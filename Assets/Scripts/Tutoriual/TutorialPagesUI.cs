using UnityEngine;
using System;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TutorialPagesUI : MonoBehaviour
{
    [Serializable]
    public struct Page
    {
        public Sprite image;
        [TextArea(2, 4)] public string text;
    }

    #region SETTINGS
    [SerializeField] private Page[] pages;

    [Header("UI")]
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text text;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text pageText;
    #endregion

    #region STATE
    private int index;
    #endregion

    private void Awake()
    {
        if (prevButton != null) prevButton.onClick.AddListener(Prev);
        if (nextButton != null) nextButton.onClick.AddListener(Next);
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Update()
    {
        if (!BookToggle.IsOpen) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current.dKey.wasPressedThisFrame) Next();
        if (Keyboard.current.aKey.wasPressedThisFrame) Prev();
    }

    public void Next()
    {
        if (pages == null || pages.Length == 0) return;
        index = (index + 1) % pages.Length;
        Refresh();
    }

    public void Prev()
    {
        if (pages == null || pages.Length == 0) return;
        index = (index - 1 + pages.Length) % pages.Length;
        Refresh();
    }

    private void Refresh()
    {
        int total = pages != null ? pages.Length : 0;
        if (total == 0) return;

        index = Mathf.Clamp(index, 0, total - 1);
        Page page = pages[index];

        if (image != null)
        {
            image.sprite = page.image;
            image.enabled = page.image != null;
        }
        if (text != null) text.text = page.text;
        if (pageText != null) pageText.text = (index + 1) + "/" + total;

        bool many = total > 1;
        if (prevButton != null) prevButton.gameObject.SetActive(many);
        if (nextButton != null) nextButton.gameObject.SetActive(many);
    }
}