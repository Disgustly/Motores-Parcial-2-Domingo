using UnityEngine;
using TMPro;
public class CurrencyText : MonoBehaviour
{
    private TMP_Text counterText;
    private void Awake()
    {
        counterText = GetComponent<TMP_Text>();
    }
    private void Update()
    {
        // Show the current count every frame
        counterText.text = CurrencyManager.Instance.Coins.ToString();
    }
}
