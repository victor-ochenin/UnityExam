using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ScreenAfterLevelFinished : MonoBehaviour
{
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button mapButton;

    //Флаг: показывать ли на Map диалог Level 2.
    //Устанавливается в ShowResult(playerWon) — true если игрок победил. Сбрасывается в MarkLevel2Seen().
    public static bool ShowLevel2OnMap { get; private set; }

    //Флаг: разблокирован ли Level 2.
    //Устанавливается один раз при победе на Level 1 и не сбрасывается.
    //Используется в IntroDialogue чтобы показывать кружок Level 2 на карте при повторных заходах.
    public static bool Level2Unlocked { get; private set; }

    private void Awake()
    {
        if (mapButton != null)
            mapButton.onClick.AddListener(GoToMap);
    }

    public void ShowResult(bool playerWon)
    {
        gameObject.SetActive(true);

        if (mapButton != null) mapButton.gameObject.SetActive(true);

        resultText.text = playerWon ? "Won" : "Lost";
        ShowLevel2OnMap = playerWon;
        if (playerWon) Level2Unlocked = true;

        if (playerWon)
            AudioManager.instance?.PlaySound("Win");
        else
        {
            AudioManager.instance?.PlaySound("Defeat game");
        }

        Time.timeScale = 0f;
    }

    public void ShowLevel2EndResult()
    {
        PlayerPrefs.SetInt("SkipDialogue", 1);
        PlayerPrefs.Save();

        gameObject.SetActive(true);

        if (mapButton != null)
        {
            mapButton.gameObject.SetActive(true);
        }

        resultText.text = "The end?";
        AudioManager.instance?.PlaySound("Win");

        Time.timeScale = 0f;
    }

    public static void MarkLevel2Seen()
    {
        ShowLevel2OnMap = false;
    }

    private void GoToMap()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Map");
    }
}
