using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
using static UnityEngine.Mathf;

namespace Nightjar
{
    // Coordinates are metres. The working waterfront is at 0, the town at +5.
    internal sealed partial class District
    {
        internal const string ScenePath = "Assets/Scenes/Nightjar.unity";
        internal const string RootName = "Nightjar - Lockwater";
        const string Folder = "Assets/Nightjar";
        readonly Transform root;
        Transform area;
        Material iron, reed, pine, oak, clay, lime, stone, slate, copper, tile, cloth, pearl, glass, lamp, pond, mist;

        District(Transform parent)
        {
            root = parent;
            iron = Surface("Blackened iron", "293E48");
            reed = Surface("Reed green", "788B68");
            pine = Surface("Painted timber", "296463");
            oak = Surface("Oiled oak", "AD7956");
            clay = Surface("Kiln brick", "B35D48");
            lime = Surface("Limewash", "E4D2AC");
            stone = Surface("Quay stone", "989088");
            slate = Surface("Roof slate", "445461");
            copper = Surface("Signal ochre", "ED9B3E");
            tile = Surface("Glazed teal", "47878A");
            cloth = Surface("Indigo cloth", "465685");
            pearl = Surface("Vesperglass", "B4E2CF", .16f);
            glass = Surface("Deep nacre", "67B3B5", .12f);
            lamp = Surface("Honey lantern", "FFCB72", 1.45f);
            pond = Surface("Reservoir", "326675", .055f);
            mist = Surface("Distant limestone", "83999A");
        }

        static Material Surface(string label, string hex, float glow = 0)
        {
            string path = Folder + "/" + label + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            ColorUtility.TryParseHtmlString("#" + hex, out Color tint);
            material = new Material(Shader.Find("Standard")) { name = label, color = tint, enableInstancing = true };
            material.SetFloat("_Glossiness", .15f);
            if (glow > 0)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", tint.linear * glow);
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        void Zone(string label, float x, float y, float z)
        {
            area = new GameObject(label).transform;
            area.SetParent(root, false);
            area.position = new Vector3(x, y, z);
        }

        Transform Shape(PrimitiveType type, string label, Material mat, Vector3 center, Vector3 size, bool solid)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = label;
            obj.transform.SetParent(area, false);
            obj.transform.position = center;
            obj.transform.localScale = size;
            if (!solid) Object.DestroyImmediate(obj.GetComponent<Collider>());
            var renderer = obj.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = mat;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            if (mat == lamp || mat == pond) renderer.shadowCastingMode = ShadowCastingMode.Off;
            GameObjectUtility.SetStaticEditorFlags(obj, StaticEditorFlags.BatchingStatic);
            return obj.transform;
        }

        Transform Box(string label, Material mat, float x, float y, float z, float width, float height, float depth, bool solid = true)
        {
            return Shape(PrimitiveType.Cube, label, mat, new Vector3(x,y,z), new Vector3(width,height,depth), solid);
        }

        Transform Drum(string label, Material mat, float x, float y, float z, float radius, float height, bool solid = false)
        {
            var item = Shape(PrimitiveType.Cylinder, label, mat, new Vector3(x,y,z), new Vector3(2*radius, height/2, 2*radius), false);
            if (solid) item.gameObject.AddComponent<BoxCollider>().size = new Vector3(.86f, 2, .86f);
            return item;
        }

        Transform Beam(string label, Material mat, Vector3 a, Vector3 b, float width, float height, bool solid = false)
        {
            var piece = Box(label, mat, 0, 0, 0, width, height, Vector3.Distance(a,b), solid);
            piece.SetPositionAndRotation((a+b)/2, Quaternion.LookRotation(b-a));
            return piece;
        }

        void Deck(string label, Material mat, float x1, float x2, float z1, float z2, float y, float thickness = .32f)
        {
            Box(label, mat, (x1+x2)/2, y-thickness/2, (z1+z2)/2, x2-x1, thickness, z2-z1);
        }

        void Rail(Vector3 a, Vector3 b, float height = 1.04f)
        {
            var up = Vector3.up;
            Beam("Handrail", oak, a+up*height, b+up*height, .105f, .11f);
            Beam("Rail infill", iron, a+up*.42f, b+up*.42f, .065f, .07f);
            // One continuous collider keeps avatars from snagging on individual posts.
            var barrier = Beam("Railing collision", iron, a+up*(height/2), b+up*(height/2), .12f, height, true);
            Object.DestroyImmediate(barrier.GetComponent<MeshRenderer>());
            Object.DestroyImmediate(barrier.GetComponent<MeshFilter>());
            float length=Vector3.Distance(a,b);
            int bays = CeilToInt(length/(length>24?4.35f:2.6f));
            for (int i=0; i<=bays; i++)
            {
                var p = Vector3.Lerp(a,b,(float)i/bays);
                Box("Stanchion", iron, p.x,p.y+height/2,p.z, .115f,height,.115f,false);
            }
        }

        void Fence(float x1, float z1, float x2, float z2, float y=0)
        {
            Rail(new Vector3(x1,y,z1),new Vector3(x2,y,z2));
        }

        void Walk(Vector3 start, Vector3 end, float width, Material mat, bool rails=true)
        {
            var dir = (end-start).normalized;
            var side = Vector3.Cross(Vector3.up,dir).normalized;
            var down = Vector3.Cross(side,dir);
            Beam("Promenade",mat,start+down*.16f,end+down*.16f,width,.32f,true);
            foreach (int sign in new[]{-1,1})
            {
                var edge = sign*side*(width/2-.12f);
                Beam("Edge stripe",copper,start+edge,end+edge,.14f,.018f);
                if (rails) Rail(start+edge,end+edge);
            }
        }

        void Lamp(float x, float y, float z, float height=2.35f)
        {
            Box("Lamp standard",iron,x,y+height/2,z,.12f,height,.12f,false);
            Box("Porcelain shade",lamp,x,y+height,z,.3f,.55f,.3f,false);
            Box("Rain cap",pine,x,y+height+.31f,z,.44f,.09f,.44f,false);
        }

        void Bench(float x, float y, float z, float length, float yaw=0)
        {
            var rotation = Quaternion.Euler(0,yaw,0);
            var back = new Vector3(x,y,z) + rotation * new Vector3(0,.77f,-.32f);
            Box("Seat",oak,x,y+.4f,z,length,.18f,.72f).rotation = rotation;
            Box("Backrest",pine,back.x,back.y,back.z,length,.56f,.12f).rotation = rotation;
            foreach(int sign in new[]{-1,1})
            {
                var foot = new Vector3(x,y,z)+rotation*new Vector3(sign*(length/2-.27f),.16f,0);
                Box("Leg",iron,foot.x,foot.y,foot.z,.17f,.32f,.6f,false).rotation = rotation;
            }
        }

        void Arc(string label, Material mat, Vector3 center, Vector3 axis, float radius, float rise, float width, float depth, int segments=14)
        {
            Vector3 At(float angle) => center + axis*(radius*Cos(angle)) + Vector3.up*(rise*Sin(angle));
            for (int i=0;i<segments;i++)
            {
                Vector3 a=At(i*PI/segments), b=At((i+1)*PI/segments);
                Vector3 tangent = (b-a).normalized;
                Beam(label,mat,a-tangent*width*.06f,b+tangent*width*.06f,depth,width);
            }
        }

        void Fork(float x, float y, float z, float scale)
        {
            Drum("Tuning stem",iron,x,y+scale,z,.19f*scale,2*scale);
            Box("Tuning yoke",copper,x,y+2*scale,z,1.84f*scale,.32f*scale,.4f*scale,false);
            foreach (int s in new[]{-1,1})
                Box("Tine",pearl,x+s*.76f*scale,y+3.6f*scale,z,.32f*scale,3.2f*scale,.4f*scale,false);
        }

        void Glow(float x, float y, float z, float range)
        {
            var light=new GameObject("Task light",typeof(Light)).GetComponent<Light>();
            light.transform.SetParent(area,false);
            light.transform.position=new Vector3(x,y,z);
            light.type=LightType.Point;
            light.color=new Color(1,.714f,.398f);
            light.range=range;
            light.intensity=2.2f;
            light.shadows=LightShadows.None;
        }

        void Lighting()
        {
            const string skyPath = Folder + "/Evening sky.mat";
            var sky = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
            if (!sky)
            {
                sky = new Material(Shader.Find("Skybox/Procedural"));
                sky.SetColor("_SkyTint",new Color(.56f,.49f,.42f));
                sky.SetColor("_GroundColor",new Color(.42f,.53f,.58f));
                sky.SetFloat("_AtmosphereThickness",1.17f);
                sky.SetFloat("_Exposure",1.12f);
                AssetDatabase.CreateAsset(sky,skyPath);
            }
            RenderSettings.skybox=sky;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.72f,.81f,.88f);
            RenderSettings.ambientEquatorColor = new Color(.51f,.59f,.65f);
            RenderSettings.ambientGroundColor = new Color(.38f,.33f,.32f);
            RenderSettings.reflectionIntensity = .15f;
            var sun = GameObject.Find("Directional Light").GetComponent<Light>();
            sun.transform.rotation = Quaternion.Euler(32,-48,0);
            sun.color = new Color(1,.86f,.69f);
            sun.intensity = 1.26f;
            RenderSettings.sun = sun;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .82f;
            var camera = GameObject.Find("Main Camera").GetComponent<Camera>();
            camera.transform.SetPositionAndRotation(new Vector3(0,1.56f,-7), Quaternion.Euler(0,0,0));
            camera.nearClipPlane = .04f;
            var world = GameObject.Find("VRCWorld");
            world.transform.SetPositionAndRotation(new Vector3(0,.08f,-7),Quaternion.identity);
            var walking = false;
            foreach(var script in world.GetComponentsInChildren<VRC.Udon.UdonBehaviour>())
            {
                if(!script.publicVariables.TryGetVariableValue<float>("jumpImpulse",out var amount)) continue;
                if(amount<=0) script.publicVariables.TrySetVariableValue("jumpImpulse",3f);
                EditorUtility.SetDirty(script);
                walking=true;
            }
            if(!walking) Debug.LogWarning("Check VRCWorld jump impulse in ClientSim.");
            var descriptor = new SerializedObject(world.GetComponent("VRCSceneDescriptor"));
            descriptor.FindProperty("RespawnHeightY").floatValue = -3;
            descriptor.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Build()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath || scene.isDirty || EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Open the saved Nightjar scene in Edit mode first.");
            var previous = GameObject.Find(RootName);
            var draft = new GameObject("Lockwater draft");
            try
            {
                var town = new District(draft.transform);
                town.Habitat();
                town.Station();
                town.Workshop();
                town.Court();
                town.Home();
                town.Market();
                town.Undertide();
                town.Platform();
                town.Lift();
                town.Lighting();
                town.Atmosphere();
                // A rebuild preserves the scope of the open scene.
                if (HasCoast(previous)) town.WholeCoast();
                else town.TownRails();
            }
            catch
            {
                Object.DestroyImmediate(draft);
                throw;
            }
            if (previous) Object.DestroyImmediate(previous);
            var floor = GameObject.Find("Floor");
            if (floor && floor.transform.parent == null && floor.transform.localScale == new Vector3(100,100,1))
                floor.SetActive(false);
            draft.name = RootName;
            EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save Nightjar.");
            Physics.SyncTransforms();
            if (SceneView.lastActiveSceneView != null)
                SceneView.lastActiveSceneView.LookAt(new Vector3(35,45,16),Quaternion.Euler(25,24,0),245,false,true);
        }

        [MenuItem("Tools/Nightjar/Rebuild habitat")]
        static void Generate()
        {
            if (!EditorUtility.DisplayDialog("Rebuild the entire Nightjar habitat?",
                "This replaces all geometry under Nightjar - Lockwater, including manual edits, and saves the scene. Bake volumes again after rebuilding.", "Rebuild", "Cancel"))
                return;
            Build();
        }
    }
}
