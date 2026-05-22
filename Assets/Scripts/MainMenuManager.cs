using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Map";
    
    void Start()
    {
        AudioManager.instance?.PlayMusic("Map music");
    }

    public void Play() 
    {  
        AudioManager.instance?.PlaySound("Common button"); 
        SceneManager.LoadScene(gameSceneName); 
    }

    public void Exit() 
    { 
        AudioManager.instance?.PlaySound("Common button"); 
        Application.Quit(); 
    }
}
