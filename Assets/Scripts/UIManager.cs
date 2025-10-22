using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private TMP_Text levelPassedText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text airtimeText;
    [SerializeField] private TMP_Text flipsText;
    [SerializeField] private TMP_Text boostLabelText;

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score.ToString();
    }
    public void UpdateAirtime(float airtime)
    {
        airtimeText.gameObject.SetActive(true);
        airtimeText.text = "Airtime: " + airtime.ToString("F1");
    }
    public void UpdateFlips(int flips)
    {
        flipsText.gameObject.SetActive(true);
        flipsText.text = "Flips: " + flips.ToString();
    }
    public void DisableAirtimeAndFlips()
    {
        airtimeText.gameObject.SetActive(false);
        flipsText.gameObject.SetActive(false);
    }
    public void ShowGameOver()
    {
        gameOverText.gameObject.SetActive(true);
    }
    public void HideGameOver()
    {
        gameOverText.gameObject.SetActive(false);
    }
    public void ShowLevelPassed()
    {
        levelPassedText.gameObject.SetActive(true);
    }
    public void HideLevelPassed()
    {
        levelPassedText.gameObject.SetActive(false);
    }
    public void showBoostLabel(string boostType)
    {
        boostLabelText.gameObject.SetActive(true);
        boostLabelText.text = boostType + "!";
    }
    public void hideBoostLabel()
    {
        boostLabelText.gameObject.SetActive(false);
        
    }
}
