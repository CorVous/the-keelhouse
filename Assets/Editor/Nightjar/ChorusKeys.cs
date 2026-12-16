using UnityEngine;
using UnityEditor;
using UdonSharpEditor;
using VRC.Udon;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    static void KeyOn(Transform t,KeelChorus bank,int number,bool desk,Vector3 size){
        var hit=t.gameObject.AddComponent<BoxCollider>();hit.size=size;hit.isTrigger=true;
        var key=UdonSharpUndo.AddComponent<KeelKey>(t.gameObject);
        key.bank=bank;key.number=number;key.console=desk;
        UdonSharpEditorUtility.CopyProxyToUdon(key);var backing=UdonSharpEditorUtility.GetBackingUdonBehaviour(key);
        backing.proximity=desk?2.04f:2.86f;backing.interactText="Sound "+calls[number];EditorUtility.SetDirty(backing);
    }
    static AudioSource NoteAt(Transform parent,int i,bool desk,Vector3 p){
        var sound=ChildAt(parent,(desk?"Return ":"Bore ")+(i+1),p).gameObject.AddComponent<AudioSource>();
        sound.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(ChoirDir+"/Voice "+(i+1).ToString("00")+".wav");
        if(!sound.clip)throw new System.Exception("Missing note "+i);
        sound.playOnAwake=false;sound.spatialBlend=1;sound.volume=desk?.51f:.69f;
        sound.rolloffMode=AudioRolloffMode.Linear;sound.minDistance=desk?2:26;sound.maxDistance=desk?19:137;
        sound.dopplerLevel=0;return sound;
    }
    void FitStop(KeelChorus bank,int i){
        var c=Well(i);var at=i==0?V(30.21f,7.47f,0):Pier(i);
        var u=i==0?-X:Balcony(i);var w=Vector3.Cross(Y,u);
        var center=i==0?V(0,15,0):c+u*48+Y*8;
        bank.pressure[i]=(10-i)*9.7f+i%2*2.1f;
        bank.pipes[i]=NoteAt(root,i,false,center);
        var key=V(30.501f,7.095f,(i-5)*.121f);
        bank.chest[i]=NoteAt(root,i,true,key);
        var handle=ChildAt(root,"Stop "+(i+1).ToString("00"),key);
        KeyOn(handle,bank,i,true,P(.109f,.21f,.115f));
        bool coral=i==2||i==7;
        Block(Vector3.zero,.134f,.15f,.094f,coral?rose:wax);
        Block(X*.069f,.012f,.037f,.055f,coral?ox:bronze);
        bank.keys[i]=Mount(handle,WorksMesh(calls[i]+" key"),CoachPaint(),Vector3.zero).transform;
        if(i>0){
            var p=at+u*3.75f;
            Drum(p,p+Y*.94f,.392f,.293f,bronze,12);
            Drum(p+Y*.92f,p+Y*1.19f,.493f,.488f,gun,16);
            var knob=p+Y*1.23f;
            Bar(knob,knob+Y*.126f,.261f,coral?rose:gilt,16);
            RingAt(knob,.338f,.057f,brass,16);
            KeyOn(ChildAt(root,"Pilot "+(i+1).ToString("00"),knob),bank,i,false,P(.72f,.52f,.72f));
            var name=p+u*.59f+Y*1.71f;
            Beam(name-w*2.19f,name+w*2.19f,.129f,.71f,deep);
            Lettering(calls[i].ToUpper(),name-u*.076f,w,.324f,cream);
            foreach(int s in sides){
                var m=name+w*s*1.84f;
                Bar(m-Y*1.74f,m+Y*.38f,.064f,bronze);Lantern(m+Y*.55f,false,coral);
                Bar(center+w*s*2.82f-Y*6,center+w*s*2.82f+Y*6,.155f,gilt);
            }
        }
        var mouth=i==0?V(-49,9,0):center;
        var fixedAt=mouth-Y*3.42f;
        Drum(fixedAt-Y*16,fixedAt,3.36f,2.96f,gun,24);
        Drum(fixedAt,fixedAt+Y*1.21f,3.57f,3.79f,bronze,24);
        Drum(fixedAt+Y*1.21f,fixedAt+Y*1.46f,3.85f,3.84f,slate,24);
        foreach(int s in sides){
            Bar(mouth+w*s*4-Y*4,mouth+w*s*4+Y*7,.32f,brass);
            Beam(mouth+w*s*4+Y*6,mouth+w*s*4+Y*6+u*6,1.2f,1.35f,gun);
        }
        Beam(mouth-w*4+Y*6.77f,mouth+w*4+Y*6.77f,.79f,1.02f,bronze);
        HallPart(i,"pilot valve",2);
        Drum(-Y*4.28f,-Y*1.78f,2.62f,2.61f,iron,24);
        Drum(-Y*1.84f,-Y*1.36f,3.98f,3.93f,coral?ox:glaze,32);
        Drum(-Y*1.34f,Y*.75f,3.17f,1.62f,gilt,24);
        Bar(Y*.7f,Y*6.68f,.47f,gun,12);
        for(int j=0;j<6;j++)Bar(Y*(1+j*.61f),Y*(1.36f+j*.61f),.67f,j==i%6?lamp:copper,12);
        var hanger=ChildAt(root,"Valve travel "+(i+1),mouth);
        bank.valves[i]=Mount(hanger,WorksMesh(calls[i]+" piston"),CoachPaint(),Vector3.zero).transform;
    }
    void Concert(KeelChorus bank){
        bank.keys=new Transform[11];bank.pipes=new AudioSource[11];bank.chest=new AudioSource[11];bank.valves=new Transform[11];bank.pressure=new float[11];
        for(int j=0;j<11;j++)FitStop(bank,j);
        bank.echo=root.Find(calls[3]+"/Horn return").GetComponent<AudioSource>();
        var tongue=GameObject.Find(VoiceRoot+"/"+Tongue).transform;
        var top=ChildAt(root,"Swing joint",V(.62f,22.59f,0));
        tongue.SetParent(top,true);bank.tongue=top;
        // Mechanical shorebird and its sliding two-colour register.
        var slide=ChildAt(root,"Coral register",V(30.087f,6.727f,0));
        Block(Vector3.zero,.47f,.096f,1.24f,wood);
        for(int i=0;i<11;i++){
            var q=X*.242f+Z*(i-5)*.103f;
            Block(q,.023f,.077f,.084f,i==2||i==7?rose:brass);
        }
        bank.drawer=Mount(slide,WorksMesh("Rising tally"),CoachPaint(),Vector3.zero).transform;
        var pivot=V(30.7f,8.407f,0);
        Bar(pivot-Y*.19f,pivot,.041f,bronze);
        Drum(pivot-Z*.16f,pivot+Z*.15f,.039f,.077f,glaze,12);
        Bar(pivot+Z*.108f,pivot+Z*.137f+Y*.088f,.038f,brass);
        Drum(pivot+Z*.126f+Y*.089f,pivot+Z*.281f+Y*.082f,.038f,.004f,gilt,10);
        foreach(int s in sides)Bar(pivot+Z*.14f+Y*.098f,pivot+Z*.14f+Y*.098f+X*.04f*s,.01f,black);
        HallPart(0,"shorebird",2,false);
        bank.wings=new Transform[2];
        for(int i=0;i<2;i++){
            int sign=i==0?-1:1;
            for(int j=0;j<9;j++){
                var q=Z*(j-4)*.019f;
                var tip=P(sign*(.047f+j*.006f),.219f+.054f*Sin(j*.36f),-.211f+j*.041f);
                Beam(q,tip,.026f,.012f,j%3==1?rose:gilt);
            }
            var pivotPoint=ChildAt(root,"Wing pivot "+i,pivot+X*.05f*sign);
            bank.wings[i]=Mount(pivotPoint,WorksMesh("Fan "+i),CoachPaint(),Vector3.zero).transform;
        }
        UdonSharpEditorUtility.CopyProxyToUdon(bank);EditorUtility.SetDirty(UdonSharpEditorUtility.GetBackingUdonBehaviour(bank));
    }
 }
}
