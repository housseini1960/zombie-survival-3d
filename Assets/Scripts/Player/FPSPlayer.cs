using UnityEngine;

namespace ZombieSurvival
{
    [RequireComponent(typeof(CharacterController))]
    public class FPSPlayer : MonoBehaviour
    {
        public float maxHealth = 100f;
        public float walkSpeed = 5f;
        public float sprintSpeed = 8.5f;
        public float mouseSensitivity = 2.2f;
        public float gravity = -22f;

        public float Health { get; private set; }
        public Camera PlayerCamera { get; private set; }

        private CharacterController controller;
        private HUDController hud;
        private float verticalSpeed;
        private float pitch;
        private float nextDamageSound;
        private float speedBoostUntil;

        public void Initialize(Camera cameraRef, HUDController hudRef)
        {
            PlayerCamera = cameraRef;
            hud = hudRef;
            controller = GetComponent<CharacterController>();
            Health = maxHealth;
            mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 2.2f);
            hud.UpdateHealth(Health, maxHealth);
        }

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.HasStarted || GameManager.Instance.IsGameOver || GameManager.Instance.IsPaused) return;

            float yaw = Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, -80f, 80f);
            transform.Rotate(0f, yaw, 0f);
            PlayerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");
            Vector3 input = Vector3.ClampMagnitude(transform.right * x + transform.forward * z, 1f);
            float baseSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
            float speed = baseSpeed * (Time.time < speedBoostUntil ? 1.45f : 1f);

            if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
            verticalSpeed += gravity * Time.deltaTime;
            Vector3 velocity = input * speed;
            velocity.y = verticalSpeed;
            controller.Move(velocity * Time.deltaTime);
        }

        public void SetSensitivity(float value)
        {
            mouseSensitivity = value;
            PlayerPrefs.SetFloat("MouseSensitivity", value);
            PlayerPrefs.Save();
        }

        public void TakeDamage(float amount)
        {
            if (GameManager.Instance.IsGameOver) return;
            Health = Mathf.Max(0f, Health - amount);
            hud.UpdateHealth(Health, maxHealth);
            hud.FlashDamage();
            if (Time.time >= nextDamageSound)
            {
                nextDamageSound = Time.time + 0.28f;
                if (GameAudio.Instance != null) GameAudio.Instance.PlayPlayerHurt(transform.position + Vector3.up);
            }
            if (Health <= 0f) GameManager.Instance.GameOver();
        }

        public bool Heal(float amount)
        {
            if (Health >= maxHealth) return false;
            Health = Mathf.Min(maxHealth, Health + amount);
            hud.UpdateHealth(Health, maxHealth);
            return true;
        }

        public void ActivateSpeedBoost(float duration)
        {
            speedBoostUntil = Mathf.Max(speedBoostUntil, Time.time) + duration;
            hud.SetSpeedBoost(speedBoostUntil);
        }
    }
}
