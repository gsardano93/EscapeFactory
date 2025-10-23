using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] Button playButton;
    [SerializeField] Button exitButton;
    [SerializeField] Button subtitlesButton;
    [SerializeField] Button cursorButton;
    Button[] allButtons;

    void Start()
    {
        SetButtonArray();
        playButton.onClick.AddListener(() =>
        {
            StartCoroutine(StartGameRoutine());
        });
        exitButton.onClick.AddListener(() =>
        {
            PlayClickSound();
            Application.Quit();
        });
        subtitlesButton.onClick.AddListener(() =>
        {
            if (!GameManager.Instance.HasSubtitles())
            {
                PlayClickSound();
                GameManager.Instance.SetSubtitles(true);
                subtitlesButton.GetComponentInChildren<TextMeshProUGUI>().text = "On";
            }
            else
            {
                PlayClickSound();
                GameManager.Instance.SetSubtitles(false);
                subtitlesButton.GetComponentInChildren<TextMeshProUGUI>().text = "Off";
            }
        });
        cursorButton.onClick.AddListener(() =>
        {
            if (!GameManager.Instance.CursorIsActive())
            {
                PlayClickSound();
                GameManager.Instance.SetCursor(true);
                cursorButton.GetComponentInChildren<TextMeshProUGUI>().text = "On";
            }
            else
            {
                PlayClickSound();
                GameManager.Instance.SetCursor(false);
                cursorButton.GetComponentInChildren<TextMeshProUGUI>().text = "Off";
            }
        });
    }

    void SetButtonArray()
    {
        allButtons = FindObjectsOfType<Button>();
    }

    IEnumerator StartGameRoutine()
    {
        foreach (Button button in allButtons)
        {
            button.enabled = false;
        }
        PlayClickSound();
        Animator fadeUI = GameObject.Find("FadeUI").GetComponent<Animator>();
        fadeUI.SetTrigger("FadeOut");
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(1);
    }
    public void PlayClickSound()
    {
        AudioManager.Instance.PlayMouseClickSound(Camera.main.transform.position);
    }
}
