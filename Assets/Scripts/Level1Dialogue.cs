using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Level1Dialogue : MonoBehaviour
{
    [SerializeField] private GameObject storyDude;
    [SerializeField] private TMP_Text speechText;
    [SerializeField] private float delay = 5f;

    private readonly string[] lines =
    {
        "The elves will be \n the first to go against you.",
        "They were offended \n by me for some reason.",
        "Probably because \n I accidentally went to the bathroom \n under their sacred tree.",
        "Your task is to destroy the \n enemy's base \n faster before they destroy yours",
        "My guys will help you with this.",
        "But not for nothing! \n Each of them is a mercenary \n and wants money",
        "Over time, they will accumulate in \n the upper-left corner.",
        "I think I've told you everything. \n When you're ready, \n press the Start button."
    };

    private void Start()
    {
        AudioManager.instance?.PlayMusic("Level 1 music");

        bool skip = PlayerPrefs.GetInt("SkipDialogue", 0) == 1;

        if (skip)
        {
            if (storyDude != null)
                storyDude.SetActive(false);
            SceneManager.LoadScene("Equipment", LoadSceneMode.Additive);
            return;
        }

        StartCoroutine(PlayDialogue());
    }

    private IEnumerator PlayDialogue()
    {
        for (int i = 0; i < lines.Length; i++)
        {
            speechText.text = lines[i];

            if (i == 4)
            {
                SceneManager.LoadScene("Equipment", LoadSceneMode.Additive);
            }

            yield return new WaitForSeconds(delay);
        }
    }
}
