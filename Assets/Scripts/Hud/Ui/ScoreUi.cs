using TMPro;
using UnityEngine;

public class ScoreUi : MonoBehaviour
{
    [SerializeField] private TMP_Text score;

    public void UpdateValue(int value)
    {
        score.text = "Score : " + value.ToString();
    }
}
