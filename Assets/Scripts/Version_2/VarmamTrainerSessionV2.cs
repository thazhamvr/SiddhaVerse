using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VarmamTrainerSessionV2 : MonoBehaviour
{
    [Serializable]
    public class PatuPointEntry
    {
        public VarmaPointData data;
        public GameObject marker3D; // Corresponding 3D sphere/pin inside Patu_Varmam
    }

    [Header("TV Monitor Panels")]
    public GameObject startPanel;
    public GameObject uiActivePanel;
    public GameObject patuPointsPanel;

    [Header("Paṭu Varmam (12 Points) Setup")]
    public GameObject patuMarkersParent; // The Patu_Varmam parent in Hierarchy
    public List<PatuPointEntry> patuPoints = new List<PatuPointEntry>();
    [Tooltip("If true, hides the other 11 points and shows ONLY the currently selected Varmam point on the body.")]
    public bool showOnlyActiveMarker = true;
    public float activeMarkerScale = 1.8f;
    public Color activeMarkerColor = new Color(1f, 0.85f, 0.1f, 1f);
    public Color inactiveMarkerColor = new Color(0.2f, 0.7f, 1f, 0.6f);

    [Header("TV Monitor — Paṭu Navigation UI")]
    public TextMeshProUGUI pointCounterText;    // e.g., "1/12"
    public TextMeshProUGUI activePointNameText; // Text inside Btn_Active_Varma_Point
    public TextMeshProUGUI switchLangBtnText;   // Text inside Btn_Language
    public TextMeshProUGUI audioBtnText;        // Text inside Btn_Audio

    [Header("TV Monitor — Scrollable Regional Anatomy & Signs")]
    public ScrollRect tvAnatomyScrollRect;
    public TextMeshProUGUI tvHeadingAnatomy;
    public TextMeshProUGUI tvBodyAnatomy;
    public TextMeshProUGUI tvHeadingManifestations;
    public TextMeshProUGUI tvBodyManifestations;
    public GameObject tvHeadingComplicationsObj;
    public TextMeshProUGUI tvHeadingComplications;
    public GameObject tvBodyComplicationsObj;
    public TextMeshProUGUI tvBodyComplications;

    [Header("Read-Only WorldSpace Display Board")]
    public GameObject worldSpaceBoardRoot;
    public TextMeshProUGUI boardTitleText;        // e.g., "1. Tilarta Varmam"
    public TextMeshProUGUI boardSubtitleText;     // Optional metadata line below title
    public TextMeshProUGUI boardDescriptionText;  // Description text
    public TextMeshProUGUI boardLocationText;     // Location text
    public TextMeshProUGUI boardAudioStatusText;  // Audio status label
    public Image boardAnatomyImage;               // Reference diagram image

    [Header("Connected Systems")]
    public AnatomyCutawayLayerController cutawayLayerController;
    public AudioSource narrationAudioSource;

    private bool isTamil = false;
    private int currentIndex = 0;
    private bool inPatuSession = false;

    void Awake()
    {
        // Auto-locate AudioSource on this GameObject if not assigned in Inspector
        if (narrationAudioSource == null)
        {
            narrationAudioSource = GetComponent<AudioSource>();
        }

        if (narrationAudioSource != null)
        {
            narrationAudioSource.playOnAwake = false;
            narrationAudioSource.spatialBlend = 0f; // 2D sound so headset hears it clearly at any distance
            narrationAudioSource.volume = 1f;
        }
    }

    void Start()
    {
        ApplyLanguageToAllUI();
        ShowStartPanel();
    }

    void Update()
    {
        // Reset audio button label automatically when narration finishes playing
        if (narrationAudioSource != null && !narrationAudioSource.isPlaying &&
            audioBtnText != null && (audioBtnText.text == "Stop Audio" || audioBtnText.text == "நிறுத்து"))
        {
            UpdateAudioLabels(false);
        }
    }

    // --- LANGUAGE SELECTION (Start_Panel & Patu_Points_Panel) ---
    public void SetLanguageEnglish()
    {
        isTamil = false;
        ApplyLanguageToAllUI();
    }

    public void SetLanguageTamil()
    {
        isTamil = true;
        ApplyLanguageToAllUI();
    }

    public void ToggleLanguage()
    {
        isTamil = !isTamil;
        ApplyLanguageToAllUI();
    }

    private void ApplyLanguageToAllUI()
    {
        LocalizedUIText[] allLocalizedTexts = FindObjectsOfType<LocalizedUIText>(true);
        foreach (LocalizedUIText item in allLocalizedTexts)
        {
            item.ApplyLanguage(isTamil);
        }

        if (switchLangBtnText != null)
        {
            switchLangBtnText.text = isTamil ? "English" : "தமிழ்";
        }

        if (inPatuSession && patuPoints.Count > 0)
        {
            ShowCurrentPatuPoint(restartAudio: false);
        }
    }

    // --- PANEL NAVIGATION ---
    public void ShowStartPanel()
    {
        inPatuSession = false;
        StopAudio();

        if (startPanel != null) startPanel.SetActive(true);
        if (uiActivePanel != null) uiActivePanel.SetActive(false);
        if (patuPointsPanel != null) patuPointsPanel.SetActive(false);
        if (worldSpaceBoardRoot != null) worldSpaceBoardRoot.SetActive(false);

        SetAllPatuMarkersActive(false);
    }

    public void OpenCategoryPanel()
    {
        inPatuSession = false;
        StopAudio();

        if (startPanel != null) startPanel.SetActive(false);
        if (uiActivePanel != null) uiActivePanel.SetActive(true);
        if (patuPointsPanel != null) patuPointsPanel.SetActive(false);
        if (worldSpaceBoardRoot != null) worldSpaceBoardRoot.SetActive(false);

        SetAllPatuMarkersActive(false);
    }

    public void OpenPatuVarmamPanel()
    {
        inPatuSession = true;
        currentIndex = 0;

        if (startPanel != null) startPanel.SetActive(false);
        if (uiActivePanel != null) uiActivePanel.SetActive(false);
        if (patuPointsPanel != null) patuPointsPanel.SetActive(true);
        if (worldSpaceBoardRoot != null) worldSpaceBoardRoot.SetActive(true);

        if (patuMarkersParent != null)
            patuMarkersParent.SetActive(true);

        if (patuPoints.Count > 0)
        {
            ShowCurrentPatuPoint(restartAudio: false);
        }
    }

    public void QuitApplication()
    {
        Application.Quit();
    }

    // --- 12-POINT NAVIGATION (Previous / Next / Active Point) ---
    public void NextPatuPoint()
    {
        if (patuPoints.Count == 0) return;
        currentIndex = (currentIndex + 1) % patuPoints.Count;
        ShowCurrentPatuPoint(restartAudio: true);
    }

    public void PreviousPatuPoint()
    {
        if (patuPoints.Count == 0) return;
        currentIndex = (currentIndex - 1 + patuPoints.Count) % patuPoints.Count;
        ShowCurrentPatuPoint(restartAudio: true);
    }

    public void FocusCurrentPoint()
    {
        if (patuPoints.Count == 0) return;
        ShowCurrentPatuPoint(restartAudio: false);
    }

    private void ShowCurrentPatuPoint(bool restartAudio)
    {
        PatuPointEntry entry = patuPoints[currentIndex];
        if (entry == null || entry.data == null) return;

        VarmaPointData data = entry.data;
        int displayNum = currentIndex + 1;

        string localizedName = (isTamil && !string.IsNullOrEmpty(data.pointNameTamil))
            ? data.pointNameTamil : data.pointName;

        string localizedSubtitle = (isTamil && !string.IsNullOrEmpty(data.subtitleTamil))
            ? data.subtitleTamil : data.subtitleEnglish;

        string localizedDesc = (isTamil && !string.IsNullOrEmpty(data.descriptionTamil))
            ? data.descriptionTamil : data.description;

        string localizedLoc = (isTamil && !string.IsNullOrEmpty(data.locationTamil))
            ? data.locationTamil : data.location;

        // 1. Update TV Monitor Counter & Active Varmam Button
        if (pointCounterText != null)
            pointCounterText.text = $"{displayNum}/{patuPoints.Count}";

        if (activePointNameText != null)
            activePointNameText.text = localizedName;

        // 2. Update Read-Only WorldSpace Display Board
        if (boardTitleText != null)
            boardTitleText.text = $"{displayNum}. {localizedName}";

        if (boardSubtitleText != null)
            boardSubtitleText.text = localizedSubtitle;

        if (boardDescriptionText != null)
            boardDescriptionText.text = localizedDesc;

        if (boardLocationText != null)
            boardLocationText.text = localizedLoc;

        if (boardAnatomyImage != null && data.anatomyImage != null)
            boardAnatomyImage.sprite = data.anatomyImage;

        // 3. Update TV Monitor — Scrollable Regional Anatomy & Signs
        if (tvHeadingAnatomy != null)
            tvHeadingAnatomy.text = isTamil ? "உடற்கூறியல்:" : "Regional Anatomy:";
        if (tvBodyAnatomy != null)
            tvBodyAnatomy.text = isTamil ? data.regionalAnatomyTamil : data.regionalAnatomyEnglish;

        if (tvHeadingManifestations != null)
            tvHeadingManifestations.text = isTamil ? "குறிகுணங்கள்:" : "Clinical Manifestations:";
        if (tvBodyManifestations != null)
            tvBodyManifestations.text = isTamil ? data.clinicalManifestationsTamil : data.clinicalManifestationsEnglish;

        // Auto-hide Complications heading & body when empty
        string complications = isTamil ? data.complicationsTamil : data.complicationsEnglish;
        bool hasComplications = !string.IsNullOrWhiteSpace(complications);

        if (tvHeadingComplicationsObj != null) tvHeadingComplicationsObj.SetActive(hasComplications);
        if (tvBodyComplicationsObj != null) tvBodyComplicationsObj.SetActive(hasComplications);
        if (hasComplications)
        {
            if (tvHeadingComplications != null)
                tvHeadingComplications.text = isTamil ? "பின்சிக்கல்கள்:" : "Complications:";
            if (tvBodyComplications != null)
                tvBodyComplications.text = complications;
        }

        // Reset ScrollRect back to the top when switching points
        if (tvAnatomyScrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            tvAnatomyScrollRect.verticalNormalizedPosition = 1f;
        }

        // 4. Ensure Patu_Varmam parent is active, then show/highlight ONLY the selected point
        if (patuMarkersParent != null && !patuMarkersParent.activeSelf)
            patuMarkersParent.SetActive(true);

        for (int i = 0; i < patuPoints.Count; i++)
        {
            GameObject marker = patuPoints[i].marker3D;
            if (marker == null) continue;

            bool isSelected = (i == currentIndex);

            if (showOnlyActiveMarker)
            {
                marker.SetActive(isSelected);
            }
            else
            {
                marker.SetActive(true);
            }

            marker.transform.localScale = isSelected
                ? Vector3.one * activeMarkerScale
                : Vector3.one;

            Renderer rend = marker.GetComponentInChildren<Renderer>(true);
            if (rend != null && rend.material != null)
            {
                Color targetColor = isSelected ? activeMarkerColor : inactiveMarkerColor;
                if (rend.material.HasProperty("_BaseColor"))
                    rend.material.SetColor("_BaseColor", targetColor);
                if (rend.material.HasProperty("_Color"))
                    rend.material.SetColor("_Color", targetColor);
                if (rend.material.HasProperty("_EmissionColor"))
                {
                    rend.material.EnableKeyword("_EMISSION");
                    rend.material.SetColor("_EmissionColor", targetColor * (isSelected ? 1.5f : 0.2f));
                }
            }
        }

        // 5. Center the Skin Cutaway Window onto the selected 3D marker
        if (cutawayLayerController != null && entry.marker3D != null)
        {
            cutawayLayerController.SetActiveVarmamTarget(entry.marker3D.transform);
        }

        // 6. Handle Audio Clip
        if (restartAudio)
        {
            StopAudio();
        }
    }

    // --- AUDIO CONTROLS ---
    public void ToggleAudio()
    {
        if (narrationAudioSource == null)
            narrationAudioSource = GetComponent<AudioSource>();

        if (narrationAudioSource == null)
        {
            Debug.LogWarning("[VarmamTrainerSessionV2] No AudioSource found on Center_Monitor!");
            return;
        }

        if (patuPoints.Count == 0) return;

        if (narrationAudioSource.isPlaying)
        {
            StopAudio();
            return;
        }

        VarmaPointData data = patuPoints[currentIndex].data;
        if (data == null) return;

        AudioClip clipToPlay = (isTamil && data.descriptionAudioTamil != null)
            ? data.descriptionAudioTamil
            : data.descriptionAudio;

        if (clipToPlay != null)
        {
            narrationAudioSource.spatialBlend = 0f;
            narrationAudioSource.volume = 1f;
            narrationAudioSource.clip = clipToPlay;
            narrationAudioSource.Play();
            UpdateAudioLabels(true);
        }
        else
        {
            Debug.LogWarning($"[VarmamTrainerSessionV2] No AudioClip assigned on {data.name}");
        }
    }

    private void StopAudio()
    {
        if (narrationAudioSource != null && narrationAudioSource.isPlaying)
        {
            narrationAudioSource.Stop();
        }
        UpdateAudioLabels(false);
    }

    private void UpdateAudioLabels(bool playing)
    {
        if (audioBtnText != null)
            audioBtnText.text = playing ? (isTamil ? "நிறுத்து" : "Stop Audio") : (isTamil ? "ஒலி" : "Audio");

        if (boardAudioStatusText != null)
            boardAudioStatusText.text = playing ? (isTamil ? "ஒலிக்கிறது..." : "Playing Audio...") : (isTamil ? "ஒலி வழிகாட்டி" : "Audio");
    }

    private void SetAllPatuMarkersActive(bool active)
    {
        if (patuMarkersParent != null)
            patuMarkersParent.SetActive(active);

        foreach (var entry in patuPoints)
        {
            if (entry != null && entry.marker3D != null)
            {
                entry.marker3D.SetActive(active);
                entry.marker3D.transform.localScale = Vector3.one;
            }
        }
    }
}