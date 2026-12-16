using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    void RainFn(){
        var o=rainStage;
        var seat=o+Z*2.29f+X*2.57f;
        for(int i=0;i<4;i++){
            var v=seat+X*(i-1.5f)*.146f+Y*.483f;
            WetBoard(v-Z*1.134f-X*.071f,v+Z*1.134f-X*.071f,v+Z*1.134f+X*.071f,v-Z*1.134f+X*.071f,plank);
        }
        foreach(int s in sides){
            var v=seat+Z*.927f*s;
            Block(v+Y*.209f,.497f,.418f,.16f,gun);
            Beam(v+X*.244f,v+X*.398f+Y*1.06f,.091f,.115f,tide);
        }
        for(int i=0;i<3;i++)Block(seat+X*(.29f+.02f*i)+Y*(.692f+.134f*i),.066f,.123f,2.27f,wood);
        foreach(int s in sides){
            var a=o+X*s*3.51f;
            for(int j=-1;j<=1;j++){
                var q=a+Z*3.41f*j;
                Bar(q,q+Y*.951f,.089f,wetPine);
                Bar(q+Y*.89f,q+Y, .107f,bronze);
                if(j<1)WetCord(q+Y*.88f,q+Y*.88f+Z*3.41f,.154f,.029f,wood);
            }
        }
        MarkFn("Rain seat",true);
        var falls=new List<(Vector3,Vector3)>();
        var log=new List<string>();
        for(int i=0;i<6;i++){
            int sign=i<3?-1:1;
            int j=i%3;
            var a=o+P(sign*(2.43f+.337f*Sin(i*2.6f)),.04f,(j-1)*1.37f-.861f);
            float r=new[]{.51f,.419f,.384f,.47f,.347f,.302f}[i];
            float h=.51f+.218f*(i%3)+.12f*Sin(i*2);
            var c=a+Y*h;
            Drum(a,a+Y*.139f,r*.78f,r*.68f,wetPine,24);
            Drum(a+Y*.139f,c,r*.66f,r*.29f,wetWhite,24);
            for(int k=0;k<6;k++){
                var v=Horiz(k*PI/3);
                Bar(a+Y*.106f+v*r*.73f,c+v*r*.35f,.022f,tide);
            }
            WetTag(0);
            var bottom=c+Y*.037f;
            Bar(c-Y*.039f,bottom,.46f*r,bronze,26);
            Drum(bottom,bottom+Y*.17f,.42f*r,r,ochre,32,false);
            Drum(bottom+Y*.17f,bottom+Y*.33f,r,r*1.035f,bronze,32,false);
            Bar(bottom+Y*.323f,bottom+Y*.351f,r*1.061f,ochre,32);
            WetTag(3);
            var surface=bottom+Y*.359f;
            Bar(surface-Y*.01f,surface,.983f*r,tide,32);
            Drum(surface,surface+Y*.043f,r,r*1.071f,cream,32,false);
            WetTag(5);
            var hit=Physics.RaycastAll(P(surface.x,surface.y+1,o.z),Y,36).Where(q=>q.collider.name.StartsWith("Bloom Joined branches")).OrderBy(q=>q.distance).FirstOrDefault();
            if(!hit.collider)throw new Exception("Missing arch "+a);
            var inlet=hit.point;
            var p=P(a.x,inlet.y-.37f-.31f*Abs(o.z-a.z),a.z);
            Drum(inlet+Y*.22f,inlet-Y*.17f,.33f,.183f,tide,18);
            Bar(inlet-Y*.17f,p,.129f,bronze,12);
            Bar(inlet+Y*.14f,p+Y*.133f,.049f,wetPine,8);
            log.Add(i+" | "+inlet+" | "+p+" | "+hit.collider.name+" | "+(p.y-surface.y-.561f).ToString("F2")+" m");
            Drum(p+Y*.24f,p-Y*.19f,.49f,.31f,tide,18);
            Drum(p-Y*.19f,p-Y*.495f,.39f,.07f,bronze,18);
            Bar(p-Y*.495f,p-Y*.561f,.095f,ochre,12);
            // Tally the cups by pitch on an enamel band. Tie a pair of carrying eyes through the lip.
            WetTag(3);
            Bar(bottom+Y*.212f,bottom+Y*.291f,r*1.036f,tide,32);
            for(int l=0;l<=i;l++){
                var v=bottom+Y*.249f+Horiz((sign==1?PI:0)+(l-i*.5f)*.186f)*r*1.039f;
                Bar(v-Y*.026f,v+Y*.026f,.012f,cream);
            }
            foreach(int s in sides){
                var hinge=bottom+Y*.262f+Z*s*r;
                WetLoop(hinge+Z*s*.073f,X,.097f,.018f,ochre,16);
                foreach(int u in sides)Bar(hinge+X*.093f*u-Z*s*.038f,hinge+X*.093f*u+Z*s*.091f,.021f,bronze);
            }
            foreach(float t in new[]{.109f,.145f}){
                float radius=r*Lerp(.42f,1,t/.17f)+.022f;
                Bar(bottom+Y*t,bottom+Y*(t+.011f),radius,bronze,32);
            }
            falls.Add((p-Y*.561f,surface+Y*.009f));
            WetTag(3);
        }
        MarkFn("Six catch basins",true);
        File.WriteAllLines(FnOut+"/Drops.txt",log);
        var uv=new List<Vector4>();
        for(int i=0;i<6;i++){
            var (p,q)=falls[i];
            Drum(p-Y*.062f,p+Y*.086f,.027f,.004f,cream,7);
            while(uv.Count<verts.Count)uv.Add(new Vector4(p.y-q.y,i,0,0));
            for(int k=0;k<24;k++){
                var a=Horiz(k*PI/12);var b=Horiz((k+1)*PI/12);
                Face(q+a,q+b,q+b*.951f,q+a*.951f,cream);
                while(uv.Count<verts.Count){
                    var dir=verts[uv.Count]-q;
                    uv.Add(new Vector4(p.y-q.y,i,dir.x,dir.z));
                }
            }
        }
        var m=WorksMesh("Fen Rain threads");m.SetUVs(0,uv);EditorUtility.SetDirty(m);
        const string path=FnDir+"/Rain threads.mat";
        var shader=Shader.Find("Nightjar/Falling into a bowl");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new Exception("Rain shader");
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
        var g=Mount(root,m,mat,Vector3.zero);g.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        GameObjectUtility.SetStaticEditorFlags(g,0);
    }
    void ListenFn(){
        void Sound(string file,Vector3 point,float volume,float reach){
            var origin=ChildAt(root,file,point);
            var src=origin.gameObject.AddComponent<AudioSource>();
            src.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(FnDir+"/"+file+".wav");
            if(!src.clip||src.clip.channels!=1)throw new Exception(file);
            src.spatialBlend=1;src.dopplerLevel=0;src.loop=true;src.playOnAwake=true;src.volume=volume;
            src.rolloffMode=AudioRolloffMode.Linear;src.minDistance=2;src.maxDistance=reach;
        }
        Sound("Rain cups",rainStage+Y, .153f,17);
        Sound("Reed beds",fenHide+Z*4+Y,.16f,23);
        Sound("First return",P(-199,2,-288),.219f,21);
        Sound("Late return",P(-189,1,-291),.192f,23);
    }
 }
}
