using UnityEngine;

public class CombatController : MonoBehaviour
{
    public float currentHp;
    private float attackTimer;
    private bool isFighting;
    private bool isStoppedByBase;

    private UnitMovement movement;
    private CharacterStats myStats;
    //Свойство-геттер для доступа из других классов (через него BaseHealth читает attackDamage / attackCooldown)
    public CharacterStats Stats => myStats;
    private Animator animator;

    private void Awake()
    {
        myStats = GetComponent<CharacterStats>();
        animator = GetComponentInChildren<Animator>();

        if (myStats != null && myStats.stats != null)
            currentHp = myStats.stats.maxHp;
    }

    private void Start()
    {
        movement = GetComponent<UnitMovement>();
        SetMoveAnim(true);
    }

    private void Update()
    {
        if (currentHp <= 0) return;

        var target = FindNearestEnemy();
        if (target != null)
        {
            isFighting = true;
            if (movement != null)
                movement.canMove = false;
            SetMoveAnim(false);

            //Ждём свой личный attackCooldown, затем наносим урон цели и проигрываем анимацию + звук атаки.
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0)
            {
                attackTimer = myStats != null && myStats.stats != null ? myStats.stats.attackCooldown : 1f;
                float dmg = myStats != null && myStats.stats != null ? myStats.stats.attackDamage : 10f;
                target.TakeDamage(dmg);
                PlayAttackAnim();
            }
        }
        else
        {
            if (!isStoppedByBase && isFighting)
            {
                isFighting = false;
                if (movement != null)
                    movement.canMove = true;
                SetMoveAnim(true);
            }
        }
    }

    private CombatController FindNearestEnemy()
    {
        float range = 3f;
        bool iAmEnemy = myStats != null && myStats.stats != null && myStats.stats.isEnemy;

        var all = FindObjectsByType<CombatController>(FindObjectsInactive.Exclude);
        CombatController nearest = null;
        float nearestDist = range;

        //Перебираем всех: если враг и в радиусе — запоминаем ближайшего.
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] == this) continue; // пропускаем себя
            if (all[i].currentHp <= 0) continue; // пропускаем мёртвых

            bool targetIsEnemy = all[i].Stats != null && all[i].Stats.stats != null && all[i].Stats.stats.isEnemy;
            if (iAmEnemy == targetIsEnemy) continue; // пропускаем своих

            float dist = Vector2.Distance(transform.position, all[i].transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = all[i];
            }
        }

        return nearest;
    }

    //Вызывается из BaseHealth.OnTriggerEnter2D() когда юнит заходит в триггер базы.
    //Устанавливает флаг isStoppedByBase(чтобы Update не возобновил движение, когда рядом нет врагов).
    public void StopMovement()
    {
        isStoppedByBase = true;
        if (movement != null)
            movement.canMove = false;
        SetMoveAnim(false);
        isFighting = true;
    }

    //Вызывается из BaseHealth.OnTriggerExit2D() когда юнит покидает триггер базы.
    //Снимает все флаги остановки и возобновляет движение.
    public void ResumeMovement()
    {
        isStoppedByBase = false;
        isFighting = false;
        if (movement != null)
            movement.canMove = true;
        SetMoveAnim(true);
    }

    public void TakeDamage(float amount)
    {
        currentHp -= amount;
        if (currentHp <= 0)
            Die();
    }

    private void Die()
    {
        SetMoveAnim(false);
        PlayDeathAnim();

        if (myStats != null && myStats.stats != null)
        {
            int soundNum = Random.Range(1, 3);
            AudioManager.instance?.PlaySound("Defeat " + soundNum);

            if (myStats.stats.isEnemy && myStats.stats.killReward > 0 && WalletManager.instance != null)
                WalletManager.instance.AddBalance(myStats.stats.killReward);
        }

        //Финальная остановка движения, уничтожение объекта через 0.5 секунды (чтобы анимация смерти успела проиграться).
        if (movement != null)
            movement.canMove = false;
        Invoke(nameof(DestroySelf), 0.5f);
    }

    private void DestroySelf()
    {
        Destroy(gameObject);
    }

    private void PlayDeathAnim()
    {
        if (animator != null)
            animator.SetTrigger("4_Death");
    }

    public void TriggerAttackAnim()
    {
        if (animator != null)
            animator.SetTrigger("2_Attack");
    }

    private void PlayAttackAnim()
    {
        if (animator != null)
            animator.SetTrigger("2_Attack");

        if (myStats != null && myStats.stats != null)
        {
            string sound = myStats.stats.isEnemy ? "Enemy attack" : "Player attack";
            AudioManager.instance?.PlaySound(sound);
        }
    }

    private void SetMoveAnim(bool moving)
    {
        if (animator != null)
            animator.SetBool("1_Move", moving);
    }
}
