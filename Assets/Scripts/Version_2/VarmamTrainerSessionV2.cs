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

    [Header("TV Monitor — Paṭu Navigation UI")]
    public TextMeshProUGUI pointCounterText;    // e.g., "1/12"
    public TextMeshProUGUI activePointNameText; // Text inside Btn_Active_Varma_Point
    public TextMeshProUGUI switchLangBtnText;   // Text inside Btn_Language
    public TextMeshProUGUI audioBtnText;        // Text inside Btn_Audio

    [Header("Read-Only WorldSpace Display Board")]
    public GameObject worldSpaceBoardRoot;
    public TextMeshProUGUI boardTitleText;        // e.g., "1. Tilarta Varmam"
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

    void Start()
    {
        ApplyLanguageToAllUI();
        ShowStartPanel();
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
        // 1. Update every LocalizedUIText across both TV Monitor and WorldSpace Canvas
        LocalizedUIText[] allLocalizedTexts = FindObjectsOfType<LocalizedUIText>(true);
        foreach (LocalizedUIText item in allLocalizedTexts)
        {
            item.ApplyLanguage(isTamil);
        }

        // 2. Update dynamic Switch Language button label if not using LocalizedUIText
        if (switchLangBtnText != null)
        {
            switchLangBtnText.text = isTamil ? "English" : "தமிழ்";
        }

        // 3. Refresh active Varmam point text & audio if currently inside Paṭu panel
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

        // Show all 12 Paṭu Varmam markers inside the 3D anatomy model
        SetAllPatuMarkersActive(true);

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

        // Resolve localized text with automatic fallback to English if Tamil field is empty
        string localizedName = (isTamil && !string.IsNullOrEmpty(data.pointNameTamil))
            ? data.pointNameTamil : data.pointName;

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

        if (boardDescriptionText != null)
            boardDescriptionText.text = localizedDesc;

        if (boardLocationText != null)
            boardLocationText.text = localizedLoc;

        if (boardAnatomyImage != null && data.anatomyImage != null)
            boardAnatomyImage.sprite = data.anatomyImage;

        // 3. Highlight active 3D marker (enlarge active marker slightly while keeping all 12 visible)
        for (int i = 0; i < patuPoints.Count; i++)
        {
            if (patuPoints[i].marker3D != null)
            {
                patuPoints[i].marker3D.SetActive(true);
                patuPoints[i].marker3D.transform.localScale = (i == currentIndex)
                    ? Vector3.one * 1.5f
                    : Vector3.one;
            }
        }

        // 4. Center the Skin Cutaway Window onto the selected 3D marker
        if (cutawayLayerController != null && entry.marker3D != null)
        {
            cutawayLayerController.SetActiveVarmamTarget(entry.marker3D.transform);
        }

        // 5. Handle Audio Clip
        if (restartAudio)
        {
            StopAudio();
        }
    }

    // --- AUDIO CONTROLS ---
    public void ToggleAudio()
    {
        if (narrationAudioSource == null || patuPoints.Count == 0) return;

        if (narrationAudioSource.isPlaying)
        {
            StopAudio();
            return;
        }

        VarmaPointData data = patuPoints[currentIndex].data;
        if (data == null) return;

        AudioClip clipToPlay = (isTamil && data.descriptionAudioTamil != null)
            ? data.descriptionAudioTamil : data.descriptionAudio;

        if (clipToPlay != null)
        {
            narrationAudioSource.clip = clipToPlay;
            narrationAudioSource.Play();
            UpdateAudioLabels(true);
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