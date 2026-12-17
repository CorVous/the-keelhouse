using Nightjar;
using System.Reflection;
using System.Text.Json;
using UnityEngine;
using VRC.SDKBase;

// Exercise the shipping Update instead of transcribing its motion and contact logic.
sealed class Ferry {
    record Course(string title, float[][] piers, float[][] rotations);
    readonly KeelCrossing driver;
    readonly VRCPlayerApi player = new();
    readonly Transform deck;
    readonly Action update;
    readonly int boat;
    const double Epoch=252_000_000d; // divisible by both cycle lengths
    static T[] Many<T>(int n) where T:new()=>Enumerable.Range(0,n).Select(_=>new T()).ToArray();

    Ferry(Course c,int index,bool vr,double t) {
        boat=index;
        driver=new KeelCrossing {
            launches=Many<Transform>(2),bars=Many<Transform>(4),shores=Many<Transform>(4),
            drums=Many<Transform>(2),winches=Many<AudioSource>(2),seats=Many<KeelPassenger>(12),
            piers=c.piers.Select(p=>new Vector3(p[0],p[1],p[2])).ToArray()
        };
        for(int k=0;k<2;k++)driver.launches[k].rotation=new Quaternion(c.rotations[k][0],c.rotations[k][1]);
        deck=driver.launches[index];
        player.vr=vr;
        Action Method(string name)=>typeof(KeelCrossing).GetMethod(name,
            BindingFlags.Instance|BindingFlags.NonPublic).CreateDelegate<Action>(driver);
        update=Method("Update");
        Method("Start")();
        Tick(t,1f/90);
        if(player.writes!=0)throw new Exception("Moved player at initialization");
    }
    void Board(Vector3 point) {
        player.feet=deck.position+deck.rotation*point;
        player.origin=player.feet-new Vector3(.82f,.01f,-.67f);
    }
    void Tick(double t,float dt) {
        Networking.LocalPlayer=player;
        Networking.now=Epoch+t;
        Time.deltaTime=dt;
        update();
        for(int i=0;i<4;i++){
            float gate=driver.bars[i].localPosition.y;
            if(driver.shores[i].localPosition.y!=gate)throw new Exception("Shore and deck bars diverged");
            if(gate<-.00001f && Vector3.Distance(driver.launches[i/2].position,driver.piers[i])>.001f)
                throw new Exception("Gate opened away from pier");
        }
    }
    void RoundTrip(Course c,int hz,int leg,int dwell) {
        var point=new Vector3(.72f,0f,-2.25f);
        Board(point);
        float error=0,join=0;
        int rest=0,joins=0;
        for(int frame=1;frame<=2*leg*hz;frame++) {
            double t=(double)frame/hz;
            int f=frame%(leg*hz);
            Vector3 step=default;
            if(f==(dwell+4)*hz)step=new(.39f,0,.49f);
            if(f==(dwell+5)*hz)step=new(0,1.05f,0);
            if(f==(dwell+6)*hz)step=new(0,-1.05f,0);
            if(f==(dwell+8)*hz)step=new(-.39f,0,-.49f);
            point+=step;
            player.feet+=deck.rotation*step;
            player.bodyYaw=Quaternion.Yaw(1.6f*MathF.Sin((float)t*1.3f));
            player.roomYaw=Quaternion.Yaw(-.7f+.9f*MathF.Cos((float)t*.35f));
            var yaw=player.bodyYaw;
            int writes=player.writes;
            Tick(t,1f/hz);
            if(player.bodyYaw!=yaw)throw new Exception("Ferry changed body yaw");
            if(f>=hz&&f<(dwell-1)*hz) {
                rest++;
                if(player.writes!=writes)throw new Exception("Moved a docked player");
            }
            error=Math.Max(error,(deck.InverseTransformPoint(player.feet)-point).magnitude);
            if(frame%(5*hz)==0) {
                var fresh=new Ferry(c,boat,player.vr,t);
                join=Math.Max(join,Vector3.Distance(fresh.deck.position,deck.position));
                joins++;
            }
        }
        Console.WriteLine($"{c.title} boat {boat+1} {hz} Hz {(player.vr?"VR":"desktop")} | {player.writes} moves | {rest} at rest | {joins} join samples | worst foot error {error*1000:F3} mm | clock gap {join*1000:F3} mm");
        if(!float.IsFinite(error+join)||error>.01f||join>.035f||rest==0||player.writes==0)
            throw new Exception("Outside ride tolerances");
    }
    void ClockChange(Course c,double t,int correction) {
        Board(default);
        var old=deck.position;
        Tick(t+correction+.01,.01f);
        if(player.writes!=1||(deck.position-old).magnitude>.16f)throw new Exception("Clock snap at boarding");
        old=deck.position;
        Tick(t+correction+.61,.6f);
        if(player.writes!=1||(deck.position-old).magnitude>0)throw new Exception("Dragged after stall");
        Tick(t+correction+.62,.01f);
        if(player.writes!=2||(deck.position-old).magnitude>.16f)throw new Exception("Snap at resume");
        driver.seats[boat*6].riding=true;
        Tick(t+correction+.63,.01f);
        if(player.writes!=2)throw new Exception("Moved seated player");
        driver.seats[boat*6].riding=false;
        Board(default);
        Tick(t+correction+.64,.01f);
        if(player.writes!=3)throw new Exception("Missed seat exit");
        Board(new Vector3(2.9f,0,6.9f)); // outside the tapered bow
        Tick(t+correction+.65,.01f);
        var fresh=new Ferry(c,boat,player.vr,t+correction+.65);
        if(player.writes!=3||Vector3.Distance(deck.position,fresh.deck.position)>.001f)
            throw new Exception("Carried a swimmer or missed empty resync");
    }
    public static void Check() {
        var courses=JsonSerializer.Deserialize<Course[]>(File.ReadAllText("Output/ferries.json"));
        if(courses.Length!=2)throw new Exception("Missing ferry");
        foreach(var c in courses) {
            bool practice=c.title=="Keelhouse Trials";
            int leg=practice?42:126,dwell=practice?12:24;
            for(int boat=0;boat<2;boat++) {
                foreach(var hz in new[]{15,30,72,90,120})new Ferry(c,boat,hz!=30,0).RoundTrip(c,hz,leg,dwell);
                foreach(bool vr in new[]{true,false})foreach(int jump in new[]{-8,8})
                    new Ferry(c,boat,vr,dwell+14).ClockChange(c,dwell+14,jump);
            }
        }
    }
}
