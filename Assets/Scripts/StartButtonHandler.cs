using System.Collections;
using UnityEngine;
using TMPro;

public class StartButtonHandler : MonoBehaviour
{
    [SerializeField] private float delayBeforeStart = 12f;

    private TextMeshProUGUI buttonText;
    private GameObject storyDude;
    private bool hasStarted;

    private void Awake()
    {
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
        var dude = GameObject.Find("Story dude");
        if (dude != null)
            storyDude = dude;
    }

    private void OnMouseDown()
    {
        OnStartClicked();
    }

    public void OnStartClicked()
    {
        if (!hasStarted)
        {
            hasStarted = true;
            AudioManager.instance?.PlaySound("Common button");

            if (buttonText != null)
                buttonText.text = "Upgrade \n50$";

            if (storyDude != null)
                storyDude.SetActive(false);

            if (WalletManager.instance != null)
                WalletManager.instance.StartIncome();

            StartCoroutine(DelayedStart());
        }
        else
        {
            if (WalletManager.instance != null && WalletManager.instance.TryUpgrade())
            {
                AudioManager.instance?.PlaySound("Bank button");
                if (buttonText != null)
                    buttonText.text = "Upgrade \n" + WalletManager.instance.upgradeCost + "$";
            }
        }
    }

    private IEnumerator DelayedStart()
    {
        float waitTime = delayBeforeStart + Random.Range(-2f, 2f);
        yield return new WaitForSeconds(waitTime);

        var spawner = FindAnyObjectByType<EnemySpawner>();
        if (spawner != null)
            spawner.StartSpawning();
    }
}
