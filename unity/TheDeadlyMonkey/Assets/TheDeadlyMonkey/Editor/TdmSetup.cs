// Mở dự án lần đầu: tự dựng cảnh Main (camera + GameRunner), đặt tên game, không gian màu Linear,
// thêm cảnh vào danh sách build. Menu "The Deadly Monkey" có nút dựng lại cảnh và build bản Windows.
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TDM.EditorTools
{
    [InitializeOnLoad]
    public static class TdmSetup
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        static TdmSetup() { EditorApplication.delayCall += FirstRun; }

        static void FirstRun()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            Settings();
            if (!File.Exists(ScenePath)) { MakeScene(); EditorSceneManager.OpenScene(ScenePath); }
        }

        static void Settings()
        {
            PlayerSettings.productName = "The Deadly Monkey";
            PlayerSettings.companyName = "Thang";
            if (PlayerSettings.colorSpace != ColorSpace.Linear) PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultScreenWidth = 1600; PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.runInBackground = false;
            // tối ưu chung PC + điện thoại (chỉ đặt khi còn giá trị mặc định, đổi tay sau này thì giữ ý bạn)
            // bản 48: dọn rác bộ nhớ từng chút mỗi khung thay vì dừng cả game một lần (các cú giật 15-30 ms rải rác)
            if (!PlayerSettings.gcIncremental) PlayerSettings.gcIncremental = true;
            if (PlayerSettings.meshDeformation == MeshDeformation.CPU) PlayerSettings.meshDeformation = MeshDeformation.GPU; // khung xương tính trên GPU: bớt việc cho CPU (quan trọng trên điện thoại)
            // điện thoại: game chơi màn ngang
            PlayerSettings.allowedAutorotateToPortrait = false; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true; PlayerSettings.allowedAutorotateToLandscapeRight = true;
            // game tự tính va chạm (World.RayHit), không có Rigidbody: vật lý của Unity không cần tự chạy mỗi bước
            if (Physics.simulationMode != SimulationMode.Script) Physics.simulationMode = SimulationMode.Script;
            // game đọc phím bằng Input Manager cũ: bật "Both" nếu dự án đang chỉ dùng Input System mới
            var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (ps != null && ps.Length > 0)
            {
                var so = new SerializedObject(ps[0]); var p = so.FindProperty("activeInputHandler");
                if (p != null && p.intValue == 1) { p.intValue = 2; so.ApplyModifiedPropertiesWithoutUndo(); Debug.Log("The Deadly Monkey: đã bật Input Manager (Both). Hãy khởi động lại Unity nếu được hỏi."); }
            }
            Mobile();
            var list = EditorBuildSettings.scenes;
            bool has = false; foreach (var s in list) if (s.path == ScenePath) has = true;
            if (!has) { var n = new EditorBuildSettingsScene[list.Length + 1]; n[0] = new EditorBuildSettingsScene(ScenePath, true); for (int i = 0; i < list.Length; i++) n[i + 1] = list[i]; EditorBuildSettings.scenes = n; }
        }

        // bản 18: Android + iOS đặt sẵn để bạn chỉ cần đổi nền tảng rồi Build
        const string AppId = "com.thang.thedeadlymonkey";
        static void Mobile()
        {
            PlayerSettings.bundleVersion = "0.25";
            PlayerSettings.Android.bundleVersionCode = 25;
            PlayerSettings.iOS.buildNumber = "25";
            // bản 24: ảnh trong gói Android nén ASTC (máy Android 8+ đời mới đều đọc được), khung hình đều hơn
            // bản 25: đặt qua tên thuộc tính để bản Unity nào thiếu một mục cũng không làm hỏng biên dịch cả thư mục Editor
            SetProp(typeof(EditorUserBuildSettings), "androidBuildSubtarget", "ASTC");
            SetProp(typeof(PlayerSettings.Android), "optimizedFramePacing", true);
            // iPad chỉ màn ngang thì phải khai "chạy toàn màn hình" (không chia đôi màn hình), không thì App Store từ chối; ẩn thanh trạng thái
            SetProp(typeof(PlayerSettings.iOS), "requiresFullScreen", true);
            SetProp(typeof(PlayerSettings), "statusBarHidden", true);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AppId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, AppId);
            // chỉ màn ngang
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            // IL2CPP + ARM64 (Google Play và iPhone đều cần 64-bit)
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26; // Android 8.0 trở lên
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.Android.forceInternetPermission = true;
            // máy chủ thử trên máy tính dùng ws:// (không mã hoá): cho phép để thử qua Wi-Fi. Khi lên VPS dùng wss:// thì có thể đặt lại "Not Allowed".
            PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;
            PlayerSettings.iOS.microphoneUsageDescription = "Dùng micro để nói chuyện bằng giọng với bạn trong phòng (chỉ khi bạn giữ nút Nói).";
            // biểu tượng app từ logo của bạn
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/TheDeadlyMonkey/Icons/app_icon.png");
            if (icon != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        }

        static void SetProp(System.Type t, string name, object v)
        {
            var p = t.GetProperty(name, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            if (p == null || !p.CanWrite) { Debug.Log("The Deadly Monkey: bản Unity này không có " + t.Name + "." + name + ", bỏ qua."); return; }
            try { p.SetValue(null, v is string s && p.PropertyType.IsEnum ? System.Enum.Parse(p.PropertyType, s) : v); } catch (System.Exception e) { Debug.LogWarning(name + ": " + e.Message); }
        }

        [MenuItem("The Deadly Monkey/Build bản Android (APK)")]
        public static void BuildAndroid()
        {
            Settings();
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android) EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.buildAppBundle = false; // tệp .apk để cài thẳng vào máy; muốn đưa lên Google Play thì bật .aab
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Build", "Android"); Directory.CreateDirectory(dir);
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = Path.Combine(dir, "TheDeadlyMonkey.apk"), target = BuildTarget.Android, options = BuildOptions.None });
            Debug.Log("Build Android: " + r.summary.result + " → " + dir);
            if (r.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorUtility.RevealInFinder(dir);
        }

        [MenuItem("The Deadly Monkey/Xuất dự án iOS (Xcode)")]
        public static void BuildIOS()
        {
            Settings();
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS) EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Build", "iOS"); Directory.CreateDirectory(dir);
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = dir, target = BuildTarget.iOS, options = BuildOptions.None });
            Debug.Log("Xuất iOS: " + r.summary.result + " → " + dir + " (mở Unity-iPhone.xcodeproj bằng Xcode trên máy Mac)");
            if (r.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorUtility.RevealInFinder(dir);
        }

        [MenuItem("The Deadly Monkey/Dựng lại cảnh Main")]
        public static void MakeScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cg = new GameObject("Main Camera"); cg.tag = "MainCamera";
            var cam = cg.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.70f, 0.65f, 0.37f);
            cam.nearClipPlane = 0.08f; cam.farClipPlane = 92; cam.fieldOfView = 70;
            cg.AddComponent<AudioListener>();
            var g = new GameObject("Game"); g.AddComponent<TDM.Client.GameRunner>();
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = Color.white;
            RenderSettings.skybox = null; RenderSettings.fog = false;
            EditorSceneManager.SaveScene(sc, ScenePath);
            Settings();
            AssetDatabase.Refresh();
        }

        // bản 27: cửa sổ Game trong Unity mặc định là giao diện máy tính (không nút cảm ứng), kể cả khi đang đặt nền tảng Android/iOS.
        // Bật mục này để thử giao diện điện thoại ngay trong cửa sổ Game (có hiệu lực từ lần bấm Play sau).
        const string MOBILE_MENU = "The Deadly Monkey/Thử giao diện điện thoại trong Unity";
        [MenuItem(MOBILE_MENU)]
        static void ToggleMobileUi() { bool on = !EditorPrefs.GetBool(TDM.Client.Platform.EDITOR_MOBILE_KEY, false); EditorPrefs.SetBool(TDM.Client.Platform.EDITOR_MOBILE_KEY, on); TDM.Client.Platform.SetEditorMobile(on); Debug.Log(on ? "[The Deadly Monkey] Cửa sổ Game sẽ hiện giao diện điện thoại từ lần Play sau." : "[The Deadly Monkey] Cửa sổ Game dùng giao diện máy tính."); }
        [MenuItem(MOBILE_MENU, true)]
        static bool ToggleMobileUiCheck() { Menu.SetChecked(MOBILE_MENU, EditorPrefs.GetBool(TDM.Client.Platform.EDITOR_MOBILE_KEY, false)); return true; }

        [MenuItem("The Deadly Monkey/Build bản Windows")]
        public static void BuildWindows()
        {
            Settings();
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Build", "TheDeadlyMonkey");
            Directory.CreateDirectory(dir); Directory.CreateDirectory(Path.Combine(dir, "models"));
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath }, locationPathName = Path.Combine(dir, "TheDeadlyMonkey.exe"),
                target = BuildTarget.StandaloneWindows64, options = BuildOptions.None,
            });
            Debug.Log("Build: " + r.summary.result + " → " + dir);
            if (r.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorUtility.RevealInFinder(dir);
        }
    }
}
