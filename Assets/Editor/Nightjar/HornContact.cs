using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

namespace Nightjar {
 public static class HornContact {
    static readonly string[] Names={"Turnmouth","Lee trumpet","Scallop"};
    static readonly string[] Housings={"Turning mouth","Storm exhaust","High intake"};
    static readonly float[] Radii={12.4f,9.8f,14.1f}, Lengths={73,57,80}, Flares={22.4f,16.6f,25.8f};
    static readonly int[] Ends={245,222,254}, Heights={46,48,49};
    const int Count=72, Last=25;
    static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;

    // Match DraftHeads.Skin exactly. Join the cylindrical bearing to the
    // sleeve ending at x=167. Keep the bore open and omit gears and rivets.
    static Vector3 Point(int n,int i,int j,int side){
        float t=Max(0,i-1)/24f, a=j*(2*PI/Count), e=t*t*(.3f+.7f*t);
        float r=Radii[n]+e*Flares[n]+.52f*side;
        float x=i==0?-3.04f:Lengths[n]*t+1.17f-18.4f*e*Cos(a);
        return new Vector3(x,e*(n==1?8:12)+r*Cos(a),r*Sin(a));
    }
    static Mesh Surface(int n,string folder){
        string path=folder+"/Scoop contact "+n+".asset";
        var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool create=!m;
        if(create)m=new Mesh{name="Scoop contact "+n};
        var v=new List<Vector3>();var faces=new List<int>();
        void Quad(int a,int b,int c,int d){
            faces.Add(a);faces.Add(b);faces.Add(c);
            faces.Add(a);faces.Add(c);faces.Add(d);
        }
        for(int i=0;i<=Last;i++)for(int j=0;j<Count;j++){
            v.Add(Point(n,i,j,0));v.Add(Point(n,i,j,1));
            int a=2*(i*Count+j),b=2*(i*Count+(j+1)%Count);
            int c=a+2*Count,d=b+2*Count;
            if(i<Last){Quad(a,c,d,b);Quad(a+1,b+1,d+1,c+1);}
            if(i==0)Quad(a,b,b+1,a+1);
            if(i==Last)Quad(a,a+1,b+1,b);
        }
        m.Clear();m.SetVertices(v);m.SetTriangles(faces,0);
        if(create)AssetDatabase.CreateAsset(m,path);
        else EditorUtility.SetDirty(m);
        return m;
    }
    static Transform Node(Transform parent,string name){
        var t=parent.Find(name);
        if(!t){
            t=new GameObject(name).transform;t.SetParent(parent,false);
            t.gameObject.layer=parent.gameObject.layer;
        }
        return t;
    }
    static T ComponentOn<T>(Transform t) where T:Component{
        var c=t.GetComponent<T>();return c?c:t.gameObject.AddComponent<T>();
    }
    static void Require(bool ok,string msg){
        if(!ok)throw new InvalidOperationException("Horn contact: "+msg);
    }
    static bool Hits(Collider c,Vector3 origin,Vector3 dir,float distance){
        return c.Raycast(new Ray(origin,dir),out var hit,distance);
    }
    static void Walk(int n,Transform hub){
        var deck=GameObject.Find(Names[n]+" air walk deck").GetComponent<MeshCollider>();
        var root=Node(deck.transform,"Inspection edge");
        Vector3 start=hub.position-X*170+Y*(42-Heights[n]);
        int end=Ends[n];
        root.position=start;
        var boxes=new List<BoxCollider>();
        void Box(string name,Vector3 pos,Vector3 size){
            var box=ComponentOn<BoxCollider>(Node(root,name));
            box.center=pos;box.size=size;boxes.Add(box);
        }
        // In OutletGallery the end slab and rail go into the next batch,
        // the decorative hangers. Only the main deck already has collision.
        Box("Sill",X*(end+.38f)-Y*.24f,new Vector3(.8f,.48f,4.19f));
        Box("Sight rail",X*(end+.69f)+Y*.55f,new Vector3(.10f,1.10f,4.22f));
        void Side(string name,int sign,float from,float to){
            Box(name,X*((from+to)*.5f)+Y*.55f+Z*(sign*2.095f),new Vector3(to-from,1.1f,.09f));
        }
        // Right = cross(up, runway) = -Z. Retain the Salt bridge doorway.
        Side("North",1,-193.29f,end);
        Side("South",-1,-193.29f,n==0?146:end);
        if(n==0)Side("South past bridge",-1,151,end);
        Physics.SyncTransforms();
        foreach(float z in new[]{-2f,0f,2f}){
            var p=start+X*end+Z*z;
            Require(Hits(deck,p-X*.05f+Y,-Y,1.01f),Names[n]+" deck");
            Require(Hits(boxes[0],p+X*.75f+Y,-Y,1.01f),Names[n]+" sill");
            Require(Hits(boxes[1],p+Y*.75f,X,.72f),Names[n]+" rail");
        }
        if(n==0)foreach(var box in boxes)
            Require(!Hits(box,start+X*148.5f+Y*.7f,-Z,3),"bridge blocked");
        foreach(var box in boxes)EditorUtility.SetDirty(box);
    }
    static void Probe(int n,Transform hub,MeshCollider shell){
        var original=hub.localRotation;
        try{
            int samples=n==0?23:1;
            for(int k=0;k<samples;k++){
                if(n==0)hub.localRotation=Quaternion.AngleAxis(-22+k*2,X);
                Physics.SyncTransforms();
                for(int i=1;i<=Last;i++)for(int j=0;j<Count;j+=6){
                    Vector3 a=Point(n,i-1,j,0),b=Point(n,i,j,0),c=Point(n,i,j+1,0);
                    var point=hub.TransformPoint((a+b+c)/3);
                    var normal=hub.TransformDirection(Vector3.Cross(b-a,c-a).normalized);
                    Require(Hits(shell,point+normal*.25f,-normal,.31f),Names[n]+" wall "+i+"/"+j);
                }
                // Walk the fixed truss from its bearing to the sight. The shell
                // cannot cross the headroom or leg space at any trim sample.
                var floor=hub.position+Y*(42-Heights[n]);
                for(int x=-3;x<=Ends[n]-170;x++)
                    foreach(float z in new[]{-2.1f,0f,2.1f})
                        Require(!Hits(shell,floor+X*x+Z*z-Y*.5f,Y,3.5f),Names[n]+" deck intersection");
            }
        }finally{
            if(n==0)hub.localRotation=original;
            Physics.SyncTransforms();
        }
    }
    public static void Apply(string folder="Assets/Nightjar/Keelhouse/Draft"){
        Require(!EditorApplication.isPlayingOrWillChangePlaymode&&AssetDatabase.IsValidFolder(folder),"edit mode and mesh folder required");
        for(int n=0;n<3;n++){
            var hub=GameObject.Find(Housings[n]).transform;
            Require(hub.Find("Draft Riveted scoop "+n)!=null,"check housing "+n);
            var child=Node(hub,"Smooth shell");
            var shell=ComponentOn<MeshCollider>(child);
            shell.sharedMesh=null;
            shell.sharedMesh=Surface(n,folder);EditorUtility.SetDirty(shell);
            Walk(n,hub);
            Probe(n,hub,shell);
        }
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Horn contact passed 25 poses, 7500 wall rays, deck clearance, 3 sills and Salt bridge opening.");
    }
 }
}
