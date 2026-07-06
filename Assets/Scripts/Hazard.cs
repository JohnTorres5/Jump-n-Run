using UnityEngine;

public class Hazard : MonoBehaviour
{
    public float damage = 100f; // instant kill by default

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerHealth>().TakeDamage(damage);
        }
    }
}
