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


        public static void SignType(){
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(QuDir+"/Signs.asset");
            var uv=mesh.uv;
            // A fixed stencil font keeps the signs readable without depending on a runtime font atlas.
            const string order="SWIM/HIGHWATERLOWWATER/EXIT01/SCREEN02/INTAKE03/LADDER04/DAYLIGHT05/SIGNAL06/SLINGS07/PRINT08/TWIST09/CLAY10/TIDE+30MIN11/KETTLE12/BRINE010202030304040505060607070808090910101111THEELEVENVOICES/DESKREMOTESTOPS/02-11TERNSKATEGULLRAYCALL/TRYTHELONGFISH/SHADOWPLAYPLAYFREIGHT/25MWHISTLINGROADLONGSPLICEGALE/BOARDSALT/BOARDSOUND/BOARD";
            const string codes="+-/0123456789ABCDEFGHIKLMNOPRSTUVWXY";
            string[] strokes={
                "0004041F040400","0000001F000000","01010204081010",
                "0E11131519110E","040C040404040E","0E11010204081F","1E01010E01011E","02060A121F0202",
                "1F10101E01011E","0E10101E11110E","1F010204080808","0E11110E11110E","0E11110F01010E",
                "0E11111F111111","1E11111E11111E","0F10101010100F","1E11111111111E","1F10101E10101F",
                "1F10101E101010","0F10101311110F","1111111F111111","04040404040404",
                "11121418141211","1010101010101F","111B1515111111","11191915131311","0E11111111110E",
                "1E11111E101010","1E11111E141211","0F10100E01011E","1F040404040404","1111111111110E",
                "111111110A0A04","11111115151B11","11110A040A1111","11110A04040404"
            };
            if(order.Length*4!=uv.Length||codes.Length!=strokes.Length)throw new Exception("Check Trials label count");
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(QuDir+"/Sign paint.asset");
            if(tex.width==512&&tex.height==512&&uv[0].x==.015625f+(codes.IndexOf('S')%8)*.125f)return;
            tex.Reinitialize(512,512,TextureFormat.RGBA32,true);
            var data=Enumerable.Repeat(new Color32(255,244,211,0),512*512).ToArray();
            for(int i=0;i<strokes.Length;i++){
                int x0=i%8*64+8,y0=i/8*64+4;
                for(int row=0;row<7;row++){
                    int bits=Convert.ToInt32(strokes[i].Substring(row*2,2),16);
                    for(int col=0;col<5;col++)if((bits&(16>>col))!=0)
                    for(int y=0;y<8;y++)for(int x=col*48/5;x<(col+1)*48/5;x++)data[x0+x+512*(y0+y+(6-row)*8)].a=255;
                }
            }
            for(int j=0;j<order.Length;j++){
                int i=codes.IndexOf(order[j]);float x=i%8*64+8,y=i/8*64+4;
                if(order[j]=='I')x+=18;
                var start=new Vector2(x,y)/512;
                var wide=Vector2.right*((order[j]=='I'?12:48)/512f);var high=Vector2.up*(56/512f);
                uv[j*4]=start;uv[j*4+1]=start+high;uv[j*4+2]=start+high+wide;uv[j*4+3]=start+wide;
            }
            tex.SetPixels32(data);tex.Apply();mesh.uv=uv;
            EditorUtility.SetDirty(tex);EditorUtility.SetDirty(mesh);AssetDatabase.SaveAssets();
        }
        // A fixed atlas and one depth-tested mesh keep distant lettering behind the nearer equipment.
        void BakeLetters(){
            var labels=shed.GetComponentsInChildren<TextMesh>();
            var font=labels.First().font;
            font.RequestCharactersInTexture(string.Concat(labels.Select(t=>t.text)),58,FontStyle.Normal);
            var atlas=new Texture2D(64,64,TextureFormat.RGBA32,true);
            T Keep<T>(T v,string path) where T:Object{
                v.name=path;
                string dest=QuDir+"/"+path+".asset";
                var old=AssetDatabase.LoadAssetAtPath<T>(dest);
                if(!old){AssetDatabase.CreateAsset(v,dest);return v;}
                EditorUtility.CopySerialized(v,old);EditorUtility.SetDirty(old);Object.DestroyImmediate(v);return old;
            }
            var letters=AssetDatabase.LoadAssetAtPath<Material>(QuDir+"/Letters.mat");
            if(!letters){letters=new Material(Shader.Find("Unlit/Transparent"));AssetDatabase.CreateAsset(letters,QuDir+"/Letters.mat");}
            letters.mainTexture=Keep(atlas,"Sign paint");EditorUtility.SetDirty(letters);
            var pts=new List<Vector3>();var uv=new List<Vector2>();var ids=new List<int>();
            foreach(var label in labels){
                int start=pts.Count;
                float pen=0;
                foreach(var c in label.text){
                    if(!font.GetCharacterInfo(c,out var ci,58,FontStyle.Normal))throw new Exception("Missing letter "+c);
                    if(c!=' '){
                        int j=pts.Count;
                        pts.Add(P(pen+ci.minX,ci.minY,0));pts.Add(P(pen+ci.minX,ci.maxY,0));
                        pts.Add(P(pen+ci.maxX,ci.maxY,0));pts.Add(P(pen+ci.maxX,ci.minY,0));
                        uv.AddRange(new[]{ci.uvBottomLeft,ci.uvTopLeft,ci.uvTopRight,ci.uvBottomRight});
                        ids.AddRange(new[]{j,j+1,j+2,j,j+2,j+3});
                    }
                    pen+=ci.advance;
                }
                var box=new Bounds(pts[start],Vector3.zero);for(int i=start;i<pts.Count;i++)box.Encapsulate(pts[i]);
                var size=label.GetComponent<Renderer>().bounds.size;
                float k=Min(Max(size.x,size.z)/box.size.x,.8f*size.y/box.size.y);
                for(int i=start;i<pts.Count;i++)pts[i]=label.transform.position+label.transform.rotation*((pts[i]-box.center)*k);
                Object.DestroyImmediate(label.gameObject);
            }
            var mesh=new Mesh();mesh.SetVertices(pts);mesh.SetUVs(0,uv);mesh.SetTriangles(ids,0);mesh.RecalculateBounds();
            var signs=Node("Quay lettering",Vector3.zero);
            signs.gameObject.AddComponent<MeshFilter>().sharedMesh=Keep(mesh,"Signs");
            signs.gameObject.AddComponent<MeshRenderer>().sharedMaterial=letters;
            SignType();
        }

    }
 }
}
