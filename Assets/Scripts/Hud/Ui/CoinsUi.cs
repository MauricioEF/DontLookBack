using TMPro;
using UnityEngine;

public class CoinsUi : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;

    public void UpdateValue(int value)
    {
        coinsText.text = "    : " + value.ToString();
    }
}
