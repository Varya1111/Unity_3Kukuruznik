using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Kukuruznik.Editor
{
    public static class AirfieldBuilder
    {
        private const string Folder = "Assets/Flight";
        public const string ScenePath = Folder + "/CornfieldAirstrip.unity";

        [MenuItem("Kukuruznik/Rebuild Airfield")]
        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            if (!AssetDatabase.IsValidFolder(Folder + "/Materials")) AssetDatabase.CreateFolder(Folder, "Materials");
            Material grass = Paint("Meadow", "#577353");
            Material field = Paint("Crop green", "#6E8353");
            Material cropRow = Paint("Crop rows", "#84915B");
            Material gravel = Paint("Runway", "#3F4946");
            Material cream = Paint("Ivory", "#F4E5BD");
            Material orange = Paint("Ochre", "#E6A03E");
            Material oxide = Paint("Oxide red", "#9F3C32");
            Material dark = Paint("Graphite", "#253032");
            Material glass = Paint("Cockpit glass", "#244859", 0.36f, 0.8f);
            Material rim = Paint("Aluminum", "#A9B6B7", 0.5f);
            Material pine = Paint("Pines", "#344E3E");
            Material ridge = Paint("Hills", "#71857C");

            var rolling = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(Folder + "/Materials/Runway contact.physicMaterial");
            if (rolling == null)
            {
                rolling = new PhysicsMaterial("Runway contact");
                AssetDatabase.CreateAsset(rolling, Folder + "/Materials/Runway contact.physicMaterial");
            }
            rolling.dynamicFriction = 0.023f;
            rolling.staticFriction = 0.028f;
            rolling.bounciness = 0f;
            EditorUtility.SetDirty(rolling);

            Transform scenery = new GameObject("Airstrip and fields").transform;
            GameObject land = Part("Ground", PrimitiveType.Cube, scenery, new Vector3(0, -1, 120), new Vector3(4500, 2, 5500), grass, true);
            land.GetComponent<Collider>().sharedMaterial = rolling;
            Box("Runway 18", scenery, new Vector3(0, 0.012f, 278), new Vector3(21, 0.019f, 630), gravel);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Box("Runway edge", scenery, new Vector3(sign * 9.9f, 0.025f, 278), new Vector3(0.28f, 0.01f, 630), cream);
                for (int i = 0; i < 8; i++)
                    Box("Threshold marking", scenery, new Vector3(sign * (1.55f + 0.91f * i), 0.029f, -13), new Vector3(0.53f, 0.01f, 10), cream);
                Box("Farmland", scenery, new Vector3(sign * 140, 0.004f, 306), new Vector3(188, 0.009f, 800), field);
                for (int i = 0; i < 25; i++)
                    Box("Planted row", scenery, new Vector3(sign * (52 + i * 6), 0.013f, 312), new Vector3(1.8f, 0.01f, 790), cropRow);
                for (int i = 0; i < 18; i++)
                {
                    float z = i * 42 - 16;
                    float x = sign * (42 + (i % 4) * 4.3f);
                    Part("Tree crown", PrimitiveType.Sphere, scenery, new Vector3(x, 3.6f, z),
                        new Vector3(5, 8 + i % 3, 5.4f), pine);
                    Part("Tree trunk", PrimitiveType.Cylinder, scenery, new Vector3(x, 0.7f, z),
                        new Vector3(0.64f, 0.95f, 0.64f), dark);
                }
                for (int i = 0; i < 7; i++)
                    Part("Horizon", PrimitiveType.Sphere, scenery, new Vector3(sign * (520 + 155 * i), -38, 90 + i * 165),
                        new Vector3(380 + 34 * i, 140 + i * 9, 500), ridge);
            }
            for (int i = 0; i < 36; i++)
                Box("Center line", scenery, new Vector3(0, 0.028f, 12 + i * 16), new Vector3(0.48f, 0.009f, 8), cream);
            for (int i = 0; i < 3; i++)
            {
                Vector3 hangar = new Vector3(-28, 2.55f, 4 + i * 18);
                Box("Hangar walls", scenery, hangar, new Vector3(11, 5.1f, 12), cream);
                Box("Hangar roof", scenery, hangar + Vector3.up * 2.65f, new Vector3(11.6f, 0.3f, 12.6f), oxide);
                Box("Hangar door", scenery, hangar + new Vector3(5.52f, -0.22f, 0), new Vector3(0.08f, 4.5f, 8.6f), dark);
            }
            Part("Windsock mast", PrimitiveType.Cylinder, scenery, new Vector3(14, 2.8f, 19), new Vector3(0.15f, 2.8f, 0.15f), dark);
            Part("Windsock", PrimitiveType.Sphere, scenery, new Vector3(15.15f, 5.5f, 19), new Vector3(2.55f, 0.55f, 0.55f), oxide);

            Transform root = new GameObject("Kukuruznik").transform;
            root.position = new Vector3(0, 1.225f, 0);
            Rigidbody body = root.gameObject.AddComponent<Rigidbody>();
            body.mass = 500f;
            body.linearDamping = 0.035f;
            body.angularDamping = 0.08f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            var hull = root.gameObject.AddComponent<CapsuleCollider>();
            hull.direction = 2;
            hull.radius = 0.60f;
            hull.height = 6.5f;

            Part("Fuselage", PrimitiveType.Sphere, root, new Vector3(0, 0, -0.28f), new Vector3(1.24f, 1.25f, 7.5f), orange);
            Part("Engine cowl", PrimitiveType.Sphere, root, new Vector3(0, 0.015f, 2.72f), new Vector3(1.32f, 1.27f, 1.65f), cream);
            Transform hub = Node("Propeller", root, new Vector3(0, 0.02f, 3.48f));
            Part("Spinner", PrimitiveType.Sphere, hub, new Vector3(0, 0, 0.10f), new Vector3(0.38f, 0.38f, 0.49f), oxide);
            Box("Propeller blades", hub, Vector3.zero, new Vector3(0.12f, 2.38f, 0.055f), dark);
            Box("Upper tip", hub, new Vector3(0, 1.08f, 0), new Vector3(0.12f, 0.22f, 0.062f), cream);
            Box("Lower tip", hub, new Vector3(0, -1.08f, 0), new Vector3(0.12f, 0.22f, 0.062f), cream);
            PlaneEngine engine = hub.gameObject.AddComponent<PlaneEngine>();
            engine.Configure(body);

            Part("Cabin", PrimitiveType.Sphere, root, new Vector3(0, 0.71f, 0.53f), new Vector3(1.13f, 1.16f, 1.96f), glass);
            Box("Canopy center post", root, new Vector3(0, 1.06f, 0.76f), new Vector3(0.058f, 0.062f, 1.27f), orange);
            Box("Cabin roof trim", root, new Vector3(0, 1.14f, 0.25f), new Vector3(0.7f, 0.071f, 0.39f), orange);
            Transform[] ailerons = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1;
                Box("Upper wing", root, new Vector3(side * 2.85f, 1.60f, 0.36f), new Vector3(5.68f, 0.16f, 1.62f), cream);
                Box("Upper leading edge", root, new Vector3(side * 2.85f, 1.60f, 1.11f), new Vector3(5.67f, 0.155f, 0.24f), orange);
                Box("Lower wing", root, new Vector3(side * 2.56f, -0.17f, 0.10f), new Vector3(5.1f, 0.15f, 1.56f), orange);
                Box("Wingtip band", root, new Vector3(side * 5.48f, 1.605f, 0.33f), new Vector3(0.38f, 0.172f, 1.65f), oxide);
                Box("Lower wingtip band", root, new Vector3(side * 4.94f, -0.17f, 0.10f), new Vector3(0.32f, 0.16f, 1.57f), oxide);
                for (int j = 0; j < 2; j++)
                    Box("Interplane strut", root, new Vector3(side * (2.7f + j * 0.7f), 0.72f, 0.6f - j * 0.72f),
                        new Vector3(0.10f, 1.8f, 0.12f), dark);
                ailerons[i] = Node(side < 0 ? "Left aileron" : "Right aileron", root, new Vector3(side * 3.9f, 1.60f, -0.42f));
                Box("Aileron panel", ailerons[i], new Vector3(0, 0, -0.22f), new Vector3(2.96f, 0.112f, 0.44f), orange);
                Transform tire = Wheel(root, new Vector3(side * 1.03f, -0.75f, -0.42f), 0.46f, dark, rim, rolling);
                var strut = Box("Landing gear strut", root, (tire.localPosition + new Vector3(side * 0.44f, -0.27f, -0.42f)) * 0.5f,
                    new Vector3(0.12f, 0.83f, 0.14f), rim);
                strut.transform.localRotation = Quaternion.FromToRotation(Vector3.up, new Vector3(-side * 0.59f, 0.48f, 0).normalized);
                Box("Fuselage stripe", root, new Vector3(side * 0.591f, 0.08f, 0.5f), new Vector3(0.05f, 0.15f, 2.95f), oxide);
            }
            Wheel(root, new Vector3(0, -0.94f, 2.52f), 0.27f, dark, rim, rolling);
            Box("Nose gear", root, new Vector3(0, -0.62f, 2.52f), new Vector3(0.12f, 0.64f, 0.14f), dark);
            Box("Tailplane", root, new Vector3(0, 0.14f, -3.10f), new Vector3(3.65f, 0.115f, 1.15f), cream);
            Transform elevator = Node("Elevator", root, new Vector3(0, 0.14f, -3.64f));
            Box("Elevator panel", elevator, new Vector3(0, 0, -0.26f), new Vector3(3.48f, 0.10f, 0.48f), orange);
            Part("Vertical fin", PrimitiveType.Sphere, root, new Vector3(0, 0.84f, -3.25f), new Vector3(0.14f, 1.72f, 1.64f), orange);
            Transform rudder = Node("Rudder", root, new Vector3(0, 0.75f, -3.87f));
            Box("Rudder panel", rudder, new Vector3(0, 0, -0.18f), new Vector3(0.11f, 1.20f, 0.43f), oxide);

            PlaneController plane = root.gameObject.AddComponent<PlaneController>();
            plane.controls = Controls();
            plane.engine = engine;
            plane.elevator = elevator;
            plane.rudder = rudder;
            plane.leftAileron = ailerons[0];
            plane.rightAileron = ailerons[1];
            plane.leftWing = Surface(root, "Aero Left Wing", new Vector3(-1.95f, 0.45f, 0.10f), 6f, 5.3f, -4f, 0.033f);
            plane.rightWing = Surface(root, "Aero Right Wing", new Vector3(1.95f, 0.45f, 0.10f), 6f, 5.3f, -4f, 0.033f);
            plane.leftTip = Surface(root, "Aero Left Tip", new Vector3(-4.4f, 0.50f, 0.09f), 3f, 5f, -4f, 0.035f, 19f);
            plane.rightTip = Surface(root, "Aero Right Tip", new Vector3(4.4f, 0.50f, 0.09f), 3f, 5f, -4f, 0.035f, 19f);
            plane.leftTip.transform.localRotation = Quaternion.Euler(2, 0, -6);
            plane.rightTip.transform.localRotation = Quaternion.Euler(2, 0, 6);
            plane.tail = Surface(root, "Aero Horizontal Stabilizer", new Vector3(0, 0.10f, -3.38f), 3.1f, 4.25f, 0f, 0.022f);
            plane.fin = Surface(root, "Aero Vertical Fin", new Vector3(0, 0.81f, -3.42f), 2.15f, 4.0f, 0f, 0.025f);
            plane.fin.transform.localRotation = Quaternion.Euler(0, 0, 90);

            Camera camera = new GameObject("Flight camera").AddComponent<Camera>();
            camera.gameObject.tag = "MainCamera";
            camera.gameObject.AddComponent<AudioListener>();
            camera.transform.position = new Vector3(3.6f, 4.3f, -11.6f);
            camera.transform.LookAt(new Vector3(0f, 2.1f, 7f));
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.51f, 0.67f, 0.76f);
            camera.farClipPlane = 3500;
            camera.fieldOfView = 58f;
            camera.gameObject.AddComponent<PlaneHud>().plane = plane;

            Light sun = new GameObject("Afternoon sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.93f, 0.78f);
            sun.intensity = 1.45f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(41, -118, 0);
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.58f, 0.66f, 0.71f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0018f;
            RenderSettings.fogColor = camera.backgroundColor;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            EditorBuildSettings.RemoveConfigObject("com.unity.input.settings.actions");
            PlayerSettings.productName = "Kukuruznik";
            AssetDatabase.SaveAssets();
        }

        private static InputActionAsset Controls()
        {
            string path = Folder + "/PlaneControls.inputactions";
            if (!File.Exists(path))
            {
                InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
                InputActionMap map = asset.AddActionMap("Plane");
                Axis(map, "Pitch", "w", "s");
                Axis(map, "Roll", "d", "a");
                Axis(map, "Yaw", "q", "e");
                Axis(map, "Throttle", "leftCtrl", "leftShift");
                File.WriteAllText(path, asset.ToJson());
                UnityEngine.Object.DestroyImmediate(asset);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            }
            return AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
        }

        private static void Axis(InputActionMap map, string name, string negative, string positive)
        {
            InputAction action = map.AddAction(name, InputActionType.Value, expectedControlLayout: "Axis");
            action.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/" + negative)
                .With("Positive", "<Keyboard>/" + positive);
        }

        private static AeroSurface Surface(Transform root, string name, Vector3 point, float area, float slope,
            float zero, float drag, float stall = 15f)
        {
            AeroSurface surface = Node(name, root, point).gameObject.AddComponent<AeroSurface>();
            surface.Configure(root.GetComponent<Rigidbody>(), area, slope, zero, drag, stall);
            return surface;
        }

        private static Transform Wheel(Transform root, Vector3 point, float radius, Material tire, Material rim, PhysicsMaterial contact)
        {
            Transform wheel = Node("Wheel", root, point);
            SphereCollider shape = wheel.gameObject.AddComponent<SphereCollider>();
            shape.radius = radius;
            shape.sharedMaterial = contact;
            Part("Tire", PrimitiveType.Cylinder, wheel, Vector3.zero, new Vector3(radius * 2, radius * 0.36f, radius * 2), tire)
                .transform.localRotation = Quaternion.Euler(0, 0, 90);
            Part("Hub", PrimitiveType.Cylinder, wheel, Vector3.zero, new Vector3(radius * 1.14f, radius * 0.38f, radius * 1.14f), rim)
                .transform.localRotation = Quaternion.Euler(0, 0, 90);
            return wheel;
        }

        private static Transform Node(string name, Transform parent, Vector3 position)
        {
            Transform result = new GameObject(name).transform;
            result.SetParent(parent, false);
            result.localPosition = position;
            return result;
        }

        private static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            return Part(name, PrimitiveType.Cube, parent, position, size, material);
        }

        private static GameObject Part(string name, PrimitiveType type, Transform parent, Vector3 position, Vector3 size,
            Material material, bool solid = false)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = size;
            part.GetComponent<Renderer>().sharedMaterial = material;
            if (!solid) UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
            return part;
        }

        private static Material Paint(string name, string hex, float metallic = 0f, float smoothness = 0.25f)
        {
            string path = $"{Folder}/Materials/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            ColorUtility.TryParseHtmlString(hex, out Color color);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
