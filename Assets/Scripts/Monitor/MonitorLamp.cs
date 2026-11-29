using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class MonitorLamp : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float offAlpha = 0.2f;

    private Image image;
    private Color color = Color.white;
    private float interval;
    private float timer;
    private bool lit = true;
    private AudioSource beepSource;
    private bool beep;

    [ContextMenu("Test Blink")]
    private void TestBlink() => SetBlink(Color.red, 0.2f);

    private void Awake()
    {
        image = GetComponent<Image>();
        beepSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (interval > 0f)
        {
            timer += Time.unscaledDeltaTime;
            if (timer >= interval)
            {
                timer = 0f;
                lit = !lit;

                if (lit && beep && beepSource != null && !PauseHelper.IsPaused)
                    beepSource.Play();
            }
        }

        Color c = color;
        c.a = lit ? 1f : offAlpha;
        image.color = c;
    }

    public void SetSteady(Color c)
    {
        color = c;
        interval = 0f;
        lit = true;
        beep = false;
    }

    public void SetBlink(Color c, float blinkInterval, bool withBeep = false)
    {
        color = c;
        interval = Mathf.Max(0.03f, blinkInterval);
        beep = withBeep;
    }

}
