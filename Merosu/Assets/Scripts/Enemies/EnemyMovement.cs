using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 1.0f;
    void Update()
    {
        MoveLeft();
    }

    private void MoveLeft()
    {
        transform.position += moveSpeed * Vector3.left * Time.deltaTime;
    }
}