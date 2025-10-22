using UnityEngine;

public class SnowTrail : MonoBehaviour
{
    [SerializeField] private ParticleSystem BoardParticles;
    [SerializeField] private AudioSource BoardSound;
    PlayerController playerController;
    
    private void Start()
    {
        playerController = GetComponentInParent<PlayerController>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag(Constants.FloorTag))
        {
            if (!GameManager.gameOver)
            {
                BoardParticles.Play();
                BoardSound.Play();
            }
            
            playerController.SetIsGrounded(true);
        }
    }
    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag(Constants.FloorTag))
        {
            BoardParticles.Stop();
            BoardSound.Stop();
            playerController.SetIsGrounded(false);
        }
    }
}
