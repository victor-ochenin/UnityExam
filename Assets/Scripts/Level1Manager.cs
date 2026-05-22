using UnityEngine;
using UnityEngine.SceneManagement;

public class Level1Manager : MonoBehaviour
{
    private string equipmentSceneName = "Equipment";

    private void OnDestroy()
    {
        if (SceneManager.GetSceneByName(equipmentSceneName).isLoaded)
            SceneManager.UnloadSceneAsync(equipmentSceneName);
    }
}
