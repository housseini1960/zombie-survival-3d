using System.Collections;
using UnityEngine;

namespace ZombieSurvival
{
    public class WeaponController : MonoBehaviour
    {
        public int magazineSize = 30;
        public int reserveAmmo = 120;
        public float damage = 34f;
        public float headshotMultiplier = 2.2f;
        public float fireRate = 9f;
        public float reloadTime = 1.65f;
        public float range = 90f;

        private int ammo;
        private float nextShot;
        private bool reloading;
        private Camera fpsCamera;
        private HUDController hud;
        private Transform muzzle;

        public void Initialize(Camera cameraRef, HUDController hudRef, Transform muzzleRef)
        {
            fpsCamera = cameraRef;
            hud = hudRef;
            muzzle = muzzleRef;
            ammo = magazineSize;
            hud.UpdateAmmo(ammo, reserveAmmo, false);
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.IsGameOver) return;
            if (Input.GetKeyDown(KeyCode.R)) StartCoroutine(Reload());
            if (Input.GetMouseButton(0) && Time.time >= nextShot && !reloading)
            {
                if (ammo > 0) Fire();
                else StartCoroutine(Reload());
            }
        }

        private void Fire()
        {
            nextShot = Time.time + 1f / fireRate;
            ammo--;
            hud.UpdateAmmo(ammo, reserveAmmo, false);

            Vector3 origin = fpsCamera.transform.position;
            Vector3 direction = fpsCamera.transform.forward;
            if (Physics.Raycast(origin, direction, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
            {
                ZombieHealth zombie = hit.collider.GetComponentInParent<ZombieHealth>();
                if (zombie != null)
                {
                    bool headshot = hit.collider.gameObject.name.Contains("Head");
                    zombie.TakeDamage(damage * (headshot ? headshotMultiplier : 1f), headshot);
                    hud.ShowHitMarker(headshot);
                }
                CreateImpact(hit.point, hit.normal, zombie != null);
            }

            StartCoroutine(MuzzleFlash());
        }

        private IEnumerator Reload()
        {
            if (reloading || ammo == magazineSize || reserveAmmo <= 0) yield break;
            reloading = true;
            hud.UpdateAmmo(ammo, reserveAmmo, true);
            yield return new WaitForSeconds(reloadTime);
            int required = magazineSize - ammo;
            int loaded = Mathf.Min(required, reserveAmmo);
            ammo += loaded;
            reserveAmmo -= loaded;
            reloading = false;
            hud.UpdateAmmo(ammo, reserveAmmo, false);
        }

        public void AddAmmo(int amount)
        {
            reserveAmmo += amount;
            hud.UpdateAmmo(ammo, reserveAmmo, reloading);
        }

        private IEnumerator MuzzleFlash()
        {
            if (muzzle == null) yield break;
            muzzle.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.035f);
            muzzle.gameObject.SetActive(false);
        }

        private void CreateImpact(Vector3 point, Vector3 normal, bool blood)
        {
            GameObject impact = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            impact.name = blood ? "BloodImpact" : "BulletImpact";
            impact.transform.position = point + normal * 0.02f;
            impact.transform.localScale = Vector3.one * (blood ? 0.12f : 0.06f);
            Destroy(impact.GetComponent<Collider>());
            impact.GetComponent<Renderer>().material = RuntimeGameBuilder.MakeMaterial(blood ? new Color(0.35f, 0.01f, 0.01f) : Color.gray);
            Destroy(impact, 0.35f);
        }
    }
}
