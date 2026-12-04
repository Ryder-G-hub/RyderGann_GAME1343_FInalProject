using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioClip BarrelSpawn;
    public AudioClip PlayerJump;

    public AudioClip SpawnNoise;

    public AudioClip BarrelHit;


    public static SoundManager self; 
    AudioSource audioSource;


    private void Awake()
    {
        self = this; 
    }
    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>(); 
    }

    public void PlayBarrelSpawn()
    {
        audioSource.PlayOneShot(SpawnNoise);
    }

    public void PlayPlayerJump()
    {
        audioSource.PlayOneShot(PlayerJump);
    }

    public void PlayBarrelHit()
    {
        audioSource.PlayOneShot(BarrelHit);
    }
}
