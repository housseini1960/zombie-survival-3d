using UnityEngine;

namespace ZombieSurvival
{
    public enum PickupType { Health, Ammo, DoubleDamage, Speed }

    public class Pickup : MonoBehaviour
    {
        private PickupType type;
        private float bornAt;
        private Vector3 basePosition;

        public void Initialize(PickupType pickupType)
        {
            type = pickupType;
            bornAt = Time.time;
            basePosition = transform.position;
            Destroy(gameObject, 18f);
        }

        private void Update()
        {
            transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
            transform.position = basePosition + Vector3.up * (Mathf.Sin((Time.time - bornAt) * 3f) * 0.16f);
        }

        private void OnTriggerEnter(Collider other)
        {
            FPSPlayer player = other.GetComponentInParent<FPSPlayer>();
            if (player == null) return;
            WeaponController weapon = player.GetComponent<WeaponController>();
            bool consumed = true;
            string label = "";
            switch (type)
            {
                case PickupType.Health: consumed = player.Heal(35f); label = "+35 VIE"; break;
                case PickupType.Ammo: weapon.AddAmmo(45); label = "+45 MUNITIONS"; break;
                case PickupType.DoubleDamage: weapon.ActivateDoubleDamage(15f); label = "DÉGÂTS x2 • 15 SEC"; break;
                case PickupType.Speed: player.ActivateSpeedBoost(12f); label = "VITESSE +45% • 12 SEC"; break;
            }
            if (!consumed) return;
            HUDController hud = FindObjectOfType<HUDController>();
            if (hud != null) hud.ShowPickup(label);
            Destroy(gameObject);
        }
    }

    public static class PickupSpawner
    {
        private static int activePickups;

        public static void TrySpawn(Vector3 position, int wave)
        {
            if (activePickups >= 5 || Random.value > 0.22f) return;
            PickupType type = (PickupType)Random.Range(0, 4);
            Create(type, position + Vector3.up * 0.65f);
        }

        private static void Create(PickupType type, Vector3 position)
        {
            GameObject root = GameObject.CreatePrimitive(type == PickupType.Ammo ? PrimitiveType.Cube : PrimitiveType.Sphere);
            root.name = "Bonus " + type;
            root.transform.position = position;
            root.transform.localScale = type == PickupType.Ammo ? new Vector3(0.55f, 0.35f, 0.4f) : Vector3.one * 0.52f;
            Color color = type == PickupType.Health ? new Color(0.1f, 0.9f, 0.2f) : type == PickupType.Ammo ? new Color(0.95f, 0.7f, 0.08f) : type == PickupType.DoubleDamage ? new Color(0.95f, 0.08f, 0.03f) : new Color(0.08f, 0.65f, 1f);
            root.GetComponent<Renderer>().material = AssetLibrary.MakeMaterial(color);
            Collider collider = root.GetComponent<Collider>();
            collider.isTrigger = true;
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            Light light = root.AddComponent<Light>();
            light.color = color;
            light.range = 3.5f;
            light.intensity = 1.1f;
            Pickup pickup = root.AddComponent<Pickup>();
            pickup.Initialize(type);
            activePickups++;
            root.AddComponent<PickupCounter>();
        }

        private class PickupCounter : MonoBehaviour
        {
            private void OnDestroy() { activePickups = Mathf.Max(0, activePickups - 1); }
        }
    }
}
