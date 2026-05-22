using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class DropdownOpener : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private string dropdownSceneName = "Drop-down menu";
    [SerializeField] private DropdownContext context = DropdownContext.Default;

    public static DropdownContext Context { get; private set; } = DropdownContext.Default;

    public void OnPointerClick(PointerEventData eventData)
    {
        AudioManager.instance?.PlaySound("Common button");

        var scene = SceneManager.GetSceneByName(dropdownSceneName);
        if (scene.isLoaded)
        {
            Time.timeScale = 1f;
            SceneManager.UnloadSceneAsync(dropdownSceneName);
            return;
        }

        Context = context;
        SceneManager.LoadScene(dropdownSceneName, LoadSceneMode.Additive);
        Time.timeScale = 0f;
    }
}

public enum DropdownContext
{
    Default,
    Menu,
    Map
}
