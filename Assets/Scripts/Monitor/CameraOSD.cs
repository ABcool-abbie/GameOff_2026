using TMPro;
using UnityEngine;

public class CameraOSD : MonoBehaviour
{
    #region SETTINGS
    [SerializeField] private MonitorManager monitorManager;
    [SerializeField] private TMP_Text camLabel;
    [SerializeField] private TMP_Text recLabel;
    [SerializeField] private string camFormat = "CAM {0:00}";
    [SerializeField] private float recBlink = 0.8f;
    #endregion

    #region STATE
    private float timer;
    private bool recOn = true;
    #endregion

    private void OnEnable()
    {
        if (monitorManager != null) monitorManager.ViewChanged += OnViewChanged;
        RefreshCam();
    }

    private void OnDisable()
    {
        if (monitorManager != null) monitorManager.ViewChanged -= OnViewChanged;
    }

    private void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (timer < recBlink) return;
        timer = 0f;
        recOn = !recOn;

        if (recLabel != null)
            recLabel.text = recOn
                ? "<color=#FF3333>●</color> REC"
                : "<color=#FF333300>●</color> REC";
    }

    private void OnViewChanged(int view) => RefreshCam();

    private void RefreshCam()
    {
        if (camLabel == null || monitorManager == null) return;
        int index = monitorManager.CurrentCameraIndex;
        camLabel.text = index >= 0 ? string.Format(camFormat, index + 1) : "";
    }
}
