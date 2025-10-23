using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InsertableCylinder : MonoBehaviour, IInteractable
{
    Vector3 startPos;
    public enum Color
    {
        Blue,
        Red,
        Green
    }
    public enum Shape
    {
        Pentagon,
        Arrow,
        Heart
    }
    [SerializeField] Color color;
    [SerializeField] Shape shape;
    private bool canInteractAgain = true;
    bool isPicked;
    CylinderOfCageController cylinderOfCageController;
    Rigidbody rb;
    GameObject pickItemTransform;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
        pickItemTransform = GameObject.Find("PickItem");
    }
    void FixedUpdate()
    {

        if (isPicked)
        {
            float lerpSpeed = 20f;
            Vector3 newPosition = Vector3.Lerp(transform.position, pickItemTransform.transform.position, Time.deltaTime * lerpSpeed);
            rb.MovePosition(newPosition);
        }
    }
    public void StartInteraction()
    {
        isPicked = !isPicked;
        GetComponent<BoxCollider>().isTrigger = false;
        transform.eulerAngles = new Vector3(0, 0, 0);
        if (isPicked == true)
        {
            rb.useGravity = false;
        }
        else
        {
            rb.useGravity = true;
        }
        if (cylinderOfCageController != null)
        {
            cylinderOfCageController.SetHasInteractableCylinder(false);
            cylinderOfCageController = null;
        }

    }

    public bool CanInteractAgain()
    {
        return canInteractAgain;
    }
    public void SetIsPicked(bool isPicked)
    {
        this.isPicked = isPicked;
    }

    public string GetInteractionName()
    {
        if (isPicked)
            return "Drop";
        else
            return "Grab";
    }
    public Color GetColor()
    {
        return color;
    }
    public Shape GetShape()
    {
        return shape;
    }
    public void ResetPosition()
    {
        transform.position = startPos;
        rb.useGravity = true;
        transform.eulerAngles = new Vector3(0, 0, 0);
        GetComponent<BoxCollider>().isTrigger = false;
        if (cylinderOfCageController != null)
        {
            cylinderOfCageController.SetHasInteractableCylinder(false);
            cylinderOfCageController = null;
        }
    }
    public void SetCylinderOfCageController(CylinderOfCageController cylinderOfCageController)
    {
        this.cylinderOfCageController = cylinderOfCageController;
    }
}
