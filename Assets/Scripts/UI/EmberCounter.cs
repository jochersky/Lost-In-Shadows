using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EmberCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;

    private void Start()
    {
        GameManager.Instance.Player.OnEmbersUpdated += UpdateEmberCount;
        text.text = "*~ " + GameManager.Instance.Player.Embers;
    }
    
    private void UpdateEmberCount(int amt)
    {
        text.text = "*~ " + amt;
    }
}
