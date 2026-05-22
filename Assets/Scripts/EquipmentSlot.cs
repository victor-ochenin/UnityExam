using UnityEngine;

public class EquipmentSlot : MonoBehaviour
{
    //Статический флаг — блокировка спавна юнитов. Устанавливается в true перед волной 3 в Level 2, сбрасывается в false при Start() каждого слота.
    public static bool SpawnBlocked;

    [SerializeField] private string characterResourcePath;
    [SerializeField] private string spawnpointName = "Player spawnpoint";
    [SerializeField] private int spawnCost = 10;
    [SerializeField] private SpriteRenderer slotRenderer;

    private Color originalColor;
    private readonly Color disabledColor = new Color(0.4f, 0.4f, 0.4f, 1f);

    private void Start()
    {
        //Сбрасываем статический флаг при старте каждого слота (чтобы не остался true после предыдущей игры).
        SpawnBlocked = false;

        if (slotRenderer == null)
            slotRenderer = GetComponent<SpriteRenderer>();

        if (slotRenderer != null)
            originalColor = slotRenderer.color;

        UpdateSlotState();

        if (WalletManager.instance != null)
            WalletManager.instance.OnBalanceChanged += UpdateSlotState;
    }

    private void OnDestroy()
    {
        if (WalletManager.instance != null)
            WalletManager.instance.OnBalanceChanged -= UpdateSlotState;
    }

    private void UpdateSlotState()
    {
        if (slotRenderer == null) return;

        //Слот доступен если: не заблокирован спавн, есть WalletManager, хватает денег.
        bool canAfford = !SpawnBlocked && WalletManager.instance != null && WalletManager.instance.CanAfford(spawnCost);
        //Запоминаем, был ли слот серым до этого вызова (чтобы проиграть звук только при переходе из серого в цветной).
        bool wasDisabled = slotRenderer.color == disabledColor;

        slotRenderer.color = canAfford ? originalColor : disabledColor;

        if (canAfford && wasDisabled)
            AudioManager.instance?.PlaySound("Recharge");
    }

    private void OnMouseDown()
    {
        if (SpawnBlocked) return;
        if (string.IsNullOrEmpty(characterResourcePath)) return;

        if (WalletManager.instance == null || !WalletManager.instance.CanAfford(spawnCost)) return;

        var spawnpoint = GameObject.Find(spawnpointName);
        if (spawnpoint == null) return;

        AudioManager.instance?.PlaySound("Bank button");
        WalletManager.instance.TryDeduct(spawnCost);

        //Загружаем префаб из Resources/, спавним на точке, добавляем в Persons on scene, настраиваем движение.
        var prefab = Resources.Load<GameObject>(characterResourcePath);
        if (prefab != null)
        {
            var character = Instantiate(prefab, spawnpoint.transform.position, Quaternion.identity);
            character.transform.SetParent(GetPersonsParent());
            SetupAlly(character);
        }
    }

    private void SetupAlly(GameObject character)
    {
        var movement = character.AddComponent<UnitMovement>();
        movement.directionX = 1;
        movement.stopX = 15f;
        movement.speed = 2f;
        movement.FlipSprite(); //// отражаем спрайт вправо (по умолчанию SPUM смотрит влево)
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
