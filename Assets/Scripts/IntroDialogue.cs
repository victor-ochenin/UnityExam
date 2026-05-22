using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class IntroDialogue : MonoBehaviour
{
    [SerializeField] private TMP_Text speechText;
    [SerializeField] private GameObject storyDude;
    [SerializeField] private GameObject textLevel1;
    [SerializeField] private GameObject textLevel2;
    [SerializeField] private GameObject treeZoneCircle;
    [SerializeField] private GameObject gravelandCircle;
    [SerializeField] private float delay = 3f;

    //Статический флаг — был ли хотя бы раз проигран Level 1 диалог (чтобы не повторять).
    private static bool _hasPlayed;

    private readonly string[] lines =
    {
        "Hi, my name is Trevor.",
        "I'll be your assistant.",
        "This is an exam game \n by a student \n from the Top Academy",
        "The game is pretty simple, \n I think you'll figure it out.",
        "Let's move on to level 1."
    };

    private readonly string[] level2Lines =
    {
        "Phew, we somehow escaped \n from these elves",
        "But this is \n just the beginning!",
        "Let's take a look \n at the graveland"
    };

    private void Start()
    {
        AudioManager.instance?.PlayMusic("Map music");

        bool skip = PlayerPrefs.GetInt("SkipDialogue", 0) == 1;
        bool isLevel2 = ScreenAfterLevelFinished.ShowLevel2OnMap;

        if (isLevel2)
        {
            //Сбрасываем ShowLevel2OnMap = false — чтобы при следующем заходе на карту снова не показывать этот диалог.
            ScreenAfterLevelFinished.MarkLevel2Seen();

            if (skip)
            {
                storyDude.SetActive(false);
                textLevel1.SetActive(true);
                treeZoneCircle.SetActive(true);
                textLevel2.SetActive(true);
                gravelandCircle.SetActive(true);
            }
            else
            {
                textLevel1.SetActive(true);
                treeZoneCircle.SetActive(true);
                textLevel2.SetActive(false);
                gravelandCircle.SetActive(false);
                storyDude.SetActive(true);
                StartCoroutine(PlayLevel2Dialogue());
            }
            return;
        }

        if (skip || _hasPlayed)
        {
            storyDude.SetActive(false);
            textLevel1.SetActive(true);
            treeZoneCircle.SetActive(true);

            bool level2Unlocked = ScreenAfterLevelFinished.Level2Unlocked;
            textLevel2.SetActive(level2Unlocked);
            gravelandCircle.SetActive(level2Unlocked);
            return;
        }

        textLevel1.SetActive(false);
        textLevel2.SetActive(false);
        treeZoneCircle.SetActive(false);
        gravelandCircle.SetActive(false);

        StartCoroutine(PlayDialogue());
    }

    private IEnumerator PlayDialogue()
    {
        for (int i = 0; i < lines.Length; i++)
        {
            speechText.text = lines[i];

            if (i == lines.Length - 1)
            {
                textLevel1.SetActive(true);
                treeZoneCircle.SetActive(true);
                _hasPlayed = true;
            }

            yield return new WaitForSeconds(delay);
        }
    }

    private IEnumerator PlayLevel2Dialogue()
    {
        for (int i = 0; i < level2Lines.Length; i++)
        {
            speechText.text = level2Lines[i];

            if (i == level2Lines.Length - 1)
            {
                textLevel2.SetActive(true);
                gravelandCircle.SetActive(true);
            }

            yield return new WaitForSeconds(delay);
        }
    }
}
