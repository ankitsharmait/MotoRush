using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float speed = 10f;
    public float followDistance = 50f;
    public float rotationSpeed = 5f;
    public float avoidDistance = 5f; // How close enemies can be before avoiding each other

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }
    }

    void Update()
    {
        if (player == null)
            return;

        // Find direction to player
        Vector3 direction = (player.position - transform.position).normalized;

        // Smooth rotation toward player
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);

        // Move forward
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // Avoid nearby enemies
        AvoidOtherEnemies();
    }

    void AvoidOtherEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if (enemy != gameObject)
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance < avoidDistance)
                {
                    // Move slightly away from the nearby enemy
                    Vector3 awayDir = (transform.position - enemy.transform.position).normalized;
                    transform.position += awayDir * Time.deltaTime * speed * 0.5f;
                }
            }
        }
    }
}
