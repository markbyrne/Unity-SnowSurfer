using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controls the player character.
/// </summary>


public class PlayerController : MonoBehaviour
{
    // Movement variables
    [SerializeField] float normalTorqueAmount = 3f;
    [SerializeField] float normalSpeed = 15f;
    [SerializeField] float boostSpeed = 25f;
    InputAction inputAction;
    Rigidbody2D rb;

    // Flip and score variables
    int flipCount = 0;
    float previousRotation = 0f;
    float totalRotation = 0f;
    bool isGrounded = false;
    float airtime = 0f;
    int score = 0;

    // Powerup variables
    float powerupTimer = 0f;
    PowerupSO currentPowerup;


    void Start()
    {
        inputAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        GameManager.Instance.SetFloorSpeed(normalSpeed);
        score = 0;
    }

    void Update()
    {
        if (!GameManager.gameOver && !GameManager.levelWon)
        {
            HandleInput();
        }
        if (currentPowerup != null)
        {
            powerupTimer -= Time.deltaTime;
            if (powerupTimer <= 0f)
            {
                removePowerup();
            }   
        }
    }

    void removePowerup()
    {
        currentPowerup = null;
        powerupTimer = 0f;
        GameManager.Instance.uiManager.hideBoostLabel();
    }   

    void HandleInput()
    {
        HandleRotation();
        HandleSpeed();
        calculateFlips();
    }

    void HandleRotation()
    {
        Vector2 inputVector = inputAction.ReadValue<Vector2>();
        float torqueAmount = normalTorqueAmount;

        // Apply rotation boost from powerup if active
        if (currentPowerup != null && currentPowerup.powerupTypeEnum == PowerupSO.PowerupTypeEnum.Rotate_Boost)
        {
            torqueAmount *= currentPowerup.BoostMultiplier;
        }

        rb.AddTorque(-inputVector.x * torqueAmount);
    }
    void HandleSpeed()
    {
        Vector2 inputVector = inputAction.ReadValue<Vector2>();
        float moveSpeed = normalSpeed;

        // boost input
        if (inputVector.y > 0)
        {
            moveSpeed = boostSpeed;
        }

        // Apply speed boost from powerup if active
        if (currentPowerup != null && currentPowerup.powerupTypeEnum == PowerupSO.PowerupTypeEnum.Speed_Boost)
        {
            moveSpeed *= currentPowerup.BoostMultiplier;
        }

        GameManager.Instance.SetFloorSpeed(moveSpeed);
    }

    public void SetIsGrounded(bool grounded)
    {
        isGrounded = grounded;
        if (isGrounded)
        {
            scoreFlips();
            previousRotation = transform.rotation.eulerAngles.z;
            totalRotation = 0f;
            flipCount = 0;
            airtime = 0f;
            GameManager.Instance.uiManager.DisableAirtimeAndFlips();
        }
    }

    void scoreFlips()
    {
        score += flipCount * 100 * (int)airtime;
        print("Score: " + score);
        GameManager.Instance.uiManager.UpdateScore(score);
    }

    void calculateFlips()
    {
        if (!isGrounded)
        {
            airtime += Time.deltaTime;
            float currentRotation = transform.rotation.eulerAngles.z;

            float deltaRotation = Mathf.DeltaAngle(previousRotation, currentRotation);
            totalRotation += deltaRotation;

            if (Mathf.Abs(totalRotation) >= 340f)
            {
                flipCount += 1;
                totalRotation = totalRotation % 340f;
                print("Flip Count: " + flipCount);
            }

            if (airtime > 1f)
            {
                GameManager.Instance.uiManager.UpdateAirtime(airtime);
                GameManager.Instance.uiManager.UpdateFlips(flipCount);
            }


            previousRotation = currentRotation;
        }
    }

    public void ApplyPowerup(PowerupSO powerup)
    {
        currentPowerup = powerup;
        powerupTimer = powerup.time;
        GameManager.Instance.uiManager.showBoostLabel(powerup.powerupTypeEnum.ToString().Replace("_"," "));
    }
}
