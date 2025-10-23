using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour, ILock
{
    [SerializeField] string keyName;
    public void UnlockDevice()
    {
        GetComponent<Collider>().enabled = false;
        GetComponent<Animator>().SetTrigger("Open");
        AudioManager.Instance.PlaySlidingDoor(transform.position);
    }

    public string GetName()
    {
        return keyName;
    }
}
