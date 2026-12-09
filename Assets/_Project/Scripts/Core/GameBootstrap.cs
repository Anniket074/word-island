using System.Collections;
using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Entry point. Boots services, builds the diorama camera and lighting,
    /// then hands control to the screen flow.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap I { get; private set; }

        public Camera Cam { get; private set; }
        public Camera BoardCam { get; private set; }
        public Canvas Canvas { get; private set; }
        public RectTransform ScreenRoot { get; private set; }
        public Transform WorldRoot { get; private set; }
        public Light Sun { get; private set; }
        public IslandTheme Theme { get; private set; } = Themes.Cozy;

        GameObject _skyQuad;
        Material _skyMaterial;
        Vector3 _camTarget = new Vector3(0f, 0.4f, 0f);
        float _camSize = 6.4f;

        void Awake()
        {
            I = this;
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;

            ApplyWindowMode();

            BuildWorldRoot();
            BuildCamera();
            BuildLighting();
            BuildUi();
            BuildSky();
            BuildBoardCamera();

            SaveService.Create();
            WordDictionary.Load();
            LevelRepository.Load();
            AudioService.Create(transform);
            AdService.Create();
            Settings.Apply();
            InitCrazyGames();

            ScreenFlow.Boot(this);
            AutoShot.MaybeRun(this, AutoShot.AutoSolve ? 9.0f : 3.0f);
        }

        void InitCrazyGames()
        {
            CrazyGamesSdk.Ready += () =>
            {
                CrazyGamesSdk.RefreshMute();
                CrazyGamesSdk.ReportProgress(SaveService.Instance.CompletedLevels);

                CrazyGamesSdk.LoadCloud(json =>
                {
                    if (!string.IsNullOrEmpty(json))
                    {
                        SaveService.Instance.MergeCloud(json);
                        Debug.Log("[CrazyGames] cloud save merged.");
                        ScreenFlow.RefreshCurrent();
                    }
                    SaveService.Instance.Save();
                });

#if UNITY_WEBGL && !UNITY_EDITOR
                // Local verification hook: index.html?testad=rewarded shows a demo ad.
                if (Application.absoluteURL.Contains("testad=rewarded"))
                {
                    CrazyGamesSdk.RequestRewarded("Debug", granted =>
                        Debug.Log("[CrazyGames] test rewarded result=" + granted));
                }
#endif
            };

            CrazyGamesSdk.Init();
        }

        void Start()
        {
            AudioService.Instance.PlayMusic(Themes.Cozy);
            Analytics.SessionStart();

            if (AutoShot.HasFlag("-demo"))
            {
                StartCoroutine(DemoSequence());
                return;
            }

            int autoLevel = AutoShot.AutoPlayLevel();
            if (autoLevel > 0) Tw.Delay(0.25f, () => ScreenFlow.ShowLevel(autoLevel));

            string gallery = AutoShot.ArgValue("-gallery");
            if (!string.IsNullOrEmpty(gallery)) DebugGallery.TryShow(gallery);

            string postcard = AutoShot.ArgValue("-postcard");
            if (!string.IsNullOrEmpty(postcard))
            {
                SaveService.Instance.AddPostcard("island_" + postcard);
                Tw.Delay(0.3f, () => PostcardScreen.Show(postcard));
            }

            if (AutoShot.HasFlag("-login")) Tw.Delay(0.3f, LoginScreen.Show);

            if (AutoShot.HasFlag("-cover")) Tw.Delay(0.35f, ScreenFlow.ShowCover);

            if (AutoShot.HasFlag("-grant")) SaveService.Instance.AddPostcard("island_cozy");

            string screen = AutoShot.ArgValue("-screen");
            if (!string.IsNullOrEmpty(screen)) Tw.Delay(0.35f, () => OpenScreen(screen));
        }

        /// <summary>
        /// Scripted play-through for the store preview videos: the title is visible briefly,
        /// then a level builds itself one letter at a time and the build quits after the result.
        /// </summary>
        IEnumerator DemoSequence()
        {
            yield return new WaitForSecondsRealtime(25f);
            ScreenFlow.ShowLevel(20);
            yield return new WaitForSecondsRealtime(16f);
            Application.Quit();
        }

        static void OpenScreen(string name)        {
            switch (name)
            {
                case "map": ScreenFlow.ShowMap(); break;
                case "collection":
                    ScreenFlow.ShowMap();
                    CollectionScreen.Show();
                    break;
                case "login": LoginScreen.Show(); break;
                case "settings": SettingsScreen.Show(); break;
                case "daily": DailyScreen.Show(); break;
                case "cover": ScreenFlow.ShowCover(); break;
                default: ScreenFlow.ShowTitle(); break;
            }
        }

        void OnApplicationQuit()
        {
            if (SaveService.Instance != null) SaveService.Instance.Save();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused && SaveService.Instance != null) SaveService.Instance.Save();
        }

        /// <summary>
        /// Desktop builds open borderless fullscreen at the display resolution. Alt+Enter still
        /// toggles a resizable window, and any explicit -screen-fullscreen flag wins (used by the
        /// capture scripts so store assets are shot at fixed sizes).
        /// </summary>
        static void ApplyWindowMode()
        {
            if (Application.isEditor) return;
#if UNITY_WEBGL
            return;
#else
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
                if (args[i] == "-screen-fullscreen") return;

            var display = Screen.currentResolution;
            Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
#endif
        }

        void BuildWorldRoot()
        {
            var root = new GameObject("World");
            WorldRoot = root.transform;
        }

        void BuildCamera()
        {
            var go = new GameObject("Main Camera", typeof(Camera));
            go.tag = "MainCamera";
            Cam = go.GetComponent<Camera>();
            Cam.orthographic = true;
            Cam.orthographicSize = _camSize;
            Cam.nearClipPlane = 0.1f;
            Cam.farClipPlane = 90f;
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.backgroundColor = Theme.SkyBottom;
            Cam.allowHDR = false;
            Cam.allowMSAA = true;
            Cam.depth = 0;
            ApplyFraming();
        }

        /// <summary>Frames the diorama. Levels push the island up so the board can sit underneath.</summary>
        public void SetFraming(Vector3 target, float orthoSize)
        {
            _camTarget = target;
            _camSize = orthoSize;
            ApplyFraming();
        }

        void ApplyFraming()
        {
            if (Cam == null) return;
            Cam.transform.rotation = Quaternion.Euler(34f, 45f, 0f);
            Cam.transform.position = _camTarget - Cam.transform.forward * 26f;
            Cam.orthographicSize = _camSize;
        }

        void BuildBoardCamera()
        {
            var go = new GameObject("Board Camera", typeof(Camera));
            BoardCam = go.GetComponent<Camera>();
            BoardCam.orthographic = true;
            BoardCam.orthographicSize = 3f;
            BoardCam.clearFlags = CameraClearFlags.SolidColor;
            BoardCam.backgroundColor = Theme.SkyBottom;
            BoardCam.enabled = false;
            BoardCam.depth = 1;
            BoardCam.allowHDR = false;
            BoardCam.allowMSAA = true;
            BoardCam.nearClipPlane = 0.1f;
            BoardCam.farClipPlane = 40f;
            BoardCam.rect = new Rect(0f, 0f, 1f, 0.40f);
            BoardCam.transform.rotation = Quaternion.Euler(10f, 0f, 0f);
            BoardCam.transform.position = new Vector3(0f, -200f, 0f) + new Vector3(0f, 1.55f, -8.8f);
        }

        /// <summary>Toggles the lower board camera. Only live levels show it.</summary>
        public void SetBoardActive(bool active)
        {
            if (BoardCam == null) return;
            if (active)
            {
                BoardCam.rect = new Rect(0f, 0f, 1f, Screen.height > Screen.width ? 0.46f : 0.40f);
                BoardCam.backgroundColor = Theme.SkyBottom;
            }
            BoardCam.enabled = active;
        }

        void BuildLighting()
        {
            var go = new GameObject("Sun", typeof(Light));
            Sun = go.GetComponent<Light>();
            Sun.type = LightType.Directional;
            Sun.color = new Color(1f, 0.96f, 0.88f);
            Sun.intensity = 0.75f;
            Sun.shadows = LightShadows.None;
            Sun.transform.rotation = Quaternion.Euler(48f, 34f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.78f, 0.88f, 0.95f);
            RenderSettings.ambientEquatorColor = new Color(0.96f, 0.94f, 0.88f);
            RenderSettings.ambientGroundColor = new Color(0.55f, 0.62f, 0.50f);
            RenderSettings.fog = false;
            RenderSettings.skybox = null;
        }

        void BuildUi()
        {
            Canvas = UIFactory.CreateCanvas("UI", 10);
            Canvas.transform.SetParent(transform, false);
            ScreenRoot = UIFactory.Stretch(UIFactory.Node(Canvas.transform, "ScreenRoot"));
        }

        void BuildSky()
        {
            _skyQuad = new GameObject("Sky", typeof(MeshFilter), typeof(MeshRenderer));
            _skyQuad.transform.SetParent(Cam.transform, false);
            _skyQuad.transform.localPosition = new Vector3(0, 0, 30f);
            _skyQuad.transform.localRotation = Quaternion.identity;
            _skyQuad.GetComponent<MeshFilter>().sharedMesh = ArtLibrary.QuadXY;
            var mr = _skyQuad.GetComponent<MeshRenderer>();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            _skyMaterial = new Material(ArtLibrary.TransparentShader);
            mr.sharedMaterial = _skyMaterial;
            RefreshSky(Theme);
        }

        public void RefreshSky(IslandTheme theme)
        {
            if (theme == null) return;
            Theme = theme;
            if (Cam != null) Cam.backgroundColor = theme.SkyBottom;
            if (BoardCam != null) BoardCam.backgroundColor = theme.SkyBottom;
            if (_skyQuad == null || _skyMaterial == null) return;
            _skyMaterial.SetTexture("_MainTex", ArtLibrary.SkyGradient(theme.SkyTop, theme.SkyBottom));
            _skyMaterial.SetColor("_BaseColor", Color.white);
            FitSky();
        }

        void FitSky()
        {
            if (_skyQuad == null || Cam == null) return;
            float height = Cam.orthographicSize * 2f;
            float aspect = Cam.aspect > 0.01f ? Cam.aspect : 16f / 9f;
            float width = height * aspect;
            _skyQuad.transform.localScale = new Vector3(width * 1.1f, height * 1.1f, 1f);
            _skyQuad.transform.localPosition = new Vector3(0, 0, 30f);
        }

        void Update()
        {
            FitSky();
        }
    }
}
