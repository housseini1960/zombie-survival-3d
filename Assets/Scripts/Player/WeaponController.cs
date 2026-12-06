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
        private Transform weaponRoot;
        private Vector3 weaponBasePosition;
        private Vector3 recoilOffset;
        private float doubleDamageUntil;

        public void Initialize(Camera cameraRef, HUDController hudRef, Transform muzzleRef)
        {
            fpsCamera = cameraRef;
            hud = hudRef;
            muzzle = muzzleRef;
            ammo = magazineSize;
            if (muzzle != null)
            {
                Transform t = muzzle;
                while (t.parent != null && t.parent != fpsCamera.transform) t = t.parent;
                if (t.parent == fpsCamera.transform) { weaponRoot = t; weaponBasePosition = weaponRoot.localPosition; }
            }
            hud.UpdateAmmo(ammo, reserveAmmo, false);
        }

        private void Update()
        {
            UpdateRecoil();
            if (GameManager.Instance == null || !GameManager.Instance.HasStarted || GameManager.Instance.IsGameOver || GameManager.Instance.IsPaused) return;
            if (Input.GetKeyDown(KeyCode.R)) StartCoroutine(Reload());
            if (Input.GetMouseButton(0) && Time.time >= nextShot && !reloading)
            {
                if (ammo > 0) Fire();
                else if (reserveAmmo > 0) StartCoroutine(Reload());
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
            RaycastHit[] hits = Physics.RaycastAll(origin, direction, range, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider.transform.IsChildOf(transform)) continue;
                ZombieHealth zombie = hit.collider.GetComponentInParent<ZombieHealth>();
                if (zombie != null)
                {
                    RaycastHit impact = hit;
                    bool headshot = hit.collider.name.Contains("Head");
                    if (!headshot)
                    {
                        foreach (RaycastHit other in hits)
                        {
                            if (other.distance > hit.distance + 0.8f) break;
                            if (other.collider.name.Contains("Head") && other.collider.GetComponentInParent<ZombieHealth>() == zombie)
                            { headshot = true; impact = other; break; }
                        }
                    }
                    float boost = Time.time < doubleDamageUntil ? 2f : 1f;
                    zombie.TakeDamage(damage * boost * (headshot ? headshotMultiplier : 1f), headshot, impact.point, impact.normal);
                    hud.ShowHitMarker(headshot);
                    GameEffects.SpawnBulletImpact(impact.point, impact.normal, true);
                }
                else GameEffects.SpawnBulletImpact(hit.point, hit.normal, false);
                break;
            }

            if (GameAudio.Instance != null) GameAudio.Instance.PlayGunshot(muzzle != null ? muzzle.position : origin);
            GameEffects.SpawnMuzzleFlash(muzzle);
            recoilOffset += new Vector3(Random.Range(-0.01f, 0.01f), -0.015f, -0.05f);
            recoilOffset = Vector3.ClampMagnitude(recoilOffset, 0.09f);
        }

        private void UpdateRecoil()
        {
            if (weaponRoot == null) return;
            recoilOffset = Vector3.Lerp(recoilOffset, Vector3.zero, Time.unscaledDeltaTime * 14f);
            weaponRoot.localPosition = weaponBasePosition + recoilOffset;
        }

        private IEnumerator Reload()
        {
            if (reloading || ammo == magazineSize || reserveAmmo <= 0) yield break;
            reloading = true;
            hud.UpdateAmmo(ammo, reserveAmmo, true);
            if (GameAudio.Instance != null) GameAudio.Instance.PlayReload(fpsCamera.transform.position);
            yield return new WaitForSeconds(reloadTime);
            int loaded = Mathf.Min(magazineSize - ammo, reserveAmmo);
            ammo += loaded;
            reserveAmmo -= loaded;
            reloading = false;
            hud.UpdateAmmo(ammo, reserveAmmo, false);
        }

        public void AddAmmo(int amount)
        {
            reserveAmmo = Mathf.Min(reserveAmmo + amount, 300);
            hud.UpdateAmmo(ammo, reserveAmmo, reloading);
        }

        public void ActivateDoubleDamage(float duration)
        {
            doubleDamageUntil = Mathf.Max(doubleDamageUntil, Time.time) + duration;
            hud.SetDoubleDamage(doubleDamageUntil);
        }
    }
}
