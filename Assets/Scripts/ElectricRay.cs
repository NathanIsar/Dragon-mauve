using UnityEngine;

public class ElectricDamage : MonoBehaviour
{
    [SerializeField] private int damagePerTick = 1;
    [SerializeField] private float damageInterval = 0.1f; // every 0.1 seconds
    [SerializeField] private string targetTag = "ElecWeak";

    private float timer = 0f;

    private void OnTriggerStay(Collider collider)
    {
        if (!collider.CompareTag(targetTag))
            return;

        timer += Time.deltaTime;

        if (timer >= damageInterval)
        {
            if (collider.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(damagePerTick);
                Debug.Log($"{gameObject.name} dealt {damagePerTick} damage!");
            }

            timer = 0f;
        }
    }

    private void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag(targetTag))
        {
            timer = 0f; // reset when leaving target
        }
    }
}
