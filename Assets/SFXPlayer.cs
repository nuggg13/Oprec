using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SFXPlayer : MonoBehaviour
{
    public static SFXPlayer Instance { get; private set; }

    public AudioClip jumpClip;
    public AudioClip enemyDefeatClip;
    public AudioClip playerDeathClip;
    public AudioClip keyPickupClip;
    public AudioClip doorOpenClip;
    public AudioClip victoryClip;

    private const float DoorTransitionDelay = 1.75f;

    private AudioSource audioSource;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        SetVolume(PlayerPrefs.GetFloat("SfxVolume", 1f));
    }

    public void PlayJump()
    {
        Play(jumpClip);
    }

    public void PlayEnemyDefeat()
    {
        Play(enemyDefeatClip);
    }

    public float PlayPlayerDeath()
    {
        if (playerDeathClip == null) return 0f;

        Play(playerDeathClip);
        return playerDeathClip.length;
    }

    public void PlayKeyPickup()
    {
        Play(keyPickupClip);
    }

    public float PlayDoorOpen()
    {
        if (doorOpenClip == null) return 0f;

        Play(doorOpenClip);
        return Mathf.Min(doorOpenClip.length, DoorTransitionDelay);
    }

    public float PlayVictory()
    {
        if (victoryClip == null) return 0f;

        Play(victoryClip);
        return victoryClip.length;
    }

    public void SetVolume(float volume)
    {
        audioSource.volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("SfxVolume", audioSource.volume);
    }

    public void Play(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
