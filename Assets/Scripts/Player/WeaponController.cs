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
        private Vector3 weaponBasePosition;

        public void Initialize(Camera cameraRef, HUDController hudRef, Transform muzzleRef)
        {
            fpsCamera = cameraRef;
            hud = hudRef;
            muzzle = muzzleRef;
            ammo = magazineSize;
            if (muzzle != null) weaponBasePosition = muzzle.root == null ? Vector3.zero : muzzle.parent.localPosition;
            hud.UpdateAmmo(ammo, reserveAmmo, false);
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.IsGameOver) return;
            if (Input.GetKeyDown(KeyCode.R)) StartCoroutine(Reload());
            if (Input.GetMouseButton(0) && Time.time >= nextShot && !reloading)
            {
                if (ammo > 0) Fire();
                else
                {
                    nextShot = Time.time + 0.22f;
                    if (GameAudio.Instance != null) GameAudio.Instance.PlayEmpty(fpsCamera.transform.position);
                }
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
                    zombie.TakeDamage(damage * (headshot ? headshotMultiplier : 1f), headshot, hit.point, hit.normal);
                    hud.ShowHitMarker(headshot);
                }
                GameEffects.SpawnBulletImpact(hit.point, hit.normal, zombie != null);
            }

            if (GameAudio.Instance != null) GameAudio.Instance.PlayGunshot(muzzle != null ? muzzle.position : fpsCamera.transform.position);
            GameEffects.SpawnMuzzleFlash(muzzle);
            StartCoroutine(RecoilRoutine());
        }

        private IEnumerator Reload()
        {
            if (reloading || ammo == magazineSize || reserveAmmo <= 0) yield break;
            reloading = true;
            hud.UpdateAmmo(ammo, reserveAmmo, true);
            if (GameAudio.Instance != null) GameAudio.Instance.PlayReload(fpsCamera.transform.position);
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

        private IEnumerator RecoilRoutine()
        {
            if (muzzle == null || muzzle.parent == null) yield break;
            Transform weapon = muzzle.parent;
            Vector3 start = weapon.localPosition;
            Vector3 kick = start + new Vector3(Random.Range(-0.012f, 0.012f), -0.018f, -0.055f);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 22f;
                weapon.localPosition = Vector3.Lerp(start, kick, t);
                yield return null;
            }
            t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 12f;
                weapon.localPosition = Vector3.Lerp(kick, start, t);
                yield return null;
            }
            weapon.localPosition = start;
        }
    }
}
