using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoundBarrell : MonoBehaviour, IInteractable
{
    float timerSoundMax = 0.1f;
    float startValue = 0f;
    float endValue = 60f;
    float angleX = 0f;
    float rotateTime = 0.5f;
    bool canInteractAgain = true;
   
    RoundBarrelDevice roundBarrelDevice;
    public enum ColorBarrell
    {
        Verde,
        Rosso,
        Nero,
        Blu,
        Grigio,
        Giallo

    }
    ColorBarrell colorBarrell;
     [SerializeField] string interactionName;
    public string GetInteractionName()
    {
        return interactionName;
    }
    void Awake()
    {
        roundBarrelDevice = GetComponentInParent<RoundBarrelDevice>();
        colorBarrell = ColorBarrell.Verde;
      
    }
    private void Update()
    {
        timerSoundMax -= Time.deltaTime;
        if (timerSoundMax < 0f)
        {
            if (!canInteractAgain)
            {
                timerSoundMax = 0.1f;
                AudioManager.Instance.PlayCrick(transform.position);
            }
        }


    }

    public void StartInteraction()
    {
        StartCoroutine(RotateRoutine());
    }

    public bool CanInteractAgain()
    {
        return canInteractAgain;
    }

    IEnumerator RotateRoutine()
    {
        canInteractAgain = false;
       
        float elapsedTime = 0;
        while (elapsedTime < rotateTime)
        {
            elapsedTime += Time.deltaTime;
            angleX = Mathf.Lerp(startValue, endValue, elapsedTime / rotateTime);
            transform.rotation = Quaternion.Euler(angleX, 90, 90);
            yield return null;
        }

        startValue += 60f;
        endValue += 60f;
        if (startValue == 360)
        {
            startValue = 0f;
            endValue = 60f;
        }
        switch (startValue)
        {
            case 0:
                colorBarrell = ColorBarrell.Verde;
                break;
            case 60:
                colorBarrell = ColorBarrell.Rosso;
                break;
            case 120:
                colorBarrell = ColorBarrell.Nero;
                break;
            case 180:
                colorBarrell = ColorBarrell.Blu;
                break;
            case 240:
                colorBarrell = ColorBarrell.Grigio;
                break;
            case 300:
                colorBarrell = ColorBarrell.Giallo;
                break;

        }

        roundBarrelDevice.CheckSequence();
        canInteractAgain = true;
        timerSoundMax = 0.2f;

        Debug.Log(colorBarrell);
        Debug.Log(startValue);

    }
    public ColorBarrell GetColorBarrell()
    {
        return colorBarrell;
    }

}
