using UnityEngine;

public class Live : MonoBehaviour
{
    [SerializeField] int live;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AddLives(live);
            Destroy(gameObject);
        }
    }

    public void AddLives(int live)
    {
        CharacterData.Lives += live;

        HudManager.Instance.UpdateLives(CharacterData.Lives);
    }

    public void RemoveLives(int live) 
    {
        if (CharacterData.Lives == 0) return;

        CharacterData.Lives -= live;

        HudManager.Instance.UpdateLives(CharacterData.Lives);

    }
}
