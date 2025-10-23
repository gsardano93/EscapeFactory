using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonContainer : MonoBehaviour, ILock
{
    [SerializeField] string keyName;
    [SerializeField] Transform missingButton;
    [SerializeField] Transform moveRightButton;
    public string GetName()
    {
        return keyName;
    }

    public void UnlockDevice()
    {
        missingButton.gameObject.SetActive(false);
        moveRightButton.gameObject.SetActive(true);
        GetComponent<BoxCollider>().enabled = false;
    }


}
