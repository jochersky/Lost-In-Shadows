using UnityEngine;

public class HUDUI : MonoBehaviour
{
    [SerializeField] private GameObject addToInventoryText;
    [SerializeField] private GameObject navigateDialogueText;
    [SerializeField] private GameObject talkToNPCText;

    private void Start()
    {
        EventBus.Instance.OnChestOpened += chestInteractable =>
        {
            if (addToInventoryText) addToInventoryText?.SetActive(chestInteractable);
        };

        EventBus.Instance.OnDialogueOptionsToggled += visible =>
        {
            if (navigateDialogueText) navigateDialogueText?.SetActive(visible);
        };

        EventBus.Instance.OnNPCNearby += nearby =>
        {
            if (talkToNPCText) talkToNPCText?.SetActive(nearby);
        };
    }
}
