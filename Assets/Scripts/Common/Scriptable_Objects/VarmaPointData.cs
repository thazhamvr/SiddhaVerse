using UnityEngine;

[CreateAssetMenu(fileName = "NewVarmaPoint", menuName = "SiddhaVerse/Varma Point Data")]
public class VarmaPointData : ScriptableObject
{
    [Header("1. Point Identity (WorldSpace Title & Subtitle)")]
    public string pointNameEnglish;
    public string pointNameTamil;

    [Tooltip("e.g., Paṭu Varmam • Single Point • Head • Cuḻimuṉai Nāṭi")]
    public string subtitleEnglish;
    public string subtitleTamil;

    [Header("2. WorldSpace Box 1 — Description & Avati")]
    [TextArea(4, 10)] public string descriptionEnglish;
    [TextArea(4, 10)] public string descriptionTamil;

    [Header("3. WorldSpace Box 2 — Location & Management")]
    [TextArea(4, 10)] public string locationEnglish;
    [TextArea(4, 10)] public string locationTamil;

    [Header("4. TV Monitor — Regional Anatomy & Signs (Scrollable)")]
    [TextArea(3, 8)] public string regionalAnatomyEnglish;
    [TextArea(3, 8)] public string regionalAnatomyTamil;

    [TextArea(3, 8)] public string clinicalManifestationsEnglish;
    [TextArea(3, 8)] public string clinicalManifestationsTamil;

    [Tooltip("Leave empty for points without complications — UI hides automatically.")]
    [TextArea(2, 6)] public string complicationsEnglish;
    [TextArea(2, 6)] public string complicationsTamil;

    [Header("5. Visual & Audio Assets")]
    public Sprite anatomyReferenceSprite;
    public AudioClip audioEnglish;
    public AudioClip audioTamil;

    // Backward-compatibility aliases for existing managers
    public string pointName => pointNameEnglish;
    public string location => locationEnglish;
    public string description => descriptionEnglish;
    public Sprite anatomyImage => anatomyReferenceSprite;
    public AudioClip descriptionAudio => audioEnglish;
    public AudioClip descriptionAudioTamil => audioTamil;
}