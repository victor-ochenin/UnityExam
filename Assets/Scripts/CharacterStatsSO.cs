using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterStats", menuName = "Game/Character Stats")]
public class CharacterStatsSO : ScriptableObject
{
    public string characterName;
    public float maxHp = 100f;
    public float attackDamage = 10f;
    public float moveSpeed = 2f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    public int killReward;
    public bool isEnemy;
}
