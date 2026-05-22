using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    [SerializeField] private float maxHp = 500f;
    [SerializeField] private string attackSound = "Base attack";
    [SerializeField] private bool isPlayerBase = true;
    [SerializeField] private TextMeshProUGUI hpText;

    private float currentHp;
    private readonly List<CombatController> attackers = new();
    // Для каждого атакующего хранится время, когда он сможет нанести следующий удар. Каждый юнит атакует в своём темпе.
    private readonly Dictionary<CombatController, float> nextAttackTimes = new();

    private void Awake()
    {
        currentHp = maxHp;
    }

    private void Start()
    {
        UpdateHpText();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var cc = other.GetComponent<CombatController>();
        if (cc == null) return;

        //- Если это база игрока (isPlayerBase == true) — атакуют только враги (isEnemy == true)
        //-Если это база врага(isPlayerBase == false) — атакуют только союзники(isEnemy == false)
        bool isEnemy = cc.Stats?.stats?.isEnemy ?? false;
        bool shouldAttack = (isPlayerBase && isEnemy) || (!isPlayerBase && !isEnemy);

        if (shouldAttack && !attackers.Contains(cc))
        {
            attackers.Add(cc);
            nextAttackTimes[cc] = 0f;
            cc.StopMovement();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var cc = other.GetComponent<CombatController>();
        if (cc != null && attackers.Remove(cc))
        {
            nextAttackTimes.Remove(cc);
            cc.ResumeMovement();
        }
    }

    private void Update()
    {
        attackers.RemoveAll(a =>
        {
            if (a == null || a.currentHp <= 0)
            {
                nextAttackTimes.Remove(a);
                return true;
            }
            return false;
        });

        if (attackers.Count == 0) return;

        bool attacked = false;

        //Проходим по списку с конца (чтобы удаление не сломало индексацию)
        for (int i = attackers.Count - 1; i >= 0; i--)
        {
            var a = attackers[i];
            if (a == null) continue;

            float nextTime = nextAttackTimes[a];
            if (Time.time >= nextTime)
            {
                float dmg = a.Stats?.stats?.attackDamage ?? 10f;
                currentHp = Mathf.Max(0, currentHp - dmg);
                attacked = true;

                AudioManager.instance?.PlaySound(attackSound);
                a.TriggerAttackAnim();

                float cd = a.Stats?.stats?.attackCooldown ?? 1f;
                nextAttackTimes[a] = Time.time + cd;
            }
        }

        if (attacked)
        {
            UpdateHpText();

            if (currentHp <= 0)
            {
                foreach (var a in attackers)
                    if (a != null) a.ResumeMovement();
                Destroy(gameObject);
                LoadResultScene();
            }
        }
    }

    private void LoadResultScene()
    {
        var screens = FindObjectsByType<ScreenAfterLevelFinished>(FindObjectsInactive.Include);
        if (screens.Length > 0)
            screens[0].ShowResult(!isPlayerBase);
    }

    private void UpdateHpText()
    {
        if (hpText == null) return;
        hpText.text = ((int)currentHp).ToString();
    }
}
