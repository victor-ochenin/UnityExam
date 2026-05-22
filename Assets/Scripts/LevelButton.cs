using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private string levelSceneName = "Level 2";
    [SerializeField] private string soundName = "Common button";

    private void OnMouseDown()
    {
        AudioManager.instance?.PlaySound(soundName);
        SceneManager.LoadScene(levelSceneName);
    }
}
