using System.Collections;
using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public struct EnemyEntry
    {
        public string resourcePath;
        public int count;
    }

    [System.Serializable]
    public struct Wave
    {
        public EnemyEntry[] enemies;
        public float spawnInterval;
    }

    [SerializeField] private Wave[] waves;
    [SerializeField] private string spawnpointName = "Enemys spawnpoint";
    [SerializeField] private float timeBetweenWaves = 12f;

    [Header("Level 2")]
    [SerializeField] private bool isLevel2;
    [SerializeField] private TMP_Text bossSpeechText;
    //Имя точки спавна для героя
    [SerializeField] private string playerSpawnpointName = "Player spawnpoint";

    //Кешированные Transform'ы точек спавна.
    private Transform spawnpoint;
    private Transform playerSpawnpoint;

    private void Awake()
    {
        if (!isLevel2 && (waves == null || waves.Length == 0))
            SetupDefaultWaves();

        var obj = GameObject.Find(spawnpointName);
        if (obj != null)
            spawnpoint = obj.transform;

        var playerObj = GameObject.Find(playerSpawnpointName);
        if (playerObj != null)
            playerSpawnpoint = playerObj.transform;

        if (isLevel2 && bossSpeechText == null)
        {
            var speechObj = GameObject.Find("speech");
            if (speechObj != null)
                bossSpeechText = speechObj.GetComponentInChildren<TMP_Text>(true);
        }
    }

    private void SetupDefaultWaves()
    {
        string elfDir = "Addons/BasicPack/2_Prefab/Elf";

        waves = new Wave[]
        {
            new Wave
            {
                enemies = new EnemyEntry[]
                {
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911222150076", count = 3 }
                },
                spawnInterval = 3f
            },
            new Wave
            {
                enemies = new EnemyEntry[]
                {
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911215638140", count = 2 }
                },
                spawnInterval = 3f
            },
            new Wave
            {
                enemies = new EnemyEntry[]
                {
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911222235923", count = 2 },
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911222150076", count = 2 }
                },
                spawnInterval = 2.5f
            },
            new Wave
            {
                enemies = new EnemyEntry[]
                {
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911215638140", count = 2 },
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911222150076", count = 2 },
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911222235923", count = 1 }
                },
                spawnInterval = 2f
            },
            new Wave
            {
                enemies = new EnemyEntry[]
                {
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911222235923", count = 3 },
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911215638140", count = 2 }
                },
                spawnInterval = 2f
            },
            new Wave
            {
                enemies = new EnemyEntry[]
                {
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911222346858", count = 1 },
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911222235923", count = 2 },
                    new EnemyEntry { resourcePath = $"{elfDir}/SPUM_20240911222150076", count = 3 }
                },
                spawnInterval = 2.5f
            }
        };
    }

    public void StartSpawning()
    {
        if (isLevel2)
            StartCoroutine(SpawnLevel2());
        else
            StartCoroutine(SpawnWaves());
    }

    private IEnumerator SpawnWaves()
    {
        while (true)
        {
            for (int w = 0; w < waves.Length; w++)
            {
                Wave wave = waves[w];

                if (w == waves.Length - 1)
                    AudioManager.instance?.PlayMusic("Boss music");

                for (int e = 0; e < wave.enemies.Length; e++)
                {
                    EnemyEntry entry = wave.enemies[e];

                    for (int i = 0; i < entry.count; i++)
                    {
                        SpawnEnemy(entry.resourcePath);
                        yield return new WaitForSeconds(wave.spawnInterval);
                    }
                }

                if (w < waves.Length - 1)
                    yield return new WaitForSeconds(timeBetweenWaves);
            }

            yield return new WaitForSeconds(timeBetweenWaves);

            for (int i = 0; i < 2; i++)
            {
                Wave wave = waves[i];
                for (int e = 0; e < wave.enemies.Length; e++)
                {
                    EnemyEntry entry = wave.enemies[e];
                    for (int j = 0; j < entry.count; j++)
                    {
                        SpawnEnemy(entry.resourcePath);
                        yield return new WaitForSeconds(wave.spawnInterval);
                    }
                }
                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }
    }

    private IEnumerator SpawnLevel2()
    {
        string devilDir = "Addons/BasicPack/2_Prefab/Devil";
        string humanDir = "Addons/BasicPack/2_Prefab/Human";

        AudioManager.instance?.PlayMusic("Level 2 music");

        for (int i = 0; i < 2; i++)
        {
            SpawnEnemy($"{devilDir}/SPUM_20240911215637878");
            yield return new WaitForSeconds(3f);
        }

        yield return new WaitForSeconds(5f);

        for (int i = 0; i < 2; i++)
        {
            SpawnEnemy($"{devilDir}/SPUM_20240911215637772");
            yield return new WaitForSeconds(3f);
        }

        yield return new WaitForSeconds(timeBetweenWaves);

        for (int i = 0; i < 2; i++)
        {
            SpawnEnemy($"{devilDir}/SPUM_20240911222030968");
            yield return new WaitForSeconds(3f);
        }

        yield return new WaitForSeconds(5f);

        for (int i = 0; i < 2; i++)
        {
            SpawnEnemy($"{devilDir}/SPUM_20240911215637772");
            yield return new WaitForSeconds(3f);
        }

        yield return new WaitForSeconds(timeBetweenWaves);

        AudioManager.instance?.PlayMusic("Boss music");

        KillAllUnits();

        EquipmentSlot.SpawnBlocked = true;
        if (WalletManager.instance != null)
            WalletManager.instance.StopIncome();

        GameObject minibossObj = null;
        if (spawnpoint != null)
        {
            var prefab = Resources.Load<GameObject>($"{devilDir}/SPUM_20240911215640719");
            if (prefab != null)
            {
                minibossObj = Instantiate(prefab, spawnpoint.position, Quaternion.identity);
                minibossObj.transform.SetParent(GetPersonsParent());
                SetupEnemy(minibossObj);
            }
        }

        GameObject heroObj = null;
        CombatController heroCc = null;
        if (playerSpawnpoint != null)
        {
            var prefab = Resources.Load<GameObject>($"{humanDir}/SPUM_20240911215638389");
            if (prefab != null)
            {
                heroObj = Instantiate(prefab, playerSpawnpoint.position, Quaternion.identity);
                heroObj.transform.SetParent(GetPersonsParent());
                heroCc = SetupAlly(heroObj);
            }
        }

        UnitMovement minibossMovement = null;
        UnitMovement heroMovement = null;

        if (minibossObj != null)
            minibossMovement = minibossObj.GetComponent<UnitMovement>();

        if (heroObj != null)
            heroMovement = heroObj.GetComponent<UnitMovement>();

        if (minibossMovement != null) minibossMovement.canMove = false;
        if (heroMovement != null) heroMovement.canMove = false;

        if (bossSpeechText != null)
        {
            bossSpeechText.transform.parent.gameObject.SetActive(true);

            string[] speechLines = new string[]
            {
                "You will never defeat \n the demon lord!",
                "I will avenge what \n you did to the sacred tree!",
                "My grandmother lived there!",
                "You will suffer!"
            };

            for (int i = 0; i < speechLines.Length; i++)
            {
                bossSpeechText.text = speechLines[i];
                yield return new WaitForSeconds(5f);
            }

            bossSpeechText.transform.parent.gameObject.SetActive(false);
        }

        if (minibossMovement != null) minibossMovement.canMove = true;
        if (heroMovement != null) heroMovement.canMove = true;

        if (heroCc != null)
            yield return new WaitUntil(() => heroCc == null || heroCc.currentHp <= 0);

        if (minibossMovement != null)
        {
            minibossMovement.canMove = false;
            var minibossAnim = minibossObj.GetComponentInChildren<Animator>();
            if (minibossAnim != null)
                minibossAnim.SetBool("1_Move", false);
        }

        yield return new WaitForSeconds(3f);

        var screens = FindObjectsByType<ScreenAfterLevelFinished>(FindObjectsInactive.Include);
        if (screens.Length > 0)
            screens[0].ShowLevel2EndResult();
    }

    private void KillAllUnits()
    {
        var personsParent = GetPersonsParent();
        for (int i = personsParent.childCount - 1; i >= 0; i--)
        {
            var child = personsParent.GetChild(i);
            if (child != null)
                Destroy(child.gameObject);
        }
    }

    private void SpawnEnemy(string resourcePath)
    {
        if (spawnpoint == null) return;

        var prefab = Resources.Load<GameObject>(resourcePath);
        if (prefab != null)
        {
            var enemy = Instantiate(prefab, spawnpoint.position, Quaternion.identity);
            enemy.transform.SetParent(GetPersonsParent());
            SetupEnemy(enemy);
        }
    }

    private void SetupEnemy(GameObject enemy)
    {
        var movement = enemy.AddComponent<UnitMovement>();
        movement.directionX = -1;
        movement.stopX = -13f;
        movement.speed = 1.5f;
    }

    private CombatController SetupAlly(GameObject character)
    {
        var movement = character.AddComponent<UnitMovement>();
        movement.directionX = 1;
        movement.stopX = 15f;
        movement.speed = 2f;
        movement.FlipSprite();

        return character.GetComponent<CombatController>();
    }

    private Transform GetPersonsParent()
    {
        var obj = GameObject.Find("Persons on scene");
        if (obj == null)
        {
            obj = new GameObject("Persons on scene");
        }
        return obj.transform;
    }
}
