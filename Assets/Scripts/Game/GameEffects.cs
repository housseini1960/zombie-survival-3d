using UnityEngine;

namespace ZombieSurvival
{
    public static class GameEffects
    {
        private static Material particleMaterial;

        public static void SpawnBulletImpact(Vector3 point, Vector3 normal, bool blood)
        {
            if (blood) SpawnBlood(point, normal);
            else SpawnDust(point, normal);
        }

        public static void SpawnBlood(Vector3 point, Vector3 normal)
        {
            ParticleSystem ps = CreateBurst("Blood Spray", point, normal);
            ParticleSystem.MainModule main = ps.main;
            main.duration = 0.18f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.22f, 0.58f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 4.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.095f);
            main.startColor = new Color(0.33f, 0.005f, 0.005f, 1f);
            main.gravityModifier = 0.8f;
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 36f;
            shape.radius = 0.04f;
            ps.Play();
            ps.Emit(22);
            Object.Destroy(ps.gameObject, 1.4f);
        }

        public static void SpawnDust(Vector3 point, Vector3 normal)
        {
            ParticleSystem ps = CreateBurst("Bullet Dust", point, normal);
            ParticleSystem.MainModule main = ps.main;
            main.duration = 0.12f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.16f, 0.34f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 2.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.07f);
            main.startColor = new Color(0.38f, 0.36f, 0.32f, 1f);
            main.gravityModifier = 0.3f;
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 25f;
            shape.radius = 0.02f;
            ps.Play();
            ps.Emit(12);
            Object.Destroy(ps.gameObject, 0.8f);
        }

        private static ParticleSystem CreateBurst(string name, Vector3 point, Vector3 normal)
        {
            GameObject obj = new GameObject(name);
            obj.transform.position = point + normal * 0.03f;
            obj.transform.rotation = Quaternion.LookRotation(normal);
            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;

            ParticleSystemRenderer renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetParticleMaterial();
            return ps;
        }

        private static Material GetParticleMaterial()
        {
            if (particleMaterial != null) return particleMaterial;
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
            particleMaterial = new Material(shader);
            return particleMaterial;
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
                    MuzzleFlashAutoOff off = child.gameObject.GetComponent<MuzzleFlashAutoOff>();
                    if (off == null) off = child.gameObject.AddComponent<MuzzleFlashAutoOff>();
                    child.gameObject.SetActive(true);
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
