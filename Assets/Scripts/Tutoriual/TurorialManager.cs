using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TurorialManager : MonoBehaviour
{
    #region SETTINGS
    [Header("References")]
    [SerializeField] private TankState[] tanks; 
    [SerializeField] private MonitorManager monitorManager;
    [SerializeField] private MonsterBookUI bookUI;
    [SerializeField] private TutorialLayout spotlight;
    [SerializeField] private TMPro.TMP_Text promptText;

    [Header("Trigger")]
    [SerializeField] private MonsterConfig goldfish;
    [SerializeField] private int goldfishBehaviour = 0;
    [SerializeField] private float delayBeforePause = 2f;

    [Header("Highlight")]
    [SerializeField] private RectTransform tabButton;
    [SerializeField] private RectTransform temperatureSlider;
    [SerializeField] private RectTransform soundButton;
    [SerializeField] private RectTransform monsterLamp;
    [SerializeField] private TemperatureLevel targetTemperature = TemperatureLevel.Cold;

    [Header("Prompts")]
    [SerializeField, TextArea] private string introText;
    [SerializeField, TextArea] private string openBookText;
    [SerializeField, TextArea] private string readLinesText;
    [SerializeField, TextArea] private string closeBookText;
    [SerializeField, TextArea] private string temperatureText;
    [SerializeField, TextArea] private string soundText;
    [SerializeField, TextArea] private string lampText;
    [SerializeField, TextArea] private string rulesText;
    [SerializeField, TextArea] private string soundOffText;
    [SerializeField, TextArea] private string tempNormalText;
    [SerializeField, TextArea] private string goodLuckText;

    [SerializeField] private GameProgress game;
    [SerializeField] private float graceAfterTutorial = 15f;

    #endregion

    #region STATE
    private bool started;
    #endregion

    private void Awake()
    {
        SetPrompt("");
    }

    private void OnEnable()
    {
        foreach (TankState t in tanks)
            if (t != null) t.OnMonsterCountChanged += OnMonsterCountChanged;
    }

    private void OnDisable()
    {
        foreach (TankState t in tanks)
            if (t != null) t.OnMonsterCountChanged -= OnMonsterCountChanged;
    }

    private void OnDestroy()
    {
        PauseHelper.Resume(this);
        if (bookUI != null) bookUI.PagingLocked = false;
        if (BookToggle.HasInstance) BookToggle.Instance.Locked = false;
        if (monitorManager != null) monitorManager.InputLocked = false;

    }

    #region TRIGGER
    private void OnMonsterCountChanged(int oldCount, int newCount)
    {
        if (started || newCount <= oldCount) return;
        if (!IsFirstDay()) return;

        Monster monster = FindGoldfishEvent();
        if (monster == null) return;

        started = true;
        StartCoroutine(Run(monster));
    }

    private bool IsFirstDay()
    {
        SaveData data = SaveDataContainer.Instance.CurrentData;
        return data != null && data.day == 0;
    }

    private Monster FindGoldfishEvent()
    {
        if (goldfish == null || goldfish.behaviours == null) return null;
        if (goldfishBehaviour < 0 || goldfishBehaviour >= goldfish.behaviours.Length) return null;
        Behaviour key = goldfish.behaviours[goldfishBehaviour].behaviour;

        foreach (Monster m in FindObjectsByType<Monster>(FindObjectsSortMode.None))
        {
            if (m.State == MonsterState.Wondering && m.BehaviourType == key)
                return m;
        }
        return null;
    }
    #endregion

    #region STEPS
    private IEnumerator Run(Monster monster)
    {
        TankState tank = monster.Tank;

        //1. show goldfish
        int camera = System.Array.IndexOf(tanks, tank);

        if (monitorManager != null)
        {
            monitorManager.InputLocked = true;
            if (camera >= 0) monitorManager.ShowCamera(camera);
        }


        //2. player need to look at it move move
        yield return new WaitForSeconds(delayBeforePause);
        if (monster == null || monster.State != MonsterState.Wondering)
        {
            if (monitorManager != null) monitorManager.InputLocked = false;
            yield break;
        }

        //3. Pause
        if (BookToggle.IsOpen) BookToggle.Instance.Close();
        if (camera >= 0 && monitorManager != null) monitorManager.ShowCamera(camera);
        PauseHelper.Pause(this);

        yield return Step(introText, null, null);

        //4. ask to press tab to book

        UnlockBothLines(monster);
        if (bookUI != null)
        {
            bookUI.SetEntry(goldfish);
            bookUI.PagingLocked = true;
        }
        yield return Step(openBookText, tabButton, () => BookToggle.IsOpen);

        //5. read the goldfish lines (book locked open, click only)
        BookToggle.Instance.Locked = true;
        RectTransform row = bookUI != null ? bookUI.GetEventRow(goldfishBehaviour) : null;
        yield return Step(readLinesText, row, null);
        BookToggle.Instance.Locked = false;

        //6. ask to press tab to close the book
        yield return Step(closeBookText, tabButton, () => !BookToggle.IsOpen);
        if (bookUI != null) bookUI.PagingLocked = false;
        BookToggle.Instance.Locked = true;

        //7. ask to set the temp sliider
        yield return Step(temperatureText, temperatureSlider,
            () => tank.Temperature == targetTemperature && MouseReleased());

        //8. ask to play sound
        yield return Step(soundText, soundButton, () => tank.SoundOn);

        //9. show the lamp
        if (game != null) game.DelayUpcomingMonsters(graceAfterTutorial);
        PauseHelper.Resume(this);
        yield return Step(lampText, monsterLamp,
            () => monster == null || monster.State != MonsterState.Wondering);

        yield return new WaitForSeconds(1f);
        PauseHelper.Pause(this);

        //10. ask to set back to normal
        yield return Step(rulesText, null, null);

        ////sound normal
        yield return Step(soundOffText, soundButton, () => !tank.SoundOn);

        ////temp normal
        yield return Step(tempNormalText, temperatureSlider,
            () => tank.Temperature == TemperatureLevel.Normal && MouseReleased());

        yield return Step(goodLuckText, null, null);

        //Done
        BookToggle.Instance.Locked = false;
        spotlight.Hide();
        SetPrompt("");
        PauseHelper.Resume(this);
        if (monitorManager != null) monitorManager.InputLocked = false;
    }

    private IEnumerator Step(string text, RectTransform highlight, System.Func<bool> done)
    {
        SetPrompt(text);
        spotlight.Show(highlight);
        yield return null; 

        if (done != null)
            yield return new WaitUntil(done);
        else
            yield return new WaitUntil(LeftClicked);

        yield return new WaitUntil(MouseReleased);
    }

    private bool MouseReleased()
    {
        return Mouse.current == null || !Mouse.current.leftButton.isPressed;
    }

    private bool LeftClicked()
    {
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
    }


    private void UnlockBothLines(Monster monster)
    {
        SaveData data = SaveDataContainer.Instance.CurrentData;
        if (data == null) return;

        int key = (int)monster.BehaviourType;
        MonsterBookSave.UnlockRandomLine(data, key, 2);
        MonsterBookSave.UnlockRandomLine(data, key, 2);
        SaveDataContainer.Instance.SaveCurrentData();
    }

    private void SetPrompt(string text)
    {
        if (promptText == null) return;
        promptText.text = text;
        promptText.gameObject.SetActive(!string.IsNullOrEmpty(text));
    }
    #endregion
}
