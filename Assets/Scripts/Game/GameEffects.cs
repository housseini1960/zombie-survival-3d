using UnityEngine;

namespace ZombieSurvival
{
    public static class GameEffects
    {
        public static void SpawnBulletImpact(Vector3 point, Vector3 normal, bool blood)
        {
            if (blood) SpawnBlood(point, normal);
            else SpawnDust(point, normal);
        }

        public static void SpawnBlood(Vector3 point, Vector3 normal)
        {
            GameObject obj = new GameObject("Blood Spray");
            obj.transform.position = point + normal * 0.03f;
            obj.transform.rotation = Quaternion.LookRotation(normal);
            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.duration = 0.18f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.22f, 0.58f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 4.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.095f);
            main.startColor = new Color(0.33f, 0.005f, 0.005f, 1f);
            main.gravityModifier = 0.8f;
            main.loop = false;
            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 36f;
            shape.radius = 0.04f;
            ps.Emit(22);
            Object.Destroy(obj, 1.4f);
        }

        public static void SpawnDust(Vector3 point, Vector3 normal)
        {
            GameObject obj = new GameObject("Bullet Dust");
            obj.transform.position = point + normal * 0.03f;
            obj.transform.rotation = Quaternion.LookRotation(normal);
            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.duration = 0.12f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.16f, 0.34f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 2.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.07f);
            main.startColor = new Color(0.38f, 0.36f, 0.32f, 1f);
            main.loop = false;
            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            ps.Emit(12);
            Object.Destroy(obj, 0.8f);
        }

        public static void SpawnBloodPool(Vector3 point)
        {
            GameObject pool = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pool.name = "Fresh Blood Pool";
            pool.transform.position = new Vector3(point.x, 0.025f, point.z);
            pool.transform.localScale = new Vector3(Random.Range(0.55f, 1.15f), 0.014f, Random.Range(0.55f, 1.15f));
            pool.GetComponent<Renderer>().material = AssetLibrary.MakeMaterial(new Color(0.18f, 0.002f, 0.002f));
            Object.Destroy(pool.GetComponent<Collider>());
            Object.Destroy(pool, 18f);
        }

        public static void SpawnMuzzleFlash(Transform muzzle)
        {
            if (muzzle == null) return;
            foreach (Transform child in muzzle)
            {
                if (child.name.Contains("MuzzleFlash"))
                {
                    child.gameObject.SetActive(true);
                    MuzzleFlashAutoOff off = child.gameObject.GetComponent<MuzzleFlashAutoOff>();
                    if (off == null) off = child.gameObject.AddComponent<MuzzleFlashAutoOff>();
                    off.ResetTimer();
                }
            }

            GameObject lightObj = new GameObject("Shot Light");
            lightObj.transform.position = muzzle.position;
            Light l = lightObj.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1f, 0.43f, 0.08f);
            l.range = 5f;
            l.intensity = 2.2f;
            Object.Destroy(lightObj, 0.045f);
        }
    }

    public class MuzzleFlashAutoOff : MonoBehaviour
    {
        private float timer;
        public void ResetTimer() => timer = 0.045f;
        private void OnEnable() => ResetTimer();
        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) gameObject.SetActive(false);
        }
    }
}
