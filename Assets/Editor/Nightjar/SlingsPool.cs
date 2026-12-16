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
    void DripRoomM(){
        var p=P(634,95.15f,-950.7f);
        var path=SpanM("Behind the beds",2.36f,4,NurseryM(17.92f,-12.5f),P(654,103.81f,-964.5f),P(658,102.75f,-961),P(658,100.74f,-954),
            P(654,99.31f,-950.7f),P(646,96.94f,-950.7f),p+X*5.55f,p+X*3.95f);
        routes.Add(("Outer pots",new[]{NurseryM(12,-12),NurseryM(16,-12.5f),path[0]+X*.3f}));
        for(int i=2;i<path.Length-1;i+=3){
            var q=path[i]-Y*.71f;
            Beam(q-RailSideM(path,i)*1.29f,q+RailSideM(path,i)*1.29f,.23f,.28f,bronze);
            BraceToStone(q,q.x>652?-Y+X*.5f:-Y+X*.84f,.27f,true);
        }
        StageM(p+X*1.78f,4.44f,5.6f,new[]{(0,0f,5.66f),(1,0f,2.69f)},navyM);
        // Sampling grate. Thin cross ribs leave a continuous line of sight under one's feet.
        var grate=ChildAt(root,"Sampling grate",p-P(2.22f,.035f,0)).gameObject.AddComponent<BoxCollider>();
        grate.size=P(3.56f,.07f,5.5f);
        for(int i=0;i<=23;i++){
            var q=p-X*(.46f+3.49f*i/23);
            Beam(q-Y*.046f-Z*2.76f,q-Y*.046f+Z*2.76f,.032f,.092f,i%4==0?bronze:gun);
        }
        for(int i=0;i<=8;i++){
            var q=p+Z*((i-4)*.685f);
            Beam(q-X*4-Y*.14f,q-X*.36f-Y*.14f,.05f,.127f,gun);
        }
        foreach(int s in sides){
            var q=p+Z*s*2.74f;
            Rail(q-X*3.95f,q-X*.43f);
            Beam(q-X*4-Y*.33f,q-X*.41f-Y*.33f,.14f,.62f,bronze);
        }
        Rail(p-X*3.95f-Z*2.74f,p-X*3.95f+Z*2.74f);
        Beam(p-X*3.95f-Z*2.8f-Y*.34f,p-X*3.95f+Z*2.8f-Y*.34f,.17f,.68f,gun);
        foreach(int s in sides){
            var v=p+Z*s*2.46f-Y*.87f;
            Beam(v-X*4.1f,v+X*4.1f,.41f,.42f,bronze);
            Beam(v-X*3.77f,v+X*6.57f-Y*3,.41f,.42f,gun);
            Beam(v+X*3.77f,v+X*6.57f-Y*3,.37f,.41f,bronze);
            BraceToStone(v+X*6.57f-Y*3,-Y+X,.36f,true);
        }
        WorkTable(p+P(1.65f,0,1.95f),3.88f,.69f,.449f,dryOak);
        var pivot=p+P(-3.71f,0,1.45f);
        Bar(pivot,pivot+Y*2.18f,.097f,gun);
        var tip=pivot+Y*2.15f-X*2.45f;
        Beam(pivot+Y*2.15f+X*.641f,tip,.179f,.178f,bronze);
        Beam(pivot+Y*1.01f,tip+X*.52f,.09f,.09f,bronze);
        var v0=pivot+Y*.913f+X*.3f;
        Beam(pivot+Y*.872f,v0,.16f,.17f,gun);
        Bar(v0-Z*.214f,v0+Z*.23f,.131f,bronze);
        for(int i=0;i<13;i++)Bar(v0-Z*.18f+Z*(.029f*i),v0-Z*.156f+Z*(.029f*i),.141f,goldM);
        Bar(v0+X*.136f,pivot+X*.44f+Y*2.24f,.014f,goldM);
        Bar(pivot+X*.44f+Y*2.24f,tip+Y*.091f,.014f,goldM);
        Bar(tip-Z*.11f,tip+Z*.11f,.106f,gun);
        Bar(tip-X*.091f,tip-X*.091f-Y*97.5f,.014f,goldM,5);
        MendPart("Sampling ledge",1,true);
        var bucket=tip-X*.091f-Y*97.5f;
        Drum(bucket-Y*.59f,bucket,.172f,.286f,copper,12);
        for(int i=0;i<6;i++){
            var q=p+P(.52f+.425f*i,.449f,2);
            Bar(q,q+Y*.278f,.081f,i%2==0?kelpM:glaze,10);
            Drum(q+Y*.278f,q+Y*.34f,.081f,.033f,glaze,10);
            Bar(q+Y*.34f,q+Y*.417f,.035f,bronze);
            Bar(q+Y*.095f,q+Y*.208f,.084f,cream,10);
        }
        MendPart("Water samples",7);
        Loop("Beneath the beds","Lower air",p,3.1f,15,.41f,.52f);
        routes.Add(("Low pool",new[]{p+X*4.26f,p,p-X*3.33f,p-X*3.33f-Z*1.9f}));
    }
 }
}
