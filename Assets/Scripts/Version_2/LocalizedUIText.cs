using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizedUIText : MonoBehaviour
{
    [TextArea(2, 6)] public string englishText;
    [TextArea(2, 6)] public string tamilText;

    private TextMeshProUGUI tmpText;

    void Awake()
    {
        tmpText = GetComponent<TextMeshProUGUI>();
    }

    public void ApplyLanguage(bool isTamil)
    {
        if (tmpText == null) tmpText = GetComponent<TextMeshProUGUI>();
        if (tmpText == null) return;

        if (isTamil && !string.IsNullOrEmpty(tamilText))
            tmpText.text = tamilText;
        else if (!string.IsNullOrEmpty(englishText))
            tmpText.text = englishText;
    }
}