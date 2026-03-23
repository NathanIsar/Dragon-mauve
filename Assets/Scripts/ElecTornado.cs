using UnityEngine;

public class TornadoDamage : MonoBehaviour
{
    [SerializeField] int damage;

    private void OnTriggerEnter(Collider collision)
    {
        
        if (collision.gameObject.CompareTag("ElecWeak"))
        {
            if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(damage);
                Debug.Log($"{gameObject.name} a pris {damage} dégâts!");
                
            }
        }
    }
}
