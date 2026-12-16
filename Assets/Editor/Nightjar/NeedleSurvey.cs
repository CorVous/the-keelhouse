using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Nightjar {
 internal sealed partial class Keelhouse {

    const string NkOut=Out+"/Needle",NkScene="Assets/Scenes/Keelhouse Needle.unity",NkDir=Dir+"/Needle",NkName="The eye of the bridge";
    static readonly Vector3 nkA=P(207,11,160),nkB=P(491,44,294),nkC=P(899,49,620);
    static readonly Vector3 nkF=FlatDir(nkB-nkA),nkG=FlatDir(nkC-nkB);
    static readonly float nkTurn=Vector3.ProjectOnPlane(nkB-nkA,Y).magnitude,nkEnd=nkTurn+Vector3.ProjectOnPlane(nkC-nkB,Y).magnitude;
    static Vector3 NkForward(float s)=>s<nkTurn?nkF:nkG;
    static Vector3 NkRight(float s)=>Vector3.Cross(Y,NkForward(s));
    static Vector3 Nk(float s,float x=0,float h=0){
        Vector3 at=s<nkTurn?nkA+nkF*s+Y*(33*InverseLerp(16,nkTurn,s)):
            nkB+nkG*(s-nkTurn)+Y*(5*InverseLerp(nkTurn,nkEnd-16,s));
        return at+x*NkRight(s)+h*Y;
    }
    static float[] NkFeet(){
        var d=new List<float>{8};
        for(int j=0;j<4;j++)d.Add(16+(j+.5f)*(nkTurn-16)/4);
        for(int j=0;j<6;j++)d.Add(nkTurn+(j+.5f)*(nkEnd-nkTurn-16)/6);
        d.Add(nkEnd-8);return d.ToArray();
    }
    [MenuItem("Tools/Nightjar/Survey needle")]
    static void NkSurvey(){
        var s=SceneManager.GetActiveScene();
        if(s.path!=HazeScene||EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Open Air first");
        Physics.SyncTransforms();Directory.CreateDirectory(NkOut);
        var lines=new List<string>{"From\tTo\tObject\tPart"};
        var near=new Dictionary<string,List<int>>();
        for(int n=0;n<=nkEnd;n+=2){
            var point=Nk(n);
            foreach(var c in Physics.OverlapBox(point+Y*2,P(29,35,1.05f),Quaternion.LookRotation(NkForward(n)),~0,QueryTriggerInteraction.Ignore)){
                string key=c.transform.root.name+"\t"+c.name;
                if(!near.ContainsKey(key))near.Add(key,new List<int>());
                near[key].Add(n);
            }
        }
        foreach(var item in near)lines.Add($"{item.Value.Min()}\t{item.Value.Max()}\t{item.Key}");
        File.WriteAllLines(NkOut+"/Neighbours.tsv",lines);
        File.WriteAllLines(NkOut+"/Pier heads.txt",NkFeet().Select(f=>$"{f:F4} {Nk(f):F3}"));
        var deck=new List<string>();
        for(int n=0;n<=nkEnd;n+=2){
            for(int col=-1;col<2;col++){
                var p=Nk(n,col*5);var hits=Physics.RaycastAll(p+Y*2.5f,-Y,4,~0,QueryTriggerInteraction.Ignore);
                foreach(var hit in hits)deck.Add($"{n}\t{col}\t{hit.point.y-p.y:F4}\t{hit.collider.name}");
            }
        }
        File.WriteAllLines(NkOut+"/Deck.tsv",deck);
        NkPhotos("Before");
    }
    static void NkPhotos(string suffix){
        HazePhotos(suffix,NkOut,shot=>{
            void Eye(string id,float s,float x,float y,float t,float a=0,float b=2.6f,float vf=66)=>shot(id,Nk(s,x,y),Nk(t,a,b),vf);
            shot("01 Along the Sound",P(530,95,603),P(530,34,-541),77);
            shot("02 From the south",P(584,15,-51),P(511,41,310),54);
            shot("03 North bank",P(421,5,618),P(577,49,366),45);
            Eye("04 West rise",31,1,1.6f,85,0,4);
            Eye("05 Approach",201,-3.6f,1.62f,318,0,6,58);
            Eye("06 The turn",309,-1,1.62f,396,0,6);
            Eye("07 Eastern end",809,1.8f,1.62f,752,0,6);
            Eye("08 Middle",399,2,1.63f,458,1,6);
            Eye("09 Back to Lockwater",318,3.3f,1.62f,175,0,3,59);
            Eye("10 Bearings",531,-60,-28,520,0,1,61);
            Eye("11 Boat",469,64,-42,526,0,-17,63);
            Eye("12 Under the truss",226,-49,-31,202,0,-11,62);
            Eye("13 Channel",585,-4,1.63f,673,-1,5,61);
            Eye("14 East stairs",763,127,62,609,0,4,58);
            Eye("15 Spring arcade",821,0,1.6f,880,0,1);
            Eye("16 West threshold",51,2,1.64f,6);
            Eye("17 Below",535,16,-6.4f,566,16,-6);
            Eye("18 Above the span",433,-163,137,511,0,3,62);
        });
    }
 }
}
