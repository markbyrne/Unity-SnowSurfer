using UnityEngine;

public class PowerupManager : MonoBehaviour
{
    [SerializeField] private PowerupSO powerup;
    [SerializeField] private ParticleSystem particles;

    private void Start()
    {
        if (powerup == null)
        {
            PowerupSO[] powerupTypes = Resources.LoadAll<PowerupSO>("");
            powerup = powerupTypes[Random.Range(0, powerupTypes.Length)];
            Debug.Log("Selected Powerup: " + powerup.name);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player collected powerup: " + powerup.name);
            other.GetComponent<PlayerController>().ApplyPowerup(powerup);
            particles.Play();
            GetComponent<SpriteRenderer>().enabled = false;
            Invoke("kill", 1);
        }
    }

    void kill()
    {
        Destroy(gameObject);
    }
}
