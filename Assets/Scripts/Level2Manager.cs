using UnityEngine;
using UnityEngine.SceneManagement;

public class Level2Manager : MonoBehaviour
{
    private const string EquipmentScene = "Equipment";

    private void Start()
    {
        AudioManager.instance?.PlayMusic("Level 2 music");
        SceneManager.LoadScene(EquipmentScene, LoadSceneMode.Additive);
    }
}
