using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DropdownMenuManager : MonoBehaviour
{
    private const string MenuScene = "Menu";
    private const string MapScene = "Map";

    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button mapButton;
    [SerializeField] private Button backButton;
    //Корневой Transform Canvas — чтобы менять масштаб.
    [SerializeField] private Transform canvasTransform;
    //Коэффициент уменьшения для compact-режима (Menu и Map) так как там размер камеры 5
    [SerializeField] private float compactScale = 0.5f;
    [SerializeField] private Toggle skipDialogueToggle;

    //Кеши: оригинальный масштаб Canvas, RectTransform'ы кнопок и позиция MainMenuButton
    private Vector3 originalScale;
    private RectTransform mainMenuRect;
    private RectTransform backRect;
    private Vector3 mainMenuPosition;

    private void Awake()
    {
        //Запоминаем оригинальный масштаб Canvas
        originalScale = canvasTransform.localScale;
    }

    private void Start()
    {
        var ctx = DropdownOpener.Context;
        bool isCompact = ctx != DropdownContext.Default;
        bool showToggle = ctx == DropdownContext.Menu;

        if (isCompact)
        {
            canvasTransform.localScale = originalScale * compactScale;

            if (ctx == DropdownContext.Map)
            {
                mainMenuButton.gameObject.SetActive(true);
                mapButton.gameObject.SetActive(false);

                var mapRect = mapButton.GetComponent<RectTransform>();
                backRect = backButton.GetComponent<RectTransform>();
                backRect.anchoredPosition3D = mapRect.anchoredPosition3D;
            }
            else
            {
                mainMenuButton.gameObject.SetActive(false);
                mapButton.gameObject.SetActive(false);

                mainMenuRect = mainMenuButton.GetComponent<RectTransform>();
                backRect = backButton.GetComponent<RectTransform>();
                mainMenuPosition = mainMenuRect.anchoredPosition3D;
                backRect.anchoredPosition3D = mainMenuPosition;
            }

            backButton.gameObject.SetActive(true);
        }
        else
        {
            canvasTransform.localScale = originalScale;
            mainMenuButton.gameObject.SetActive(true);
            mapButton.gameObject.SetActive(true);
            backButton.gameObject.SetActive(true);
        }

        if (showToggle && skipDialogueToggle != null)
        {
            skipDialogueToggle.gameObject.SetActive(true);
            skipDialogueToggle.isOn = PlayerPrefs.GetInt("SkipDialogue", 0) == 1;
            skipDialogueToggle.onValueChanged.AddListener(v => PlayerPrefs.SetInt("SkipDialogue", v ? 1 : 0));

            var mapRect = mapButton.GetComponent<RectTransform>();
            var toggleRect = skipDialogueToggle.GetComponent<RectTransform>();
            toggleRect.anchoredPosition3D = mapRect.anchoredPosition3D;
        }
        else if (skipDialogueToggle != null)
        {
            skipDialogueToggle.gameObject.SetActive(false);
        }

        backButton.onClick.RemoveAllListeners();
        backButton.onClick.AddListener(GoBack);
    }

    public void GoToMenu()
    {
        AudioManager.instance?.PlaySound("Common button");
        Time.timeScale = 1f;
        SceneManager.LoadScene(MenuScene);
    }

    public void GoToMap()
    {
        AudioManager.instance?.PlaySound("Common button");
        Time.timeScale = 1f;
        SceneManager.LoadScene(MapScene);
    }

    public void GoBack()
    {
        AudioManager.instance?.PlaySound("Common button");
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync("Drop-down menu");
    }
}
