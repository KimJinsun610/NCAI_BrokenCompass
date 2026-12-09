using NightDuty;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 엔딩을 한 번이라도 본 기록(PlayerPrefs). 엔딩 크레딧(<c>EndingCredits</c>)이 뜰 때 남기고, 메인 화면 「For Player...」 버튼이 읽는다.
/// </summary>
public static class EndingRecord
{
    /// <summary>저장 키.</summary>
    public const string Key = "nightduty.endingSeen";

    /// <summary>엔딩을 한 번이라도 봤는지.</summary>
    public static bool Seen
    {
        get { return PlayerPrefs.GetInt(Key, 0) == 1; }
    }

    /// <summary>엔딩을 봤다고 남긴다.</summary>
    public static void MarkSeen()
    {
        if (Seen) return;
        PlayerPrefs.SetInt(Key, 1);
        PlayerPrefs.Save();
    }
}

/// <summary>
/// 메인 화면(HUD_Main) 왼쪽 아래 「Thanks for...」 위의 「For Player...」(한국어 「플레이해주신 분들께...」) 버튼.
/// <list type="bullet">
/// <item><b>엔딩을 한 번이라도 본 뒤에만</b> 보인다(<see cref="EndingRecord"/>). 보이기 전에는 누를 수도 없다.</item>
/// <item>누르면 엔딩 크레딧의 서류 이미지(<c>Resources/Ending/note_paper</c>)가 반투명 검은 화면 위에 뜨고, 그 위에 편지가 적힌다(<c>BodyText</c>, 제목 없음). 맨 아래 설문 링크 둘(<see cref="SurveyKo"/> · <see cref="SurveyEn"/>)은 눌러서 열린다.</item>
/// <item>close · Esc로 닫는다. 글은 <c>BodyText</c>의 한국어 원문을 고치면 되고, 영어는 번역표(<c>note.p1~p6</c> · <c>note.sign</c> · <c>note.linkKo</c> · <c>note.linkEn</c>)에 있다.</item>
/// </list>
/// 프리팹·씬은 고치지 않는다 — 이름이 「HUD_Main」으로 시작하는 루트에 스스로 붙는다(<see cref="MainMenuCredits"/>와 같은 방식).
/// </summary>
[DisallowMultipleComponent]
public sealed class MainMenuPlayerNote : MonoBehaviour
{
    private const string HudPrefix = "HUD_Main";
    private const string QuitButtonName = "Btn_Quit";
    private const string PaperPath = "Ending/note_paper";

    /// <summary>버튼 글자(영어 원문 — 한국어는 <see cref="GameLanguage"/>가 바꾼다).</summary>
    public const string ButtonLabel = "For Player...";

    /// <summary>한국어 피드백 설문 주소.</summary>
    public const string SurveyKo = "https://forms.gle/14Zj68v6bqkL1p8D9";

    /// <summary>영문 피드백 설문 주소.</summary>
    public const string SurveyEn = "https://forms.gle/CFH87sgQcDCihYvt8";

    private const string LinkColor = "#1F4E9C";

    /// <summary>닫기 버튼 글자.</summary>
    public const string CloseLabel = "close";

    /// <summary>팝업 바탕의 불투명도(0~1).</summary>
    public const float DimAlpha = 0.85f;

    private const float ButtonBottom = 84f;    // 「Thanks for...」(36) 바로 위 — 간격 48
    private const float PaperHeight = 980f;    // 서류가 화면(1080)에서 차지하는 높이
    private static readonly Color PaperTextColor = new Color(0.16f, 0.16f, 0.16f, 1f);

    private Button _quit;
    private TMP_Text _quitLabel;
    private CanvasGroup _quitGroup;
    private Button _button;
    private CanvasGroup _group;
    private TMP_FontAsset _font;
    private GameObject _popup;
    private bool _released;

    // ── 자동 설치 ─────────────────────────────────────────────

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Install()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InstallForFirstScene()
    {
        EnsureFor(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureFor(scene);
    }

    private static void EnsureFor(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded) return;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (!root.name.StartsWith(HudPrefix)) continue;
            if (root.GetComponent<MainMenuPlayerNote>() != null) continue;
            root.AddComponent<MainMenuPlayerNote>().Build();
        }
    }

    // ── 버튼 ─────────────────────────────────────────────────

    private void Build()
    {
        _quit = FindButton(QuitButtonName);
        if (_quit == null)
        {
            Debug.LogWarning("[MainMenuPlayerNote] 메인 화면에서 Btn_Quit을 찾지 못했습니다 — 버튼을 붙이지 않습니다.");
            return;
        }

        _quitLabel = _quit.GetComponentInChildren<TMP_Text>(true);
        _quitGroup = _quit.GetComponent<CanvasGroup>();
        _font = MainMenuCredits.PickFont(_quitLabel);

        _button = MakeButton((RectTransform)transform, "Btn_PlayerNote", ButtonLabel, 30f,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(48f, ButtonBottom), new Vector2(460f, 56f),
            TextAlignmentOptions.MidlineLeft, Open);
        _group = _button.gameObject.GetComponent<CanvasGroup>();
        _released = _quit.interactable;
        RefreshLabel();
        GameLanguage.Changed += RefreshLabel;
    }

    private void RefreshLabel()
    {
        if (_button == null) return;
        TMP_Text label = _button.GetComponentInChildren<TMP_Text>(true);
        if (label == null) return;
        string text = GameLanguage.Localize(ButtonLabel);
        label.text = text;
        GameLanguage.FitFont(label, text);

        // 언어가 바뀌면 서류 글도 다시 써야 하므로 다음에 열 때 새로 세운다.
        if (_popup != null)
        {
            Destroy(_popup);
            _popup = null;
        }
    }

    private void OnDestroy()
    {
        GameLanguage.Changed -= RefreshLabel;
    }

    private Button FindButton(string buttonName)
    {
        foreach (Button b in GetComponentsInChildren<Button>(true))
        {
            if (b.name == buttonName) return b;
        }

        return null;
    }

    private void LateUpdate()
    {
        if (_button == null || _quit == null) return;

        // QUIT 글자가 나타나는 박자 · 다른 화면(OPTIONS)이 QUIT을 감출 때(CanvasGroup) 같이 감춘다. 엔딩을 보기 전에는 아예 안 보인다.
        float a = _quitLabel != null ? _quitLabel.alpha : 1f;
        if (_quitGroup != null) a *= _quitGroup.alpha;
        bool seen = EndingRecord.Seen;
        _group.alpha = seen ? a : 0f;
        _group.blocksRaycasts = seen;

        if (!_released && _quit.interactable) _released = true;
        _button.interactable = seen && _released;

        if (_popup != null && _popup.activeSelf && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    // ── 팝업 ─────────────────────────────────────────────────

    /// <summary>팝업을 연다(처음이면 세운다).</summary>
    public void Open()
    {
        if (!EndingRecord.Seen) return;
        if (_popup == null) _popup = BuildPopup();
        _popup.SetActive(true);
        if (UnityEngine.EventSystems.EventSystem.current != null) UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
    }

    /// <summary>팝업을 닫는다.</summary>
    public void Close()
    {
        if (_popup != null) _popup.SetActive(false);
        if (UnityEngine.EventSystems.EventSystem.current != null) UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
    }

    private GameObject BuildPopup()
    {
        // 이름이 「HUD_Main」으로 시작하면 메인 화면 자동 설치에 걸리므로 다르게 짓는다.
        GameObject go = new GameObject("MainMenuPlayerNotePopup", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform root = (RectTransform)go.transform;

        GameObject dim = new GameObject("Dim", typeof(RectTransform), typeof(Image));
        dim.transform.SetParent(root, false);
        Stretch((RectTransform)dim.transform);
        Image dimImage = dim.GetComponent<Image>();
        dimImage.color = new Color(0f, 0f, 0f, DimAlpha);
        dimImage.raycastTarget = true;

        // 서류 — 엔딩 크레딧의 종이.
        Sprite paper = Resources.Load<Sprite>(PaperPath);
        float paperHeight = PaperHeight;
        float paperWidth = paper != null ? paperHeight * CompanyLogos.Aspect(paper) : 900f;
        RectTransform paperRt = NewRect(root, "Paper", new Vector2(paperWidth, paperHeight), Vector2.zero);
        if (paper != null)
        {
            Image img = paperRt.gameObject.AddComponent<Image>();
            img.sprite = paper;
            img.preserveAspect = true;
            img.raycastTarget = false;
        }
        else
        {
            Debug.LogWarning("[MainMenuPlayerNote] 서류 이미지를 찾지 못했습니다: Resources/" + PaperPath);
        }

        // 제목 · 본문(종이 위, 어두운 글자).
        TMP_Text body = MakeText(paperRt, "Body", BodyText(), 26f, TextAlignmentOptions.TopLeft);
        body.color = PaperTextColor;
        body.textWrappingMode = TextWrappingModes.Normal;
        body.enableAutoSizing = true;   // 내용이 길어 종이 안에 맞춘다
        body.fontSizeMax = 26f;
        body.fontSizeMin = 14f;
        body.raycastTarget = true;      // 링크 클릭을 받는다
        GameLanguage.FitFont(body, body.text);
        body.gameObject.AddComponent<LinkClick>().Text = body;
        RectTransform bodyRt = body.rectTransform;
        bodyRt.anchorMin = new Vector2(0.5f, 1f);
        bodyRt.anchorMax = new Vector2(0.5f, 1f);
        bodyRt.pivot = new Vector2(0.5f, 1f);
        bodyRt.anchoredPosition = new Vector2(0f, -110f);
        bodyRt.sizeDelta = new Vector2(paperWidth * 0.82f, paperHeight - 180f);

        // 오른쪽 아래 close.
        MakeButton(root, "Btn_Close", CloseLabel, 36f,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-64f, 48f), new Vector2(260f, 64f),
            TextAlignmentOptions.MidlineRight, Close);

        return go;
    }

    /// <summary>서류 본문 — 문단마다 번역 키가 있다(note.p1 …). 맨 아래에 서명과 설문 링크 둘.</summary>
    private static string BodyText()
    {
        string[] paragraphs =
        {
            Loc.T("note.p1", "플레이어 여러분께,"),
            Loc.T("note.p2", "먼저 Instruction을 플레이해 주셔서 진심으로 감사드립니다."),
            Loc.T("note.p3", "Instruction은 NCAI의 지원을 받아 VARCO 3D, VARCO Sound를 활용하여 개발한 게임으로, 소규모 개발팀 Team Broken Compass가 함께 고민하고 노력하며 만들어 나가고 있는 프로젝트입니다."),
            Loc.T("note.p4", "아직 부족한 부분이 있을 수 있지만, 이번 데모를 통해 보내주시는 여러분의 관심과 의견은 게임을 더욱 발전시켜 나가는 데 큰 도움이 될 것입니다. 여러분께서 경험하신 모든 순간과 남겨주시는 피드백을 소중히 여기며, 이를 바탕으로 더 나은 게임을 만들어 나가겠습니다."),
            Loc.T("note.p5", "이번 데모가 끝이 아닌, 앞으로 선보일 정식 버전의 시작이 되기를 바랍니다. 정식 버전에서 더욱 발전된 모습으로 다시 찾아뵙겠습니다."),
            Loc.T("note.p6", "플레이해 주셔서 다시 한번 감사드립니다."),
        };

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < paragraphs.Length; i++)
        {
            sb.Append(paragraphs[i]).Append("\n\n");
        }

        sb.Append("<align=\"right\">").Append(Loc.T("note.sign", "Team Broken Compass 올림")).Append("</align>\n\n");
        sb.Append(Link(SurveyKo, Loc.T("note.linkKo", "한글 피드백 설문 링크"))).Append('\n');
        sb.Append(Link(SurveyEn, Loc.T("note.linkEn", "영문 피드백 설문 링크")));
        return sb.ToString();
    }

    private static string Link(string url, string label)
    {
        return "<link=\"" + url + "\"><color=" + LinkColor + "><u>" + label + "</u></color></link>";
    }

    /// <summary>본문 안 링크를 누르면 그 주소를 연다(http·https만).</summary>
    private sealed class LinkClick : MonoBehaviour, UnityEngine.EventSystems.IPointerClickHandler
    {
        public TMP_Text Text;

        public void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (Text == null) return;
            int index = TMP_TextUtilities.FindIntersectingLink(Text, eventData.position, eventData.pressEventCamera);
            if (index < 0) return;
            string url = Text.textInfo.linkInfo[index].GetLinkID();
            if (url.StartsWith("https://") || url.StartsWith("http://")) Application.OpenURL(url);
        }
    }

    // ── 부품 ─────────────────────────────────────────────────

    private static RectTransform NewRect(Transform parent, string name, Vector2 size, Vector2 position)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        return rt;
    }

    private Button MakeButton(RectTransform parent, string objectName, string text, float fontSize,
        Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size, TextAlignmentOptions align, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasGroup));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;

        TMP_Text label = MakeText(rt, "Text", text, fontSize, align);
        Stretch(label.rectTransform);
        label.raycastTarget = true;

        Button button = go.AddComponent<Button>();
        button.targetGraphic = label;
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(1f, 1f, 1f, 0.65f);
        colors.highlightedColor = Color.white;
        colors.selectedColor = new Color(1f, 1f, 1f, 0.65f);
        colors.pressedColor = new Color(1f, 1f, 1f, 0.8f);
        colors.disabledColor = new Color(1f, 1f, 1f, 0.3f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.1f;
        button.colors = colors;
        button.onClick.AddListener(onClick);
        return button;
    }

    private TMP_Text MakeText(RectTransform parent, string objectName, string text, float fontSize, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        if (_font != null) t.font = _font;
        t.text = text;
        t.fontSize = fontSize;
        t.alignment = align;
        t.color = Color.white;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.raycastTarget = false;
        return t;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
