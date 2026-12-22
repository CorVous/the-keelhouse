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
    [MenuItem("Tools/Nightjar/Build Harbour Visit")]
    public static void BuildHarbourVisit(){
        const string title="Harbour visit";
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=SceneFile || SceneManager.sceneCount!=1 || EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Open the working Keelhouse scene in edit mode");
        var old=scene.GetRootGameObjects().SingleOrDefault(g=>g.name==title);
        var root=new GameObject(title);
        try {
            var h=new HarbourVisit(root.transform);
            h.Court();
            h.Shops();
            h.Waterfront();
            AssetDatabase.SaveAssets();
            Debug.Log($"Harbour visit, {root.transform.childCount} pieces, {h.triangles} triangles");
        }catch { UnityEngine.Object.DestroyImmediate(root); throw; }
        if(old)UnityEngine.Object.DestroyImmediate(old);
        EditorSceneManager.MarkSceneDirty(scene);
    }
    sealed class HarbourVisit {
        readonly Keelhouse w=new Keelhouse();
        readonly Transform parent;
        readonly Material lace;
        const string folder=Dir+"/HarbourVisit";
        public int triangles;
        readonly Color ink=H("183342"),red=H("C5452D"),gold=H("EFA735"),ivory=H("FFE6B4"),
            reed=H("8BA45C"),bay=H("368D88"),oak=H("985235"),violet=H("794B71"),black=H("271B26");
        Vector3 p,u,f;
        Color dye;
        public HarbourVisit(Transform root){
            parent=root;
            lace=AssetDatabase.LoadAssetAtPath<Material>(LcDir+"/The Exchange.mat");
            if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder(Dir,"HarbourVisit");
        }
        void Set(Vector3 origin,Vector3 face,Color c){
            p=origin;f=face;u=Vector3.Cross(Y,f);dye=c;
        }
        Vector3 Q(float x,float y,float z=0)=>p+u*x+Y*y+f*z;
        void Slab(float x,float y,float z,float width,float height,float depth,Color c){
            w.Beam(Q(x,y,z-depth/2),Q(x,y,z+depth/2),width,height,c);
        }
        void Rod(Vector3 a,Vector3 b,float r,Color c,int n=7)=>w.Bar(a,b,r,c,n);
        void Turn(float x,float z,float y,float h,float r,float top,Color c,int n=9){
            w.Drum(Q(x,y,z),Q(x,y+h,z),r,top,c,n);
        }
        void Finish(string name,string support=null){
            var mat=support==null?lace:GameObject.Find(support)?.GetComponent<MeshRenderer>()?.sharedMaterial;
            if(!mat || !mat.shader || ShaderUtil.ShaderHasError(mat.shader))throw new Exception("Check surface "+support);
            if(w.verts.Count>65000 || w.indices.Count==0)throw new Exception(name);
            string path=folder+"/"+name+".asset";
            var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!m)m=new Mesh{name=name};else m.Clear();
            w.WetTag(0);
            m.SetVertices(w.verts);m.SetNormals(w.normals);m.SetColors(w.colors);m.SetUVs(3,w.wetUv);m.SetTriangles(w.indices,0);
            if(!AssetDatabase.Contains(m))AssetDatabase.CreateAsset(m,path);else EditorUtility.SetDirty(m);
            var go=new GameObject(name);go.transform.SetParent(parent,false);
            go.AddComponent<MeshFilter>().sharedMesh=m;
            var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
            r.shadowCastingMode=ShadowCastingMode.Off;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            var g=go.AddComponent<LODGroup>();
            g.SetLODs(new[]{new LOD(.047f,new Renderer[]{r})});
            g.size=Clamp(m.bounds.size.magnitude,.46f,1.25f);g.localReferencePoint=m.bounds.center;
            triangles+=w.indices.Count/3;
            w.verts.Clear();w.normals.Clear();w.colors.Clear();w.wetUv.Clear();w.indices.Clear();
        }
        // The bill, three trailing feathers and folded elbow recur from the pattern model to the stage.
        void Egret(float x,float z,float size,Color wing,bool open=false){
            Vector3 A(float a,float b,float c=0)=>Q(x+a*size,b*size,z+c*size);
            foreach(int s in sides){
                Rod(A(.019f*s,.015f,.018f*s),A(.012f*s,.139f,.018f*s),.008f*size,ink);
                Rod(A(-.026f,.009f,.018f*s),A(.034f,.009f,.018f*s),.01f*size,gold);
            }
            w.Drum(A(-.059f,.139f),A(.051f,.159f),.055f*size,.027f*size,ivory,10);
            for(int i=0;i<3;i++){
                float a=open?.075f+i*.048f:.003f-i*.016f;
                w.Drum(A(-.043f,.15f,.027f),A(.119f-i*.021f,.153f+a,.04f),.027f*size,.006f*size,i==1?gold:wing,7);
            }
            var neck=new[]{A(-.038f,.14f),A(-.08f,.196f),A(-.039f,.249f),A(-.045f,.286f),A(-.083f,.303f)};
            for(int j=0;j<4;j++)Rod(neck[j],neck[j+1],(.022f-j*.002f)*size,ivory);
            Rod(A(-.088f,.304f,-.018f),A(-.088f,.304f,.018f),.029f*size,ivory,10);
            Rod(A(-.094f,.308f,-.022f),A(-.094f,.308f,.022f),.008f*size,ink);
            w.Drum(A(-.109f,.3f),A(-.193f,.294f),.015f*size,.002f*size,gold,6);
        }
        void Pages(int n,float x=0){
            for(int j=0;j<n;j++){
                float h=.042f*j;float dx=x+.012f*Sin(j*2);
                Slab(dx,h+.019f,0,.196f,.03f,.131f,ivory);
                Slab(dx-.1f,h+.021f,0,.018f,.04f,.145f,j%2==0?dye:ink);
                foreach(int s in sides)Slab(dx,h+.021f+.017f*s,0,.207f,.008f,.144f,j%2==0?dye:ink);
            }
            Slab(x+.039f,.042f*n-.017f,.091f,.025f,.006f,.061f,red);
        }
        void Reel(float x,float z,float height,Color c){
            Turn(x,z,0,height,.029f,.029f,oak);
            Turn(x,z,.018f,height-.04f,.042f,.042f,c);
            foreach(float h in new[]{.002f,height-.023f})Turn(x,z,h,.018f,.052f,.052f,gold);
            for(int j=0;j<3;j++)Turn(x,z,height*.5f-.019f+j*.014f,.006f,.045f,.045f,ivory);
        }
        void Pot(float x,float z,float h,Color tint,int leaves=0){
            Turn(x,z,0,h*.77f,.045f,.071f,tint);
            Turn(x,z,h*.75f,h*.25f,.073f,.066f,tint);
            Turn(x,z,h*.77f,.013f,.076f,.076f,gold);
            Turn(x,z,h-.003f,.006f,.057f,.057f,leaves>0?black:oak);
            for(int j=0;j<leaves;j++){
                float a=j*2.4f;
                var b=Q(x+.067f*Cos(a),h+.065f+.016f*j,z+.054f*Sin(a));
                var t=Q(x+.118f*Cos(a),h+.07f+.02f*j,z+.082f*Sin(a));
                Rod(Q(x,h,z),b,.006f,reed,5);
                w.Drum(b,t,.023f,.004f,j%2==0?reed:bay,5);
            }
        }
        void Chime(int n,bool bells){
            Slab(0,.024f,0,.31f,.048f,.108f,ink);
            for(int j=0;j<n;j++){
                float x=(j-(n-1)*.5f)*.059f,h=.106f+.033f*j;
                Turn(x,0,.043f,h,.013f,.013f,gold,6);
                Turn(x,0,h,.067f,.023f,bells?.008f:.023f,j%2==0?dye:ivory);
                if(!bells)Rod(Q(x,h+.04f,.019f),Q(x,h+.04f,.026f),.01f,ink,6);
            }
        }
        void Boat(bool sail,Color hull){
            w.Beam(Q(-.105f,.035f),Q(.105f,.035f),.096f,.07f,hull);
            foreach(int s in sides)w.Beam(Q(s*.1f,.035f),Q(s*.15f,.075f),.095f,.055f,hull);
            Slab(0,.072f,0,.229f,.013f,.082f,gold);
            if(!sail){Slab(-.041f,.111f,0,.081f,.069f,.078f,ivory);return;}
            Rod(Q(-.027f,.066f),Q(-.027f,.285f),.007f,oak);
            w.Face(Q(-.024f,.104f),Q(.123f,.113f),Q(-.024f,.273f),Q(-.024f,.104f),ivory);
            w.Face(Q(-.035f,.123f),Q(-.142f,.11f),Q(-.035f,.241f),Q(-.035f,.123f),red);
        }
        void Trays(int n,Color c){
            for(int i=0;i<n;i++){
                float h=i*.041f;
                Turn(0,0,h,.064f,.062f,.116f,c,12);
                Turn(0,0,h+.06f,.018f,.119f,.119f,ivory,12);
            }
            Turn(0,0,n*.041f+.034f,.008f,.101f,.101f,ink);
        }
        void Pearls(int n){
            Slab(0,.012f,0,.308f,.024f,.206f,ink);
            for(int i=0;i<3;i++){
                Rod(Q(-.147f,.043f,.067f*(i-1)),Q(.147f,.043f,.067f*(i-1)),.006f,gold);
                for(int j=0;j<6;j++)Turn(-.12f+.038f*j+(j<(n+i)%6?0:.04f),.067f*(i-1),.023f,.037f,.017f,.017f,i==1?red:ivory,6);
            }
            foreach(int s in sides)Slab(.146f*s,.039f,0,.019f,.061f,.194f,oak);
        }
        void CourtPiece(int i){
            switch(i){
                case 0: Reel(-.081f,0,.198f,red); Reel(.056f,.02f,.093f,ivory); break; // Frayed scarlet and repair yarn
                case 1: Pearls(2);break; // Counting out the next warp
                case 2: Trays(2,red); Rod(Q(-.141f,.143f),Q(.044f,.119f),.009f,oak);break; // Spoon across two bowls
                case 3: Egret(0,0,.77f,red);break; // A carved night bird
                case 4: Pages(1); p+=Y*.042f; Reel(0,0,.153f,dye); break; // Binding a sample book
                case 5: Pot(0,0,.116f,bay,8);break; // Eight cuttings
                case 6: Boat(true,bay);break; // Full sail on the channel
                case 7: Chime(4,false);break; // Four notes to practise
                case 8: Pot(-.085f,0,.16f,red); Pot(.083f,.01f,.121f,ivory);break; // Last preserves
                case 9: Pages(5);break; // A pile of returns
                case 10: Reel(-.082f,0,.155f,ink);Reel(.064f,0,.205f,bay);break; // Indigo test against the new dye
                case 11: Boat(false,red);break; // A closed ferry for night work
                case 12: Pot(-.075f,0,.118f,bay);Pot(.082f,0,.118f,bay);break; // Matching tea bowls
                case 13: Chime(5,true);break; // Descending bell sizes
                case 14: Egret(-.059f,.026f,.49f,bay); Egret(.077f,-.042f,.61f,red,true);break; // A race to unfold
                case 15: Pot(-.048f,0,.146f,red,3); Turn(.091f,0,0,.092f,.027f,.018f,ink);break; // Three shoots and a dose
                case 16: Pages(1); p+=Y*.042f; Pot(0,0,.1f,ivory);break; // Tea on a borrowed book
                case 17: Reel(0,.01f,.197f,red);Reel(-.113f,0,.132f,gold);Reel(.113f,0,.154f,bay);break; // Three warp colours
                case 18: Pearls(4);break; // Score left standing overnight
                case 19: Pot(0,0,.176f,ink);Rod(Q(0,.162f),Q(-.11f,.252f),.009f,gold);break; // Stirrer in the last drink
                case 20: Chime(2,true);break; // Two warning bells
                case 21: Trays(4,bay);break; // Four bowls laid by
                case 22: Boat(true,red);break; // Red ferry rigging study
                case 23: Reel(0,0,.226f,ivory);break; // White line for the wash
                case 24: Reel(-.062f,0,.129f,violet);Reel(.063f,.015f,.112f,reed);break; // Two ends of the rag weave
                case 25: Pages(2);p+=Y*.084f;Egret(0,0,.44f,gold);break; // Tiny gilded paperweight
                case 26: Chime(5,false);break; // Choir pitch pipes
                case 27: Pot(0,0,.182f,ink,5);break; // A shady fern
                case 28: Reel(-.087f,0,.208f,dye);Reel(.052f,0,.208f,ivory);break; // Thread passed between friends
                case 29: Pearls(0);break; // Three prices for pearls
                case 30: Pages(3);p+=Y*.126f;Pot(0,0,.068f,red);break; // Infusion and bedside stories
                case 31: Trays(5,gold);break; // Enough bowls for five
                case 32: Pot(-.077f,0,.103f,gold,2);Pot(.081f,0,.094f,bay,1);break; // Two shoots ahead of one
                case 33: Egret(-.066f,0,.42f,red);Egret(.059f,0,.42f,red);break; // Twin hatchlings
                case 34: Pages(4);p+=Y*.168f;Reel(0,0,.082f,red);break; // Finished pattern and last thread
                case 35: Egret(.021f,0,.91f,bay,true);break; // Wings open on the return
            }
        }
        public void Court(){
            for(int i=0;i<36;i++){
                var face=i%4<2?Z:-Z;
                var post=LcPos(LcHome(i),i,3.61f,1.292f,0)-face*2.757f;
                Set(post+face*.428f,face,LcFabric(i));
                // A folding shelf on the existing lamp standard, pinned through the back.
                Slab(0,-.049f,-.211f,.081f,.055f,.421f,oak);
                w.Beam(post-Y*.318f,Q(0,-.047f,.004f),.047f,.045f,ink);
                Slab(0,-.019f,0,.391f,.038f,.279f,oak);
                Slab(0,-.021f,.143f,.394f,.023f,.013f,dye);
                foreach(int s in sides)Rod(Q(.159f*s,-.021f,.145f),Q(.159f*s,-.021f,.156f),.01f,gold);
                CourtPiece(i);
                Finish("Lamp shelf "+i.ToString("00"));
            }
        }
        public void Shops(){
            // The free strip between goods and brass lip is only 15 cm on the cloth counters.
            void Shop(string name,string row,float x,float z,int side,int item){
                Set(P(x,5.94f,z+1.387f*side),Z*side,LcFabric(item));
                switch(item){
                    case 0:Chime(3,false);break; // Tuning reference
                    case 1:Pot(0,0,.089f,ivory,2);break; // First transplant
                    case 2:Egret(.018f,0,.68f,bay);break; // Fired glaze sample
                    case 3:Pot(0,0,.12f,red);break; // Salt glaze
                    case 4:Reel(-.067f,0,.121f,gold);Reel(.069f,0,.142f,red);break; // Dye pair
                    case 5:Pot(0,0,.132f,ink,4);break; // Rooted sprig
                    case 6:Chime(5,true);break; // Bronze tuning set
                    case 7:Egret(.016f,0,.84f,red,true);break; // Second firing
                    case 8:Reel(0,0,.188f,bay);break; // Last indigo
                    case 9:Pot(0,0,.091f,bay,6);break; // Medicinal fern
                }
                Finish(name,"Vela - "+row);
            }
            Shop("Tone master","south arcade",28.75f,51,1,0);
            Shop("Budding","south arcade",34.83f,51,1,1);
            Shop("Green wing","south arcade",46.99f,51,1,2);
            Shop("Kiln sample","north arcade",28.75f,61.28f,-1,3);
            Shop("Pairing","north arcade",34.83f,61.28f,-1,4);
            Shop("Cuttings","north arcade",40.91f,61.28f,-1,5);
            Shop("Five voices","north arcade",46.99f,61.28f,-1,6);
            Shop("Copper wing","canal stalls",29.5f,39.48f,1,7);
            Shop("Blue remnant","canal stalls",39.5f,39.48f,1,8);
            Shop("Apothecary","canal stalls",49.5f,39.48f,1,9);
        }
        // Hand crank, bronze axle, two eccentric pins, pinned links and a rocking wing.
        // The model is stopped partway through a stroke. Its two cheeks expose the linkage.
        void Press(bool theatrical){
            Slab(0,.028f,0,.653f,.056f,.476f,ink);
            foreach(int s in sides){
                Slab(.126f,.167f,.143f*s,.076f,.246f,.057f,oak);
                Rod(Q(.126f,.232f,.107f*s),Q(.126f,.232f,.179f*s),.057f,gold,10);
                Rod(Q(.126f,.232f,.181f*s),Q(.126f,.232f,.206f*s),.119f,dye,16);
                Rod(Q(.126f,.232f,.201f*s),Q(.126f,.232f,.216f*s),.076f,ink,12);
                var a=Q(.076f,.293f,.23f*s);var b=Q(-.03f,.5f,.23f*s);
                Rod(a,b,.013f,ivory);
                Rod(a-f*.045f*s,a+f*.018f*s,.019f,gold);
                Rod(b-f*.114f*s,b+f*.021f*s,.019f,gold);
                Slab(-.205f,.276f,.125f*s,.041f,.446f,.061f,oak);
                w.Beam(Q(-.256f,.466f,.166f*s),Q(.172f,.54f,.166f*s),.032f,.053f,dye);
                Rod(Q(-.205f,.475f,.088f*s),Q(-.205f,.475f,.202f*s),.031f,gold);
                for(int j=0;j<3;j++){
                    var tip=Q(.28f-.095f*j,.74f-.043f*j,s*(.174f+.028f*j));
                    w.Drum(Q(.142f-.069f*j,.534f-.012f*j,.166f*s),tip,.039f,.006f,j==1?gold:theatrical?ivory:bay,8);
                }
            }
            Rod(Q(.126f,.232f,-.224f),Q(.126f,.232f,.265f),.024f,gold);
            Rod(Q(.126f,.232f,.256f),Q(.219f,.129f,.256f),.021f,red);
            Rod(Q(.219f,.129f,.246f),Q(.219f,.129f,.371f),.026f,oak);
            if(theatrical){
                // Head and bill are the last pieces installed at the players' table.
                Rod(Q(-.204f,.464f,-.115f),Q(-.204f,.464f,.115f),.043f,ink);
                var a=Q(-.203f,.467f);var b=Q(-.303f,.587f);var c=Q(-.239f,.728f);
                Rod(a,b,.052f,ivory);Rod(b,c,.043f,ivory);
                Rod(c-f*.049f,c+f*.049f,.072f,ivory,12);
                Rod(c-f*.059f,c+f*.059f,.022f,black);
                w.Drum(c-u*.061f,c-u*.259f-Y*.041f,.034f,.004f,gold,8);
            }
        }
        void Route(){
            Slab(0,.023f,0,1.08f,.046f,.703f,oak);
            Slab(0,.051f,0,1.011f,.014f,.648f,bay);
            // The bend of the crossing seen in plan, from Yera to the shell and canal stalls.
            Vector3 A(float x,float z)=>Q(.306f-x*.013f,.066f,.25f-z*.011f);
            var line=new[]{A(0,0),A(0,8),A(9,23),A(9,43),A(22,43),A(39,43)};
            for(int j=0;j<line.Length-1;j++)w.Beam(line[j],line[j+1],.051f,.02f,ivory);
            foreach(var a in line)Rod(a-Y*.011f,a+Y*.032f,.028f,ink);
            for(int j=0;j<3;j++){
                var b=A(29+10*j,37);
                w.Beam(b-u*.046f,b+u*.046f,.05f,.088f,red);
            }
            foreach(int s in sides){
                var b=A(-8*s,12);
                Rod(b-Y*.009f,b+Y*.021f,.047f,reed);
                var save=p;p=b+Y*.021f;Egret(0,0,s<0?.55f:.42f,ivory,s>0);p=save;
            }
        }
        void Winder(){
            Slab(0,.021f,0,.484f,.042f,.282f,oak);
            foreach(int s in sides){
                Slab(.144f*s,.119f,0,.041f,.179f,.106f,ink);
                Rod(Q(.109f*s,.204f),Q(.183f*s,.204f),.043f,gold);
                Rod(Q(.089f*s,.204f),Q(.107f*s,.204f),.116f,red,12);
            }
            Rod(Q(-.197f,.204f),Q(.218f,.204f),.017f,ink);
            Rod(Q(-.094f,.204f),Q(.094f,.204f),.076f,ivory,12);
            for(int i=-2;i<=2;i++)Rod(Q(.032f*i,.204f),Q(.032f*i+.009f,.204f),.081f,bay,12);
            Rod(Q(.202f,.204f),Q(.202f,.303f,.061f),.016f,gold);
            Rod(Q(.199f,.303f,.061f),Q(.279f,.303f,.061f),.019f,oak);
            Rod(Q(-.082f,.041f,.11f),Q(-.082f,.217f,.11f),.009f,ink);
            Rod(Q(-.082f,.206f,.11f),Q(.026f,.206f,.11f),.01f,gold);
            Rod(Q(.024f,.207f,.11f),Q(-.002f,.265f,.035f),.005f,ivory);
            Rod(Q(.024f,.207f,.11f),Q(.094f,.047f,.128f),.005f,ivory);
        }
        public void Waterfront(){
            Set(P(2.2f,.78f,-9),Z,red);
            Route(); Finish("The bird crossing","Yera - handover and receiver cases");
            Set(P(13.46f,.94f,44.84f),X,red);
            Press(false); Finish("Open wing mechanism","Mero - shell trials and brush roll");
            Set(P(324.074f,617.876f,100.361f),Z,bay);
            Press(true);Finish("First rehearsal","Lantern Archive");
            Set(P(59.6f,6.03f,56.9f),X,bay);
            Chime(5,false);p+=u*.332f;Chime(3,true);
            Finish("Teaching the overtones","Vela - organ rack and chime testing");
            Set(P(7.668f,10.68f,72.29f),X,bay);
            Winder();Finish("Take up the slack","Vela - pattern cards and draw table");
            Set(P(43.413f,1.08f,75.465f),X,gold);
            Reel(0,0,.144f,ivory);Reel(-.124f,0,.142f,red);
            Finish("Recorder spares","Vela - dial bank and shift record");
            Set(P(19.392f,1.038f,65.78f),Z,violet);
            Pages(3);Finish("Past due","Teku - late returns");
            Set(P(8.025f,1.05f,66.263f),Z,bay);
            Trays(3,bay);p+=u*.271f;Egret(0,0,.54f,red);
            Finish("Closing time","Teku - night hatch");
            Set(P(-5.387f,5.78f,56.107f),Z,red);
            Boat(true,bay);Finish("The fourth place","Naku - family tea and oilskins");
            Set(P(19.4775f,5.7135f,69.7775f),Z,red);
            Egret(0,0,.453f,red,true);
            Finish("The wild piece","Muka - house toys and shell game");
            Set(P(8.366f,5.49f,57.117f),Z,ink);
            Slab(0,.042f,0,.488f,.084f,.326f,ivory);
            Slab(.013f,.122f,.016f,.472f,.077f,.337f,red);
            foreach(int s in sides)Slab(.153f*s,.163f,.016f,.026f,.009f,.336f,gold);
            p+=Y*.16f;Boat(false,ink);
            Finish("After the bath","Muku - flues and wash stones");
            foreach(int i in new[]{0,1}){
                Set(P(i==0?2.805f:7.265f,5.8f,73.4f),-Z,red);
                if(i==0)Pot(0,0,.106f,bay,4);
                else {Turn(0,0,0,.037f,.073f,.104f,bay);Turn(0,0,.033f,.01f,.089f,.089f,ivory);Rod(Q(.012f,.046f),Q(.037f,.051f,.153f),.009f,reed);}
                Finish(i==0?"Before supper":"Last leaf","Yamu - supper and rain bells");
            }
            var d=Rad(PI/6);
            Set(Pivot(26.1f)+d*41.27f,-d,red);
            Trays(4,bay);
            var start=p;
            for(int i=0;i<4;i++){
                p=start+u*(.411f+.293f*i);
                Slab(0,.016f,0,.263f,.032f,.298f,oak);
                p+=Y*.032f;
                Pot(0,0,.136f,i==3?ivory:bay,i==3?0:3);
                Rod(Q(-.096f,.01f,-.09f),Q(-.096f,.01f,.117f),.009f,gold);
            }
            p=start-u*.41f;Pages(2);p+=Y*.084f;Egret(0,0,.77f,gold,true);
            Finish("Meals for the night crew","Shift galley");
        }
    }
 }
}

