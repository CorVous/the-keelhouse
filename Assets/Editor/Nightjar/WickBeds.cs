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

    const string WkName="The wick fields",WkDir=Dir+"/Wicks",WkOut=Out+"/Wicks",WkScene="Assets/Scenes/Keelhouse Wicks.unity";
    static readonly string[] wkNames={"Sheaves","The comb","Sun lines","The reel","The dip","The lamp room"};
    static readonly int[] wkSide={-1,1,-1,1,-1,1},wkTurn={-1,-1,1,-1,1,1};
    static readonly float[] wkLen={13,11,17,15,12,20},wkDepth={5.7f,7,5.4f,7.6f,6.8f,9};
    static Vector3 WkRead(string s){
        var f=s.Trim('(',')').Split(',').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        return P(f[0],f[1],f[2]);
    }
    readonly Vector3[] wkDock=new Vector3[6];
    readonly List<string> wkLines=new List<string>();
    void WkSurvey(){
        foreach(var row in File.ReadAllLines(FlOut+"/Paths.tsv")){
            var parts=row.Split('\t');var path=parts.Skip(1).Select(WkRead).ToArray();
            if(path[0].z>2000)continue;
            wkLines.Add(row);
            for(int j=1;j<path.Length;j++){
                int steps=CeilToInt(Vector3.Distance(path[j-1],path[j]));
                for(int k=0;k<=steps;k++)flPaths.Add(Vector3.Lerp(path[j-1],path[j],k/(float)steps));
            }
            if(parts[0].StartsWith("Wade ")){
                int i=Array.IndexOf(new[]{1,3,4},int.Parse(parts[0].Split(' ')[1]))*2+(parts[0].EndsWith("-1")?0:1);
                wkDock[i]=path[0]-X*(wkSide[i]*4.34f);
            }
        }
        if(wkDock.Any(p=>p==Vector3.zero))throw new Exception("Wick landings missing");
    }
    bool WkSpace(Vector3 p,float r){
        if(FlNear(p,r+1.98f))return false;
        for(int i=0;i<6;i++){
            var d=p-wkDock[i];float x=d.x*wkSide[i];float z=d.z*wkTurn[i];
            if(x>-4.8f-r&&x<4.6f+wkLen[i]+r&&z>-4.6f-r&&z<2+wkDepth[i]+r)return false;
        }
        return (p-P(638,10,1052)).sqrMagnitude>(r+7)*(r+7);
    }
    void WkBeds(){
        var production=GameObject.Find("/"+FlName).transform;
        var source=AssetDatabase.LoadAssetAtPath<Material>(RainDir+"/fern.mat");
        string path=WkDir+"/Wick rush.mat";
        wickLeaf=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!wickLeaf){wickLeaf=new Material(source){name="Wick rush",enableInstancing=true};AssetDatabase.CreateAsset(wickLeaf,path);}
        var journal=new List<string>{"Basin\tIslands\tClusters\tWater height"};
        for(int i=0;i<6;i++){
            string tag="Stairs Basin "+(i+1);
            var islands=production.Find(tag+" islands").GetComponent<MeshFilter>().sharedMesh.vertices;
            const int stride=4*7*4*2;
            if(islands.Length%stride!=0)throw new Exception("Check island rings "+tag);
            int prev=wickPlants.Count;
            var height=flLevel[i];
            // Each island has one master rock with three satellite boulders, each with a seven-sided cap.
            for(int j=0;j<islands.Length;j+=stride){
                var c=Vector3.zero;
                for(int k=0;k<7;k++)c+=islands[j+k*4]/7;
                c.y=height;float r=0;
                for(int k=0;k<7;k++)r+=Vector3.Distance(c,islands[j+4*k])/7;
                float phase=R(0,6.283f);int dominant=(i==1||i==2)?1:(i==3||i==4)?0:3;
                bool mast=(i==0||i==4||i==2)&&Sin(c.x*.045f+.064f*c.z)>.03f;
                if(mast&&WkSpace(c,8.5f))WkPlant(c,2,R(.85f,1.37f),R(.94f,1.48f),phase*57);
                for(int k=0;k<7;k++){
                    var side=Horiz(phase+2.39996f*k);
                    var b=c+side*(k<2?r*.51f:r*1.08f);
                    float w=R(.84f,1.41f);
                    if(!WkSpace(b,4.96f*w))continue;
                    int kind=k==4?3:k==6?1:k==2?0:dominant;
                    WkPlant(b,kind,w,R(.68f,1.36f)*(kind==0&&i==3?1.36f:1),R(0,360));
                }
                // Drifts gather in the downstream lee, keeping the feeder notches open.
                for(int k=0;k<4;k++){
                    var b=c+Z*(r+1.2f*k)+X*R(-r-2,r+2);
                    if(!WkSpace(b,4.3f))continue;
                    WkPlant(b,4,R(.69f,1.54f),R(.8f,1.44f),R(-26,26));
                }
            }
            for(int j=1;j<flN-1;j++){
                if(flCut[i+1].Any(g=>Abs(g-j)<2))continue;
                float u=(j+.5f)/flN;
                var pt=FlP(i,u,1)-Z*R(2.5f,5.2f);
                if(!WkSpace(pt,4.35f))continue;
                int kind=Sin(33*u+i)>.1f?0:3;
                WkPlant(pt,kind,R(.68f,1.08f),R(.51f,.89f),j*41);
                if(j%2==0)WkPlant(pt-Z*2.95f,4,.88f,.81f,12*j);
            }
            foreach(string label in new[]{" feather beds"," seed heads"}){
                var old=production.Find(tag+label);
                if(!old||old.GetComponentInChildren<Collider>())throw new Exception("Check verge "+label);
                old.gameObject.SetActive(false);
            }
            journal.Add($"{i+1}\t{islands.Length/stride}\t{wickPlants.Count-prev}\t{height:F3}");
        }
        File.WriteAllLines(WkOut+"/Beds.tsv",journal);
        File.WriteAllLines(WkOut+"/Planting.tsv",wickPlants);
    }

 }
}
