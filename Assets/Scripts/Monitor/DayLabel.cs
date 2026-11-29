using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class DayLabel : MonoBehaviour
{
    #region SETTINGS
    [SerializeField] private string format = "DAY 0{0}";
    #endregion

    private void Start()
    {
        TMP_Text label = GetComponent<TMP_Text>();

        int day = 0;
        if (SaveDataContainer.Instance != null && SaveDataContainer.Instance.CurrentData != null)
            day = SaveDataContainer.Instance.CurrentData.day;

        label.text = string.Format(format, day + 1); 
    }
}
