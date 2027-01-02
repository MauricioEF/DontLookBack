using UnityEngine;

public class Score : MonoBehaviour
{
    [SerializeField] int score;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AddScore(score);
            Destroy(gameObject);
        }
    }

    public void AddScore(int score)
    {
        CharacterData.Score += score;

        HudManager.Instance.UpdateScore(CharacterData.Score);
    }

    public void RemoveScore(int score)
    {
        if (CharacterData.Score == 0) return;

        CharacterData.Score = Mathf.Max(0, CharacterData.Score - score);

        HudManager.Instance.UpdateScore(CharacterData.Score);
    }
}
