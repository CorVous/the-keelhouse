"""Replay the literal station and Keelhouse mesh methods against simple math doubles."""
from pathlib import Path
import subprocess, os
here=Path(__file__).resolve().parent
src=here.parents[1]/'Assets/Editor/Nightjar'
read=lambda f: f.read_text(encoding='utf-8-sig')
k=read(src/'Keelhouse.cs')
b=read(here/'BelowWorks.cs.txt')
eye=read(src/'Instruments.cs')
d=read(here.parent/'Dive/Replay/Doubles.cs')
out=here/'Output'
out.mkdir(exist_ok=True)
def between(data,a,b): return data[data.index(a):data.index(b,data.index(a)+1)]
code="""using System;
using System.Collections.Generic;
using static System.MathF;
using System.IO;
""" + between(d,'public struct Vector3','public struct Quaternion').replace('public float x=x,y=y,z=z;',"""
  public float x=x,y=y,z=z;
  public float magnitude=>Sqrt(sqrMagnitude);
  public static Vector3 operator /(Vector3 v,float q)=>v*(1f/q); public static Vector3 right=>new(1,0,0);
  public static Vector3 operator -(Vector3 v)=>v*(-1f);
  public static Vector3 operator *(float k,Vector3 v)=>v*k;
  public static Vector3 Lerp(Vector3 a,Vector3 b,float t)=>a+(b-a)*t;
""")+"""
struct Color {
    public static Color Lerp(Color a,Color b,float t)=>a;
}
class Smoke {
    static int Abs(int i)=>Math.Abs(i); static float Abs(float i)=>Math.Abs(i); static Color H(string s)=>default;
    static Color Shade(Color c,float f)=>c;
    static Color srCloth,srRed,srGold,srTeal,bronze,srPine,srDark,srRust;
    static int[] sides={-1,1};
    void WetTag(int k){}
    void Bar(Vector3 a,Vector3 b,float r,Color c,int n=8)=>Drum(a,b,r,r,c,n);
    void SrPart(string name,int kind,bool solid){
        using var log=new BinaryWriter(File.Create(name+".bin"));
        foreach(int i in indices){
            var v=verts[i];
            log.Write(v.x);log.Write(v.y);log.Write(v.z);
        }
        Console.WriteLine(name+" "+indices.Count/3);
        indices.Clear();verts.Clear();
    }
    static void Main(){var s=new Smoke();for(int i=0;i<belowSites.Length;i++)s.BelowStation(i);}
""" +between(k,'static Vector3 P(','static Color H(')+between(k,'static readonly Color shell','Transform root;').replace('Color32','Color')+between(k,'void Face(','void Flush(')+between(k,'void Join(','// Section lofts')+between(eye,'void Eyelet(','Mesh EbbTongue')+between(b,'static readonly (string name','internal static void BuildBelowWorks')+between(b,'void BelowLamp','var filter=root.Find')+'}\n'+b[b.index('static readonly Vector3[] belowShore'):].rstrip()[:-1]
(out/'Smoke.cs').write_text(code)
(out/'Smoke.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><NuGetAudit>false</NuGetAudit><NoWarn>0649</NoWarn></PropertyGroup></Project>')
subprocess.run(['dotnet','run','-c','Release','--project','Smoke.csproj'],cwd=out,env=dict(os.environ,DOTNET_CLI_HOME=str(out)),check=True)
