using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void ToneRoom(){
        // A folded lime shell shelters the pattern wall. Its open side faces the bells.
        Vector3 Arch(float t,float z,float skin=0)=>Found(52-(12.11f+skin)*Cos(t),z,16+(8.1f+skin)*Sin(t));
        for(int i=0;i<29;i++){
            float a=i*PI/38,b=(i+1)*PI/38;
            Vector3[] Section(float t)=>new[]{Arch(t,-76.41f),Arch(t,-61.34f),Arch(t,-61.34f,.56f),Arch(t,-76.41f,.56f)};
            if(i<5){
                foreach(var pair in new[]{new[]{-76.41f,-69.5f},new[]{-64.26f,-61.34f}}){
                    Vector3[] S(float t)=>new[]{Arch(t,pair[0]),Arch(t,pair[1]),Arch(t,pair[1],.56f),Arch(t,pair[0],.56f)};
                    Join(S(a),S(b),bone,new[]{cream,stone,shell,bone});
                }
            }else{
                Join(Section(a),Section(b),bone,new[]{cream,stone,shell,bone});
                if(i==5)Cap(Section(a),stone,false);
            }
            if(i==28)Cap(Section(b),stone,true);
            foreach(float z in new[]{-76.22f,-68.86f,-61.62f})
                Beam(Arch(a,z,-.062f),Arch(b,z,-.062f),.147f,.168f,bronze);
        }
        // Openings in the low portion let the two approaches join the room.
        // The approach skirts the open eastern edge.
        foreach(float d in new[]{-76,-61.84f}){
            Beam(Found(60.65f,d,16),Arch(29*PI/38,d),.257f,.229f,bronze);
            Beam(Found(60.65f,d,19),Arch(25*PI/38,d),.132f,.134f,gun);
            Lantern(Found(60.58f,d,18.72f),false);
        }
        BellPart("Listening shell",5);
        WorkTable(Found(53.4f,-64.73f,16),6.32f,1.52f,.924f,wood);
        WorkTable(Found(48.24f,-64.73f,16),3.51f,1.49f,.92f,cork);
        WorkTable(Found(50.72f,-74.51f,16),7,1.73f,.88f,wood);
        foreach(int s in sides)WorkTable(Found(50.74f,-72.82f,16)+X*s*2.086f,2.31f,.46f,.485f,plank);
        var trunk=Found(47.77f,-64.48f,16.925f);
        Block(trunk+Y*.233f,1.51f,.466f,.82f,wood);
        Block(trunk+Z*.393f+Y*.734f,1.51f,.742f,.099f,umber);
        foreach(int s in sides){
            var a=trunk+X*.493f*s;
            Block(a+Y*.159f,.109f,.33f,.846f,bronze);
            Block(a+Y*.74f+Z*.334f,.104f,.71f,.047f,brass);
            Bar(a+Y*.466f-Z*.191f,a+Y*.827f+Z*.31f,.012f,brass,7);
        }
        Block(trunk+Y*.451f-Z*.429f,.223f,.183f,.079f,brass);
        {
            var p=Found(54.7f,-65.08f,18.29f);
                Lantern(p,false);Bar(p+Y*.249f,p+Y*6,.018f,bronze,7);
                Beam(p+Y*5.78f,Found(54.7f,-61.75f,23.76f),.083f,.076f,bronze);
        }
        BellPart("The sample table",0);
        var top=Found(53.4f,-64.72f,16.931f);
        Block(top,6.187f,.023f,1.455f,indigo);
        Block(top-Z*.721f-Y*.18f,6.187f,.381f,.033f,indigo);
        for(int j=0;j<4;j++){
            var p=TrialBell(j)-Y*.031f;
            Bar(p-Y*.021f,p,.336f,deep,24);
            Block(p-Z*.749f-Y*.183f,1.094f,.243f,.031f,marine);
            Lettering(guild[j].ToUpperInvariant(),p-Z*.771f-Y*.181f,X,.131f,polish);
        }
        foreach(int s in sides){
            var p=top+X*2.87f*s;
            for(int i=0;i<2;i++){
                var a=p-X*.033f*s*i;
                Beam(a+Z*.691f+Y*.017f,a-Z*.738f+Y*.017f,.016f,.011f,polish);
                Beam(a-Z*.746f+Y*.019f,a-Z*.746f-Y*.369f,.016f,.011f,polish);
            }
        }
        BellPart("Dyers cloth",4,false);
        var mallet=Found(49.47f,-65.08f,17.098f);
        Bar(mallet-X*.91f-Z*.218f,mallet+X*.164f,.061f,cork,12);
        Bar(mallet-Z*.274f,mallet+Z*.274f,.169f,vellum,16);
        for(int j=0;j<14;j++){
            var p=mallet+Z*(j-6.5f)*.036f;
            Bar(p-Z*.015f,p+Z*.015f,.177f,j%5==0?umber:canvasWhite,14);
        }
        var chart=Found(50.77f,-74.44f,16.91f);
        Block(chart,3.37f,.049f,1.424f,bone);
        foreach(int s in sides)Bar(chart-X*1.69f*s-Z*.73f+Y*.076f,chart-X*1.69f*s+Z*.73f+Y*.076f,.107f,shell,16);
        for(int j=0;j<4;j++){
            var p=chart+Y*.032f+Z*(j-1.5f)*.311f;
            Beam(p-X*1.56f,p+X*1.56f,.011f,.012f,gun);
            for(int i=0;i<36;i++){
                var v=p+X*(i-17.5f)*.084f;
                float k=.139f*Abs(Sin((j+2)*i*.26f))*Exp(-.041f*i);
                Beam(v-Z*k,v+Z*k,.027f,.013f,j%2==0?ox:indigo);
            }
        }
        Stoneware(chart+X*2.46f,.161f,tide);Stoneware(chart-X*2.286f,.142f,ox);
        BellPart("Tuning book",0,false);
        routes.Add(("Inside the shell",new[]{Found(34,-67,16),Found(41,-67,16),Found(49,-67,16),Found(53,-66.36f,16),Found(58,-66.36f,16)}));
        routes.Add(("All four samples",new[]{Found(48.3f,-66.33f,16),Found(51.33f,-66.33f,16),Found(55.49f,-66.33f,16),Found(57.74f,-66.33f,16),Found(58,-62.45f,16),Found(47,-62.45f,16)}));
        routes.Add(("Tuning book",new[]{Found(57,-68,16),Found(56,-74.83f,16),Found(56,-71.47f,16),Found(45,-71.47f,16),Found(44,-65.87f,16),Found(48.17f,-66.33f,16)}));
    }
 }
}
