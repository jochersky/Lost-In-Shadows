using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] string menuSceneName;
    [SerializeField] GameObject pauseMenuUI;
    [SerializeField] private string[] activeActions;
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    [SerializeField] GameObject backButtonGO;
    [SerializeField] GameObject unpausedSelectedGO;
    [SerializeField] EventSystem eventSystem;
    [SerializeField] bool debug;
    bool showing = false; 
    
    void Start()
    {
        if (!debug) FindAnyObjectByType<MapGenerator>().OnPlayerPlaced += SetupInput;
        else SetupInput(GameManager.Instance.Player);
        MixerManager mixMan = FindAnyObjectByType<MixerManager>();
        if (mixMan) mixMan.SyncSliders();
    }

    void SetupInput(Player player)
    {
        InputManager.Instance.OnPlayerPressedPause += Toggle;
    }

    public void Toggle()
    {
        if (showing)
        {
            eventSystem.SetSelectedGameObject(unpausedSelectedGO);
            Time.timeScale = 1f;
            pauseMenuUI.SetActive(false);
            showing = false;
            InputManager.Instance.ToggleInputsBesides(activeActions, false);
        } else
        {
            eventSystem.SetSelectedGameObject(backButtonGO);
            Time.timeScale = 0f;
            pauseMenuUI.SetActive(true);
            showing = true;
            InputManager.Instance.ToggleInputsBesides(activeActions, true);
        }
    }
    
    public void Toggle(InputAction.CallbackContext context)
    {
        Toggle();
    }
    
    public void OnQuitPressed()
    {
        Time.timeScale = 1f;
        SceneManagement.SwapScene(menuSceneName);
    }
}
