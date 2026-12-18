// Mở dự án lần đầu: tự dựng cảnh Main (camera + GameRunner), đặt tên game, không gian màu Linear,
// thêm cảnh vào danh sách build. Menu "The Deadly Monkey" có nút dựng lại cảnh và build bản Windows.
using System.IO;
using UnityEditor;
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
            var list = EditorBuildSettings.scenes;
            bool has = false; foreach (var s in list) if (s.path == ScenePath) has = true;
            if (!has) { var n = new EditorBuildSettingsScene[list.Length + 1]; n[0] = new EditorBuildSettingsScene(ScenePath, true); for (int i = 0; i < list.Length; i++) n[i + 1] = list[i]; EditorBuildSettings.scenes = n; }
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
