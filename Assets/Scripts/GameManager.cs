using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using UnityEngine.Audio;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public static bool gameOver = false;
    public static bool levelWon = false;
    private static GameObject player;
    [SerializeField] private CinemachineCamera followCam;
    [SerializeField] private SurfaceEffector2D snowFloorSurfaceEffector2D;
    [SerializeField] public UIManager uiManager;

    // Audio fields
    [SerializeField] private AudioSource gameMusicPlayer;
    [SerializeField] private AudioResource gameplayMusic;
    [SerializeField] private AudioResource gameoverMusic;
    [SerializeField] private AudioResource levelCompleteMusic;



    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        ResetGameState();
    }

    public void GameOver()
    {
        Debug.Log("Game Over!");
        gameOver = true;
        StopFloorMovement();
        uiManager.ShowGameOver();
        PlayGameoverAudio();
    }

    private void PlayGameoverAudio()
    {
        gameMusicPlayer.resource = gameoverMusic;
        gameMusicPlayer.loop = false;
        gameMusicPlayer.Play();
    }
    private void PlayLevelCompleteAudio()
    {
        gameMusicPlayer.resource = levelCompleteMusic;
        gameMusicPlayer.loop = false;
        gameMusicPlayer.Play();
    }
    public void PlayGameplayAudio()
    {
        gameMusicPlayer.resource = gameplayMusic;
        gameMusicPlayer.Play();
    }

    public void ResetGame()
    {
        Debug.Log("Resetting game...");
        ResetGameState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ResetGameState()
    {
        gameOver = false;
        levelWon = false;
        uiManager.HideGameOver();
        uiManager.HideLevelPassed();
    }

    public void LevelWon()
    {
        Debug.Log("Level Won!");
        levelWon = true;
        uiManager.ShowLevelPassed();
        StopFloorMovement();
        PlayLevelCompleteAudio();
    }

    private void StopFloorMovement()
    {
        snowFloorSurfaceEffector2D.forceScale = 0f;
    }

    public void SetFloorSpeed(float speed)
    {
        snowFloorSurfaceEffector2D.speed = speed;
    }
    public static GameObject GetPlayer()
    {
        if (player == null)
        {
            player = GameObject.FindWithTag(Constants.PlayerTag);
            if (player == null)
            {
                Debug.LogError("Player object not found in the scene!");
            }
        }
        return player;
    }

    private void Update()
    {
        if (gameOver || levelWon)
        {
            if ((Mathf.Approximately(GetPlayer().GetComponent<Rigidbody2D>().linearVelocity.x, 0.0f) && !gameMusicPlayer.isPlaying) || InputSystem.actions.FindAction("Restart").triggered)
            {
                ResetGame();
            }
        }
    }

    
}
