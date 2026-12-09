#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Trailer 씬을 촬영할 수 있는 상태로 정리한다. 메뉴: Tools > Video > Clean Up Trailer Scene
///
/// - Trailer 씬이 활성일 때만 동작한다(다른 씬은 건드리지 않는다).
/// - 여러 번 실행해도 같다. 이미 옮겨 둔 컷 앵커는 다시 옮기지 않는다.
/// </summary>
public static class TrailerSceneSetup
{
    const string ScenePath = "Assets/2. Art/01 Scene/Video/Trailer.unity";
    const string FlashlightName = "Flashlight_ON_FirstPerson";

    // 컷 앵커의 처음 자리: 위치와 바라볼 점(월드). 1층 바닥 y=1.5, 눈높이는 게임 카메라와 같은 y=2.93.
    private struct Shot
    {
        public string Name;
        public Vector3 Position;
        public Vector3 LookAt;

        public Shot(string name, Vector3 position, Vector3 lookAt)
        {
            Name = name;
            Position = position;
            LookAt = lookAt;
        }
    }

    static readonly Shot[] Shots =
    {
        new Shot("Cut1_GuardRoom", new Vector3(33.9f, 2.93f, 46.1f), new Vector3(32.4f, 2.2f, 47.6f)),
        new Shot("Cut2_Hallway", new Vector3(38.2f, 2.93f, 46.4f), new Vector3(50f, 2.7f, 46.4f)),
        new Shot("Cut3a_Classroom", new Vector3(40.5f, 2.93f, 37.5f), new Vector3(49f, 2.5f, 33f)),
        new Shot("Cut3b_Science", new Vector3(43f, 2.93f, 42.6f), new Vector3(52f, 2.4f, 42f)),
        new Shot("Cut3c_HallFigure", new Vector3(40f, 2.93f, 46.4f), new Vector3(53.3f, 2.6f, 46.4f)),
        new Shot("Cut4a_Toilet", new Vector3(5.3f, 2.93f, 32.6f), new Vector3(0f, 2.2f, 34.6f)),
        new Shot("Cut4b_Window", new Vector3(8.25f, 2.93f, 53.2f), new Vector3(8.25f, 2.7f, 57.3f)),
        new Shot("Cut5_TabletClose", new Vector3(38f, 2.93f, 46.4f), new Vector3(50f, 2.7f, 46.4f)),
        new Shot("Cut6_Title", new Vector3(33.9f, 2.93f, 46.1f), new Vector3(32.4f, 2.2f, 47.6f)),
    };

    [MenuItem("Tools/Video/Clean Up Trailer Scene")]
    public static void CleanUp()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("[Trailer] 플레이 중에는 정리하지 않습니다.");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            Debug.LogWarning("[Trailer] Trailer 씬을 연 상태에서 실행하세요. 지금 씬: " + scene.path);
            return;
        }

        GameObject rig = FindRoot(scene, "TrailerRig");
        GameObject player = FindRoot(scene, "FPController");
        if (rig == null || player == null)
        {
            Debug.LogError("[Trailer] TrailerRig 또는 FPController가 없습니다.");
            return;
        }

        Transform camTransform = rig.transform.Find("TrailerCam");
        Transform anchors = rig.transform.Find("CutAnchors");
        Camera playerCam = player.GetComponentInChildren<Camera>(true);
        if (camTransform == null || anchors == null || playerCam == null)
        {
            Debug.LogError("[Trailer] TrailerCam · CutAnchors · 플레이어 카메라 중 없는 것이 있습니다.");
            return;
        }

        Camera cam = camTransform.GetComponent<Camera>();
        MatchPlayerCamera(cam, playerCam);
        CopyFlashlight(playerCam.transform, camTransform);
        PlaceAnchors(anchors);
        BindTablet(scene, camTransform);

        // 키 안내·조준점(화면 UI), 게임 전용 기능(일차 인트로·상호작용·결과 이동), 플레이어(이동·시선·발소리)를 끈다.
        GameObject hud = FindRoot(scene, "HUD_Play_Design");
        if (hud != null) hud.SetActive(false);
        GameObject playSystems = FindRoot(scene, "PlaySystems");
        if (playSystems != null) playSystems.SetActive(false);
        player.SetActive(false);

        TrailerStage stage = rig.GetComponent<TrailerStage>();
        if (stage == null) stage = rig.AddComponent<TrailerStage>();
        stage.trailerCamera = cam;
        stage.cutAnchors = anchors;
        EditorUtility.SetDirty(stage);

        Transform first = anchors.GetChild(0);
        camTransform.SetPositionAndRotation(first.position, first.rotation);

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
        {
            Debug.LogError("[Trailer] 씬 저장 실패: " + ScenePath);
            return;
        }

        Debug.Log("[Trailer] 정리 완료");
    }

    [MenuItem("Tools/Video/Preview Next Cut (Play Mode)")]
    public static void PreviewNextCut()
    {
        TrailerStage stage = Object.FindAnyObjectByType<TrailerStage>();
        if (!EditorApplication.isPlaying || stage == null)
        {
            Debug.LogWarning("[Trailer] Trailer 씬을 플레이한 상태에서 실행하세요.");
            return;
        }

        stage.ShowCut(stage.CurrentCut + 1);
    }

    // 마지막 2초 「무서운 장면 몰아치기」 — 샷 목록은 같은 폴더의 ScareShots.json.
    [MenuItem("Tools/Video/Scare Montage/Play (Play Mode)")]
    public static void PlayScareMontage()
    {
        TrailerScareMontage.PlayActive();
    }

    [MenuItem("Tools/Video/Scare Montage/Preview Next Shot (Play Mode)")]
    public static void PreviewNextScareShot()
    {
        TrailerScareMontage.PreviewNextActive();
    }

    [MenuItem("Tools/Video/Scare Montage/Preview Same Shot Again (Play Mode)")]
    public static void PreviewSameScareShot()
    {
        TrailerScareMontage.PreviewSameActive();
    }

    [MenuItem("Tools/Video/Scare Montage/Reload Shots (Play Mode)")]
    public static void ReloadScareShots()
    {
        TrailerScareMontage.ReloadActive();
    }

    // 게임 화면과 색감·화각이 같도록 플레이어 카메라의 설정(URP 후처리·안티앨리어싱 포함)을 옮긴다.
    static void MatchPlayerCamera(Camera cam, Camera source)
    {
        cam.fieldOfView = source.fieldOfView;
        cam.nearClipPlane = source.nearClipPlane;
        cam.farClipPlane = source.farClipPlane;
        cam.clearFlags = source.clearFlags;
        cam.backgroundColor = source.backgroundColor;
        cam.cullingMask = source.cullingMask;
        cam.allowHDR = source.allowHDR;
        cam.allowMSAA = source.allowMSAA;
        // 벤더 벽 키트의 Occluder가 화면을 지우는 문제가 있어 게임 카메라와 같은 값을 쓴다(CLAUDE.md §7).
        cam.useOcclusionCulling = source.useOcclusionCulling;

        UniversalAdditionalCameraData from = source.GetUniversalAdditionalCameraData();
        UniversalAdditionalCameraData to = cam.GetUniversalAdditionalCameraData();
        to.renderPostProcessing = from.renderPostProcessing;
        to.antialiasing = from.antialiasing;
        to.antialiasingQuality = from.antialiasingQuality;
        to.volumeLayerMask = from.volumeLayerMask;
        to.renderShadows = from.renderShadows;
        to.stopNaN = from.stopNaN;
        to.dithering = from.dithering;

        EditorUtility.SetDirty(cam);
        EditorUtility.SetDirty(to);
    }

    // 플레이어를 끄면 손전등도 같이 꺼지므로, 같은 자리 값으로 영상 카메라에 하나 복제한다.
    static void CopyFlashlight(Transform playerCam, Transform trailerCam)
    {
        if (trailerCam.Find(FlashlightName) != null) return;

        Transform source = playerCam.Find(FlashlightName);
        if (source == null)
        {
            Debug.LogWarning("[Trailer] 손전등을 찾지 못했습니다: " + FlashlightName);
            return;
        }

        GameObject copy = Object.Instantiate(source.gameObject, trailerCam, false);
        copy.name = FlashlightName;

        // 벤더 스크립트(F 키 토글)는 타입을 참조하지 않고 이름으로 찾아 끈다(CLAUDE.md §5.1).
        MonoBehaviour toggle = copy.GetComponent("Flashlight") as MonoBehaviour;
        if (toggle != null) toggle.enabled = false;
    }

    static void PlaceAnchors(Transform anchors)
    {
        foreach (Shot shot in Shots)
        {
            Transform anchor = anchors.Find(shot.Name);
            if (anchor == null || anchor.position != Vector3.zero) continue;

            anchor.SetPositionAndRotation(shot.Position, Quaternion.LookRotation(shot.LookAt - shot.Position, Vector3.up));
        }
    }

    // 손에 든 태블릿은 영상 카메라에 붙이고, 키 입력(Tab)으로 움직이지 않게 한다.
    static void BindTablet(Scene scene, Transform trailerCam)
    {
        GameObject hudTablet = FindRoot(scene, "HUD_Tablet");
        PlayerTablet tablet = hudTablet != null ? hudTablet.GetComponent<PlayerTablet>() : null;
        if (tablet == null)
        {
            Debug.LogWarning("[Trailer] HUD_Tablet의 PlayerTablet을 찾지 못했습니다.");
            return;
        }

        tablet.attachTo = trailerCam;
        tablet.readInput = false;
        EditorUtility.SetDirty(tablet);
        PrefabUtility.RecordPrefabInstancePropertyModifications(tablet);
    }

    static GameObject FindRoot(Scene scene, string name)
    {
        foreach (GameObject go in scene.GetRootGameObjects())
        {
            if (go.name == name) return go;
        }

        return null;
    }
}
#endif
