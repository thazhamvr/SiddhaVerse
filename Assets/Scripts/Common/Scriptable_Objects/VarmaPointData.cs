using UnityEngine;

[CreateAssetMenu(fileName = "New Varma Point", menuName = "Siddha/Varma Point Data")]
public class VarmaPointData : ScriptableObject
{
    public string pointName;
    public string location;

    [TextArea(3, 10)]
    public string description;

    public Sprite anatomyImage;

    public enum VarmamClassification { Patu, Totu }
    public VarmamClassification classification;

    [Header("Audio Guide")]
    public AudioClip descriptionAudio;

    // --- NEW TAMIL FIELDS (ADD BELOW EXISTING FIELDS) ---
    [Header("Tamil Content (Optional)")]
    public string pointNameTamil;
    [TextArea] public string locationTamil;
    [TextArea(4, 10)] public string descriptionTamil;
    public AudioClip descriptionAudioTamil;
}
