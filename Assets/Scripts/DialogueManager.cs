using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    private int[] fontSizes = { 42, 32 };
    [SerializeField] TextMeshProUGUI characterName;
    [SerializeField] TextMeshProUGUI characterText;

    void Awake()
    {
        int currFontSize = PlayerPrefs.GetInt("fontSize", fontSizes[0]);
        characterName.fontSize = currFontSize;
        characterText.fontSize = currFontSize - 10;
    }

    private void OnEnable()
    {
        TextSettingsManager.OnFontSizeChanged += OnFontSizeChanged;
    }

    private void OnDisable()
    {
        TextSettingsManager.OnFontSizeChanged -= OnFontSizeChanged;
    }

    void OnFontSizeChanged(int sizeNum)
    {
        int size = fontSizes[sizeNum];
        PlayerPrefs.SetInt("fontSize", size);
        characterName.fontSize = size;
        characterText.fontSize = size - 10;
    }
}
