using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] AudioClip[] pickUpItemSounds; 
    [SerializeField] AudioClip[] switchSounds;
    [SerializeField] AudioClip[] failSounds;
    [SerializeField] AudioClip[] successSounds;
    [SerializeField] AudioClip[] bipSounds;
    [SerializeField] AudioClip crickSound;
    [SerializeField] AudioClip tlacSound;
    [SerializeField] AudioClip tingSound;
    [SerializeField] AudioClip paperFrush;
    [SerializeField] AudioClip slidingDoor;
    [SerializeField] AudioClip lockerSound;
    [SerializeField] AudioClip jumpscareSound;
    [SerializeField] AudioClip mouseClickSound;
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    public void PlayPickUpItem(Vector3 position)
    {
        int i = Random.Range(0, pickUpItemSounds.Length);
        AudioSource.PlayClipAtPoint(pickUpItemSounds[i], position, 0.25f);
    }
    public void PlaySwitch(Vector3 position)
    {
        int i = Random.Range(0, switchSounds.Length);
        AudioSource.PlayClipAtPoint(switchSounds[i], position, 0.5f);
    }
    public void PlaySuccessSound(Vector3 position)
    {
        int i = Random.Range(0, successSounds.Length);
        AudioSource.PlayClipAtPoint(successSounds[i], position, 0.1f);
    }
    public void PlayFailSound(Vector3 position)
    {
        int i = Random.Range(0, failSounds.Length);
        AudioSource.PlayClipAtPoint(failSounds[i], position, 0.1f);
    }
    public void PlayBip(Vector3 position)
    {
        int i = Random.Range(0, bipSounds.Length);
        AudioSource.PlayClipAtPoint(bipSounds[i], position);
    }
    public void PlayCrick(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(crickSound, position);
    }
    public void PlayTlac(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(tlacSound, position);
    }
    public void PlayFrush(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(paperFrush, position, 0.4f);
    }
    public void PlaySlidingDoor(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(slidingDoor, position, 2.5f);
    }
    public void PlayTingSound(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(tingSound, position);
    }
    public void PlayLockerSound(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(lockerSound, position);
    }
    public void PlayJumpScareSound(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(jumpscareSound, position);
    }
    public void PlayMouseClickSound(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(mouseClickSound, position);
    }
}
