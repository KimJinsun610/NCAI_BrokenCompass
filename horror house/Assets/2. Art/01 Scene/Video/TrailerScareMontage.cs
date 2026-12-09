using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>샷 하나: 어떤 인물을 어디에 세우고 카메라를 어디서 어디로 향하게 할지.</summary>
[Serializable]
public class ScareShot
{
    public string name;
    [Tooltip("Resources/StandIns 안의 인물 ID. 비우면 인물 없이 배경만.")]
    public string figure;
    public Vector3 figurePos;
    [Tooltip("인물이 바라보는 방향(도). 0 = +Z, 90 = +X, 180 = -Z, 270 = -X")]
    public float figureYaw;
    public float figureScale = 1f;
    public Vector3 camPos;
    public Vector3 lookAt;
    public float fov = 50f;
    public float seconds = 0.25f;
    [Tooltip("카메라를 옆으로 기울이는 각도(도).")]
    public float roll;
    [Tooltip("손떨림 세기(도). 0이면 흔들리지 않는다.")]
    public float shake;
    [Tooltip("컷이 바뀔 때 화면을 번쩍이게 할지.")]
    public bool flash = true;
}

[Serializable]
public class ScareShotList
{
    public ScareShot[] shots = new ScareShot[0];
}

/// <summary>
/// 홍보 영상 마지막 2초용 「무서운 장면 몰아치기」. Trailer 씬이 열리면 스스로 설치된다(씬 파일은 고치지 않는다).
///
/// - 샷 목록은 같은 폴더의 <c>ScareShots.json</c>. 고치면 재컴파일 없이 <see cref="Reload"/>(메뉴)로 다시 읽는다.
/// - 플레이 중 F9 = 재생, 메뉴 「Tools/Video/Scare Montage」 = 재생 · 다음 샷 미리보기 · 다시 읽기.
/// - 샷 시간은 누적 목표 시각으로 맞춰 프레임이 흔들려도 전체가 밀리지 않는다.
/// </summary>
[DisallowMultipleComponent]
public sealed class TrailerScareMontage : MonoBehaviour
{
    public const string SceneName = "Trailer";
    public const string ShotsFileName = "ScareShots.json";
    private const float FlashFadeSeconds = 0.07f;

    public KeyCode playKey = KeyCode.F9;

    private static TrailerScareMontage s_active;

    private TrailerStage _stage;
    private Camera _cam;
    private Camera _viewmodelCam;
    private ScareShotList _list = new ScareShotList();
    private GameObject _figure;
    private Image _flash;
    private Image _black;
    private Coroutine _run;
    private int _preview = -1;
    private Vector3 _basePos;
    private Quaternion _baseRot = Quaternion.identity;
    private float _shake;

    /// <summary>재생 중인가.</summary>
    public bool IsPlaying
    {
        get { return _run != null; }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        s_active = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        if (SceneManager.GetActiveScene().name != SceneName) return;
        if (FindAnyObjectByType<TrailerScareMontage>() != null) return;
        new GameObject("ScareMontage (auto)").AddComponent<TrailerScareMontage>();
    }

    // ───────────────── 메뉴에서 부르는 진입점 ─────────────────

    public static void PlayActive()
    {
        if (s_active != null) s_active.Play();
        else Debug.LogWarning("[Scare] Trailer 씬을 플레이한 상태에서 실행하세요.");
    }

    public static void PreviewNextActive()
    {
        if (s_active != null) s_active.PreviewNext();
        else Debug.LogWarning("[Scare] Trailer 씬을 플레이한 상태에서 실행하세요.");
    }

    public static void PreviewSameActive()
    {
        if (s_active != null) s_active.PreviewSame();
        else Debug.LogWarning("[Scare] Trailer 씬을 플레이한 상태에서 실행하세요.");
    }

    public static void ReloadActive()
    {
        if (s_active != null) s_active.Reload();
        else Debug.LogWarning("[Scare] Trailer 씬을 플레이한 상태에서 실행하세요.");
    }

    // ───────────────── 생명 주기 ─────────────────

    private void Awake()
    {
        s_active = this;
    }

    private void OnDestroy()
    {
        if (s_active == this) s_active = null;
        ClearFigure();
    }

    private void Start()
    {
        _stage = FindAnyObjectByType<TrailerStage>();
        if (_stage == null || _stage.trailerCamera == null)
        {
            Debug.LogWarning("[Scare] TrailerStage의 영상 카메라를 찾지 못했습니다.");
            enabled = false;
            return;
        }

        _cam = _stage.trailerCamera;
        BuildOverlay();
        Reload();
    }

    private void Update()
    {
        if (Input.GetKeyDown(playKey)) Play();

        if (_flash != null && _flash.color.a > 0f)
        {
            Color c = _flash.color;
            c.a = Mathf.MoveTowards(c.a, 0f, Time.unscaledDeltaTime / FlashFadeSeconds);
            _flash.color = c;
        }
    }

    private void LateUpdate()
    {
        if (_cam == null || _shake <= 0f) return;

        // 샷의 기준 자세 위에 매 프레임 작은 떨림을 얹는다.
        Quaternion jitter = Quaternion.Euler(UnityEngine.Random.insideUnitSphere * _shake);
        _cam.transform.SetPositionAndRotation(_basePos, _baseRot * jitter);
    }

    // ───────────────── 샷 목록 ─────────────────

    /// <summary>ScareShots.json을 다시 읽는다(에디터에서만 파일을 찾는다).</summary>
    public void Reload()
    {
        _list = new ScareShotList();
#if UNITY_EDITOR
        string[] found = Directory.GetFiles(Application.dataPath, ShotsFileName, SearchOption.AllDirectories);
        if (found.Length == 0)
        {
            Debug.LogWarning("[Scare] " + ShotsFileName + "을 찾지 못했습니다.");
            return;
        }

        try
        {
            ScareShotList parsed = JsonUtility.FromJson<ScareShotList>(File.ReadAllText(found[0]));
            if (parsed != null && parsed.shots != null) _list = parsed;
        }
        catch (Exception e)
        {
            Debug.LogError("[Scare] 샷 목록을 읽지 못했습니다: " + e.Message);
            return;
        }
#endif
        Debug.Log("[Scare] 샷 " + _list.shots.Length + "개, 합계 " + TotalSeconds().ToString("0.00") + "초");
    }

    private float TotalSeconds()
    {
        float t = 0f;
        foreach (ScareShot s in _list.shots) t += s.seconds;
        return t;
    }

    // ───────────────── 재생 · 미리보기 ─────────────────

    public void Play()
    {
        if (_cam == null) return;
        if (_run != null) StopCoroutine(_run);
        Reload();
        _run = StartCoroutine(Run());
    }

    public void PreviewNext()
    {
        ShowPreview(_preview + 1);
    }

    /// <summary>JSON을 다시 읽고 방금 본 샷을 그대로 다시 보여 준다(좌표를 고친 뒤 확인용).</summary>
    public void PreviewSame()
    {
        ShowPreview(Mathf.Max(0, _preview));
    }

    private void ShowPreview(int index)
    {
        if (_run != null)
        {
            StopCoroutine(_run);
            _run = null;
        }

        Reload();
        if (_list.shots.Length == 0) return;
        _preview = index % _list.shots.Length;
        SetBlack(false);
        ShowShot(_list.shots[_preview], false);
        Debug.Log("[Scare] 미리보기 " + (_preview + 1) + "/" + _list.shots.Length + ": " + _list.shots[_preview].name);
    }

    private IEnumerator Run()
    {
        SetBlack(false);
        float start = Time.unscaledTime;
        float target = start;

        for (int i = 0; i < _list.shots.Length; i++)
        {
            ScareShot shot = _list.shots[i];
            ShowShot(shot, shot.flash);
            target += shot.seconds;
            while (Time.unscaledTime < target) yield return null;
        }

        // 끝나면 검은 화면에서 멈춘다(영상은 여기서 자르면 된다).
        ClearFigure();
        _shake = 0f;
        SetBlack(true);
        Debug.Log("[Scare] 끝: " + (Time.unscaledTime - start).ToString("0.000") + "초 걸림(목표 " + TotalSeconds().ToString("0.00") + "초)");
        _run = null;
    }

    private void ShowShot(ScareShot shot, bool flash)
    {
        ClearFigure();

        if (!string.IsNullOrEmpty(shot.figure))
        {
            _figure = StandInFactory.Create(shot.figure, shot.figurePos, Quaternion.Euler(0f, shot.figureYaw, 0f), string.Empty);
            if (_figure != null && !Mathf.Approximately(shot.figureScale, 1f)) _figure.transform.localScale *= shot.figureScale;
        }

        Vector3 dir = shot.lookAt - shot.camPos;
        Quaternion rot = dir.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(dir.normalized, Vector3.up) : Quaternion.identity;
        rot *= Quaternion.AngleAxis(shot.roll, Vector3.forward);

        _basePos = shot.camPos;
        _baseRot = rot;
        _shake = shot.shake;
        _cam.transform.SetPositionAndRotation(_basePos, _baseRot);
        _cam.fieldOfView = shot.fov;

        // 손에 든 태블릿을 그리는 오버레이 카메라도 화각을 맞춘다.
        if (_viewmodelCam == null)
        {
            Transform t = _cam.transform.Find("ViewmodelCamera");
            if (t != null) _viewmodelCam = t.GetComponent<Camera>();
        }

        if (_viewmodelCam != null) _viewmodelCam.fieldOfView = shot.fov;

        if (flash && _flash != null) _flash.color = new Color(1f, 1f, 1f, 0.55f);
    }

    private void ClearFigure()
    {
        if (_figure != null) Destroy(_figure);
        _figure = null;
    }

    // ───────────────── 화면 덮개(번쩍임 · 암전) ─────────────────

    private void BuildOverlay()
    {
        GameObject canvasGo = new GameObject("ScareOverlay");
        canvasGo.transform.SetParent(transform, false);
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;

        _flash = MakeFullscreenImage(canvasGo.transform, "Flash", new Color(1f, 1f, 1f, 0f));
        _black = MakeFullscreenImage(canvasGo.transform, "Black", new Color(0f, 0f, 0f, 0f));
    }

    private static Image MakeFullscreenImage(Transform parent, string name, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image image = go.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        RectTransform rt = image.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return image;
    }

    private void SetBlack(bool on)
    {
        if (_black != null) _black.color = new Color(0f, 0f, 0f, on ? 1f : 0f);
    }
}
