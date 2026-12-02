using UnityEngine;
using UnityEngine.InputSystem;

public class MenuHandler : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] private Canvas pause;
    [SerializeField] private Canvas englishC;
    [SerializeField] private Canvas mathC;
    [SerializeField] private Canvas scienceC;

    [Header("Settings")]
    [SerializeField] private InputAction pauseAction;

    [Header("References")]
    [SerializeField] private Player player;

    private bool isPaused = false;
    private bool engOpen = false;
    private bool mathOpen = false;
    private bool sciOpen = false;
    private bool dialogueOpen = false;
    public void ChangeDialogue() { dialogueOpen = !dialogueOpen; }

    void OnEnable()
    {
        pauseAction.Enable();
    }

    void Update()
    {
        if (pauseAction.WasPressedThisFrame())
        {
            if (dialogueOpen) return;

            if (engOpen) {
                CloseEnglish();
                return;
            }

            if (mathOpen) {
                CloseMath();
                return;
            }

            if (isPaused)
                ClosePause();
            else
                OpenPause();
        }
    }

    public void Pause()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        player.SetPaused(true);
    }

    public void Resume()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        player.SetPaused(false);
    }

    public void Quit()
    {
        Application.Quit();
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void OpenPause()
    {
        Pause();
        isPaused = true;
        Time.timeScale = 0f;
        pause.gameObject.SetActive(true);
    }

    public void ClosePause()
    {
        Resume();
        isPaused = false;
        Time.timeScale = 1f;
        pause.gameObject.SetActive(false);
    }

    public void OpenEnglish()
    {
        Pause();
        englishC.gameObject.SetActive(true);
        engOpen = true;
    }

    public void CloseEnglish()
    {
        Resume();
        englishC.gameObject.SetActive(false);
        engOpen = false;
    }

    public void OpenMath()
    {
        Pause();
        mathC.gameObject.SetActive(true);
        mathOpen = true;
    }

    public void CloseMath()
    {
        Resume();
        mathC.gameObject.SetActive(false);
        mathOpen = false;
    }

    public void OpenSciences()
    {
        Pause();
        scienceC.gameObject.SetActive(true);
        sciOpen = true;
    }

    public void CloseSciences()
    {
        Resume();
        scienceC.gameObject.SetActive(false);
        sciOpen = false;
    }
}
