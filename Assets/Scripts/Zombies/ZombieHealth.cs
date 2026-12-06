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
        private ZombieVisualAnimator visual;
        private Renderer[] renderers;
        private Color[] originalColors;

        public void Initialize(float hp, ZombieAI zombieAI, WaveManager manager, ZombieVisualAnimator visualAnimator = null)
        {
            MaxHealth = hp;
            health = hp;
            ai = zombieAI;
            waveManager = manager;
            visual = visualAnimator;
            renderers = GetComponentsInChildren<Renderer>();
            originalColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
                originalColors[i] = renderers[i].material.HasProperty("_Color") ? renderers[i].material.color : Color.white;
        }

        public void TakeDamage(float amount, bool headshot)
        {
            TakeDamage(amount, headshot, transform.position + Vector3.up, -transform.forward);
        }

        public void TakeDamage(float amount, bool headshot, Vector3 hitPoint, Vector3 hitNormal)
        {
            if (IsDead) return;
            health -= amount;
            if (GameAudio.Instance != null) GameAudio.Instance.PlayZombieHit(hitPoint);
            StartCoroutine(DamageFlash());
            if (health <= 0f) Die(headshot, hitPoint);
        }

        private void Die(bool headshot, Vector3 hitPoint)
        {
            IsDead = true;
            if (ai != null) ai.enabled = false;
            if (visual != null) visual.SetDead();
            foreach (Collider col in GetComponentsInChildren<Collider>()) col.enabled = false;
            GameManager.Instance.AddKill(headshot ? 150 : 100);
            waveManager.NotifyZombieKilled(this);
            GameEffects.SpawnBloodPool(transform.position);
            GameEffects.SpawnBlood(hitPoint, Vector3.up);
            if (GameAudio.Instance != null) GameAudio.Instance.PlayZombieDeath(transform.position + Vector3.up);
            transform.rotation = Quaternion.Euler(80f, transform.eulerAngles.y, Random.Range(-18f, 18f));
            Destroy(gameObject, 3.2f);
        }

        private IEnumerator DamageFlash()
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null && renderers[i].material.HasProperty("_Color"))
                    renderers[i].material.color = new Color(0.95f, 0.06f, 0.025f);
            }
            yield return new WaitForSeconds(0.07f);
            if (!IsDead)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null && renderers[i].material.HasProperty("_Color"))
                        renderers[i].material.color = originalColors[i];
                }
            }
        }
    }
}
