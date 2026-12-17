using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class Intro : MonoBehaviour
{
    [TextArea]
    [SerializeField] string[] textToDisplay;
    [SerializeField] TextMeshProUGUI textUI;
    [SerializeField] TextMeshProUGUI skipText;
    [SerializeField] float alphaChangeSpeed = -1;
    [SerializeField] string sceneToLoadOnComplete = "Tutorial";
    bool sceneChangeCalled = false;
    int textIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textUI.text = textToDisplay[textIndex];
        InputSystem.onAnyButtonPress.Call((_arg) => { 
            if (!sceneChangeCalled)
            {
                sceneChangeCalled = true;
                SceneManagement.SwapScene(sceneToLoadOnComplete); 
            }
        });
    }

    // Update is called once per frame
    void Update()
    {
        {
           textUI.alpha = Mathf.Clamp(textUI.alpha + alphaChangeSpeed * Time.deltaTime, 0, 1);
        skipText.alpha = Mathf.Clamp(skipText.alpha + -1 * Mathf.Abs(alphaChangeSpeed * Time.deltaTime), 0, 1);
        if (textUI.alpha <= 0f)
        {
            textIndex += 1;
            if (textIndex >= textToDisplay.Length)
            {
                if (!sceneChangeCalled)
                {
                    sceneChangeCalled = true;
                    SceneManagement.SwapScene(sceneToLoadOnComplete);    
                }
            } else
            {
                alphaChangeSpeed *= -1;
                textUI.text = textToDisplay[textIndex]; 
            }
        } else if (textUI.alpha >= 1f)
        {
            alphaChangeSpeed *= -1;
        } 
        }
        
    }
}
