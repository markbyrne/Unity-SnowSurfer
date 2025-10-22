using UnityEngine;
using UnityEngine.Audio;

public class PlayerCollisionDetector : MonoBehaviour
{
    [SerializeField] private ParticleSystem headCollisionParticles;
    [SerializeField] private AudioSource crashSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(Constants.FloorTag))
        {
            print("Player head collided with the floor.");
            if (!GameManager.levelWon)
            {
                crashSound.Play();
                headCollisionParticles.Play();
                if (!GameManager.gameOver)
                {
                    GameManager.Instance.GameOver();
                }
            }
        }
    }

}
