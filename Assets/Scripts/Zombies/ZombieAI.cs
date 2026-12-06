using UnityEngine;

namespace ZombieSurvival
{
    [RequireComponent(typeof(CharacterController))]
    public class ZombieAI : MonoBehaviour
    {
        private Transform target;
        private FPSPlayer player;
        private CharacterController controller;
        private float speed;
        private float damage;
        private float attackDistance;
        private float attackCooldown;
        private float nextAttack;
        private float verticalVelocity;

        public void Initialize(FPSPlayer playerRef, float moveSpeed, float hitDamage)
        {
            player = playerRef;
            target = player.transform;
            controller = GetComponent<CharacterController>();
            speed = moveSpeed;
            damage = hitDamage;
            attackDistance = 1.65f;
            attackCooldown = 0.85f;
        }

        private void Update()
        {
            if (target == null || GameManager.Instance.IsGameOver) return;
            Vector3 delta = target.position - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;

            if (distance > 0.05f)
            {
                Quaternion desired = Quaternion.LookRotation(delta.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, desired, Time.deltaTime * 7f);
            }

            if (distance > attackDistance)
            {
                verticalVelocity = controller.isGrounded ? -1f : verticalVelocity - 20f * Time.deltaTime;
                Vector3 movement = delta.normalized * speed;
                movement.y = verticalVelocity;
                controller.Move(movement * Time.deltaTime);
            }
            else if (Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackCooldown;
                player.TakeDamage(damage);
            }
        }
    }
}
