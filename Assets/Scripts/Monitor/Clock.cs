using TMPro;
using UnityEngine;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

[RequireComponent(typeof(TMP_Text))]
public class Clock : MonoBehaviour
{
    #region SETTINGS
    [SerializeField] private GameProgress game;
    [SerializeField] private int startHour = 0;
    [SerializeField] private int endHour = 6;
    [SerializeField] private bool showMinutes = false;
    #endregion

    #region STATE
    private TMP_Text label;
    private float totalTime;
    private int shownMinute = -1;
    #endregion

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if (game == null) return;

        if (totalTime <= 0f)
        {
            totalTime = game.TimeLeft;
            if (totalTime <= 0f) return;
        }

        float progress = 1f - Mathf.Clamp01(game.TimeLeft / totalTime);
        int totalMinutes = Mathf.FloorToInt(progress * (endHour - startHour) * 60f);

        int step = showMinutes ? totalMinutes : totalMinutes / 60 * 60;
        if (step == shownMinute) return;
        shownMinute = step;

        int hour24 = startHour + step / 60;
        int minute = step % 60;
        int hour12 = hour24 % 12 == 0 ? 12 : hour24 % 12;
        string ampm = hour24 % 24 < 12 ? "AM" : "PM";

        label.text = $"<mspace=0.6em>{hour12:00}:{minute:00}</mspace> {ampm}";
    }
}
