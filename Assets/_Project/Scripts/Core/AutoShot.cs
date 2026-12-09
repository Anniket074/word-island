using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Screenshot harness used while developing without a human at the keyboard.
    /// Launch the player with -shot "C:\path\shot.png" to capture and quit.
    /// </summary>
    public static class AutoShot
    {
        public static string Path { get; private set; }
        public static bool Active => !string.IsNullOrEmpty(Path);
        public static int ShotWidth { get; private set; }
        public static int ShotHeight { get; private set; }

        public static void MaybeRun(MonoBehaviour host, float delay = 1.5f)
        {
            var args = System.Environment.GetCommandLineArgs();
            Path = null;
            ShotWidth = 0;
            ShotHeight = 0;
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-shot") Path = args[i + 1];
                if (args[i] == "-shotdelay" && float.TryParse(args[i + 1], out float custom)) delay = custom;
                if (args[i] == "-shotw" && int.TryParse(args[i + 1], out int w)) ShotWidth = w;
                if (args[i] == "-shoth" && int.TryParse(args[i + 1], out int h)) ShotHeight = h;
            }
            if (!Active) return;
            host.StartCoroutine(Capture(delay));
        }

        static System.Collections.IEnumerator Capture(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);

            if (ShotWidth > 0 && ShotHeight > 0)
            {
                try { CaptureOffscreen(ShotWidth, ShotHeight); }
                catch (System.Exception e) { Debug.LogError("[Capture] offscreen failed: " + e); }
            }
            else
            {
                ScreenCapture.CaptureScreenshot(Path);
            }

            yield return new WaitForSecondsRealtime(1.0f);
            Application.Quit();
        }

        /// <summary>Renders the 3D view and the overlay canvas into an exact-size PNG.</summary>
        static void CaptureOffscreen(int width, int height)
        {
            var game = GameBootstrap.I;
            if (game == null || game.Cam == null || game.Canvas == null) return;

            var cam = game.Cam;
            var canvas = game.Canvas;

            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            rt.Create();

            var previousTarget = cam.targetTexture;
            var previousMode = canvas.renderMode;
            var previousCamera = canvas.worldCamera;
            float previousPlane = canvas.planeDistance;

            cam.targetTexture = rt;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = cam.nearClipPlane + 0.6f;

            Canvas.ForceUpdateCanvases();
            cam.Render();

            RenderTexture.active = rt;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            RenderTexture.active = null;

            System.IO.File.WriteAllBytes(Path, texture.EncodeToPNG());
            Debug.Log("[Capture] wrote " + width + "x" + height + " to " + Path);

            cam.targetTexture = previousTarget;
            canvas.renderMode = previousMode;
            canvas.worldCamera = previousCamera;
            canvas.planeDistance = previousPlane;
            UnityEngine.Object.Destroy(texture);
            rt.Release();
        }

        /// <summary>Returns a level id supplied with -autoplay, or 0.</summary>
        public static int AutoPlayLevel()
        {
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-autoplay" && int.TryParse(args[i + 1], out int levelId)) return levelId;
            }
            return 0;
        }

        public static bool AutoSolve
        {
            get
            {
                var args = System.Environment.GetCommandLineArgs();
                for (int i = 0; i < args.Length; i++)
                    if (args[i] == "-autosolve") return true;
                return false;
            }
        }

        /// <summary>Returns the string following a command-line switch, or null.</summary>
        public static string ArgValue(string name)
        {
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }

        /// <summary>True when a bare switch is present on the command line.</summary>
        public static bool HasFlag(string name)
        {
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
                if (args[i] == name) return true;
            return false;
        }
    }
}
