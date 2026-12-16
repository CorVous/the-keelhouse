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
using UdonSharpEditor;
using UdonSharp;
using System.Reflection;
using Seat=VRC.SDK3.Components.VRCStation;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    sealed partial class QuYard{

        void Music(){
            var bank=Get<KeelChorus>();
            var discard=new GameObject("Old organ").transform;
            foreach(Transform t in bank.transform.Cast<Transform>().ToArray())t.SetParent(discard,true);
            bank.transform.SetParent(shed,true);
            var keys=all.OfType<KeelKey>().OrderBy(k=>k.number).ToArray();
            for(int i=0;i<11;i++){
                var key=keys.First(k=>k.console&&k.number==i);
                float x=(i-5)*.5f;
                Move(key.transform,Q(x,1.13f,5.14f),1,90);
                Cub(Q(x,.81f,5.23f),P(.38f,.12f,.18f),i==2||i==7?amber:ivory);
                Label((i+1).ToString("00"),Q(x,.83f,5.087f),0,.442f,.245f);
                Move(bank.valves[i],Q(x,1.66f,5.63f),.052f);
                Cub(Q(x,1.72f,5.96f),P(.073f,1.63f,.07f),green);
                Move(bank.chest[i].transform,Q(x,.85f,5.57f));
                Move(bank.pipes[i].transform,Q(-9.3f+i*.87f,2.41f,10.65f));
                if(i==0)continue;
                float px=-10.5f+i*.96f;
                var remote=keys.First(k=>!k.console&&k.number==i);
                Move(remote.transform,Q(px,1.12f,10.65f));
                Cub(Q(px,.43f,10.65f),P(.51f,.86f,.46f),green);
                Cub(Q(px,1.05f,10.65f),P(.29f,.29f,.29f),amber);
                Label((i+1).ToString("00"),Q(px,.56f,10.39f),0,.55f,.29f);
            }
            Cub(Q(0,.46f,5.52f),P(5.83f,.92f,.54f),green);
            Cub(Q(0,.964f,5.49f),P(5.87f,.088f,.61f),amber);
            foreach(var s in sides)Cub(Q(s*2.96f,1.48f,5.83f),P(.13f,2.96f,.13f),iron);
            Label("THE ELEVEN VOICES     /     DESK",Q(0,2.87f,5.8f),0,6.14f,.56f);
            Label("REMOTE STOPS     /     02 - 11",Q(-5.25f,2.48f,10.9f),0,5.1f,.52f);
            foreach(var x in new[]{-7.6f,-2.9f})Cub(Q(x,1.24f,11.04f),P(.12f,2.48f,.12f),green);
            Move(bank.drawer,Q(0,.53f,5.31f),1,90);
            for(int i=0;i<2;i++)Move(bank.wings[i],Q((i-.5f)*.4f,2.34f,5.23f));
            Move(bank.tongue,Q(-10.59f,3.25f,10.74f),.12f);
            Move(bank.echo.transform,Q(-6.04f,1.72f,11.1f));
            Object.DestroyImmediate(discard.gameObject);
            for(int i=0;i<4;i++){
                string name=new[]{"Tern","Skate","Gull","Ray"}[i];
                float x=-12.45f+i*1.86f;
                var small=all.OfType<KeelChime>().Single(t=>t.name=="Try "+name);
                var call=all.OfType<KeelChime>().Single(t=>t.name=="Call "+name);
                Pack(small,Q(x,.83f,3.82f));
                Move(call.transform,Q(x,1.76f,3.88f));Move(call.lever,Q(x,1.76f,3.88f));
                Move(call.voice.transform,Q(x,3.4f,4.48f));
                Move(call.hammer,Q(x,4.27f,4.71f),.137f);
                Move(call.drum,Q(x+.5f,4.11f,4.71f),.15f);
                Move(call.weight,Q(x+.5f,3.85f,4.59f),.15f);
                Cub(Q(x,.248f,3.82f),P(.77f,.496f,.72f),iron);
                Cub(Q(x,2.16f,4.34f),P(.135f,4.32f,.135f),green);
                Cub(Q(x,.83f,3.89f),P(.21f,.31f,.21f),amber);
                Cub(Q(x,.629f,3.89f),P(.076f,.31f,.076f),green);
                Cub(Q(x,1.75f,4.12f),P(.098f,.12f,.51f),amber);
                Cub(Q(x+.26f,4.1f,4.67f),P(.56f,.1f,.1f),iron);
                Label(name.ToUpperInvariant(),Q(x,2.53f,4.02f),0,1.38f,.32f);
            }
            Cub(Q(-9.66f,4.32f,4.65f),P(7.57f,.19f,.21f),red);
            Label("CALL   /   TRY",Q(-9.66f,4.72f,4.46f),0,4.25f,.55f);
            Cub(Q(-9.66f,4.55f,4.64f),P(.18f,.54f,.13f),green);
            var show=all.OfType<KeelPageant>().First(t=>!t.seat);
            // Turn the complete shadow engine toward the central aisle.
            Pack(show,Q(12.18f,.88f,8.65f),180);
            Cub(Q(7.3f,1.79f,12.53f),P(7.88f,3.58f,.15f),ivory);
            Cub(Q(7.3f,.15f,12.03f),P(8.33f,.3f,1.14f),green);
            foreach(int s in sides)Cub(Q(7.3f+s*4.04f,2.06f,12.1f),P(.23f,4.12f,.58f),red);
            Label("THE LONG FISH    /    SHADOW PLAY",Q(7.3f,3.91f,12.07f),0,8.36f,.65f);
            Cub(Q(12.18f,.351f,8.65f),P(.66f,.702f,.64f),green);
            Cub(Q(12.18f,.84f,8.65f),P(.55f,.28f,.52f),amber);
            Placard("PLAY",Q(12.2f,0,9.43f),0,1.44f);
            var ear=Get<KeelEarshot>();
            var source=ear.sources.First(t=>t&&t.clip&&t.transform.childCount==0&&!t.GetComponent<Renderer>()&&!t.GetComponent<UdonSharpBehaviour>());
            Move(source.transform,Q(0,1,-17.8f));source.volume=Min(source.volume,.15f);
            ear.transform.SetParent(shed,true);
            ear.sources=new[]{source};ear.enterSquared=new[]{36f};ear.leaveSquared=new[]{64f};
        }

    }
 }
}
