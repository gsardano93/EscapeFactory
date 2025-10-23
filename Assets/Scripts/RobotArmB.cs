using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class RobotArmB : MonoBehaviour
{
    Animator animator;
    [SerializeField] int relativePosition;
    [SerializeField] int maxPosition;
    [SerializeField] int minPosition;
    [SerializeField] Transform grabPoint;

    [SerializeField] float grabRadius;
    [SerializeField] float moveTime;
    bool hasGrabbedSomething = false;
    Vector3 currentPosition;
    Vector3 newPosition;
    public event EventHandler OnMoveTerminated;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            animator.SetTrigger("Grab");
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            Debug.Log("Right pressed");
            currentPosition = transform.position;
            newPosition = new Vector3(transform.position.x + 2f, transform.position.y, transform.position.z);
            StartCoroutine(MoveRoutine());
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentPosition = transform.position;
            newPosition = new Vector3(transform.position.x - 2f, transform.position.y, transform.position.z);
            Debug.Log("Left pressed");
            StartCoroutine(MoveRoutine());
        }
        GrabItem();
    }
    public void MoveLeft()
    {
        if (relativePosition == minPosition)
        {
             OnMoveTerminated?.Invoke(this, EventArgs.Empty);
            return;
        }
        relativePosition--;
        currentPosition = transform.position;
        newPosition = new Vector3(transform.position.x - 2f, transform.position.y, transform.position.z);
        Debug.Log("Left pressed");
        StartCoroutine(MoveRoutine());
    }
    public void MoveRight()
    {
        if (relativePosition == maxPosition)
        {
             OnMoveTerminated?.Invoke(this, EventArgs.Empty);
            return;
            
        }
        relativePosition++;
        Debug.Log("Right pressed");
        currentPosition = transform.position;
        newPosition = new Vector3(transform.position.x + 2f, transform.position.y, transform.position.z);
        StartCoroutine(MoveRoutine());
    }
    public void GrabItemAnimation()
    {
        animator.SetTrigger("Grab");
    }

    void GrabItem()
    {
        if (hasGrabbedSomething)
            return;
        if (Physics.Raycast(grabPoint.position, grabPoint.up, out RaycastHit hitInfo, grabRadius))
        {
            if (hitInfo.collider.TryGetComponent(out MonoBehaviour _object))
            {
                hasGrabbedSomething = true;
                _object.transform.SetParent(grabPoint);

                if (_object.TryGetComponent(out Rigidbody rigidbody))
                {
                    rigidbody.useGravity = false;
                }
            }
        }
    }

    void ReleaseAnimEvent()
    {
        if (grabPoint.childCount > 0)
        {
            if (grabPoint.GetChild(0).TryGetComponent(out Rigidbody rigidbody))
            {
                rigidbody.useGravity = true;
            }
            grabPoint.GetChild(0).transform.SetParent(null);
        }
        StartCoroutine(ReadyToGrabAgain());
    }

    IEnumerator MoveRoutine()
    {
        float elapsedTime = 0;
        while (elapsedTime < moveTime)
        {
            elapsedTime += Time.deltaTime;
            transform.position = Vector3.Lerp(currentPosition, newPosition, elapsedTime / moveTime);
            yield return null;
        }
        OnMoveTerminated?.Invoke(this, EventArgs.Empty);
    }

    IEnumerator ReadyToGrabAgain()
    {
        yield return new WaitForSeconds(2f);
        hasGrabbedSomething = false;
        OnMoveTerminated?.Invoke(this, EventArgs.Empty);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(grabPoint.position, grabPoint.position + grabPoint.up * grabRadius);
    }
}
