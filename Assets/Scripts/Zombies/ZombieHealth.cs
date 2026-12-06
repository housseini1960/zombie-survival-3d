using System.Collections;
using UnityEngine;

namespace ZombieSurvival
{
    public class ZombieHealth : MonoBehaviour
    {
        public float MaxHealth { get; private set; }
        public bool IsDead { get; private set; }
        private float health;
        private ZombieAI ai;
        private WaveManager waveManager;
        private Renderer[] renderers;

        public void Initialize(float hp, ZombieAI zombieAI, WaveManager manager)
        {
            MaxHealth = hp;
            health = hp;
            ai = zombieAI;
            waveManager = manager;
            renderers = GetComponentsInChildren<Renderer>();
        }

        public void TakeDamage(float amount, bool headshot)
        {
            if (IsDead) return;
            health -= amount;
            StartCoroutine(DamageFlash());
            if (health <= 0f) Die(headshot);
        }

        private void Die(bool headshot)
        {
            IsDead = true;
            ai.enabled = false;
            foreach (Collider col in GetComponentsInChildren<Collider>()) col.enabled = false;
            GameManager.Instance.AddKill(headshot ? 150 : 100);
            waveManager.NotifyZombieKilled(this);
            transform.rotation = Quaternion.Euler(80f, transform.eulerAngles.y, Random.Range(-15f, 15f));
            Destroy(gameObject, 2.5f);
        }

        private IEnumerator DamageFlash()
        {
            foreach (Renderer r in renderers) r.material.color = new Color(0.9f, 0.08f, 0.04f);
            yield return new WaitForSeconds(0.07f);
            if (!IsDead)
                foreach (Renderer r in renderers) r.material.color = new Color(0.2f, 0.42f, 0.18f);
        }
    }
}
