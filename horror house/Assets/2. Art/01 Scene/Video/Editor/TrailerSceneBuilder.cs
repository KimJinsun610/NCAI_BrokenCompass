#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

/// <summary>
/// 홍보 영상용 Trailer 씬을 만든다. 메뉴: Tools > Video > Create Trailer Scene
///
/// - PlayScene을 복제하므로 원본 씬은 바뀌지 않는다.
/// - 근무 로직은 「GameTime이 있는 씬」에서만 자동 설치되므로(FlowAutoInstall.IsDutyScene),
///   복제본에서 GameTime을 제거해 게임 로직이 돌지 않게 한다.
/// - 이미 Trailer 씬이나 타임라인이 있으면 덮어쓰지 않는다.
/// </summary>
public static class TrailerSceneBuilder
{
    const string SourceScene = "Assets/0. Main/01 Scene/PlayScene.unity";
    const string VideoDir = "Assets/2. Art/01 Scene/Video";
    const string TargetScene = VideoDir + "/Trailer.unity";
    const string TimelinePath = VideoDir + "/Trailer_Timeline.playable";

    static readonly string[] CutAnchors =
    {
        "Cut1_GuardRoom", "Cut2_Hallway", "Cut3a_Classroom", "Cut3b_Science",
        "Cut3c_HallFigure", "Cut4a_Toilet", "Cut4b_Window", "Cut5_TabletClose", "Cut6_Title"
    };

    [MenuItem("Tools/Video/Create Trailer Scene")]
    public static void Create()
    {
        if (!AssetDatabase.IsValidFolder(VideoDir))
        {
            Debug.LogError("[Trailer] 폴더가 없습니다: " + VideoDir);
            return;
        }

        if (File.Exists(TargetScene) || File.Exists(TimelinePath))
        {
            Debug.LogWarning("[Trailer] 이미 있습니다. 덮어쓰지 않습니다: " + TargetScene + " / " + TimelinePath);
            return;
        }

        // 저장 확인 대화상자는 원격 실행(MCP)을 멈추게 하므로, 수정된 씬이 있으면 그냥 중단한다.
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            if (SceneManager.GetSceneAt(i).isDirty)
            {
                Debug.LogWarning("[Trailer] 저장하지 않은 씬이 있어 중단합니다: " + SceneManager.GetSceneAt(i).name);
                return;
            }
        }

        if (!AssetDatabase.CopyAsset(SourceScene, TargetScene))
        {
            Debug.LogError("[Trailer] PlayScene 복제 실패: " + SourceScene);
            return;
        }

        // 원본은 LFS 잠금 대상이라 읽기 전용일 수 있고, 복제본이 그 속성을 물려받으면 저장에 실패한다.
        FileInfo copied = new FileInfo(TargetScene);
        if (copied.IsReadOnly)
        {
            copied.IsReadOnly = false;
        }

        Scene scene = EditorSceneManager.OpenScene(TargetScene, OpenSceneMode.Single);

        // 1) 근무 로직 자동 설치를 막는다: GameTime 제거.
        int removed = 0;
        foreach (GameTime t in Object.FindObjectsByType<GameTime>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Object.DestroyImmediate(t);
            removed++;
        }
        Debug.Log("[Trailer] GameTime 제거: " + removed);

        // 2) 기존 카메라와 오디오 리스너는 끄고 영상용 카메라를 둔다.
        foreach (Camera c in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            c.enabled = false;
        }

        foreach (AudioListener l in Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            l.enabled = false;
        }

        GameObject rig = new GameObject("TrailerRig");
        GameObject camGo = new GameObject("TrailerCam");
        camGo.transform.SetParent(rig.transform);
        Camera cam = camGo.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.fieldOfView = 70f;
        cam.nearClipPlane = 0.05f;
        camGo.AddComponent<AudioListener>();

        // 3) 컷 앵커(위치는 에디터에서 직접 옮긴다).
        GameObject anchors = new GameObject("CutAnchors");
        anchors.transform.SetParent(rig.transform);
        foreach (string n in CutAnchors)
        {
            GameObject a = new GameObject(n);
            a.transform.SetParent(anchors.transform);
        }

        // 4) Timeline + Director.
        TimelineAsset timeline = ScriptableObject.CreateInstance<TimelineAsset>();
        timeline.editorSettings.frameRate = 60;
        AssetDatabase.CreateAsset(timeline, TimelinePath);
        timeline.CreateTrack<ActivationTrack>(null, "Stage Activation");
        timeline.CreateTrack<AnimationTrack>(null, "Camera Move");
        timeline.CreateTrack<AudioTrack>(null, "SFX");
        EditorUtility.SetDirty(timeline);

        PlayableDirector dir = rig.AddComponent<PlayableDirector>();
        dir.playableAsset = timeline;
        dir.playOnAwake = false;
        dir.extrapolationMode = DirectorWrapMode.Hold;

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
        {
            Debug.LogError("[Trailer] 씬 저장 실패: " + TargetScene);
            return;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[Trailer] 생성 완료: " + TargetScene);
    }
}
#endif
