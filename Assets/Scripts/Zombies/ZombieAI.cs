using UnityEngine;

namespace ZombieSurvival
{
    [RequireComponent(typeof(CharacterController))]
    public class ZombieAI : MonoBehaviour
    {
        private Transform target;
        private FPSPlayer player;
        private CharacterController controller;
        private ZombieVisualAnimator visual;
        private float speed;
        private float damage;
        private float attackDistance;
        private float attackCooldown;
        private float nextAttack;
        private float nextGroan;
        private float verticalVelocity;

        public void Initialize(FPSPlayer playerRef, float moveSpeed, float hitDamage, ZombieVisualAnimator visualAnimator = null)
        {
            player = playerRef;
            target = player.transform;
            controller = GetComponent<CharacterController>();
            visual = visualAnimator;
            speed = moveSpeed;
            damage = hitDamage;
            attackDistance = 1.65f;
            attackCooldown = 0.85f;
            nextGroan = Time.time + Random.Range(1.5f, 5.5f);
            nextAttack = Time.time + 0.4f;
        }

        private void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null && gm.IsPaused) return;
            if (target == null || gm == null || gm.IsGameOver)
            {
                if (visual != null) visual.SetMoving(false);
                return;
            }

            Vector3 delta = target.position - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;

            if (Time.time >= nextGroan)
            {
                nextGroan = Time.time + Random.Range(4f, 8f);
                if (GameAudio.Instance != null) GameAudio.Instance.PlayZombieGroan(transform.position + Vector3.up);
            }

            if (distance > 0.05f)
            {
                Quaternion desired = Quaternion.LookRotation(delta.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, desired, Time.deltaTime * 7f);
            }

            if (distance > attackDistance)
            {
                if (visual != null) visual.SetMoving(true);
                verticalVelocity = controller.isGrounded ? -1f : verticalVelocity - 20f * Time.deltaTime;
                Vector3 movement = delta.normalized * speed;
                movement.y = verticalVelocity;
                controller.Move(movement * Time.deltaTime);
            }
            else
            {
                if (visual != null) visual.SetMoving(false);
                if (Time.time >= nextAttack)
                {
                    nextAttack = Time.time + attackCooldown;
                    if (visual != null) visual.TriggerAttack();
                    if (GameAudio.Instance != null) GameAudio.Instance.PlayZombieAttack(transform.position + Vector3.up);
                    player.TakeDamage(damage);
                }
            }
        }
    }
}
