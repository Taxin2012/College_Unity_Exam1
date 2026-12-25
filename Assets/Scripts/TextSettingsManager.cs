using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections;

public class TextSettingsManager : MonoBehaviour
{
    private int numSelectedFontSize = -1;
    public static event Action<int> OnFontSizeChanged;
    [SerializeField] private Button[] fontButtons;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button applyButton;
    [SerializeField] private CanvasGroup settingsPanelCanvasGroup;
    [SerializeField] private AudioSource clickSound;

    private void Awake()
    {
        for (int i = 0; i < fontButtons.Length; i++)
            AddListenerToButton(fontButtons[i], i);

        settingsButton.onClick.AddListener(() => OnSettingsButtonPressed());
        applyButton.onClick.AddListener(() => OnApplyButtonPressed());
    }

    void AddListenerToButton(Button btn, int index)
    {
        btn.onClick.AddListener(() => {
            numSelectedFontSize = index;
        });
    }

    void OnApplyButtonPressed()
    {
       clickSound.Play();
       //settingsPanel.SetActive(false);
       FadePanelOut();

        if (numSelectedFontSize == -1) return;
        OnFontSizeChanged.Invoke(numSelectedFontSize);
        numSelectedFontSize = -1;
    }

    void OnSettingsButtonPressed()
    {
        clickSound.Play();
        //settingsPanel.SetActive(true);
        FadePanelIn();
    }

    public void FadePanelOut()
    {
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(0f, false));
    }

    public void FadePanelIn()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(1f, true));
    }

    private IEnumerator FadeRoutine(float targetAlpha, bool isAppearing)
    {
        if (!isAppearing)
        {
            settingsPanelCanvasGroup.interactable = false;
            settingsPanelCanvasGroup.blocksRaycasts = false;
        }

        float startAlpha = settingsPanelCanvasGroup.alpha;
        float time = 0f;

        while (time < .2f)
        {
            time += Time.deltaTime;
            settingsPanelCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / .2f);
            yield return null;
        }

        settingsPanelCanvasGroup.alpha = targetAlpha;

        if (isAppearing)
        {
            settingsPanelCanvasGroup.interactable = true;
            settingsPanelCanvasGroup.blocksRaycasts = true;
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
