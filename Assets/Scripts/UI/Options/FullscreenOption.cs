using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FullscreenOption : MonoBehaviour
{
    #region SETTINGS
    [SerializeField] private Button prevBtn;
    [SerializeField] private Button nextBtn;
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private string onText = "ON";
    [SerializeField] private string offText = "OFF";

    [SerializeField] private int windowWidth = 1280;
    [SerializeField] private int windowHeight = 720;
    #endregion

    #region STATE
    private bool isFullscreen;
    #endregion

    private void Awake()
    {
        if(prevBtn != null)
        {
            prevBtn.onClick.AddListener(Toggle);
        }

        if (nextBtn != null)
        {
            nextBtn.onClick.AddListener(Toggle);
        }
    }

    private void OnEnable()
    {
        isFullscreen = Screen.fullScreen;
        ShowValue(isFullscreen);
    }

    #region OPTION

    public void Toggle()
    {
        isFullscreen = !isFullscreen;

        if (isFullscreen)
            Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
        else
            Screen.SetResolution(windowWidth, windowHeight, FullScreenMode.Windowed);

        ShowValue(isFullscreen);
    }

    private void ShowValue(bool on)
    {
        if (valueText == null) return;
        valueText.text = on ? onText : offText;
    }
    #endregion
}
