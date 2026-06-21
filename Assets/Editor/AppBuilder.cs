using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DumbassBenkyou.Editor
{
    public static class AppBuilder
    {
        private static readonly string[] OverlayScenes = { "Settings Overlay", "Credits Overlay", "Customization Overlay", "Task Journal Overlay" };

        [MenuItem("dumbassbenkyou/Regenerate Project Scenes")]
        public static void GenerateProject()
        {
            Directory.CreateDirectory("Assets/Scenes");
            CreateBootScene();
            CreateMainScene();
            foreach (var sceneName in OverlayScenes) CreateOverlayScene(sceneName);

            // Create dummy materials to force shader compilation in builds (placed in Resources to prevent stripping)
            Directory.CreateDirectory("Assets/Resources/Materials");
            var unlitTexShader = Shader.Find("Unlit/Texture");
            if (unlitTexShader != null && !File.Exists("Assets/Resources/Materials/UnlitTextureDummy.mat"))
            {
                var mat = new Material(unlitTexShader);
                AssetDatabase.CreateAsset(mat, "Assets/Resources/Materials/UnlitTextureDummy.mat");
            }
            var unlitTransShader = Shader.Find("Unlit/Transparent");
            if (unlitTransShader != null && !File.Exists("Assets/Resources/Materials/UnlitTransparentDummy.mat"))
            {
                var mat = new Material(unlitTransShader);
                AssetDatabase.CreateAsset(mat, "Assets/Resources/Materials/UnlitTransparentDummy.mat");
            }
            var standardShader = Shader.Find("Standard");
            if (standardShader != null && !File.Exists("Assets/Resources/Materials/StandardDummy.mat"))
            {
                var mat = new Material(standardShader);
                AssetDatabase.CreateAsset(mat, "Assets/Resources/Materials/StandardDummy.mat");
            }
            var urpLitShader = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLitShader != null && !File.Exists("Assets/Resources/Materials/URPLitDummy.mat"))
            {
                var mat = new Material(urpLitShader);
                AssetDatabase.CreateAsset(mat, "Assets/Resources/Materials/URPLitDummy.mat");
            }
            var urpUnlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (urpUnlitShader != null && !File.Exists("Assets/Resources/Materials/URPUnlitDummy.mat"))
            {
                var mat = new Material(urpUnlitShader);
                AssetDatabase.CreateAsset(mat, "Assets/Resources/Materials/URPUnlitDummy.mat");
            }
            var urpParticlesUnlitShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (urpParticlesUnlitShader != null && !File.Exists("Assets/Resources/Materials/URPParticlesUnlitDummy.mat"))
            {
                var mat = new Material(urpParticlesUnlitShader);
                AssetDatabase.CreateAsset(mat, "Assets/Resources/Materials/URPParticlesUnlitDummy.mat");
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Boot.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Main Room.unity", true)
            };
            ConfigurePlayer();
            CreateOriginalIcon();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("dumbassbenkyou project scenes and settings generated.");
        }

        [MenuItem("dumbassbenkyou/Build Windows x86_64")]
        public static void BuildWindows()
        {
            GenerateProject();
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
            Directory.CreateDirectory("Builds/Windows");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Boot.unity", "Assets/Scenes/Main Room.unity" },
                locationPathName = "Builds/Windows/dumbassbenkyou.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Windows build failed: {report.summary.result} ({report.summary.totalErrors} errors)");
            Debug.Log($"Windows build succeeded: {report.summary.outputPath} ({report.summary.totalSize} bytes)");
        }

        private static void CreateBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Loading Camera");
            var camera = cameraObject.AddComponent<Camera>(); camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.055f, 0.045f, 0.06f); cameraObject.tag = "MainCamera";
            new GameObject("Boot Loader").AddComponent<BootLoader>();
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Boot.unity");
        }

        private static void CreateMainScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Runtime systems and room are generated safely at startup");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main Room.unity");
        }

        private static void CreateOverlayScene(string title)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var marker = new GameObject(title + " - implemented as runtime overlay in Main Room");
            marker.SetActive(false);
            EditorSceneManager.SaveScene(scene, $"Assets/Scenes/{title}.unity");
        }

        private static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "jomebe";
            PlayerSettings.productName = "dumbassbenkyou";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.jomebe.dumbassbenkyou");
        }

        private static void CreateOriginalIcon()
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var background = new Color(0.11f, 0.08f, 0.10f);
            var warm = new Color(0.95f, 0.58f, 0.31f);
            var cream = new Color(0.96f, 0.88f, 0.72f);
            for (var y = 0; y < size; y++) for (var x = 0; x < size; x++)
            {
                var uv = new Vector2(x, y) / size;
                var color = background;
                var lamp = Vector2.Distance(uv, new Vector2(0.34f, 0.64f));
                if (lamp < 0.22f) color = Color.Lerp(warm, cream, lamp / 0.22f);
                if (uv.y < 0.26f && uv.x > 0.18f && uv.x < 0.82f) color = warm * 0.72f;
                if (uv.x > 0.62f && uv.x < 0.70f && uv.y > 0.24f && uv.y < 0.65f) color = cream;
                texture.SetPixel(x, y, color);
            }
            texture.Apply();
            File.WriteAllBytes("Assets/Art/dumbassbenkyou-icon.png", texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset("Assets/Art/dumbassbenkyou-icon.png", ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath("Assets/Art/dumbassbenkyou-icon.png");
            importer.textureType = TextureImporterType.Sprite; importer.SaveAndReimport();
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/dumbassbenkyou-icon.png");
#pragma warning disable 618
            var iconSizes = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Standalone);
            var icons = new Texture2D[iconSizes.Length];
            for (var i = 0; i < icons.Length; i++) icons[i] = icon;
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Standalone, icons);
#pragma warning restore 618
        }
    }
}
