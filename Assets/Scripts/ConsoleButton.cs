using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConsoleButton : MonoBehaviour, IInteractable
{
    public enum Function
    {
        MoveLeft,
        MoveRight,
        Grab
    }

    [SerializeField] Function function;
    [SerializeField] RobotArmB robotArmB;
    bool canInteractAgain = true;
    ConsoleButton[] consoleButtonArray;
    void Awake()
    {
        robotArmB.OnMoveTerminated += ReenableConsoleButtons;
        consoleButtonArray = FindObjectsOfType<ConsoleButton>();
    }
    void DisableConsoleButtons()
    {
        foreach (ConsoleButton consoleButton in consoleButtonArray)
        {
            consoleButton.SetInteractAgain(false);
        }
    }
    void ReenableConsoleButtons(object sender, EventArgs e)
    {
        foreach (ConsoleButton consoleButton in consoleButtonArray)
        {
            consoleButton.SetInteractAgain(true);
        }
    }

    public void StartInteraction()
    {
        DisableConsoleButtons();
        switch (function)
        {
            case Function.MoveLeft:
                robotArmB.MoveLeft();
                break;
            case Function.MoveRight:
                robotArmB.MoveRight();
                break;
            case Function.Grab:
                robotArmB.GrabItemAnimation();
                break;

        }
    }

    public void SetInteractAgain(bool canInteractAgain) {
        this.canInteractAgain = canInteractAgain;
    }

    public bool CanInteractAgain()
    {
        return canInteractAgain;
    }

    public string GetInteractionName()
    {
        if (!canInteractAgain)
            return "BUSY";
        switch (function)
            {
                case Function.MoveLeft:
                    return "Move Left";
                case Function.MoveRight:
                    return "Move Right";
                case Function.Grab:
                    return "Grab";
                default:
                    return "";
            }
    }
}
