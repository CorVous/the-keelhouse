using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

namespace Nightjar
{
    internal static class DistrictReview
    {
        const string Output = "Library/NightjarReview";
        static readonly List<string> report = new List<string>();

        // Join only paths whose floor checks and both walks succeeded. Points
        // sharing a 15 cm cell form a junction, including mid-route crossings.
        static readonly Dictionary<Vector3Int,int> joins=new Dictionary<Vector3Int,int>();
        static readonly List<int> parents=new List<int>();
        static readonly List<string> paths=new List<string>();
        static int Root(int index)
        {
            while(parents[index]!=index) index=parents[index];
            return index;
        }
        static void Network(string label,Vector3[] points)
        {
            int index=parents.Count;
            parents.Add(index);
            paths.Add(label);
            for(int i=1;i<points.Length;i++)
            {
                int steps=CeilToInt(Vector3.Distance(points[i-1],points[i])/.06f);
                for(int j=0;j<=steps;j++)
                {
                    var point=Vector3.Lerp(points[i-1],points[i],(float)j/steps);
                    var key=Vector3Int.RoundToInt(point/.15f);
                    if(joins.TryGetValue(key,out int other)) parents[Root(index)]=Root(other);
                    else joins[key]=index;
                }
            }
        }

        // Test at small intervals on each segment, including the ramp transitions.
        static void Route(string label, params Vector3[] points)
        {
            int first=report.Count;
            Check(label,points);
            Traverse(label,points);
            System.Array.Reverse(points);
            Traverse(label+" back",points);
            if(report[first].Contains(" OK ") && report[first+1].EndsWith(" walked") && report[first+2].EndsWith(" walked"))
                Network(label,points);
        }

        static void Traverse(string label,Vector3[] points)
        {
            var player = new GameObject("Walk check");
            player.hideFlags = HideFlags.HideAndDontSave;
            player.transform.position = points[0] + Vector3.up*.02f;
            var capsule = player.AddComponent<CharacterController>();
            capsule.radius=.33f;
            capsule.height=1.85f;
            capsule.center=Vector3.up*.925f;
            capsule.stepOffset=.28f;
            capsule.skinWidth=.025f;
            capsule.minMoveDistance=0;
            capsule.slopeLimit=40;
            Physics.SyncTransforms();
            try
            {
                for(int i=1;i<points.Length;i++)
                {
                    var distance=Vector3.Distance(points[i],points[i-1]);
                    int steps=CeilToInt(distance/.08f);
                    for(int j=1;j<=steps;j++)
                    {
                        var goal=Vector3.Lerp(points[i-1],points[i],(float)j/steps);
                        var delta=goal-player.transform.position;
                        delta.y=0;
                        capsule.Move(Vector3.ClampMagnitude(delta,.105f));
                        capsule.Move(Vector3.down*.085f);
                        if(Vector3.Distance(goal,player.transform.position)>.22f)
                        {
                            report.Add($"{label} stopped at {player.transform.position}, target {goal}");
                            return;
                        }
                    }
                }
                report.Add(label+" walked");
            }
            finally { Object.DestroyImmediate(player); }
        }

        static void Check(string label, Vector3[] points)
        {
            int count=0;
            float length=0;
            for(int i=1;i<points.Length;i++)
            {
                var a=points[i-1];
                var b=points[i];
                float distance=Vector3.Distance(a,b);
                length+=distance;
                int samples=CeilToInt(distance/.16f);
                for(int step=0;step<=samples;step++)
                {
                    var p=Vector3.Lerp(a,b,(float)step/samples);
                    if (!Physics.Raycast(p+Vector3.up*.35f,Vector3.down,out var hit,.55f) ||
                        Abs(hit.point.y-p.y)>.1f || hit.normal.y<.89f)
                    {
                        report.Add($"{label} floor issue at {p} {hit.collider?.name}");
                        return;
                    }
                    var blocked=Physics.OverlapCapsule(p+Vector3.up*.54f,p+Vector3.up*2.02f,.38f);
                    if (blocked.Length!=0)
                    {
                        report.Add($"{label} clearance issue at {p} {blocked[0].name} in {blocked[0].transform.parent?.name}");
                        return;
                    }
                    count++;
                }
            }
            report.Add($"{label} OK - {length:F1} m / {count} samples");
        }

        [MenuItem("Tools/Nightjar/Review routes")]
        internal static void Review()
        {
            if (SceneManager.GetActiveScene().path!=District.ScenePath || !GameObject.Find(District.RootName)) return;
            Directory.CreateDirectory(Output);
            Physics.SyncTransforms();
            report.Clear();
            parents.Clear();
            paths.Clear();
            joins.Clear();
            Vector3 P(float x,float z) => new Vector3(x,0,z);
            Vector3 U(float x,float z) => new Vector3(x,5,z);
            Route("Station to quay",P(0,-7),P(0,17),P(2,18),P(9,25),P(9,38));
            Route("Quay to upper courtyard",P(9,38),P(19.5f,38),P(19.5f,40),U(19.5f,56),U(19.5f,60));
            Route("Repair shop to garden",P(9,38),P(9,52.5f),P(23,52.5f),P(23,46),P(39,46));
            Route("Undertide to shaft",P(39,46),P(39,67),P(34,68));
            Route("Eastern ramp",P(39,46),P(46,45.5f),U(62,45.5f),U(65.5f,45.5f),U(65.5f,49.84f),U(52,49.84f),U(52,56));
            Route("Instrument workshop",U(52,56),U(56.7f,56.7f),U(56.7f,60),U(61.45f,60));
            Route("Market",U(52,56),U(28,56),U(26,57.9f),U(19.5f,60));
            Route("Market light well",U(41,56),U(38.5f,54),U(38,50),U(37.6f,41.96f),U(44,41.96f),U(44,49.8f),U(44,56));
            Route("Court to kitchen",U(19.5f,60),U(17,66.9f),U(5,67.3f),U(5,73.41f));
            Route("Family home",U(5,67.3f),U(1.18f,66),U(1.18f,60.95f),U(-2,60.95f),U(-4,59.37f),U(-9.6f,59.37f),U(-9.6f,55.5f));
            Route("Western ramp",U(1.18f,66),U(0,66),P(-16,66),P(-19,66),P(-19,69),P(0,69));
            Route("Platform to shaft",P(0,69),P(26,69),P(34,68));
            Route("Weight circuit",P(34,68),P(40.8f,68),P(40.8f,81.5f),P(28.68f,81.5f),P(28.68f,68),P(34,68));
            Vector3 L(float x,float z) => new Vector3(x,9.8f,z);
            Route("Booth",P(39,67),P(44.6f,68),P(44.6f,76.61f));
            Route("Bath",U(19.5f,60),U(16.6f,63.1f),U(11.72f,63.16f),U(11.72f,59.16f),U(8,59.16f));
            Route("Upper lane",U(1.18f,66),U(1.18f,69.86f),U(-6.81f,69.86f),U(-6.81f,81.8f),U(-5.6f,81.8f),L(10.4f,81.8f),L(13,81.8f),L(13,74.6f));
            Route("Shift flat and loom",L(6,74.6f),L(13,74.6f),L(20,74.6f),L(20,71.78f));
            Route("Dye yard",U(13.37f,67),U(14.7f,74),U(20.42f,74));
            Route("Orchard descent",U(65.5f,45.5f),U(68,45.5f),P(84,45.5f),P(87,45.5f),P(87,25));
            Route("Return to marsh",P(87,25),P(9,25));
            Route("West beds",P(87,25),P(86,23),P(86,-7),P(71,-7),P(71,-10));
            Route("East beds",P(87,25),P(101,25),P(101,7),P(116,7),P(131,7),P(131,11.5f));
            Route("Grafting wharf",P(86,7),P(116,7),P(116,-10));
            if (District.HasCoast(GameObject.Find(District.RootName))) District.Trails(Route);
            if (GameObject.Find(OpenLock.Root)) OpenLock.Survey(Route);
            var lost=new List<string>();
            int origin=paths.IndexOf("Station to quay");
            for(int i=0;i<paths.Count;i++)
                if(origin<0 || Root(i)!=Root(origin)) lost.Add(paths[i]);
            int total=report.Count/3;
            lost.Insert(0,$"{paths.Count-lost.Count}/{total} routes in the network from the listening station, {paths.Count} traversable");
            File.WriteAllLines(Output+"/network.txt",lost);
            File.WriteAllLines(Output+"/routes.txt",report);
            joins.Clear();
        }

        [MenuItem("Tools/Nightjar/Photograph")]
        static void Capture()
        {
            if (SceneManager.GetActiveScene().path!=District.ScenePath || !GameObject.Find(District.RootName)) return;
            Directory.CreateDirectory(Output);
            var cam = new GameObject("Survey camera",typeof(Camera)).GetComponent<Camera>();
            cam.gameObject.hideFlags=HideFlags.HideAndDontSave;
            cam.CopyFrom(GameObject.Find("Main Camera").GetComponent<Camera>());
            var rt = RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var thumbnail=Resources.Load<RenderTexture>("ThumbnailCapture");
            var targetRT=rt;
            // SDK capture is linear HDR. Convert to display RGB before JPEG readback.
            RenderTexture display=thumbnail ? RenderTexture.GetTemporary(thumbnail.width,thumbnail.height,0,
                RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB) : null;
            bool originalWrite=GL.sRGBWrite;
            var original=RenderTexture.active;
            Texture2D Frame(RenderTexture target) => new Texture2D(target.width,target.width*9/16,TextureFormat.RGB24,false);
            var image=Frame(rt);
            void View(string name,Vector3 eye,Vector3 target,float fov=63)
            {
                cam.transform.position=eye;
                cam.transform.LookAt(target);
                float ratio=targetRT.height*16f/(targetRT.width*9);
                cam.fieldOfView=2*Rad2Deg*Atan(Tan(fov*.5f*Deg2Rad)*ratio);
                cam.targetTexture=targetRT;
                cam.aspect=(float)targetRT.width/targetRT.height;
                cam.Render();
                if(targetRT==thumbnail)
                {
                    GL.sRGBWrite=QualitySettings.activeColorSpace==ColorSpace.Linear;
                    Graphics.Blit(targetRT,display);
                    GL.sRGBWrite=originalWrite;
                    RenderTexture.active=display;
                }
                else RenderTexture.active=targetRT;
                image.ReadPixels(new Rect(0,(targetRT.height-image.height)/2,image.width,image.height),0,0);
                image.Apply();
                File.WriteAllBytes(Output+"/"+name+".jpg",image.EncodeToJPG(92));
                RenderTexture.active=original;
            }
            try
            {
                View("Basin",new Vector3(56,102,-46),new Vector3(56,0,30),55);
                View("Overview",new Vector3(69,77,-22),new Vector3(18,0,42),48);
                View("District",new Vector3(-16,53,5),new Vector3(23,2,56),42);
                View("ShaftClear",new Vector3(26.5f,1.58f,68),new Vector3(34.5f,5.15f,75.4f),71);
                View("Coast",new Vector3(81,366,-416),new Vector3(37,58,21),46);
                View("Breadth",new Vector3(-348,370,260),new Vector3(28,51,12),51);
                View("LowMap",new Vector3(35,84,-96),new Vector3(35,0,21),79);
                View("End",new Vector3(38,149,-221),new Vector3(35,84,0),64);
                View("PorchClear",new Vector3(0,1.56f,2),new Vector3(6,3.8f,39));
                if(thumbnail)
                {
                    targetRT=thumbnail;
                    Object.DestroyImmediate(image);
                    image=Frame(thumbnail);
                    cam.depthTextureMode|=DepthTextureMode.Depth;
                }
                View("Chart",new Vector3(.11f,1.73f,-9.14f),new Vector3(0,2.16f,-11.6f),63);
                View("Openings",new Vector3(35,23.62f,-148),new Vector3(-3,37,-164),78);
                View("Ranked",new Vector3(35,23.62f,-99),new Vector3(2,50,-163),70);
                View("Skyline",new Vector3(-68,67.6f,43),new Vector3(35,81,4),74);
                View("Return",new Vector3(-48,23.56f,132.6f),new Vector3(40,34,10),66);
                View("Singing",new Vector3(92,89.61f,-42),new Vector3(35,71,-152),68);
                View("River",new Vector3(44,1.58f,-43),new Vector3(35,37,-161),60);
                View("DryDock",new Vector3(-63.7f,67.61f,33.4f),new Vector3(19,13,58),61);
                View("Forest",new Vector3(201,45.65f,-76),new Vector3(204,53,-64),73);
                View("Rank",new Vector3(-65,23.63f,-151),new Vector3(-43,35,-162),79);
                View("Downstream",new Vector3(35,23.56f,-118),new Vector3(35,11,20),64);
                View("Chapel",new Vector3(-151,67.6f,-18),new Vector3(-155,67.4f,-9),62);
                View("Keel",new Vector3(-119,1.58f,-42),new Vector3(-155,6,-42),72);
                View("Crosscut",new Vector3(244,1.64f,62),new Vector3(222,10,44),64);
                View("Tide",new Vector3(-202,1.56f,-181),new Vector3(-41,39,-114),67);
                View("Fires",new Vector3(-68,23.56f,143.3f),new Vector3(46,12,188),65);
                View("Council",new Vector3(35,133.62f,30.83f),new Vector3(35,133,36),58);
                View("Stand",new Vector3(86,133.64f,-38.35f),new Vector3(35,73,32),65);
                View("Organ",new Vector3(-30,23.65f,-117),new Vector3(21,43,-163),76);
                View("Mouth",new Vector3(35,23.58f,-158.8f),new Vector3(35,38,-163),87);
                View("School",new Vector3(35,1.58f,-137.8f),new Vector3(30.5f,1.23f,-143),64);
                View("Slip",new Vector3(83,12.65f,-132),new Vector3(43,5,-136),70);
                View("Inlet",new Vector3(-86,1.62f,-18),new Vector3(-95,1.43f,-15));
                View("Crown",new Vector3(-212.4f,133.6f,66),new Vector3(-212.4f,143,88));
                View("Keyboard",new Vector3(-170,89.65f,-18),new Vector3(-175.7f,90.2f,-21.7f));
                View("Wind",new Vector3(-165.8f,89.65f,-43),new Vector3(-173,102,-76));
                View("Boughs",new Vector3(144,1.62f,-23),new Vector3(162,17,-20));
                View("East",new Vector3(156,1.62f,-20.8f),new Vector3(162,1.4f,-13.1f));
                View("Graft",new Vector3(176,23.5f,86),new Vector3(182,23.9f,93.5f));
                View("Chimes",new Vector3(276,133.6f,87.4f),new Vector3(282.9f,134.6f,91.5f));
                View("Trees",new Vector3(121,133.6f,-42),new Vector3(227,83,30));
                View("Shore",new Vector3(35,1.61f,-33),new Vector3(34,16,-143));
                View("Gates",new Vector3(-35,1.6f,68),new Vector3(-68,17,38));
                View("Mirror",new Vector3(-68,67.6f,-31),new Vector3(74,33,42));
                View("Kilns",new Vector3(35,23.6f,142),new Vector3(35,3,182));
                View("Furnace",new Vector3(35,1.62f,173),new Vector3(35,3,188));
                View("Gallery",new Vector3(-108,1.6f,-74),new Vector3(-110,6,-46));
                View("Crossing",new Vector3(-137,89.6f,-42),new Vector3(50,83,-45));
                View("Vote",new Vector3(35,133.58f,23),new Vector3(35,134.2f,36),65);
                View("Orrery",new Vector3(35,133.58f,11),new Vector3(35,146,36),70);
                View("Crest",new Vector3(77,133.6f,-39.3f),new Vector3(5,4,26),63);
                View("House",new Vector3(-47,133.6f,-16),new Vector3(-57,133.3f,-20));
                View("PorchMist",new Vector3(0,1.56f,2),new Vector3(6,3.8f,39));
                View("Quay",new Vector3(9,1.62f,34.4f),new Vector3(29,6,47),68);
                View("Evening",new Vector3(85.7f,1.54f,32.77f),new Vector3(60,4.25f,35),57);
                View("Pilings",new Vector3(38.6f,1.57f,58.9f),new Vector3(38.25f,1.55f,43),60);
                View("Cultivation",new Vector3(87,1.65f,34.5f),new Vector3(100,4,23),68);
                View("Shells",new Vector3(65.2f,6.66f,40.53f),new Vector3(93,5,12),56);
                View("Nursery",new Vector3(72.21f,1.57f,-6.51f),new Vector3(68,1.5f,-7.46f),59);
                View("Orchard",new Vector3(85.3f,1.63f,18),new Vector3(86,2f,9));
                View("Receiver",new Vector3(-3.21f,1.43f,-5.88f),new Vector3(-3.33f,1.2f,-4.68f),41);
                View("Loom",new Vector3(20.4f,11.41f,71.42f),new Vector3(11,7,61));
                View("Seated",new Vector3(3.86f,1.12f,1.4f),new Vector3(-24,5.6f,16));
                View("Angler",new Vector3(41,1.13f,43.68f),new Vector3(41,.08f,33));
                View("Station",new Vector3(0,1.55f,-7),new Vector3(0,1.5f,14));
                View("Marsh",new Vector3(1,1.6f,16),new Vector3(1,2, -6),57);
                View("Arrival",new Vector3(9,1.6f,28),new Vector3(13,3.4f,45));
                View("Home",new Vector3(-1.32f,1.47f+5,61.78f),new Vector3(-5,6.35f,54));
                View("Kitchen",new Vector3(5,6.42f,69.3f),new Vector3(5,6.6f,76));
                View("Court",new Vector3(2,6.65f,66.8f),new Vector3(17,7.6f,67));
                View("Market",new Vector3(23,6.58f,56.55f),new Vector3(41,9.5f,56));
                View("Water",new Vector3(38.1f,1.58f,49.91f),new Vector3(41,1.07f,43.65f));
                View("Repair",new Vector3(10,1.63f,41),new Vector3(7,1.83f,46.5f),72);
                View("Weight",new Vector3(26.5f,1.58f,68),new Vector3(34.5f,5.15f,75.4f),71);
                View("Rail",new Vector3(-5,1.62f,70),new Vector3(16,1.74f,70));
            }
            finally
            {
                RenderTexture.active=original;
                cam.targetTexture=null;
                GL.sRGBWrite=originalWrite;
                if(display) RenderTexture.ReleaseTemporary(display);
                RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(image);
                Object.DestroyImmediate(cam.gameObject);
            }
        }
    }
}
