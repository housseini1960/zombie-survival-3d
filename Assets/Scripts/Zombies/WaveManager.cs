using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ZombieSurvival
{
    public class WaveManager : MonoBehaviour
    {
        private readonly List<ZombieHealth> alive = new List<ZombieHealth>();
        private FPSPlayer player;
        private int wave = 1;
        private bool startingWave;
        private bool begun;
        private Vector3[] spawnPoints;

        public void Initialize(FPSPlayer playerRef)
        {
            player = playerRef;
            spawnPoints = new[]
            {
                new Vector3(-18, 1, -18), new Vector3(18, 1, -18), new Vector3(-18, 1, 18), new Vector3(18, 1, 18),
                new Vector3(0, 1, 22), new Vector3(22, 1, 0), new Vector3(-22, 1, 0), new Vector3(0, 1, -22)
            };
        }

        public void BeginGame()
        {
            if (begun) return;
            begun = true;
            StartCoroutine(StartWave());
        }

        private IEnumerator StartWave()
        {
            startingWave = true;
            GameManager.Instance.SetWave(wave, 0);
            HUDController hud = FindObjectOfType<HUDController>();
            if (hud != null) hud.ShowAnnouncement(wave == 1 ? "SURVIS" : "VAGUE " + wave);
            yield return new WaitForSeconds(wave == 1 ? 1.2f : 3f);

            int count = Mathf.Min(4 + wave * 2, 38);
            float hp = 65f + wave * 14f;
            float speed = Mathf.Min(2.1f + wave * 0.08f, 4.2f);
            float damage = Mathf.Min(7f + wave * 0.7f, 18f);
            for (int i = 0; i < count; i++)
            {
                Vector3 point = spawnPoints[Random.Range(0, spawnPoints.Length)] + new Vector3(Random.Range(-2f, 2f), 0f, Random.Range(-2f, 2f));
                ZombieHealth zombie = RuntimeGameBuilder.CreateZombie(point, player, this, hp, speed, damage, (wave + i) % 4);
                alive.Add(zombie);
                GameManager.Instance.SetAlive(alive.Count);
                yield return new WaitForSeconds(Mathf.Max(0.15f, 0.65f - wave * 0.025f));
            }
            startingWave = false;
        }

        public void NotifyZombieKilled(ZombieHealth zombie)
        {
            alive.Remove(zombie);
            GameManager.Instance.SetAlive(alive.Count);
            if (alive.Count == 0 && !startingWave && !GameManager.Instance.IsGameOver)
            {
                int bonus = wave * 250;
                GameManager.Instance.AddWaveBonus(bonus);
                player.Heal(10f);
                WeaponController weapon = player.GetComponent<WeaponController>();
                if (weapon != null) weapon.AddAmmo(20);
                HUDController hud = FindObjectOfType<HUDController>();
                if (hud != null) hud.ShowPickup("VAGUE TERMINÉE  +" + bonus + " • +10 VIE • +20 BALLES");
                wave++;
                StartCoroutine(StartWave());
            }
        }
    }
}
