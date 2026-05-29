using UnityEngine;

public class CarSoundController : MonoBehaviour
{
    public AudioSource startAudio;
    public AudioSource engineAudio;
    public Rigidbody carRb;

    private bool started = false;

    void Start()
    {
        engineAudio.loop = true;
        engineAudio.Stop();
        startAudio.Stop();
    }

    void Update()
    {
        float speed = carRb.linearVelocity.magnitude;

        // IMPORTANT FIX → ignore tiny physics movement at start
        if (!started && speed > 1.0f)
        {
            startAudio.Play();
            engineAudio.Play();
            started = true;
        }

        if (started)
        {
            engineAudio.pitch = Mathf.Clamp(0.8f + speed / 25f, 0.8f, 2f);
        }
    }
}