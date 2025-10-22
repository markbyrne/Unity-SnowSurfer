using UnityEngine;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private ParticleSystem fireworks;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !GameManager.gameOver)
        {
            Debug.Log("Player has reached the finish line!");
            fireworks.Play();
            GameManager.Instance.LevelWon();
        }
    }
}
