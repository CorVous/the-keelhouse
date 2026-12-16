using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Nightjar {
 internal sealed partial class Keelhouse {
    void SampleTable(){
        var pole=Air(182.8f,45,deckH);
        Bar(pole,pole+Y*2.67f,.061f,brass,10);
        var o=pole+Y*2.18f;
        Eyelet(o,.495f,.04f,.041f,brass,36);
        foreach(int side in sides){
            var a=o+Y*side*.467f;
            Bar(a-X*.043f,a+X*.046f,.075f,bronze);
        }
        DraftPart("Wind sampler",1,false);
        var stem=ChildAt(root,"Loom samples",o);
        for(int j=0;j<3;j++)for(int i=0;i<36;i++){
            Vector3 Strip(int k,int side)=>P(k*.11f,(j-1)*.455f+side*.069f,0);
            Face(Strip(i,1),Strip(i,-1),Strip(i+1,-1),Strip(i+1,1),j==0?pearl:cream);
        }
        var strips=DraftPart("Three offcuts",4,false,stem);
        var mesh=strips.GetComponent<MeshFilter>().sharedMesh;
        var bounds=mesh.bounds;bounds.Expand(P(1,3,7));mesh.bounds=bounds;EditorUtility.SetDirty(mesh);
        flagsDraft=strips.GetComponent<Renderer>();flagsDraft.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        Bar(o-Y*.47f,o+Y*.47f,.019f,brass,6);
        DraftPart("Witness pin",1,false);
    }
 }
}
