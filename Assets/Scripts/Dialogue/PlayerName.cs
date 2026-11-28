using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerName : MonoBehaviour
{
    #region SETTINGS
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_InputField input;
    [SerializeField] private Button confirmButton;
    [SerializeField] private string defaultName = "You";
    #endregion

    #region STATE
    private bool confirmed;
    #endregion

    #region UNITY
    private void Awake()
    {
        if (confirmButton != null) confirmButton.onClick.AddListener(Confirm);
        if (input != null) input.onSubmit.AddListener(_ => Confirm()); 
        if (panel != null) panel.SetActive(false);
    }
    #endregion

    public IEnumerator Ask()
    {
        confirmed = false;
        panel.SetActive(true);
        input.text = "";
        input.ActivateInputField(); 

        yield return new WaitUntil(() => confirmed);

        panel.SetActive(false);
    }

    private void Confirm()
    {
        if (confirmed) return;

        string name = input.text.Trim();
        if (string.IsNullOrEmpty(name)) name = defaultName;

        SaveData data = SaveDataContainer.Instance.CurrentData;
        if (data != null)
        {
            data.playerName = name;
            SaveDataContainer.Instance.SaveCurrentData();
        }
        confirmed = true;
    }
}
