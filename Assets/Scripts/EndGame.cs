using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGame : MonoBehaviour
{
    [SerializeField] float radiusCheck;
    [SerializeField] Transform character;
    [SerializeField] Transform player;
    [SerializeField] Transform blackScreen;
    CameraController cameraController;
    PlayerMovement playerMovement;
     PlayerInventory playerInventory;
    bool isTriggered;
    void Awake()
    {
        playerMovement = FindObjectOfType<PlayerMovement>();
        cameraController = FindObjectOfType<CameraController>();
        playerInventory = FindObjectOfType<PlayerInventory>();
    }
    // Update is called once per frame
    void Update()
    {
        if (isTriggered)
            return;
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hitInfo, radiusCheck))
        {
            if (hitInfo.collider.TryGetComponent(out PlayerMovement playerMovement))
            {
                Debug.Log("Triggered");
                isTriggered = true;
                StartCoroutine(EndGameRoutine());
            }
        }
    }

    IEnumerator EndGameRoutine()
    {
        player.LookAt(character);
        playerMovement.SetCanMove(false);
        playerInventory.SetCanUseInventory(false);
        cameraController.enabled = false;
        yield return new WaitForSeconds(2f);
        character.SetParent(Camera.main.transform);
        character.localPosition = new Vector3(0, -1, 1);
        character.localEulerAngles = new Vector3(0, 180, 0);
        AudioManager.Instance.PlayJumpScareSound(Camera.main.transform.position);
        for (int i = 0; i < 20; i++)
        {
            blackScreen.GetComponent<Image>().enabled = true;
            yield return new WaitForSeconds(0.05f);
            Debug.Log("loop called");
            blackScreen.GetComponent<Image>().enabled = false;
            yield return new WaitForSeconds(0.05f);
        }
        blackScreen.GetComponent<Image>().enabled = true;
        yield return new WaitForSeconds(2f);
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene(2);
    }

     void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * radiusCheck);
    }
}
