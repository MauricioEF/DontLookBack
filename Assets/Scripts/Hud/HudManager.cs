using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class HudManager : MonoBehaviour
{
    public static HudManager Instance { get; private set; }

    [SerializeField] private ScoreUi scoreUI;
    [SerializeField] private CoinsUi coinsUI;
    [SerializeField] private LivesUi livesUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void UpdateScore(int value)
    {
        scoreUI.UpdateValue(value);
    }

    public void UpdateCoins(int value)
    {
        coinsUI.UpdateValue(value);
    }

    public void UpdateLives(int value)
    {
        livesUI.UpdateValue(value);
    }
}
