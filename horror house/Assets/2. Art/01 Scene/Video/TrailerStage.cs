using UnityEngine;

/// <summary>
/// 홍보 영상용 Trailer 씬에서만 쓰는 실행 중 도우미. TrailerRig에 붙인다.
///
/// - CCTV 험·엠비언트처럼 씬에 GameTime이 없어도 자동 설치되는 소리를 음소거한다.
///   영상에 넣을 소리는 TrailerRig 아래의 AudioSource(Timeline)로만 낸다.
/// - 게임의 상호작용 외곽선을 끈다.
/// - 영상 카메라를 컷 앵커 자리로 옮긴다.
/// </summary>
[DisallowMultipleComponent]
public sealed class TrailerStage : MonoBehaviour
{
    [Tooltip("영상 카메라.")]
    public Camera trailerCamera;

    [Tooltip("컷 앵커들의 부모. 자식 순서가 컷 순서다.")]
    public Transform cutAnchors;

    [Tooltip("켜면 TrailerRig 밖의 소리를 모두 음소거한다.")]
    public bool muteOutsideAudio = true;

    // 소리를 내는 오브젝트가 실행 중에 생기므로 주기적으로 다시 훑는다.
    private const float MuteIntervalSeconds = 0.2f;

    private float _nextMute;
    private InteractionOutline _outline;

    /// <summary>지금 카메라가 놓인 컷 번호(0부터). 아직 옮긴 적이 없으면 -1.</summary>
    public int CurrentCut { get; private set; } = -1;

    private void LateUpdate()
    {
        // 영상 카메라가 CCTV 모니터를 보면 게임의 상호작용 외곽선이 그려지므로, 생기는 즉시 끈다.
        if (_outline == null)
        {
            _outline = FindAnyObjectByType<InteractionOutline>();
            if (_outline != null) _outline.enabled = false;
        }

        // CCTV 등이 조작 안내("[E] CCTV 보기")를 다시 만들 수 있어 매 프레임 확인해 끈다.
        DisableAll<InteractionHud>();
        DisableAll<PlayerInteractor>();

        if (!muteOutsideAudio || Time.unscaledTime < _nextMute) return;
        _nextMute = Time.unscaledTime + MuteIntervalSeconds;

        foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (!source.transform.IsChildOf(transform)) source.mute = true;
        }
    }

    private static void DisableAll<T>() where T : Behaviour
    {
        foreach (T found in FindObjectsByType<T>(FindObjectsSortMode.None))
        {
            if (found.enabled) found.enabled = false;
        }
    }

    /// <summary>영상 카메라를 그 컷 앵커의 위치·방향으로 옮긴다. 범위를 넘으면 처음으로 돈다.</summary>
    public void ShowCut(int index)
    {
        if (trailerCamera == null || cutAnchors == null || cutAnchors.childCount == 0) return;

        CurrentCut = ((index % cutAnchors.childCount) + cutAnchors.childCount) % cutAnchors.childCount;
        Transform anchor = cutAnchors.GetChild(CurrentCut);
        trailerCamera.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
        Debug.Log("[Trailer] 컷: " + anchor.name);
    }
}
