using UnityEngine;

public class ProjectileDamage : MonoBehaviour
{
    [SerializeField] int damage;

    private void OnTriggerEnter(Collider collision)
    {
        
        if (collision.gameObject.CompareTag("FireWeak"))
        {
            Destroy(gameObject, 2f);
            if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(damage);
                Debug.Log($"{gameObject.name} a pris {damage} d�g�ts!");
                
            }
        }
    }
}
