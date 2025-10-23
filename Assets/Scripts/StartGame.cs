using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartGame : MonoBehaviour
{
    [SerializeField] string[] subtitlesArray;
    [SerializeField] TextMeshProUGUI subtitlesText;
    [SerializeField] AudioClip[] audioClipArray;
    [SerializeField] AudioSource audioSource;
    [SerializeField] Animator fadeUIAnimator;
    [SerializeField] Image blackScreen;
    CameraController cameraController;
    PlayerMovement playerMovement;
    PlayerInventory playerInventory;
    void Awake()
    {
        playerMovement = FindObjectOfType<PlayerMovement>();
        cameraController = FindObjectOfType<CameraController>();
        playerInventory = FindObjectOfType<PlayerInventory>();
    }
    void Start()
    {
        subtitlesText.text = "";
        StartCoroutine(StartSpeak());
    }

    void Update()
    {

    }
    IEnumerator StartSpeak()
    {
        fadeUIAnimator.SetTrigger("FadeOut");
        playerMovement.SetCanMove(false);
        playerInventory.SetCanUseInventory(false);
        cameraController.enabled = false;

        for (int i = 0; i < audioClipArray.Length; i++)
        {
            audioSource.PlayOneShot(audioClipArray[i]);
            if (GameManager.Instance.HasSubtitles())
            {
                subtitlesText.text = subtitlesArray[i];
            }
            yield return new WaitForSeconds(2.5f);
            subtitlesText.text = "";
        }

        subtitlesText.text = "";
        blackScreen.enabled = false;
        fadeUIAnimator.SetTrigger("FadeIn");
        playerMovement.SetCanMove(true);
        playerInventory.SetCanUseInventory(true);
        cameraController.enabled = true;
    }
}
