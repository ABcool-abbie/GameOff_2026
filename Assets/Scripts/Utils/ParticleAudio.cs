
using UnityEngine;

public class ParticleAudio : MonoBehaviour
{
    [SerializeField] ParticleSystem ps;
    [SerializeField] AudioSource audioSource;
    private int prevCount;

    void Update()
    {
        int cur = ps.particleCount;
        if (cur > prevCount && audioSource != null)
        {
            audioSource.time = 0f;
            audioSource.Play();
        }
        prevCount = cur;
    }
}