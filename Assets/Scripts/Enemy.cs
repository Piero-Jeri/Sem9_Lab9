using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float ChangeDirectionTimer;
    [SerializeField] private float currentDirectionTimer;
    [SerializeField] private Vector2 CurrentDir;
    void Start()
    {
        ChangeDirection();
    }

    void Update()
    {
        MoveToDirection();
        Timer();
    }
    public void Timer()
    {
        currentDirectionTimer += Time.deltaTime;
        if (currentDirectionTimer > ChangeDirectionTimer)
        {
            ChangeDirection();
            currentDirectionTimer = 0;
        }
    }

    public void ChangeDirection()
    {
        float randomX = Random.Range(-1f, 1f);
        float randomY = Random.Range(-1f, 1f);
        CurrentDir = new Vector2(randomX, randomY);
    }

    public void MoveToDirection()
    {
        Vector3 target = (Vector3)CurrentDir + transform.position;
        Vector3 dir = (target - transform.position).normalized;

        transform.position += dir * speed * Time.deltaTime;
    }
}
