using UnityEngine;

public class UnitMovement : MonoBehaviour
{
    public float speed = 2f;
    public int directionX = 1;
    public float stopX;
    public bool canMove = true;

    private void Update()
    {
        if (!canMove) return;

        transform.position += Vector3.right * directionX * speed * Time.deltaTime;
    }

    public void FlipSprite()
    {
        Transform target = transform.childCount > 0 ? transform.GetChild(0) : transform;

        Vector3 scale = target.localScale;
        scale.x = directionX > 0 ? -1f : 1f;
        target.localScale = scale;
    }
}
