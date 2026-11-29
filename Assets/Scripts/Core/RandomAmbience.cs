using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class RandomAmbience : MonoBehaviour
{
    #region SETTINGS
    [SerializeField] private TankState[] tanks;
    [SerializeField] private AudioClip[] clips;

    [SerializeField] private float minDelay = 15f;
    [SerializeField] private float maxDelay = 40f;
    [SerializeField] private float retryDelay = 5f;

    [SerializeField, Range(0f, 1f)] private float minVol = 0.3f;
    [SerializeField, Range(0f, 1f)] private float maxVol = 0.6f;
    [SerializeField, Range(0f, 0.3f)] private float pitchRange = 0.1f;
    [SerializeField, Range(0f, 1f)] private float maxPan = 0.8f;
    #endregion

    #region STATE
    private AudioSource source;
    private int lastIndex = -1;
    #endregion

    #region UNITY
    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
    }

    private void OnEnable()
    {
        StartCoroutine(Loop());
    }
    #endregion

    private IEnumerator Loop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));

            while (AnyMonster())
                yield return new WaitForSeconds(retryDelay);

            PlayRandom();
        }
    }

    private bool AnyMonster()
    {
        foreach (TankState t in tanks)
            if (t != null && t.MonsterCount > 0) return true;
        return false;
    }

    private void PlayRandom()
    {
        if (clips == null || clips.Length == 0) return;

        int index = Random.Range(0, clips.Length);
        if (clips.Length > 1 && index == lastIndex)
            index = (index + 1) % clips.Length;
        lastIndex = index;

        source.pitch = 1f + Random.Range(-pitchRange, pitchRange);
        source.panStereo = Random.Range(-maxPan, maxPan);
        source.PlayOneShot(clips[index], Random.Range(minVol, maxVol));
    }
}
