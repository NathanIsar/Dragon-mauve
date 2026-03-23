using UnityEngine;

public class ChargingAttack : MonoBehaviour
{
    [SerializeField] int damage;
    [SerializeField] PlayerMovement player;
    private void OnTriggerEnter(Collider collision)
    {
        if ((collision.gameObject.CompareTag("ElecWeak") || collision.gameObject.CompareTag("FireWeak")) && player.IsCharging)
        {
            if (collision.gameObject.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(damage);
                Debug.Log($"{gameObject.name} a pris {damage} dégâts!");

            }
        }
    }
}
