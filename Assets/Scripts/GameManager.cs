using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    bool hasSubtitles=false;
    bool cursorIsActive=true;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    public void SetSubtitles(bool hasSubtitles)
    {
        this.hasSubtitles = hasSubtitles;
    }
    public bool HasSubtitles()
    {
        return hasSubtitles;
    }
    public void SetCursor(bool cursorIsActive)
    {
        this.cursorIsActive = cursorIsActive;
    }
    public bool CursorIsActive()
    {
        return cursorIsActive;
    }

   
}
