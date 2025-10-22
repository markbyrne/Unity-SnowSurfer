using Unity.Cinemachine;
using UnityEngine;

public class CharacterSelectionManager : MonoBehaviour
{
    [SerializeField] GameObject playerRex;
    [SerializeField] GameObject playerFlo;
    [SerializeField] GameObject uiCanvas;
    [SerializeField] CinemachineCamera followCam;


    private void Start()
    {
        Time.timeScale = 0f;
    }

    private void StartGame()
    {

        uiCanvas.SetActive(true);
        gameObject.SetActive(false);
        Time.timeScale = 1f;
        GameManager.Instance.PlayGameplayAudio();

    }

    private void SetPlayerCharacter(GameObject player)
    {
        player.SetActive(true);
    }

    public void SelectRex()
    {
        SetPlayerCharacter(playerRex);
        followCam.Follow = playerRex.transform;
        // Destroy(playerFlo);
        StartGame();
    }
    public void SelectFlo()
    {
        SetPlayerCharacter(playerFlo);
        followCam.Follow = playerFlo.transform;
        // Destroy(playerRex);
        StartGame();
    }

}
