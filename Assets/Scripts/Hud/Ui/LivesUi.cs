using TMPro;
using UnityEngine;

public class LivesUi : MonoBehaviour
{
    [SerializeField] private TMP_Text lives;

    public void UpdateValue(int value)
    {
        lives.text = "      : " + value.ToString();
    }
}
