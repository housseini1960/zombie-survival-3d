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
        private Vector3[] spawnPoints;

        public void Initialize(FPSPlayer playerRef)
        {
            player = playerRef;
            spawnPoints = new[]
            {
                new Vector3(-18, 1, -18), new Vector3(18, 1, -18),
                new Vector3(-18, 1, 18), new Vector3(18, 1, 18),
                new Vector3(0, 1, 22), new Vector3(22, 1, 0),
                new Vector3(-22, 1, 0), new Vector3(0, 1, -22)
            };
            StartCoroutine(StartWave());
        }

        private IEnumerator StartWave()
        {
            startingWave = true;
            GameManager.Instance.SetWave(wave, 0);
            yield return new WaitForSeconds(wave == 1 ? 1f : 3f);

            int count = 4 + wave * 2;
            float hp = 65f + wave * 14f;
            float speed = Mathf.Min(2.1f + wave * 0.08f, 4.2f);
            float damage = Mathf.Min(7f + wave * 0.7f, 18f);

            for (int i = 0; i < count; i++)
            {
                Vector3 point = spawnPoints[Random.Range(0, spawnPoints.Length)] + new Vector3(Random.Range(-2f, 2f), 0f, Random.Range(-2f, 2f));
                int variant = (wave + i) % 4;
                ZombieHealth zombie = RuntimeGameBuilder.CreateZombie(point, player, this, hp, speed, damage, variant);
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
                wave++;
                StartCoroutine(StartWave());
            }
        }
    }
}
