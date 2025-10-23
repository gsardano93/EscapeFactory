using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] string keyName;

    [SerializeField] float interactRadiusCheck;
    [SerializeField] LayerMask interactableMask;
    GameObject errorMessage;
    void Awake()
    {
        errorMessage = GameObject.Find("ErrorMessage");
    }

    public void UseKey()
    {
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out RaycastHit hitInfo, interactRadiusCheck, interactableMask))
        {
            if (hitInfo.collider.TryGetComponent(out ILock myLock))
            {
                Debug.Log("lock detected");
                if (keyName == myLock.GetName())
                {
                    myLock.UnlockDevice();
                    Destroy(gameObject);
                }
                else
                {
                    errorMessage.GetComponent<Animator>().SetTrigger("Error");
                    AudioManager.Instance.PlayFailSound(Camera.main.transform.position);
                }
            }
            else
            {
                AudioManager.Instance.PlayFailSound(Camera.main.transform.position);
                errorMessage.GetComponent<Animator>().SetTrigger("Error");
            }

        }
        else
        {
             AudioManager.Instance.PlayFailSound(Camera.main.transform.position);
                errorMessage.GetComponent<Animator>().SetTrigger("Error");
        }


    }
}
