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

        void Workshop(){
            // West wall of working models. The observer faces west.
            void Bay(string title,float z,float w=4.4f){
                Cub(Q(-20.9f,.034f,z),P(4.6f,.068f,w),coal);
                Cub(Q(-18.53f,.015f,z),P(.09f,.03f,w),amber);
                Cub(Q(-18.9f,.42f,z),P(.48f,.84f,.51f),green);
                Placard(title,Q(-19.45f,0,z-w*.34f),-90,2.25f);
            }
            Bay("01   /   SCREEN",-16);
            var rake=Get<KeelRake>();float f=.115f;
            var bottom=Q(-21.21f,.51f,-15.6f);var delta=bottom-rake.foot.position*f;
            foreach(var t in rake.slats.Append(rake.head).Append(rake.foot))Move(t,t.position*f+delta,f);
            rake.radius*=f;Move(rake.handle,Q(-18.69f,.93f,-16));Move(rake.transform,Q(-18.69f,1.08f,-16));
            Move(rake.chain.transform,Q(-20,2,-16));
            Cub(Q(-18.77f,.92f,-16),P(.19f,.18f,.18f),amber);
            Bay("02   /   INTAKE",-10.8f);
            var air=Get<KeelBreath>();Move(air.transform,Q(-18.65f,1.36f,-10.8f));
            Move(air.cowl,Q(-23.6f,5.1f,-10.8f),.033f);Move(air.shaft,Q(-22.45f,4.05f,-10.8f),.27f);
            Move(air.vanes.transform,Q(-21.6f,2.15f,-10.8f),.42f);
            Cub(Q(-22.35f,2,-10.8f),P(.31f,4,.31f),green);
            Bay("03   /   LADDER",-5.6f);
            var ladder=Get<KeelPotence>();
            Pack(ladder,Q(-18.65f,1.19f,-5.6f),0,ladder.arm);
            Move(ladder.arm,Q(-21.55f,.12f,-5.6f),.17f);
            Cub(Q(-21.55f,1.3f,-5.6f),P(.11f,2.6f,.11f),amber);
            Bay("04   /   DAYLIGHT",-.4f);
            var blind=Get<KeelShade>();Move(blind.transform,Q(-18.63f,1.2f,-.4f));
            Move(blind.sail,Q(-21.4f,3.7f,-.4f),.143f);
            Move(blind.weight, Q(-20,1.85f,-.25f),.22f);
            Move(blind.pinion,Q(-20.1f,2.9f,-.4f),.25f);Move(blind.idler,Q(-20.1f,3.57f,-.4f),.25f);
            blind.boards=Cub(Q(-21.3f,.087f,-.4f),P(3.15f,.025f,4),blind.boards.sharedMaterial).GetComponent<Renderer>();
            Cub(Q(-21.4f,1.87f,-.4f),P(.16f,3.74f,.16f),green);
            Bay("05   /   SIGNAL",4.8f);Pack(Get<CapeCall>(),Q(-18.64f,1.18f,4.8f));
            Cub(Q(-19.06f,7,4.8f),P(.19f,14,.19f),green);
            Bay("06   /   SLINGS",10.4f,6);
            Pack(Get<KeelLace>(),Q(-18.62f,1.15f,10.4f));
            Cub(Q(-21,14,9.96f),P(5.3f,.31f,.36f),red);
            foreach(float x in new[]{-23.54f,-19.13f})Cub(Q(x,7,9.58f),P(.27f,14,.23f),green);
            // Print bed and rope sample come across with all of their fixed parts.
            var press=Get<KeelPrint>();Move(press.transform.parent,Q(-10.7f,.91f,-2.7f));
            Cub(Q(-10.7f,.263f,-2.7f),P(1.22f,.526f,2.65f),green);
            foreach(float x in new[]{-11.24f,-10.16f})Cub(Q(x,.646f,-2.7f),P(.084f,.26f,2.65f),iron);
            Placard("07   /   PRINT",Q(-11.45f,0,-2.7f),-90);
            var lay=Get<KeelLay>();Move(lay.transform.parent,Q(-10.64f,1.72f,-7.35f),1,90);
            Cub(Q(-10.64f,1.27f,-9.56f),P(.63f,.155f,4.82f),green);
            foreach(float z in new[]{-7.54f,-9.6f,-11.68f})Cub(Q(-10.64f,.616f,z),P(.51f,1.232f,.2f),iron);
            Cub(Q(-10.64f,1.51f,-7.35f),P(.14f,.45f,.09f),amber);
            Placard("08   /   TWIST",Q(-11.42f,0,-8.76f),-90);
            Pack(Get<KeelFlywheel>(),Q(-10.64f,.014f,-15.4f));
            Cub(Q(-10.64f,.043f,-15.4f),P(1.15f,.086f,1.15f),coal);
            Placard("09   /   CLAY",Q(-11.54f,0,-15.4f),-90);
            var clock=Get<KeelAlmanac>();Pack(clock,Q(-1.34f,1.11f,-17.34f),0,clock.signal);
            Move(clock.signal,Q(0,3.35f,-18.57f),.014f);
            Cub(Q(0,.365f,-18),P(3.3f,.73f,1.4f),green);
            Cub(Q(0,2.12f,-18.92f),P(.28f,4.24f,.28f),iron);
            Label("10   /   TIDE   +30 MIN",Q(0,.48f,-17.24f),180);
            Pack(Get<KeelKettle>(),Q(11.6f,1.01f,-14.2f));
            Cub(Q(10.26f,3.46f,-15.91f),P(3.55f,.21f,.18f),red);
            foreach(float x in new[]{8.62f,11.94f})Cub(Q(x,1.69f,-16.12f),P(.16f,3.38f,.16f),green);
            Cub(Q(11.6f,.47f,-14.48f),P(.48f,.94f,.51f),green);
            Label("11   /   KETTLE",Q(10.24f,2.73f,-15.68f),180);
            // The dipping chair over the real basin.
            Pack(Get<KeelDip>(),Q(7.85f,.94f,-9.62f),180);
            Cub(Q(6.91f,3.5f,-9.81f),P(2.4f,.14f,.15f),red);
            Cub(Q(7.86f,1.74f,-10.21f),P(.17f,3.48f,.16f),green);
            Label("12   /   BRINE",Q(7.35f,2.68f,-9.55f),180,2.16f);
            foreach(int s in sides){
                Cub(Q(s*15,.01f,-2.5f),P(.075f,.02f,34),green);
                Cub(Q(s*15.24f,.01f,-2.5f),P(.14f,.02f,34),green);
            }
        }

    }
 }
}
