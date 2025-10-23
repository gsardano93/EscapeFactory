using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MessagesDeliverer : MonoBehaviour
{
    [TextArea(2,6)]
    [SerializeField] string[] subtitlesArray;
    [SerializeField] TextMeshProUGUI subtitlesText;
    [SerializeField] float radiusCheck;
    [SerializeField] LayerMask boxMask;
    [SerializeField] AudioClip[] audioClipArray;
    [SerializeField] AudioSource audioSource;

    bool isTriggered;


    void Update()
    {
        if (isTriggered)
            return;
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hitInfo, radiusCheck, boxMask))
        {
            if (hitInfo.collider.TryGetComponent(out PlayerMovement playerMovement))
            {
                Debug.Log("Triggered");
                isTriggered = true;
                StartCoroutine(StartSpeak());
            }
        }
    }
    IEnumerator StartSpeak()
    {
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
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * radiusCheck);
    }
}
