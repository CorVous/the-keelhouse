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
    void FlOutside(){
        flNorth=true;
        // Use the Havens copy with the existing striped slip opening retained.
        var mf=GameObject.Find("Forewater Sounding line").GetComponent<MeshFilter>();
        var src=AssetDatabase.LoadAssetAtPath<Mesh>(WorksDir+"/Rescue opening Sounding.asset");
        var gaps=new List<VoidSpace>();
        foreach(int t in sides){
            var p=P(530+63*t,2,3262);
            gaps.Add(new VoidSpace(p-X*2.11f,p+X*2.11f,.25f,-.024f,1.28f));
        }
        BoreBatch(mf,src,gaps,"Two salt gates");
        foreach(int t in sides){
            // A branch on the outboard side of each roundel leaves the maintenance ladder clear.
            var a=P(530+428*t,36.1f,3150);
            var b=P(a.x,34,3160);var q=P(a.x,20,3377);
            Bar(a,b,1.31f,gun,14);Bar(b,q,1.25f,glaze,14);
            for(int j=0;j<=16;j++){
                var p=Vector3.Lerp(b,q,j/16f);
                Bar(p-Z*.26f,p+Z*.26f,1.49f,bronze,14);
                if(j%2==0){
                    Drum(P(p.x,-17,p.z),p-Y*1.4f,1.67f,.92f,slate,9);
                    Beam(p-Y*1.71f-Z*2,p-Y*1.71f+Z*2,2.9f,.74f,stone);
                    foreach(int s in sides)Beam(p-Y*6,p+Z*s*3-Y*1.34f,.42f,.56f,ox);
                }
            }
            var lip=q+Z*7-Y*1.11f;
            Block(q+Z*3.17f-Y*4.68f,11.1f,6.94f,7.4f,slate);
            foreach(int j in sides){
                Block(q+X*5.35f*j+Z*3.24f-Y*1.08f,.79f,2.43f,8.13f,stone);
                Block(q+X*5.35f*j+Z*3.54f+Y*.17f,.91f,.27f,8.7f,bronze);
            }
            Block(q-Z*.48f-Y,11,2.37f,.69f,stone);
            FlPart("Cutwater bypass "+t,"concrete_moss");
            var r=X*5.04f;
            Face(lip-r-Z*7,lip-r,lip+r,lip+r-Z*7,tide);
            FlSurface("Strainer "+t,0,.24f);
            flFalls.Add((lip+r,lip-r,Z,13.6f));
            Loop("Salt gate "+t,"Runoff",lip-Y*4,6,58,.82f,.78f);
        }
        var o=FlNode(5,.5f,.57f);
        var left=new[]{FlNode(0,.42f,.46f),FlNode(1,.18f,.53f),FlNode(2,.29f,.53f),FlNode(3,.21f,.49f),FlNode(4,.34f,.48f),o};
        var right=new[]{FlNode(0,.58f,.46f),FlNode(1,.8f,.53f),FlNode(2,.74f,.54f),FlNode(3,.85f,.53f),FlNode(4,.64f,.51f),o};
        flPads.AddRange(left);flPads.AddRange(right);
        foreach(int t in sides){
            var side=t<0?left:right;var post=P(530+t*63,2,3261.72f);
            FlWay("Gauging stairs "+t,post,post+Z*7,post+Z*72+Y*11.1f,post+Z*91+Y*12.39f,side[0]);
            var deck=P(530+t*411,14.39f,3388);
            FlWay("Brine walk "+t,side[0],FlNode(0,t<0?.28f:.72f,.48f),FlNode(0,t<0?.13f:.87f,.51f),deck);
            FlDeck("Bypass "+t,deck);
            for(int j=0;j<5;j++)FlDeck("Salt "+t+" "+j,side[j]);
            var camp=side[3]+Z*8.98f;
            flPads.Add(camp);flPaths.Add(camp);
            FlDeck("Camp "+t,camp);FlHut("Storm "+t,camp,t<0?H("A73F26"):H("317579"),false);
            routes.Add(("Canvas "+t,new[]{side[3],camp,camp-X*1.55f}));
            var edge=side[2];
            FlWay("Tide fork "+t,edge+Z*4.33f,edge+Z*12-Y*1.17f);
        }
        FlTrack("East brine",right,new[]{.73f,.83f,.81f,.74f,.58f});
        FlTrack("West brine",left,new[]{.25f,.22f,.19f,.28f,.39f});
        FlWay("Strainers",left[0],FlNode(0,.5f,.51f),right[0]);
        FlWay("Dune crossing",left[2],FlNode(2,.38f,.37f),FlNode(2,.56f,.61f),right[2]);
        FlDeck("North point",o);
        var tip=FlNode(5,.5f,1);FlWay("North slip",o,tip+Z*4);
        TideRamp("North fan",tip+Z*24-Y*(tip.y+2.47f),tip+Z*3.78f,1.49f);
        for(int i=0;i<6;i++)FlField(i);
    }
 }
}
