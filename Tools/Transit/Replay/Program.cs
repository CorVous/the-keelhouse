using Nightjar;
using System.Reflection;
using System.Text.Json;
using UnityEngine;
using VRC.SDKBase;

var routes=JsonSerializer.Deserialize<Line[]>(File.ReadAllText("Output/routes.json"));
int failures=0;
foreach(var line in routes) {
    Console.WriteLine(line.title);
    foreach(var (hz,vr) in new[]{(15,true),(30,false),(72,true),(90,true),(120,true)}) {
        var sim=new Run(line,0,1f/hz);
        var rider=sim.rider;
        rider.vr=vr;
        var point=new Vector3(.75f,0,-1.6f);
        sim.Board(point);
        float maxError=0;
        int atRest=0;
        for(int frame=1;frame<=line.period*hz;frame++) {
            double t=(double)frame/hz;
            // Physical steps and a jump. Room yaw varies independently of avatar yaw.
            Vector3 walk=default;
            if(frame==19*hz) walk=new(-.38f,0,.3f);
            if(frame==20*hz) walk=new(0,.92f,0);
            if(frame==21*hz) walk=new(0,-.92f,0);
            point+=walk;
            rider.feet+=sim.car.rotation*walk;
            if(vr) {
                rider.roomYaw=Quaternion.Yaw(1.2f+MathF.Sin((float)t*.5f));
                rider.bodyYaw=Quaternion.Yaw(.7f*MathF.Cos((float)t*1.7f));
            }
            int before=rider.writes;
            sim.Tick(t);
            float error=(sim.car.InverseTransformPoint(rider.feet)-point).magnitude;
            maxError=Math.Max(maxError,error);
            if(!(error<.01f)) throw new Exception($"Lost deck at {t:F3}s by {error:F5}m");
            if(rider.writes-before>1) throw new Exception("Multiple pose writes");
            if(t%1==0 && line.clock.Any(c=>t-c>=1&&t-c<=15)) {
                atRest++;
                if(before!=rider.writes) throw new Exception("Pose write at rest");
            }
        }
        Console.WriteLine($"  {hz} Hz {(vr?"VR":"desktop")} | {rider.writes} moves | {atRest} rest checks | worst error {maxError*1000:F3} mm");
    }
    // Board on the exact frame of a hard network clock correction.
    foreach(int shift in new[]{-8,8}) {
        var sim=new Run(line,24,.01f);
        sim.Board(default);
        var old=sim.rider.feet;
        sim.Tick(24+shift+.01);
        float dragged=(sim.rider.feet-old).magnitude;
        if(sim.rider.writes!=1 || dragged>.25f ||
            sim.car.InverseTransformPoint(sim.rider.feet).magnitude>.001f) {
            Console.WriteLine($"  FAIL {shift:+0;-0}s clock jump carried a new rider {dragged:F2} m");
            failures++;
        }
        // Off the deck, a late-joining spectator must still see cars on time.
        var outside=new Run(line,24,.01f);
        outside.Board(new(2.5f,0,0));
        outside.Tick(24+shift+.01);
        var fresh=new Run(line,24+shift+.01,.01f);
        if(outside.rider.writes!=0 || (outside.car.position-fresh.car.position).magnitude>.001f)
            throw new Exception("Unoccupied car did not seek independently");
    }
    {
        var sim=new Run(line,23,.01f);
        sim.Board(default);
        sim.car.seats[2].riding=true;
        var seatBefore=sim.car.position;
        sim.Tick(31.01);
        if(sim.rider.writes!=0 || (sim.car.position-seatBefore).magnitude>.25f)
            throw new Exception("Moved seated player or snapped seat");
        sim.car.seats[2].riding=false;
        sim.Tick(31.02);
        if(sim.rider.writes!=1) throw new Exception("No carry on exit to deck");
        sim.Board(new(2.5f,0,0));
        sim.Tick(31.03);
        if(sim.rider.writes!=1) throw new Exception("Moved dismounted player");
        sim.Board(default);
        sim.Tick(31.04);
        if(sim.rider.writes!=2) throw new Exception("Failed reboard");
        var pos=sim.rider.feet;
        sim.Tick(39.05);
        if(sim.rider.writes!=3 || (sim.rider.feet-pos).magnitude>.25f) throw new Exception("Clock snap while riding");
        Time.deltaTime=.6f;
        var stalled=sim.car.position;
        sim.Tick(39.65);
        if(sim.rider.writes!=3 || (sim.car.position-stalled).magnitude>0) throw new Exception("Dragged after stall");
        Time.deltaTime=.01f;
        sim.Tick(39.66);
        if(sim.rider.writes!=4 || (sim.car.position-stalled).magnitude>.25f) throw new Exception("Snap after stall");
    }
}
Ferry.Check();
Console.WriteLine($"Clock correction failures: {failures}");
return failures==0?0:1;

record Line(string title,int count,float[][] route,int[] starts,float[] clock,float period,float offset,int stopCount);
class Run {
    public VRCPlayerApi rider=new();
    public Transform car;
    readonly Action update;
    readonly double epoch;
    static T[] Many<T>(int n) where T:new()=>Enumerable.Range(0,n).Select(_=>new T()).ToArray();
    public Run(Line l,double start,float dt) {
        var rail=new KeelRailway {
            period=l.period,stopCount=l.stopCount,offset=l.offset,clock=l.clock,starts=l.starts,
            route=l.route.Select(p=>new Vector3(p[0],p[1],p[2])).ToArray(),
            cars=Many<Transform>(l.count),motor=Many<AudioSource>(l.count),
            gates=Many<Transform>(l.count),pointers=Many<Transform>(l.stopCount*2)
        };
        foreach(var c in rail.cars)c.seats=Many<KeelPassenger>(4);
        car=rail.cars[0];
        Networking.LocalPlayer=rider;
        Time.deltaTime=dt;
        epoch=1000d*l.period-l.offset;
        Networking.now=epoch+start;
        Action Method(string name)=>typeof(KeelRailway).GetMethod(name,
            BindingFlags.NonPublic|BindingFlags.Instance).CreateDelegate<Action>(rail);
        update=Method("Update");
        Method("Start")();
        if(rider.writes!=0)throw new Exception("Moved on initialization");
    }
    public void Board(Vector3 local) {
        rider.feet=car.position+car.rotation*local;
        rider.origin=rider.feet-new Vector3(.72f,0,-.51f);
    }
    public void Tick(double t) {
        Networking.now=epoch+t;
        update();
    }
}
