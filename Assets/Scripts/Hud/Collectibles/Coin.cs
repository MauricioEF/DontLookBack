using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] int amount;

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.CompareTag("Player"))
        {
            AddCoins(amount);
            Destroy(gameObject);
        }

    }
    public void AddCoins(int amount)
    {
        CharacterData.Coins += amount;

        HudManager.Instance.UpdateCoins(CharacterData.Coins);
    }
}
