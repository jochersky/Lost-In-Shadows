using System;
using System.Xml;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SetSeedMenu : MonoBehaviour
{
    [SerializeField] private TMP_InputField seedInputField;
    [SerializeField] private Button newGameButton;
    [SerializeField] private MainMenu mainMenu;

    private void Start()
    {
        seedInputField.onEndEdit.AddListener(Validate);
    }

    private void Validate(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            newGameButton.interactable = false;
            return;
        }
        
        bool validInt = int.TryParse(input, out int res);

        if (!validInt) newGameButton.interactable = false;
        // negative seed edge case
        else if (input[0] == '-') newGameButton.interactable = true;
        else if (input[0] != '-' && input.Length < seedInputField.characterLimit) newGameButton.interactable = true;
        else newGameButton.interactable = false;

        if (newGameButton.interactable) mainMenu.CustomSeed = res;
    }
}
