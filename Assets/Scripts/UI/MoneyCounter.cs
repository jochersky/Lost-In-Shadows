using System.ComponentModel;
using TMPro;
using UnityEngine;

public class MoneyCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;

    private void Start()
    {
        InventoryManager.Instance.OnMoneyCountChanged += UpdateMoneyCount;
        text.text = "$ " + InventoryManager.Instance.GetMoneyCount();
    }
    
    private void UpdateMoneyCount(int amt)
    {
        text.text = "$ " + amt;
    }
}
