using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour, IInteractable
{
    public enum Symbol
    {
        Cross,
        Circle,
        Plus
    }
    [SerializeField] Symbol symbol;
    private bool canInteractAgain = true;
    bool isPicked;
    [SerializeField] bool isInteractable;
    GameObject pickItemTransform;
    Rigidbody rb;
    PlayerMovement playerMovement;

    public string GetInteractionName()
    {

        if (isPicked)
            return "Drop";
        else if (!isInteractable)
            return "";
        else
            return "Grab";
    }
    void Awake()
    {

        playerMovement = FindObjectOfType<PlayerMovement>();
        rb = GetComponent<Rigidbody>();
        if (!isInteractable)
            return;
        pickItemTransform = GameObject.Find("PickItem");
    }
    public bool CanInteractAgain()
    {
        return canInteractAgain;
    }
    void FixedUpdate()
    {
        if (!isInteractable)
            return;
        if (isPicked)
        {
            float lerpSpeed = 10f;
            Vector3 newPosition = Vector3.Lerp(transform.position, pickItemTransform.transform.position, Time.deltaTime * lerpSpeed);
            rb.MovePosition(newPosition);
        }
    }

    public void StartInteraction()
    {
        if (!isInteractable)
            return;

        isPicked = !isPicked;
        rb.useGravity = !rb.useGravity;
        AudioManager.Instance.PlayPickUpItem(transform.position);
    }

    public void MoveOnConveyor(Vector3 moveVector)
    {
        rb.velocity = moveVector;
        transform.position = new Vector3(transform.position.x, 0.4f, transform.position.z);
    }
    public void SetXTransform(float x)
    {
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
    public void SetZTransform(float z)
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, z);
    }
    public Symbol GetSymbol()
    {
        return symbol;
    }
   

}
