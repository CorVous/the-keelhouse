using System;
using UdonSharpEditor;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    // A single cross-section drives the four castings and the tabletop family.
    static readonly float[] wallY={0,.033f,.083f,.15f,.31f,.59f,.81f,1.03f,1.29f,1.47f,1.55f,1.59f,1.622f,1.652f};
    static readonly float[] wallR={1,.994f,.935f,.866f,.748f,.627f,.568f,.53f,.499f,.468f,.434f,.382f,.239f,.094f};
    void CastBronze(Vector3 p,float r,int segments,Color colour){
        var skin=Shade(colour,.61f);
        for(int j=1;j<wallY.Length;j++){
            int k=j-1;
            var a=p+Y*r*wallY[k];var b=p+Y*r*wallY[j];
            Drum(a,b,wallR[k]*r,wallR[j]*r,k==0?polish:colour,segments,false);
            Drum(a,b,(wallR[k]-.078f)*r,(wallR[j]-.078f)*r,skin,segments,false);
        }
        Drum(p,p+Y*.001f,.922f*r,r,polish,segments,false);
        Bar(p+Y*1.612f*r,p+Y*1.668f*r,.27f*r,colour,segments);
        foreach(int k in new[]{1,4,7,9,11}){
            var a=p+Y*wallY[k]*r;
            Drum(a-Y*.014f*r,a+Y*.004f*r,(wallR[k]+.026f)*r,(wallR[k]+.018f)*r,polish,segments,false);
            Drum(a+Y*.004f*r,a+Y*.023f*r,(wallR[k]+.018f)*r,(wallR[k]-.008f)*r,dullGold,segments,false);
        }
    }
    // Four helically swept blades. The same blade profile is cast on each handle.
    void Screw(Vector3 hub,float radius,Color mat,int blades=4){
        Bar(hub-Z*.148f*radius,hub+Z*.148f*radius,radius*.181f,mat,16);
        for(int i=0;i<blades;i++){
            float phase=PI*2*i/blades;
            Vector3 Surface(int j,float edge,float side){
                float t=j*.1f;
                float f=.116f+.881f*t;
                float width=.049f+.173f*Sin(PI*t);
                float a=phase+.45f*t;
                var u=X*Cos(a)+Y*Sin(a);var l=-X*Sin(a)+Y*Cos(a);
                return hub+radius*(u*f+l*width*edge+Z*(side*.023f+width*edge*(1.11f-.78f*t)));
            }
            for(int j=0;j<10;j++){
                Vector3[] R(int k)=>new[]{Surface(k,-1,-1),Surface(k,0,-1),Surface(k,1,-1),Surface(k,1,1),Surface(k,0,1),Surface(k,-1,1)};
                Join(R(j),R(j+1),mat);if(j==9)Cap(R(10),polish,true);
            }
        }
    }
    void Chimes(){
        for(int n=0;n<4;n++){
            var p=Casting(n);float r=flare[n],z=pitchZ[n];string name=guild[n];
            CastBronze(p,r,72,bellTones[n]);
            var crown=p+Y*1.634f*r;
            for(int j=0;j<6;j++){
                var v=Rad(PI*j/3);
                Beam(crown+v*.196f*r,crown+Y*.171f*r+v*.101f*r,.066f*r,.058f*r,bronze);
                Beam(crown+Y*.171f*r+v*.101f*r,crown+Y*.171f*r,.062f*r,.071f*r,gun);
            }
            // A raised band of short and long strokes records the tug's call sign.
            for(int j=0;j<48;j++){
                var dir=Rad(PI*j/24);
                float dy=(j%(n+2)==0?.132f:.056f)*r;
                var a=p+Y*.64f*r+dir*.617f*r;
                Beam(a,a+Y*dy-dir*.266f*dy,.016f*r,.013f*r,polish);
            }
            // Paired raised fillets and pendants on the sound bow. Keep a bare striking patch.
            for(int j=0;j<72;j++){
                var d=Rad(PI*j/36);
                var u=Rad(PI*(j+1)/36);
                if(d.z<-.972f||u.z<-.972f)continue;
                Vector3 Lower(Vector3 v,float y)=>p+Y*(r*y)+v*r*(.87f-.7375f*(y-.15f));
                var q=Lower(d,.229f);
                var b=Lower(u,j%(n+3)==0?.294f:.248f);
                Beam(q,b,.017f*r,.014f*r,polish);
                if(j%(n+3)==0)Bar(b,b+u*.015f*r,.016f*r,polish,8);
            }
            // A cast name cartouche faces the bridge at eye level on every bell.
            float level=(31.52f-rims[n])/r;float radius=1;
            for(int k=1;k<wallY.Length;k++)if(level>wallY[k-1]&&level<=wallY[k])
                radius=Lerp(wallR[k-1],wallR[k],InverseLerp(wallY[k-1],wallY[k],level));
            var plaque=Found(93-radius*r-.031f*r-.17f,z,31.52f);
            Block(plaque+X*.54f,1.334f,.731f,3.11f,marine);
            foreach(int s in sides)foreach(int t in sides){
                var bolt=plaque+Z*1.43f*s+Y*.23f*t;
                Bar(bolt-X*.122f,bolt-X*.18f,.051f,polish,8);
            }
            Lettering(name.ToUpperInvariant(),plaque-X*.137f,-Z,.449f,polish);
            foreach(int s in sides)Block(plaque+Y*s*.355f-X*.13f,.054f,.052f,3.123f,brass);
            BellPart(name+" casting",3);
            Bar(crown,Found(93,z,55),1.32f,gun,16);
            var mount=crown+Y*.148f*r;
            Beam(mount-X*.24f*r,mount+X*.24f*r,.101f*r,.093f*r,marine);
            foreach(int s in sides)Beam(mount+X*.184f*r*s,Found(93+3*s,z,54),.52f,.69f,bronze);
            var pivot=Found(93,StrikeZ(n),rims[n]+r*.15f+9.1f);
            var tower=pivot+X*3.34f;
            var spool=tower-Y*1.05f;
            var over=Found(93,StrikeZ(n),54);
            Beam(over-X*28,over+X*28,1.35f,1.27f,gun);
            foreach(int s in sides){
                var b=pivot+X*s*1.89f;
                Beam(b,over+X*s*1.89f,.41f,.45f,marine);
                Bar(b-X*.267f,b+X*.267f,.614f,bronze,12);
                Beam(b+Y*3,over+X*s*5,.23f,.27f,bronze);
            }
            Bar(pivot-X*2.33f,pivot+X*3.47f,.279f,gun,14);
            Beam(over+X*3.34f,tower,.48f,.51f,bronze);
            Bar(tower,spool,.166f,brass,12);
            foreach(int s in sides)Bar(spool+Z*s*.83f,spool+Z*s*.83f-Y*9,.064f,gun,7);
            Eyelet(spool-Y*9,.887f,.194f,.26f,gun,18);
            Bar(spool-X*.47f,spool+X*.47f,.189f,gun);
            Beam(spool+X*.46f,spool+X*.46f-Y*9,.229f,.291f,marine);
            // The overhead drive and guide stay outboard of the inspection collar.
            for(int k=1;k<10;k++)Beam(pivot-X*1.87f+Y*k*2,pivot+X*1.87f+Y*k*2,.19f,.159f,bronze);
            var handle=ChimeHandle(n);
            Block(handle-Y*.603f,.833f,1.21f,.861f,marine);
            Block(handle-Y*.996f,1.06f,.296f,1.061f,bronze);
            Block(handle-Y*.252f-Z*.441f,.848f,.268f,.045f,brass);
            Lettering(name.ToUpperInvariant(),handle-Y*.25f-Z*.468f,X,.148f,gun);
            Block(handle-Y*.267f+X*.424f,.033f,.357f,.833f,brass);
            Lettering(name.ToUpperInvariant(),handle-Y*.265f+X*.447f,Z,.138f,gun);
            var cable=handle-X*.62f;
            Bar(handle-Y*.27f,cable-Y*.27f,.071f,bronze,10);
            Bar(cable-Y*1.24f,cable+Y*2,.078f,marine,10);
            Bar(cable+Y*2,cable+Y*(pivot.y-handle.y),.029f,brass,8);
            Bar(cable+Y*(pivot.y-handle.y),pivot-X*2.1f,.081f,bronze,10);
            for(int j=0;j<5;j++)Bar(cable+Y*(j*.61f-.79f),cable+Y*(j*.61f-.71f),.106f,brass,10);
            Bar(handle-Y*.21f,handle+Y*.21f,.164f,brass,14);
            BellPart(name+" hoist",1);
            var striker=ChildAt(root,name+" pendulum",pivot);var anvil=-Y*9.1f;
            foreach(var s in sides)Beam(X*s*.941f,anvil+X*s*.868f,.33f,.32f,marine);
            for(int j=0;j<=6;j++)Beam(X*.94f-Y*j*1.34f,-X*.94f-Y*j*1.34f,.137f,.122f,bronze);
            Bar(anvil-X*1.55f,anvil+X*1.55f,1.04f,canvasWhite,24);
            foreach(int s in sides)Bar(anvil+X*1.18f*s,anvil+X*1.34f*s,1.071f,gun,24);
            BellPart(name+" hammer",4,false,striker);
            var spoolWheel=ChildAt(root,name+" clock",spool);
            GearX(Vector3.zero,.83f,18,.277f,0,brass);
            for(int j=0;j<6;j++)Beam(Vector3.zero,DialDir(j*PI/3)*.685f,.084f,.083f,bronze);
            BellPart(name+" clockwheel",1,false,spoolWheel);
            var lead=ChildAt(root,name+" descent",spool-Y*2.09f-Z*.83f);
            Bar(-Y*.94f,Y*.94f,.55f,marine,10);
            foreach(int s in sides)Bar(Y*s*.73f,Y*s*.91f,.59f,brass,10);
            BellPart(name+" weight",1,false,lead);
            var crank=ChildAt(root,name+" pull",handle);
            Bar(Vector3.zero,Y*.369f,.043f,ox,10);Bar(Y*.321f,Y*.454f,.086f,plank,12);
            BellPart(name+" handle",0,false,crank);
            var head=pivot-Y*9.1f;
            BindChime(n,false,handle,head,striker,spoolWheel,lead,crank);
            routes.Add((name+" release",new[]{Found(93,StrikeZ(n)),Found(91.41f,StrikeZ(n)),Found(91.53f,StrikeZ(n)+1.77f)}));
            var small=TrialBell(n);
            CastBronze(small,.248f,24,bellTones[n]);
            Bar(small+Y*.395f,small+Y*.543f,.032f,bronze,10);
            Screw(small+Y*.552f,.143f,polish,n==1?3:4);
            foreach(int s in sides){
                Bar(small+X*.133f*s-Y*.024f,small+X*.133f*s+Y*.012f,.037f,brass,8);
                var up=small-Z*.251f+X*s*.073f;
                Bar(up-Y*.036f,up+Y*.24f,.013f,bronze,6);
            }
            var joint=small-Z*(.866f*.248f+.036f)+Y*.2212f;
            Bar(joint-X*.107f,joint+X*.107f,.017f,gun,8);
            BellPart(name+" model",3,false);
            var mallet=ChildAt(root,name+" tapping arm",joint);
            Bar(Vector3.zero,-Y*.184f,.013f,wood,8);
            Bar(-Y*.184f-X*.046f,-Y*.184f+X*.046f,.036f,cork,12);
            BellPart(name+" knocker",0,false,mallet);
            BindChime(n,true,small+Y*.284f,small,mallet,null,null,null);
        }
    }
    void BindChime(int n,bool quiet,Vector3 at,Vector3 contact,Transform hammer,Transform gear,Transform mass,Transform lever){
        var id=(quiet?"Try ":"Call ")+guild[n];
        var g=ChildAt(root,id,at).gameObject;
        var box=g.AddComponent<BoxCollider>();box.isTrigger=true;box.size=quiet?P(.59f,.73f,.694f):P(.828f,1,.831f);
        var sound=ChildAt(root,id+" tone",contact).gameObject.AddComponent<AudioSource>();
        sound.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(BellDir+"/"+(quiet?"Sample ":"Sounding ")+(n+1)+".wav");
        if(!sound.clip)throw new Exception(id);
        sound.playOnAwake=false;sound.loop=false;sound.volume=quiet?.34f:.59f;sound.spatialBlend=1;
        sound.minDistance=quiet?1.31f:16;sound.maxDistance=quiet?8:138;sound.rolloffMode=AudioRolloffMode.Linear;
        hammer.localRotation=Quaternion.AngleAxis(8,X);
        var a=UdonSharpUndo.AddComponent<KeelChime>(g);
        a.hammer=hammer;a.weight=mass;a.drum=gear;a.lever=lever;a.sample=quiet;a.voice=sound;
        UdonSharpEditorUtility.CopyProxyToUdon(a);
        var udon=UdonSharpEditorUtility.GetBackingUdonBehaviour(a);udon.proximity=2.54f;udon.interactText=id;
        EditorUtility.SetDirty(udon);
    }
 }
}
