using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using static UnityEngine.Mathf;

namespace Nightjar {
 internal sealed partial class Keelhouse {
    [MenuItem("Tools/Nightjar/Build Inlay Visit")]
    public static void BuildInlayVisit(){
        const string label="Carried measures";
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=SceneFile||SceneManager.sceneCount!=1||EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Open the working Keelhouse scene in edit mode");
        var previous=scene.GetRootGameObjects().SingleOrDefault(g=>g.name==label);
        var host=new GameObject(label);
        try{
            var batch=new CarriedMeasures(host.transform);
            batch.Beds();batch.Sorting();batch.Field();
            AssetDatabase.SaveAssets();
            Debug.Log($"Carried measures, {host.transform.childCount} meshes and {batch.count} triangles");
        }catch{UnityEngine.Object.DestroyImmediate(host);throw;}
        if(previous)UnityEngine.Object.DestroyImmediate(previous);
        EditorSceneManager.MarkSceneDirty(scene);
    }
    sealed class CarriedMeasures {
        readonly Keelhouse k=new Keelhouse();
        readonly Transform root;
        const string folder=Dir+"/CarriedMeasures";
        public int count;
        readonly Color brass=H("EDB650"),ivory=H("FFE6AD"),sea=H("4FACA2"),ink=H("13333F"),
            wood=H("964335"),dusk=H("614359"),red=H("EA562E");
        public CarriedMeasures(Transform host){
            root=host;
            if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder(Dir,"CarriedMeasures");
        }
        // Use the same local basis as the saved tabletop, including the rotated instruments on the strand.
        void Save(string support,string name,string paint=null){
            var tr=GameObject.Find(support).transform;
            var mat=(paint==null?tr:GameObject.Find(paint).transform).GetComponent<MeshRenderer>().sharedMaterial;
            if(!mat||!mat.shader||ShaderUtil.ShaderHasError(mat.shader)||tr.lossyScale!=Vector3.one)
                throw new Exception("Check surface and alignment of "+support);
            string path=folder+"/"+name+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh)mesh=new Mesh{name=name};else mesh.Clear();
            if(k.verts.Count==0||k.verts.Count>=65000)throw new Exception(name);
            if(support.StartsWith("Inlay ")||support.StartsWith("Imprint ")){
                // Galleries encodes surface family in the low byte.
                for(int i=0;i<k.colors.Count;i++){
                    var c=k.colors[i];c.a=(byte)(c.g>140&&c.b<100?2:0);k.colors[i]=c;
                }
            }
            mesh.SetVertices(k.verts);mesh.SetColors(k.colors);mesh.SetNormals(k.normals);mesh.SetTriangles(k.indices,0);
            if(!AssetDatabase.Contains(mesh))AssetDatabase.CreateAsset(mesh,path);else EditorUtility.SetDirty(mesh);
            var go=new GameObject(name);go.transform.SetParent(root,false);
            go.transform.SetPositionAndRotation(tr.position,tr.rotation);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
            r.shadowCastingMode=ShadowCastingMode.Off;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            var lod=go.AddComponent<LODGroup>();
            lod.SetLODs(new[]{new LOD(.041f,new Renderer[]{r})});
            lod.localReferencePoint=mesh.bounds.center;lod.size=Clamp(mesh.bounds.size.magnitude,.42f,1.13f);
            count+=k.indices.Count/3;k.verts.Clear();k.normals.Clear();k.colors.Clear();k.indices.Clear();
        }
        // Open-faced gauges and button blanks have an actual bore. Draw both rolled edges.
        void Bore(Vector3 o,Vector3 across,float r,float hole,float depth,Color enamel,int n=16){
            var normal=Vector3.Cross(across,Y);
            Vector3 At(int j,float radius,int s)=>o+(across*Cos(2*PI*j/n)+Y*Sin(2*PI*j/n))*radius+normal*(s*depth*.5f);
            for(int j=0;j<n;j++){
                foreach(int s in sides){
                    int a=s==1?j:j+1,b=2*j+1-a;
                    k.Face(At(a,hole,s),At(a,r,s),At(b,r,s),At(b,hole,s),enamel);
                }
                k.Face(At(j,r,-1),At(j+1,r,-1),At(j+1,r,1),At(j,r,1),brass);
                k.Face(At(j,hole,1),At(j+1,hole,1),At(j+1,hole,-1),At(j,hole,-1),ink);
            }
        }
        void RackGauge(Vector3 p,Vector3 along,int count){
            var axis=Vector3.Cross(along,Y);
            for(int i=0;i<count;i++){
                var a=p+along*((i-(count-1)*.5f)*.137f);
                var b=a+Y*(.154f+.04f*i);
                k.Bar(a,b-Y*.046f,.013f,brass);
                Bore(b,along,.066f,.02f+i*.013f,.035f,i==1?red:ivory);
                k.Bar(a,a+Y*.033f,.041f,ink);
                for(int j=0;j<=i;j++){
                    var c=a+axis*.034f+along*((j-i*.5f)*.017f)+Y*.016f;
                    k.Bar(c,c+axis*.012f,.0049f,ivory,5);
                }
            }
        }
        public void Beds(){
            // The six bed ends each have a vacant 29 cm between last tray and post.
            for(int i=0;i<6;i++){
                int id=i<4?i:i-1;int side=i==2||i>=4?1:-1;
                var name="Inlay Rack "+(id+1)+(side==1?" east":" west");
                var u=Z*side;var f=-X*side;var p=P(-side*.189f,.705f,-2.609f);
                Vector3 A(float x,float y,float z=0)=>p+u*x+Y*y+f*z;
                void Slat(float x,float y,float z,float w,float h,float d,Color c)=>k.Block(A(x,y,z),d,h,w,c);
                Slat(0,.021f,0,.286f,.042f,.358f,ink);
                Slat(0,.045f,0,.261f,.013f,.321f,i%2==0?wood:sea);
                if(i==0){
                    // Size the seed against two different bores.
                    RackGauge(A(0,.049f,-.052f),u,2);
                    for(int j=0;j<4;j++)k.InlBead(A(-.096f+.063f*j,.051f,.075f),.018f+j*.003f,ivory);
                }else if(i==1){
                    // Strand two coloured lines through the guide and onto separate pins.
                    for(int j=0;j<2;j++){
                        float x=j==0?-.074f:.074f;
                        var a=A(x,.052f,-.076f);var b=A(x,.339f,-.076f);var t=j==0?red:ivory;
                        k.Bar(a,b,.018f,brass);
                        k.Bar(a+Y*.022f,b-Y*.045f,.053f,t,10);
                        foreach(float h in new[]{.061f,.285f})k.Bar(A(x,h,-.076f),A(x,h+.023f,-.076f),.061f,wood,10);
                        var g=A(x,.201f,.061f);
                        Bore(g,u,.032f,.017f,.012f,brass,10);
                        k.Bar(g-Y*.023f,A(x,.048f,.061f),.007f,ink);
                        k.Bar(A(x,.206f,-.034f),g,.005f,t,5);
                        k.Bar(g,A(x,.082f+j*.013f,.123f),.005f,t,5);
                        k.Bar(A(x,.045f,.123f),A(x,.106f,.123f),.013f,brass);
                    }
                }else if(i==2){
                    // Brushes resting bristles down in a rinsing crock. Two are still stained.
                    var a=A(0,.05f);
                    k.Drum(a,a+Y*.134f,.087f,.123f,sea,12);
                    k.Bar(A(0,.174f),A(0,.192f),.128f,brass,12);
                    k.Bar(A(0,.19f),A(0,.196f),.112f,ink,12);
                    for(int j=-2;j<=2;j++){
                        var b=A(.061f*j,.371f+.064f*Cos(j*4),.036f*Sin(j));
                        k.Bar(A(.02f*j,.179f),b,.011f,ivory);
                        k.Bar(b-Y*.024f,b+Y*.011f,.014f,j<0?red:wood);
                    }
                }else if(i==3){
                    // A strand being counted into handfuls of five.
                    foreach(int s in sides)Slat(.116f*s,.177f,0,.021f,.265f,.245f,wood);
                    for(int j=0;j<3;j++){
                        float h=.096f+.082f*j;
                        k.Bar(A(-.128f,h),A(.128f,h),.006f,brass);
                        for(int n=0;n<5;n++){
                            float x=-.083f+.034f*n+(n>=2*j?.03f:0);
                            k.Drum(A(x-.015f,h),A(x+.015f,h),.025f,.022f,n==4?red:ivory,9);
                        }
                    }
                }else if(i==4){
                    // Nested standards for the scale, one knob standing above each bell.
                    foreach(int s in sides)foreach(int t in sides){
                        var a=A(.065f*s,.05f,.081f*t);float h=.144f+.049f*s+.029f*t;
                        k.Drum(a,a+Y*h,.052f,.037f,brass,10);
                        k.Bar(a+Y*(h-.019f),a+Y*(h-.007f),.044f,ink);
                        k.Bar(a+Y*(h-.002f),a+Y*(h+.042f),.018f,wood);
                    }
                }else{
                    // Pack discs in a divided case, keeping the last slot clear.
                    for(int j=-2;j<=2;j++)Slat(0,.076f,j*.072f,.267f,.057f,.012f,brass);
                    for(int j=0;j<3;j++)Bore(A(0,.146f,(j-1.5f)*.072f),u,.099f,.024f,.033f,j==1?red:ivory);
                }
                Save(name,"Bed tools "+i);
            }
        }
        public void Sorting(){
            var a=P(-2.49f,.9645f,2.928f);
            k.Block(a+Y*.044f,2.67f,.088f,.084f,wood);
            for(int i=0;i<3;i++){
                var b=a+X*((i-1)*.87f)+Y*.083f;
                RackGauge(b,X,3);
                for(int t=0;t<=i;t++){
                    var c=b+X*((t-.5f*i)*.052f)-Y*.041f+Z*.038f;
                    k.Bar(c,c+Z*.016f,.014f,ivory);
                }
            }
            Save("Imprint Spatfall shell table","Gauges over the return trays");
            // A sample order. One pin remains bare and four are sewn.
            var q=P(.42f,.943f,10.658f);
            k.Block(q+Y*.024f,1.304f,.048f,.316f,ink);
            foreach(int s in sides)k.Block(q+Y*.233f+X*(s*.563f)+Z*.073f,.037f,.416f,.05f,brass);
            k.Block(q+Y*.243f+Z*.067f,1.153f,.338f,.024f,sea);
            for(int i=0;i<5;i++){
                var b=q+X*((i-2)*.215f)+Y*.24f;
                k.Bar(b+Z*.078f,b-Z*.046f,.013f,wood);
                if(i==3)continue;
                Bore(b,X,.079f,.022f,.031f,i==1?red:ivory);
                foreach(int s in sides)k.Bar(b-Z*.032f,b+Y*(.103f*s)+Z*.061f,.006f,ink,5);
            }
            // The fifth is still at the foot of its pin.
            Bore(q+X*.215f+Y*.126f-Z*.082f,X,.079f,.022f,.031f,red);
            Save("Buttons Dry drawers and tea nook","The missing fifth","Buttons Jars of dye");
        }
        public void Field(){
            // Hut. The eighth cell is still empty in the original draining rack.
            // Place its pierced calibration plate upright on two feet beside the last scallop.
            var p=P(3.174f,.968f,1.585f);
            foreach(int s in sides){
                var a=p+X*(s*.088f);k.Bar(a,a+Y*.133f,.013f,ink);
                k.Bar(a,a+Y*.031f,.037f,brass);
            }
            Bore(p+Y*.177f,X,.119f,.067f,.027f,red);
            k.Bar(p+Y*.285f,p+Y*.354f,.009f,brass);
            k.Bar(p+Y*.348f-X*.051f,p+Y*.348f+X*.051f,.013f,ink);
            Save("/The tide gate crossing/Tide reader","The eighth cell");
            // Receiver. Three comparison chips, in order of azimuth, sit on a spare chart drum.
            var q=P(1.104f,.95f,-.931f);
            k.Block(q+Y*.013f,.134f,.026f,.622f,ink);
            foreach(int s in sides){
                k.Block(q+P(0,.098f,.279f*s),.092f,.164f,.026f,wood);
                k.Bar(q+P(0,.151f,.253f*s),q+P(0,.151f,.306f*s),.029f,brass);
            }
            var t=q+Y*.151f;
            k.Bar(t-Z*.246f,t+Z*.246f,.079f,ivory,14);
            k.Bar(t-Z*.311f,t+Z*.311f,.012f,brass);
            for(int i=0;i<3;i++){
                var a=t+Z*((i-1)*.142f);
                k.Bar(a-Z*.036f,a+Z*.036f,.084f,new[]{sea,ivory,red}[i],12);
                for(int j=0;j<=i;j++){
                    var b=a+Z*((j-i*.5f)*.017f);
                    k.Bar(b+Y*.08f,b+Y*.09f,.006f,ink,5);
                }
            }
            Save("The receiver","Comparison drum");
            // Western sight. Hold three hanging plumb weights at different lengths,
            // on the existing low pin, leaving the upper sight and its teeth clear.
            var pin=P(0,.61f,-.119f);
            k.Bar(pin,pin-Z*.364f,.023f,brass);
            var hub=pin-Z*.351f;
            k.Bar(hub-X*.237f,hub+X*.237f,.017f,ink);
            for(int i=-1;i<=1;i++){
                var a=hub+X*(i*.201f);var b=a-Y*(.155f+.049f*i);
                k.Bar(a,b,.006f,wood);
                k.Bar(a-Y*.019f,a+Y*.019f,.028f,brass);
                k.Drum(b,b-Y*.063f,.018f,.049f,new[]{sea,ivory,red}[i+1],10);
                k.Drum(b-Y*.063f,b-Y*.127f,.049f,.005f,brass,10);
            }
            Save("Three transits","Colour plummets");
        }
    }
 }
}



