using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class WishMenuUI : MonoBehaviour
{
     [Header("References")]
     [SerializeField] private GameObject menu;
     [SerializeField] private TextMeshProUGUI wishCostExplanation;
     [SerializeField] private TextMeshProUGUI emberCount;
     [SerializeField] private WishButton[] wishButtons;
     [Header("Properties")]
     [SerializeField] private string[] activeActions;

     public bool MenuOpen => menu.activeInHierarchy;
     
     private EventSystem _eventSystem;

     private Wish _healthWish;
     private Wish _manaWish;
     
     private void Start()
     {
          _eventSystem = FindFirstObjectByType<EventSystem>();
          
          InputManager.Instance.OnPlayerPressedCancel += HideMenu;
          
          InitializeButtons();
          
          foreach (WishButton wishButton in wishButtons)
          {
               wishButton.OnWishChosen += GrantWish;
               wishButton.ToggleButton(false);
          }
     }

     private void GrantWish(Wish wish)
     {
          if (!menu.activeInHierarchy) return;  
          
          GameManager.Instance.Player.LevelUp(wish);
          emberCount.text = $"*~ {GameManager.Instance.Player.Embers}";
          int emberCost = GameManager.Instance.Player.CostPerWish;
          wishCostExplanation.text = $"... I require {emberCost} embers per wish.";
          UpdateButtons(GameManager.Instance.Player.CanGetWish);
     }

     public void ShowMenu()
     {
          int emberCost = GameManager.Instance.Player.CostPerWish;
          wishCostExplanation.text = $"... I require {emberCost} embers per wish.";
          emberCount.text = $"*~ {GameManager.Instance.Player.Embers}";
          
          menu.SetActive(true);
          _eventSystem.SetSelectedGameObject(wishButtons[0].gameObject);
          InputManager.Instance.ToggleInputsBesides(activeActions, true);

          StartCoroutine(PauseButtons());
     }

     public void HideMenu()
     {
          if (!menu.activeInHierarchy) return;
          
          foreach (WishButton wishButton in wishButtons)
          {
               wishButton.ToggleButton(false);
          }
          
          menu.SetActive(false);
          InputManager.Instance.ToggleInputsBesides(activeActions, false);
     }

     private void InitializeButtons()
     {
          // As of now there are only a set amount of wishes to make,
          // TODO: in the future this could be randomized to random wishes
          _healthWish = new Wish()
          {
               wishName = "Vitality",
               statType = StatType.Health,
               increaseAmt = 1
          };
          _manaWish = new Wish()
          {
               wishName = "Mana",
               statType = StatType.Mana,
               increaseAmt = 20
          };
          
          wishButtons[0].InitializeWish(_healthWish);
          wishButtons[1].InitializeWish(_manaWish);
     }
     
     private void UpdateButtons(bool interactable)
     {
          foreach (WishButton button in wishButtons)
          {
               button.UpdateWish();
               button.ToggleButton(interactable);
          }
     }

     private IEnumerator PauseButtons()
     {
          foreach (WishButton button in wishButtons)
          {
               button.ToggleButton(false);
          }
          
          yield return new WaitForSeconds(0.1f);
          
          foreach (WishButton button in wishButtons)
          {
               button.ToggleButton(GameManager.Instance.Player.CanGetWish);
          }
     }

     private IEnumerator PauseButtons()
     {
          yield return new WaitForSeconds(0.2f);
          
          foreach (WishButton button in wishButtons)
          {
               button.ToggleButton(GameManager.Instance.Player.CanGetWish);
          }
     }
}
