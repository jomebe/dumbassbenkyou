using System.Collections.Generic;
using UnityEngine;

namespace DumbassBenkyou
{
    public sealed class ProceduralRoomBuilder : MonoBehaviour
    {
        public static ProceduralRoomBuilder Instance { get; private set; }
        public bool IsBuilt { get; private set; }
        public CompanionCharacterController Companion { get; private set; }
        private readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        private readonly Dictionary<string, ParticleSystem> particles = new Dictionary<string, ParticleSystem>();
        private Light sun;
        private Light lamp;
        private Camera roomCamera;

        private void Awake() => Instance = this;

        public void Build()
        {
            if (IsBuilt) return;
            IsBuilt = true;
            CreateMaterials();
            var room = new GameObject("Original Procedural Cozy Room").transform;
            CreateCamera(room);
            CreateLights(room);
            Box(room, "Floor", new Vector3(0f, -0.12f, 1f), new Vector3(9f, 0.24f, 7f), "wood");
            Box(room, "Back wall", new Vector3(0f, 2.4f, 4.35f), new Vector3(9f, 5f, 0.18f), "wall");
            Box(room, "Side wall", new Vector3(-4.4f, 2.4f, 1f), new Vector3(0.18f, 5f, 7f), "wallDark");
            Box(room, "Rug", new Vector3(0.8f, 0.02f, 0.6f), new Vector3(4.6f, 0.035f, 3.1f), "rug");
            BuildWindow(room);
            BuildDesk(room);
            BuildBookshelf(room);
            BuildPlant(room);
            BuildSofa(room);
            BuildDeskChair(room);
            BuildDecor(room);
            BuildCompanion(room);
            BuildParticles(room);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.008f;
        }

        private void CreateMaterials()
        {
            AddMaterial("wood", new Color(0.27f, 0.15f, 0.10f));
            AddMaterial("woodLight", new Color(0.53f, 0.31f, 0.18f));
            AddMaterial("wall", new Color(0.30f, 0.25f, 0.23f));
            AddMaterial("wallDark", new Color(0.21f, 0.20f, 0.22f));
            AddMaterial("rug", new Color(0.34f, 0.20f, 0.20f));
            AddMaterial("metal", new Color(0.12f, 0.13f, 0.15f));
            AddMaterial("leaf", new Color(0.22f, 0.43f, 0.28f));
            AddMaterial("pot", new Color(0.62f, 0.34f, 0.23f));
            AddMaterial("warm", new Color(1f, 0.63f, 0.28f), true);
            AddMaterial("glass", new Color(0.08f, 0.13f, 0.21f));
            AddMaterial("bookA", new Color(0.55f, 0.27f, 0.22f));
            AddMaterial("bookB", new Color(0.24f, 0.42f, 0.48f));
            AddMaterial("bookC", new Color(0.68f, 0.55f, 0.31f));
            AddMaterial("skin", new Color(0.93f, 0.72f, 0.58f));
            AddMaterial("sweater", new Color(0.62f, 0.39f, 0.35f));
            AddMaterial("hair", new Color(0.17f, 0.12f, 0.13f));
            AddMaterial("dark", new Color(0.055f, 0.045f, 0.05f));
            AddMaterial("sofa", new Color(0.31f, 0.39f, 0.38f));
        }

        private void AddMaterial(string key, Color color, bool emissive = false)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Diffuse");
            var material = new Material(shader) { name = $"Original {key} material", color = color };
            if (emissive && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION"); material.SetColor("_EmissionColor", color * 0.85f);
            }
            materials[key] = material;
        }

        private void CreateCamera(Transform parent)
        {
            var cameraObject = new GameObject("Room Camera");
            cameraObject.transform.SetParent(parent);
            roomCamera = cameraObject.AddComponent<Camera>();
            roomCamera.transform.position = new Vector3(3.55f, 2.55f, -3.25f);
            roomCamera.transform.LookAt(new Vector3(0.9f, 1.42f, 0.98f));
            roomCamera.fieldOfView = 32f;
            roomCamera.nearClipPlane = 0.1f;
            roomCamera.farClipPlane = 60f;
            roomCamera.clearFlags = CameraClearFlags.SolidColor;
            roomCamera.backgroundColor = new Color(0.07f, 0.07f, 0.10f);
            cameraObject.AddComponent<CameraIdleDrift>();
            cameraObject.tag = "MainCamera";
        }

        private void CreateLights(Transform parent)
        {
            var sunObject = new GameObject("Soft Key Light"); sunObject.transform.SetParent(parent);
            sun = sunObject.AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 0.68f; sun.color = new Color(1f, 0.72f, 0.52f);
            sun.transform.rotation = Quaternion.Euler(42f, -36f, 0f); sun.shadows = LightShadows.Soft;
            var lampObject = new GameObject("Desk Lamp Glow"); lampObject.transform.SetParent(parent);
            lampObject.transform.position = new Vector3(-0.2f, 2.3f, 1.6f);
            lamp = lampObject.AddComponent<Light>(); lamp.type = LightType.Point; lamp.range = 6f; lamp.intensity = 2.2f; lamp.color = new Color(1f, 0.55f, 0.25f); lamp.shadows = LightShadows.Soft;
        }

        private void BuildWindow(Transform parent)
        {
            Box(parent, "Window glass", new Vector3(-1.5f, 2.55f, 4.18f), new Vector3(3.6f, 2.45f, 0.06f), "glass");
            Box(parent, "Window top", new Vector3(-1.5f, 3.82f, 4f), new Vector3(3.9f, 0.16f, 0.22f), "woodLight");
            Box(parent, "Window sill", new Vector3(-1.5f, 1.28f, 4f), new Vector3(3.9f, 0.19f, 0.32f), "woodLight");
            Box(parent, "Window left", new Vector3(-3.42f, 2.55f, 4f), new Vector3(0.16f, 2.7f, 0.22f), "woodLight");
            Box(parent, "Window right", new Vector3(0.42f, 2.55f, 4f), new Vector3(0.16f, 2.7f, 0.22f), "woodLight");
            Box(parent, "Window middle", new Vector3(-1.5f, 2.55f, 3.98f), new Vector3(0.12f, 2.55f, 0.20f), "woodLight");
            for (var i = 0; i < 8; i++) Sphere(parent, $"Original star {i}", new Vector3(-3f + i * 0.43f, 2.0f + (i % 3) * 0.52f, 4.05f), 0.035f, "warm");
        }

        private void BuildDesk(Transform parent)
        {
            Box(parent, "Desk top", new Vector3(0.8f, 1.12f, 1.55f), new Vector3(3.7f, 0.18f, 1.45f), "woodLight");
            foreach (var x in new[] { -0.78f, 2.38f }) foreach (var z in new[] { 1.05f, 2.05f }) Box(parent, "Desk leg", new Vector3(x, 0.5f, z), new Vector3(0.18f, 1.15f, 0.18f), "wood");
            Box(parent, "Laptop", new Vector3(0.45f, 1.52f, 1.85f), new Vector3(1.25f, 0.75f, 0.08f), "metal");
            Box(parent, "Laptop screen", new Vector3(0.45f, 1.52f, 1.80f), new Vector3(1.08f, 0.58f, 0.02f), "glass");
            Box(parent, "Notebook", new Vector3(1.45f, 1.25f, 1.15f), new Vector3(0.72f, 0.05f, 0.5f), "bookC");
            Box(parent, "Lamp stem", new Vector3(-0.45f, 1.63f, 1.45f), new Vector3(0.07f, 0.9f, 0.07f), "metal");
            Sphere(parent, "Lamp shade", new Vector3(-0.45f, 2.10f, 1.45f), 0.28f, "warm");
            Box(parent, "Mug", new Vector3(2.0f, 1.38f, 1.35f), new Vector3(0.28f, 0.36f, 0.28f), "pot");
        }

        private void BuildBookshelf(Transform parent)
        {
            Box(parent, "Bookshelf", new Vector3(3.35f, 1.55f, 3.75f), new Vector3(1.55f, 3.1f, 0.42f), "wood");
            for (var y = 0; y < 4; y++)
            {
                Box(parent, "Shelf", new Vector3(3.35f, 0.35f + y * 0.75f, 3.48f), new Vector3(1.65f, 0.10f, 0.65f), "woodLight");
                for (var i = 0; i < 5; i++) Box(parent, "Book", new Vector3(2.85f + i * 0.24f, 0.63f + y * 0.75f, 3.42f), new Vector3(0.16f, 0.48f + (i % 2) * 0.08f, 0.35f), i % 3 == 0 ? "bookA" : i % 3 == 1 ? "bookB" : "bookC");
            }
        }

        private void BuildPlant(Transform parent)
        {
            Box(parent, "Plant pot", new Vector3(-3.45f, 0.38f, 3.15f), new Vector3(0.65f, 0.72f, 0.65f), "pot");
            for (var i = 0; i < 8; i++)
            {
                var leaf = Sphere(parent, "Plant leaf", new Vector3(-3.45f + Mathf.Sin(i * 1.7f) * 0.32f, 0.95f + (i % 3) * 0.22f, 3.15f + Mathf.Cos(i * 1.7f) * 0.26f), 0.30f, "leaf");
                leaf.localScale = new Vector3(0.65f, 1.5f, 0.55f);
            }
        }

        private void BuildSofa(Transform parent)
        {
            Box(parent, "Sofa seat", new Vector3(-2.6f, 0.55f, 0.4f), new Vector3(2.4f, 0.5f, 1.3f), "sofa");
            Box(parent, "Sofa back", new Vector3(-3.0f, 1.25f, 0.95f), new Vector3(2.3f, 1.15f, 0.35f), "sofa");
            Box(parent, "Sofa cushion", new Vector3(-2.35f, 0.94f, 0.55f), new Vector3(0.72f, 0.18f, 0.72f), "bookA");
        }

        private void BuildDeskChair(Transform parent)
        {
            Box(parent, "Companion chair back", new Vector3(1.35f, 1.38f, 3.03f), new Vector3(1.0f, 1.65f, 0.24f), "sofa");
            Box(parent, "Companion chair seat", new Vector3(1.35f, 0.55f, 2.70f), new Vector3(0.95f, 0.18f, 0.82f), "sofa");
            Box(parent, "Companion chair base", new Vector3(1.35f, 0.25f, 2.95f), new Vector3(0.16f, 0.55f, 0.16f), "metal");
        }

        private void BuildDecor(Transform parent)
        {
            Box(parent, "Wall art frame", new Vector3(1.75f, 3.05f, 4.05f), new Vector3(1.05f, 1.25f, 0.10f), "woodLight");
            Box(parent, "Wall art", new Vector3(1.75f, 3.05f, 3.98f), new Vector3(0.82f, 1.02f, 0.03f), "bookB");
            Sphere(parent, "Clock", new Vector3(3.35f, 3.75f, 4.0f), 0.36f, "bookC");
        }

        private void BuildCompanion(Transform parent)
        {
            var companion = new GameObject("Companion"); companion.transform.SetParent(parent); companion.transform.position = new Vector3(1.35f, 0.10f, 0.84f); companion.transform.rotation = Quaternion.identity;
            Companion = companion.AddComponent<CompanionCharacterController>();
            var shibahu = Resources.Load<GameObject>("Models/Shibahu/Shibahu");
            if (shibahu != null) Companion.AttachImportedModel(shibahu);
            else Companion.Construct(materials["skin"], materials["sweater"], materials["hair"], materials["dark"]);
        }

        private void BuildParticles(Transform parent)
        {
            particles["Dust motes"] = CreateParticleSystem(parent, "Dust motes", new Color(1f, 0.72f, 0.45f, 0.35f), 80, 0.018f, 0.03f, new Vector3(7f, 4f, 5f), new Vector3(0f, 2f, 1f));
            particles["Rain"] = CreateParticleSystem(parent, "Rain", new Color(0.48f, 0.68f, 0.90f, 0.55f), 250, 0.018f, 7f, new Vector3(4f, 0.3f, 0.3f), new Vector3(-1.5f, 4.2f, 4.0f));
            particles["Stars"] = CreateParticleSystem(parent, "Stars", new Color(1f, 0.78f, 0.42f, 0.75f), 34, 0.035f, 0.01f, new Vector3(8f, 4f, 6f), new Vector3(0f, 2.4f, 1f));
        }

        private ParticleSystem CreateParticleSystem(Transform parent, string title, Color color, int max, float size, float speed, Vector3 box, Vector3 position)
        {
            var go = new GameObject(title); go.transform.SetParent(parent); go.transform.position = position;
            var system = go.AddComponent<ParticleSystem>();
            var main = system.main; main.startLifetime = title == "Rain" ? 1.4f : 8f; main.startSpeed = speed; main.startSize = size; main.startColor = color; main.maxParticles = max; main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = system.emission; emission.rateOverTime = title == "Rain" ? 180f : title == "Stars" ? 4f : 10f;
            var shape = system.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = box;
            if (title == "Rain") { main.startSpeed = 5f; main.startRotation = Mathf.PI * 0.5f; go.transform.rotation = Quaternion.Euler(90f, 0f, 0f); }
            
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                var particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit") ?? Shader.Find("Particles/Alpha Blended") ?? Shader.Find("Legacy Shaders/Particles/Alpha Blended");
                if (particleShader != null)
                {
                    renderer.material = new Material(particleShader);
                }
            }
            
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return system;
        }

        public void SetLighting(string preset)
        {
            switch (preset)
            {
                case "Morning": sun.color = new Color(1f, 0.86f, 0.68f); sun.intensity = 1.15f; lamp.intensity = 0.6f; RenderSettings.ambientLight = new Color(0.30f, 0.28f, 0.25f); break;
                case "Night": sun.color = new Color(0.35f, 0.47f, 0.72f); sun.intensity = 0.28f; lamp.intensity = 2.6f; RenderSettings.ambientLight = new Color(0.08f, 0.09f, 0.15f); break;
                case "Rainy": sun.color = new Color(0.50f, 0.62f, 0.72f); sun.intensity = 0.42f; lamp.intensity = 2.2f; RenderSettings.ambientLight = new Color(0.12f, 0.14f, 0.17f); break;
                default: sun.color = new Color(1f, 0.68f, 0.48f); sun.intensity = 0.68f; lamp.intensity = 2.2f; RenderSettings.ambientLight = new Color(0.20f, 0.15f, 0.14f); break;
            }
        }

        public void SetCharacterPosition(string position)
        {
            if (!Companion) return;
            Companion.transform.position = position switch { "Window" => new Vector3(-1.0f, 0f, 2.85f), "Chair/Sofa" => new Vector3(-2.5f, 0f, 0.65f), _ => new Vector3(1.35f, 0.10f, 0.84f) };
        }

        public void SetParticles(string mode)
        {
            foreach (var pair in particles)
            {
                if (pair.Key == mode && mode != "Off") pair.Value.Play();
                else pair.Value.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private Transform Box(Transform parent, string title, Vector3 position, Vector3 scale, string material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = title; go.transform.SetParent(parent); go.transform.position = position; go.transform.localScale = scale; go.GetComponent<Renderer>().sharedMaterial = materials[material]; return go.transform;
        }

        private Transform Sphere(Transform parent, string title, Vector3 position, float scale, string material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere); go.name = title; go.transform.SetParent(parent); go.transform.position = position; go.transform.localScale = Vector3.one * scale; go.GetComponent<Renderer>().sharedMaterial = materials[material]; return go.transform;
        }
    }

    public sealed class CameraIdleDrift : MonoBehaviour
    {
        private Vector3 origin;
        private Quaternion rotation;
        private void Start() { origin = transform.position; rotation = transform.rotation; }
        private void LateUpdate()
        {
            transform.position = origin + new Vector3(Mathf.Sin(Time.time * 0.11f) * 0.035f, Mathf.Sin(Time.time * 0.08f) * 0.025f, 0f);
            transform.rotation = rotation * Quaternion.Euler(Mathf.Sin(Time.time * 0.07f) * 0.08f, Mathf.Sin(Time.time * 0.09f) * 0.12f, 0f);
        }
    }
}
