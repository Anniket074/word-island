using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TextCore.LowLevel;

namespace WordIsland.EditorTools
{
    /// <summary>
    /// One-shot project configuration: render pipeline, materials, fonts, player settings
    /// and the single playable scene. Safe to run repeatedly.
    /// </summary>
    public static class ProjectSetup
    {
        const string Root = "Assets/_Project";
        const string ScenePath = Root + "/Scenes/Main.unity";

        [MenuItem("Word Island/Setup Project")]
        public static void SetupAll()
        {
            EnsureFolders();
            AssetDatabase.Refresh();
            ImportTmpEssentials();
            ConfigureUrp();
            CreateMaterials();
            CreateFonts();
            ConfigurePlayer();
            CreateScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[WordIsland] Project setup complete.");
        }

        static void EnsureFolders()
        {
            string[] dirs =
            {
                Root + "/Scenes",
                Root + "/Resources",
                Root + "/Resources/Fonts",
                Root + "/Generated",
                Root + "/Art/Fonts",
                Root + "/Art/Shaders",
                Root + "/Art/Materials",
                Root + "/Scripts"
            };
            foreach (var d in dirs)
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
        }

        static void ImportTmpEssentials()
        {
            if (File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset")) return;

            var info = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(TMP_Settings).Assembly);
            if (info == null)
            {
                Debug.LogError("[WordIsland] Could not locate the TextMeshPro package.");
                return;
            }

            string packagePath = info.resolvedPath + "/Package Resources/TMP Essential Resources.unitypackage";
            if (!File.Exists(packagePath))
            {
                Debug.LogError("[WordIsland] TMP essential resources not found at " + packagePath);
                return;
            }

            AssetDatabase.ImportPackage(packagePath, false);
            AssetDatabase.Refresh();
            Debug.Log("[WordIsland] Imported TMP essential resources.");
        }

        static void ConfigureUrp()
        {
            var rp = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(Root + "/Settings/PC_RPAsset.asset");
            if (rp == null)
            {
                Debug.LogError("[WordIsland] PC_RPAsset not found - URP will fall back to built-in.");
                return;
            }

            GraphicsSettings.defaultRenderPipeline = rp;
            QualitySettings.renderPipeline = rp;

            // No HDR and no post-processing on WebGL; the diorama is flat-shaded and baked-looking.
            var urp = rp as UniversalRenderPipelineAsset;
            if (urp != null)
            {
                urp.supportsHDR = false;
                urp.msaaSampleCount = 4;
                urp.shadowDistance = 20f;
            }

            PlayerSettings.colorSpace = ColorSpace.Linear;
        }

        static void CreateMaterials()
        {
            CreateMaterial("Assets/_Project/Resources/WorldMaterial.mat", "WordIsland/FlatVertexColor", m =>
            {
                m.SetColor("_BaseColor", Color.white);
                m.SetFloat("_EmissionStrength", 2.1f);
                m.SetFloat("_Wrap", 0.5f);
                m.SetFloat("_AmbientBoost", 0.32f);
                m.SetColor("_RimColor", new Color(1f, 1f, 1f, 0.18f));
                m.SetFloat("_RimPower", 3.2f);
            });

            CreateMaterial("Assets/_Project/Resources/ShadowMaterial.mat", "WordIsland/UnlitTransparent", m =>
            {
                m.SetColor("_BaseColor", Color.white);
            });
        }

        static void CreateMaterial(string path, string shaderName, System.Action<Material> setup)
        {
            var shader = Shader.Find(shaderName);
            if (shader == null)
            {
                Debug.LogError("[WordIsland] Missing shader: " + shaderName);
                return;
            }

            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                existing.shader = shader;
                setup(existing);
                EditorUtility.SetDirty(existing);
                return;
            }

            var mat = new Material(shader);
            setup(mat);
            AssetDatabase.CreateAsset(mat, path);
        }

        static void CreateFonts()
        {
            CreateFontAsset(Root + "/Art/Fonts/Baloo2-Variable.ttf", Root + "/Resources/Fonts/Baloo2.asset");
            CreateFontAsset(Root + "/Art/Fonts/Nunito-Variable.ttf", Root + "/Resources/Fonts/Nunito.asset");
        }

        static void CreateFontAsset(string ttfPath, string assetPath)
        {
            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath) != null) return;

            var font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (font == null)
            {
                Debug.LogError("[WordIsland] Font not imported: " + ttfPath);
                return;
            }

            var fa = TMP_FontAsset.CreateFontAsset(font, 80, 8, GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic, true);
            if (fa == null)
            {
                Debug.LogError("[WordIsland] Could not create TMP font asset from " + ttfPath);
                return;
            }

            fa.name = Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(fa, assetPath);

            if (fa.atlasTextures != null && fa.atlasTextures.Length > 0 && fa.atlasTextures[0] != null)
            {
                fa.atlasTextures[0].name = fa.name + " Atlas";
                AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
            }

            if (fa.material != null)
            {
                fa.material.name = fa.name + " Material";
                AssetDatabase.AddObjectToAsset(fa.material, fa);
            }
            EditorUtility.SetDirty(fa);
            AssetDatabase.SaveAssets();
            Debug.Log("[WordIsland] Created font asset " + assetPath);
        }

        static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "Danzer Game Co.";
            PlayerSettings.productName = "Word Island";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.runInBackground = true;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.allowFullscreenSwitch = true;
            PlayerSettings.defaultIsNativeResolution = true;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.danzer.wordisland");

            try
            {
                PlayerSettings.WebGL.template = "PROJECT:WordIsland";
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[WordIsland] Could not set the WebGL template: " + e.Message);
            }

            try
            {
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.WebGL, ScriptingImplementation.IL2CPP);
                PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.High);
                PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.WebGL, ApiCompatibilityLevel.NET_Standard);
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
                PlayerSettings.WebGL.decompressionFallback = false;
                PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[WordIsland] WebGL settings partially applied: " + e.Message);
            }

            try
            {
                var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
                if (assets != null && assets.Length > 0)
                {
                    var so = new SerializedObject(assets[0]);
                    var handler = so.FindProperty("activeInputHandler");
                    if (handler != null)
                    {
                        handler.intValue = 0;
                        so.ApplyModifiedProperties();
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[WordIsland] Could not set input handler: " + e.Message);
            }
        }

        static void CreateScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EnsureSceneInBuild();
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("Game");
            go.AddComponent<GameBootstrap>();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EnsureSceneInBuild();
        }

        static void EnsureSceneInBuild()
        {
            var scenes = EditorBuildSettings.scenes;
            foreach (var s in scenes)
                if (s.path == ScenePath) return;

            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes)
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
