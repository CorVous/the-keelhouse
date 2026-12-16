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
    void GillWays(){
        const string body="07  Calcified bearing trees";
        var filter=GameObject.Find(Root+"/"+body).GetComponent<MeshFilter>();
        var source=AssetDatabase.LoadAssetAtPath<Mesh>(Dir+"/"+body+".asset");
        BoreBatch(filter,source,new List<VoidSpace>{new VoidSpace(GM(-44,0),GM(-104,0),1.47f,.44f,3.37f)},"Market pierced toe");
        Physics.SyncTransforms();
        var road=MarketRoad(-698);
        var a=road-X*4.98f;
        var passage=new List<Vector3>{a,a-X*9};
        for(int i=1;i<=18;i++)passage.Add(Vector3.Lerp(a-X*9,GM(-32,-13),i/18f));
        passage.Add(GM(-39.36f,-13));
        Span("Gills from West Lock",passage.ToArray(),4.26f,.569f,0,33,-10);
        routes.Add(("To the market",new[]{road,a-X*6}));
        foreach(int s in sides){
            var post=a-X*8+Z*2.07f*s;
            Beam(post-Y*.3f,post+Y*4.4f,.173f,.151f,jGreen);
            Beam(post+Y*2.61f,post+Y*3.5f-Z*s*.9f,.103f,.094f,jGold);
            GillLamp(post+Y*4.61f,.19f);
            for(int i=2;i<passage.Count-1;i+=4){
                var p=passage[i]+Z*s*2.074f;Beam(p,p+Y*1.36f,.079f,.084f,jDark);
                GillLamp(p+Y*1.46f,.105f);
            }
        }
        GillSign(a-X*8+Y*3.7f,Z,"UNDERMARKET",.498f,jGreen);
        GillPart("West Lock arch",0);
        StageM(GM(-45.5f,0),13,36,new[]{(0,0f,3.3f),(1,-13f,4.41f),(3,2.5f,4.46f)},H("937960"));
        GillPart("Quay",1,true);
        for(int j=-17;j<18;j+=4){
            var p=GM(-40,j,-.86f);var q=GM(-55,j,-1.4f);
            Beam(p,q,.39f,.786f,jDark);
            Bar(p,GM(-55,j,-12),.225f,jGreen,8);
            for(int k=0;k<4;k++)Beam(p-X*(k*3.5f),p-X*(k*3.5f)-Y*1.41f,.205f,.235f,jBrass);
        }
        for(int j=0;j<144;j++){
            var p=GM(-45.5f,-17.875f+j*.25f);
            Block(p+Y*.006f,12.85f,.014f,.242f,j%7==3?H("786654"):j%4==0?H("89735E"):H("947D65"));
            foreach(float x in new[]{-5.67f,1.47f,5.67f})
                Drum(p+X*x+Y*.013f,p+X*x+Y*.018f,.014f,.014f,jDark,5);
        }
        GillPart("Bolted quay",1);
        foreach(int j in new[]{-17,-9,-4,2,8,14,17}){
            var p=GM(-39.16f,j);
            Beam(p,p+Y*1.331f,.122f,.129f,jDark);
            GillLamp(p+Y*1.448f);
        }
        GillPart("Quay lights",2);
        routes.Add(("Counter street",new[]{GM(-39.3f,-13),GM(-43,-13),GM(-43,17.69f)}));
        var r=GillWalk(-558,0);
        var arc=new List<Vector3>{GM(-43,17.91f),GM(-43,25,.6f),GM(-46,34,1.5f),GM(-57,52,4),GM(-77,90,8),GM(-96,121,10),GM(-119,146,11),GM(-151,159,14),GM(-190,159,17),GM(-231,154,19),GM(-266,144,20.81f),GM(-311,127,22.588f),r+X*6,r+X*1.88f};
        Span("Along the open palms",arc.ToArray(),4.24f,.71f,0,29,-11,(j,d)=>j==arc.Count-1);
        routes.Add(("North arc to Port",new[]{GM(-43,13),arc[0],arc[1]}));
        routes.Add(("Gallery meeting",new[]{r+X*5,r}));
        for(int i=0;i<arc.Count-1;i++){
            var axis=(arc[i+1]-arc[i]).normalized;var right=Vector3.Cross(Y,axis).normalized;
            var q=(arc[i]+arc[i+1])*.5f+right*1.98f;
            Beam(q,q+Y*1.21f,.14f,.15f,jDark);GillLamp(q+Y*1.38f,.166f);
        }
        GillSign(r+X*14+Y*3.63f,Z,"UNDERMARKET",.437f,jGreen);
        foreach(int s in sides)Beam(r+X*14+Z*2*s,r+X*14+Z*2*s+Y*3.69f,.121f,.139f,jDark);
        GillPart("North channel lamps",2);
        // A real lining closes the bore in the existing stone. Both mouths open onto a deck.
        Block(GM(-79,0,-.29f),54.2f,.58f,3.47f,wood);
        Block(GM(-78,0,3.47f),52,.454f,3.5f,jDark);
        foreach(int s in sides)Block(GM(-78,s*1.524f,1.68f),52.25f,3.79f,.44f,H("604E42"));
        GillPart("Inspection passage",1,true);
        foreach(int s in sides){
            for(int i=0;i<14;i++){
                var p=GM(-52.15f-i*3.956f,s*1.252f);
                Beam(p,p+Y*3.25f,.141f,.156f,jGreen);
                Beam(p+Y*2.67f,p+Y*3.18f-s*Z*.586f,.119f,.092f,bronze);
                if(s>0)Beam(p+Y*3.155f,p+Y*3.155f-Z*2.56f,.149f,.16f,jGreen);
                if(i%2==(s+1)/2)GillLamp(p+Y*2.54f-Z*s*.127f,.123f);
                Bar(p-Z*s*.087f+Y*.825f,p-Z*s*.087f+Y*.976f,.076f,jBrass);
            }
            Bar(GM(-52,s*1.16f,.951f),GM(-104,s*1.16f,.951f),.041f,jBrass);
        }
        GillPart("Inspection ribs",0);
        StageM(GM(-110,0),8,18,new[]{(1,0f,3.55f)},plank);
        GillPart("Whisper chamber",1,true);
        for(int i=-2;i<=2;i++){
            var p=GM(-110,i*3.68f,-.68f);
            Beam(p-X*23,p+X*18,.449f,.684f,jDark);
            Beam(p-X*21-Y*7,p,.483f,.461f,jBrass);
        }
        Block(GM(-110,0,1.11f),3,.101f,.97f,jBrass);
        foreach(int s in sides)Beam(GM(-110+s*1.25f,0),GM(-110+s*1.25f,0,1.07f),.23f,.272f,jGreen);
        for(int j=-4;j<=4;j++){
            var p=GM(-110+j*.284f,0,1.17f);
            var k=j+5;
            Drum(p,p+Y*.076f,.087f,.113f,bronze,12);
            Drum(p+Y*.077f,p+Y*(.14f+k*.029f),.103f,.071f,j==0?jLamp:pearl,12);
            Drum(p+Y*(.14f+k*.029f),p+Y*(.172f+k*.029f),.091f,.079f,jGold,12);
        }
        GillPart("Nine samples",2,true);
        // The hinged brass comb compares a living specimen against eight fired standards.
        foreach(int s in sides){
            var basePt=GM(-110+1.398f*s,.372f,1.16f);
            Drum(basePt,basePt+Y*.065f,.083f,.077f,jBrass,12);
            Bar(basePt,basePt+Y*.894f,.026f,jDark);
            Bar(basePt+Y*.848f,basePt+Y*.848f-Z*.38f,.024f,jBrass);
            Beam(basePt+Y*.51f,basePt+Y*.836f-Z*.31f,.024f,.025f,bronze);
            GillLamp(basePt+Y*.735f-Z*.373f,.102f);
            var foot=GM(-110+3.89f*s,0);
            for(int i=-1;i<=1;i++){
                var p=foot+Z*i*6.46f;
                Beam(p-Y*.38f,p+Y*2.72f,.132f,.132f,jGreen);
                Beam(p+Y*2.65f,p+Y*2.65f-X*s*1.18f,.112f,.151f,jBrass);
                Beam(p+Y*1.79f,p+Y*2.65f-X*s*.89f,.086f,.093f,jBrass);
                GillLamp(p+Y*2.41f-X*s*1.07f,.194f);
            }
        }
        Bar(GM(-111.398f,.372f,1.87f),GM(-108.602f,.372f,1.87f),.023f,jBrass);
        for(int j=-4;j<=4;j++){
            var p=GM(-110+j*.284f,0,1.17f);
            var top=p+Z*.372f;
            var end=top+Y*(.186f+(j+5)*.029f);
            Bar(top+Y*.71f,end,.008f,jBrass);
            Bar(end,end-Z*.273f,.008f,jGold);
            Block(p-Z*.466f-Y*.111f,.211f,.082f,.029f,jInk);
            for(int i=0;i<j+5;i++){
                var at=p-Z*.483f-Y*.11f+X*(i-(j+4)*.5f)*.019f;
                Beam(at-Y*.026f,at+Y*.026f,.005f,.006f,jWhite);
            }
        }
        GillPart("Gauges",2);
        for(int j=0;j<18;j++){
            float angle=(j%2==0?0:PI);float h=3.66f+j*1.47f;
            float z=Sin(j*2.37f)*9;
            var ray=new Ray(GM(-110-.84f*h,z,h),j%2==0?-X:X);
            var prev=Physics.queriesHitBackfaces;
            Vector3 origin;
            try{
                Physics.queriesHitBackfaces=true;
                if(!filter.GetComponent<MeshCollider>().Raycast(ray,out var hit,36f))throw new Exception("No chamber surface "+j);
                origin=hit.point+ray.direction*.66f;
            }finally{Physics.queriesHitBackfaces=prev;}
            GillFan(origin,angle,j%2==0?17:13,6.7f,1.71f,j,36);
        }
        GillPart("Listening cups",3,false,null,gillUV);
        routes.Add(("Through the toe",new[]{GM(-43,-1.22f),GM(-46.61f,-1.25f),GM(-51,0),GM(-107.51f,0),GM(-108,-3),GM(-112,-3),GM(-112,6.8f),GM(-109,6.8f)}));
    }
 }
}
