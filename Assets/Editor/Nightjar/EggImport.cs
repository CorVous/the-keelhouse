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
    void EggObject(string rel,Vector3 at,float turn,int tag,float cutoff,string dir=EggDir){
        var vv=new List<Vector3>();var cc=new List<Color32>();var ii=new List<int>();
        var rot=Quaternion.Euler(0,turn,0);
        foreach(string raw in File.ReadLines(Out+"/"+rel+".obj")){
            if(!(raw.StartsWith("v ")||raw.StartsWith("f ")))continue;
            var t=raw.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
            float F(int i)=>float.Parse(t[i],System.Globalization.CultureInfo.InvariantCulture);
            if(t[0]=="v"){vv.Add(rot*P(F(1),F(2),F(3)));cc.Add(new Color(F(4),F(5),F(6)));}
            else{if(t.Length!=4)throw new Exception(rel);for(int j=1;j<4;j++)ii.Add(int.Parse(t[j])-1);}
        }
        if(vv.Count<1500||ii.Count<6000||ii.Max()>=vv.Count||ii.Min()<0)throw new Exception("Invalid prop "+rel);
        string key=Path.GetFileNameWithoutExtension(rel);
        var m=new Mesh();m.SetVertices(vv);m.SetColors(cc);m.SetTriangles(ii,0);m.RecalculateNormals();
        m.SetUVs(3,Enumerable.Repeat(new Vector4(0,0,0,tag),vv.Count).ToList());
        var mesh=EggAsset(m,key,dir);Mount(root,mesh,srCoat,at,false);
        var o=root.Find(key);var r=o.GetComponent<MeshRenderer>();
        // Merge nearby positions for the distant silhouette, and preserve the oval of the woven wire.
        var lookup=new Dictionary<Vector3Int,int>();var lowV=new List<Vector3>();var lowC=new List<Color32>();
        var lowI=new List<int>();float step=key=="Loom"?.066f:key=="Lunch"?.017f:tag==13?.022f:.010f;
        int Cluster(int j){
            var cell=Vector3Int.RoundToInt(vv[j]/step);
            if(lookup.TryGetValue(cell,out int id))return id;
            id=lowV.Count;lookup.Add(cell,id);lowV.Add(vv[j]);lowC.Add(cc[j]);return id;
        }
        var taken=new HashSet<(int,int,int)>();
        for(int i=0;i<ii.Count;i+=3){
            int a=Cluster(ii[i]),b=Cluster(ii[i+1]),c=Cluster(ii[i+2]);
            if(a==b||b==c||c==a||!taken.Add((a,b,c)))continue;
            lowI.Add(a);lowI.Add(b);lowI.Add(c);
        }
        if(tag==13){
            int n=lowV.Count;
            for(int i=0;i<22;i++){
                float a=2*PI*i/22;
                lowV.Add(rot*P(.283f*Cos(a),.017f,.208f*Sin(a)));lowC.Add(H("806446"));
                if(i>=2){lowI.Add(n);lowI.Add(n+i);lowI.Add(n+i-1);}
            }
        }
        var low=new Mesh();low.SetVertices(lowV);low.SetColors(lowC);low.SetTriangles(lowI,0);low.RecalculateNormals();
        low.SetUVs(3,Enumerable.Repeat(new Vector4(0,0,0,tag),lowV.Count).ToList());
        var group=AddDistant(o.GetComponent<MeshFilter>(),EggAsset(low,key+" away",dir));
        var levels=group.GetLODs();levels[0].screenRelativeTransitionHeight=Clamp(group.size/(cutoff*2.7f),.002f,.11f);group.SetLODs(levels);
    }
    void EggBeach(){
        var nest=Ep(613.40f,1507.35f,962.56f);
        var r=new System.Random(413);
        float Pick()=> (float)r.NextDouble();
        // A bed of fines with a chalk berm, sloping from the two existing cones to the dry scrape.
        Vector3 ShorePoint(int j,int k){
            float a=j*PI/32;float h=k/5f;
            float rad=(.726f+.063f*Cos(a*3+.6f)+.049f*Sin(a*9)+.043f*Sin(a*19))*(1+h*.991f);
            return nest+P(Cos(a)*rad,.011f-.63f*h*h+.051f*Sin(7*a+.3f*k)*h,Sin(a)*rad*(1.14f+.76f*h));
        }
        for(int j=0;j<64;j++){
            for(int k=0;k<5;k++){
                var a=ShorePoint(j,k);var b=ShorePoint(j+1,k);
                Face(a,b,ShorePoint(j+1,k+1),ShorePoint(j,k+1),Shade(k>2?srSalt:H("E2CFAD"),.94f+.075f*Sin(17*j+3*k)));
            }
        }
        Cap(Enumerable.Range(0,64).Select(j=>ShorePoint(j,0)).Reverse().ToArray(),H("DFBB91"),true);
        for(int i=0;i<66;i++){
            float t=i/65f*PI;
            var p=nest-X*(.32f+.72f*Sin(t))+Z*(Cos(t)*1.45f)+Rad(6.28f*Pick())*.11f;
            float h=.076f+.264f*Sin(t)+.09f*Pick();
            Drum(p-Y*.6f,p+Y*(h-.43f),.267f,.061f,Shade(H("DFC6B0"),.93f+Pick()*.14f),7);
        }
        WetTag(2);
        for(int i=0;i<530;i++){
            float d=.145f+.615f*Sqrt(Pick());var p=nest+Rad(Pick()*PI*2)*d;
            float l=.003f+.025f*Pow(Pick(),2);
            Drum(p,p+Y*(.011f+l*.53f),l*1.23f,l*.79f,Shade(i%3==1?srDark:srCloth,.69f+.35f*Pick()),5);
        }
        WetTag(7);
        for(int i=0;i<136;i++){
            float a=i*2.4f;
            int j=i*19%64;int k=1+i%3;
            var q=ShorePoint(j,k);var v=Rad(a);
            Drum(q-Y*.076f,q+Y*.035f,.104f,.052f,i%3==0?srCloth:srSalt,6);
            if(i%2==0)SrValve(q+Y*.042f,Vector3.Cross(v,Y),v,.096f+.022f*Sin(i*.78f),i);
        }
        for(int i=0;i<142;i++){
            float a=Pick()*PI*2;float d=.26f+Pick()*.48f;
            var p=nest+Y*.0135f+Rad(a)*d;
            var v=Rad(2*PI*Pick());
            SrValve(p,Vector3.Cross(v,Y),v,.041f+.062f*Pick(),i);
        }
        WetTag(10);
        for(int i=0;i<3;i++){
            var p=nest+Rad(i*2.094f)*.022f+P(.045f,.011f,-.076f);
            Drum(p,p+Y*.014f,.009f,.012f,H("AB8660"),11);
            Drum(p+Y*.014f,p+Y*.026f,.012f,.005f,H("C1A076"),11);
            for(int j=0;j<8;j++){
                var v=Rad(Pick()*PI*2);var a=p+v*.0091f+Y*(Pick()*.016f+.005f);
                Bar(a,a+v*.0026f,.0018f,srDark,5);
            }
        }
        SrPart("Nest of flakes",7);
        EggObject("Plover/Alert",nest+P(.037f,.011f,.173f),119,12,38);
        EggObject("Plover/Brooding",nest+P(-.036f,.011f,-.098f),66,12,38);
    }
    void EggTable(){
        var q=Ep(616.86f,1506.34f,963.621f);
        EggObject("Sieve/Sieve",q,7,13,13);
        var p=q-Z*.84f;
        SrBasket(p,.251f,.277f);
        WetTag(0);
        Drum(p+Y*.157f,p+Y*.254f,.19f,.234f,srSalt,18);
        for(int i=0;i<26;i++){
            var v=Rad(i*2.4f);
            SrValve(p+v*(.0056f*i)+Y*(.304f-.0017f*i),Vector3.Cross(v,Y),v,.083f+.017f*Sin(i*3),i);
            if(i<13)SrValve(q+Z*(.421f+.054f*i)+X*(.14f*Cos(i*7)),Vector3.Cross(v,Y),v,.079f,i);
        }
        WetTag(10);
        // A red tally on the folded band marks a resting pan.
        for(int k=0;k<2;k++){
            var a=q+P(.17f+.08f*k,.033f,.833f);
            for(int j=0;j<27;j++){
                Vector3 G(int i,float s)=>a+Z*s+P(Min(.242f,i*.024f),-Max(0,i-10)*.023f+.016f*Sin(.62f*i+.3f*k),.033f*Sin(i*.39f+k));
                Face(G(j,-.046f),G(j,.046f),G(j+1,.046f),G(j+1,-.046f),j==19||j==20||j==5?srRed:srCloth);
            }
        }
        SrPart("Tally cloth",4);
    }
 }
}
