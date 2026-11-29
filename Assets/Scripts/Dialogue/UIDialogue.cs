using System;
using System.Collections;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIDialogue : MonoBehaviour, IPointerClickHandler
{
    const float FADE_DURATION = 0.2f;

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] RectTransform container;
    [SerializeField] TextMeshProUGUI txtSpeaker;
    [SerializeField] TextMeshProUGUI txtMessage;
    [SerializeField] Image imageCharacter;
    [SerializeField] Sprite[] characterImages;

    [SerializeField] bool isDebugDay;
    [SerializeField] int debugDay;

    [SerializeField] DialogConfig dialogCoffee;
    [SerializeField] PlayerName nameInput; //BBR


    DialogConfig _config;
    private TweenerCore<string, string, StringOptions> _curTween;
    private bool _isContinue;
    private bool _hasDialogue;

    [SerializeField] RectTransform rectTutorials;

    void Start()
    {
        container.gameObject.SetActive(false);

        if (SaveDataContainer.Instance.CurrentData == null)
            SaveDataContainer.Instance.LoadOrNewCurrentData(0, true);
        int day = SaveDataContainer.Instance.CurrentData?.day ?? 0;

#if DEBUG
        if (isDebugDay)
            day = debugDay;
#endif
        day = Mathf.Clamp(day, 0, GameConfigContainer.Instance.Config.dayConfigs.Length - 1);

        for (int i=0; i<rectTutorials.childCount; ++i)
        {
            rectTutorials.GetChild(i).gameObject.SetActive(false);
        }

        StartDialogue(GameConfigContainer.Instance.Config.dayConfigs[day].DialogConfig);
    }

    void Onestroy()
    {
    }

    public void StartDialogue(DialogConfig config)
    {
        _config = config;

        StartCoroutine(StartDialogueCoroutine());
    }

    void RefreshImageCharacter(Image image, int iMessage, DialogConfig.Dialog dialog)
    {
        int spriteIdx = iMessage >=0 && iMessage < dialog.SpriteIdxes.Length ? dialog.SpriteIdxes[iMessage] : -1;
        image.sprite = characterImages.ElementAtOrDefault(spriteIdx);
        image.enabled = image.sprite != null;
    }

    IEnumerator StartDialogueCoroutine()
    {
        _hasDialogue = true;

        canvasGroup.alpha = 0f;
        container.gameObject.SetActive(true);

        yield return StartOneDialog(_config);

        if (SaveDataContainer.Instance.CurrentData.day > 0)
        {
            yield return new WaitForSeconds(1f);
            yield return StartOneDialog(dialogCoffee);

            SaveDataContainer.Instance.CurrentData.san = Mathf.Min(
                SaveDataContainer.Instance.CurrentData.san + 2, 
                GameConfigContainer.Instance.Config.SanInit);
            SaveDataContainer.Instance.SaveCurrentData(); //BBR: +SAN asap
        }
        else
        {
            yield return canvasGroup.DOFade(1f, FADE_DURATION).WaitForCompletion();

            int cnt = rectTutorials.childCount;
            for (int i=0; i<cnt; ++i)
            {
                var inst = rectTutorials.GetChild(i).gameObject;
                inst.SetActive(true);
                yield return new WaitForSeconds(0.5f);
                yield return new WaitUntil(()=>_isContinue);
                _isContinue = false;
                inst.Unwrap()?.SetActive(false);
            }

            yield return canvasGroup.DOFade(1f, FADE_DURATION).WaitForCompletion();
        }

        _hasDialogue = false;
        container.gameObject.SetActive(false);

        // Ensure not to load scene on the same frame when scene loaded
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        UILoading.Instance.Load(SceneNames.Aquarium, null);
    }

    IEnumerator StartOneDialog(DialogConfig dialogConfig)
    {
        const float PER_TEXT_DURATION = 0.2f;

        int iSpeaker = 0;
        while (iSpeaker < dialogConfig.dialogs.Length)
        {
            var dialog = dialogConfig.dialogs[iSpeaker];

            if (dialog.Speaker == ASK_NAME)
            {
                if (nameInput != null) yield return nameInput.Ask();
                _isContinue = false; 
                iSpeaker++;
                continue;
            }

            int iMessage = 0;
            txtSpeaker.text = Fill(dialog.Speaker);
            txtSpeaker.enabled = !string.IsNullOrWhiteSpace(dialog.Speaker);

            txtMessage.text = "";
            RefreshImageCharacter(imageCharacter, 0, dialog);

            yield return canvasGroup.DOFade(1f, FADE_DURATION).WaitForCompletion();

            while(iMessage < dialog.Speaches.Length)
            {
                RefreshImageCharacter(imageCharacter, iMessage, dialog);
                var msg = Fill(dialog.Speaches[iMessage]); ;
                var tweenTime = msg.Split(' ').Length * PER_TEXT_DURATION;
                _curTween = DOTween.To(()=>"", x => txtMessage.text = x,  msg, tweenTime).SetEase(Ease.Linear);
                yield return _curTween.WaitForCompletion();
                _curTween = null;

                yield return new WaitUntil(()=>_isContinue);
                _isContinue = false;

                iMessage++;
            }

            yield return canvasGroup.DOFade(0f, FADE_DURATION).WaitForCompletion();
            txtSpeaker.text = "";
            txtMessage.text = "";

            iSpeaker++;
        }
    }

    void ContinueDialogue()
    {
        if (!_hasDialogue)
            return;

        if (_curTween != null)
            _curTween.Kill(true);
        else
            _isContinue = true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        ContinueDialogue();
    }

    #region BBR: NAME
    const string ASK_NAME = "{ask_name}";
    const string PLAYER = "{player}";

    string Fill(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        var data = SaveDataContainer.Instance.CurrentData;
        string name = data != null && !string.IsNullOrEmpty(data.playerName) ? data.playerName : "You";
        return text.Replace(PLAYER, name);
    }

    #endregion
}

