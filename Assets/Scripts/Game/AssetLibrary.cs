using UnityEngine;

namespace ZombieSurvival
{
    public static class AssetLibrary
    {
        public static Transform CreateWeaponVisual(Transform cameraParent)
        {
            GameObject prefab = Resources.Load<GameObject>("Models/Weapons/AssaultRifle");
            if (prefab != null)
            {
                GameObject weapon = Object.Instantiate(prefab, cameraParent);
                weapon.name = "Assault Rifle Model";
                weapon.transform.localPosition = new Vector3(0.28f, -0.28f, 0.55f);
                weapon.transform.localRotation = Quaternion.Euler(2f, -2f, 0f);
                weapon.transform.localScale = Vector3.one;
                Transform muzzleFromPrefab = FindDeepChild(weapon.transform, "Muzzle");
                if (muzzleFromPrefab != null) return muzzleFromPrefab;
                return CreateMuzzlePoint(weapon.transform, new Vector3(0f, 0.03f, 0.92f));
            }

            GameObject root = new GameObject("Procedural Tactical Rifle");
            root.transform.SetParent(cameraParent, false);
            root.transform.localPosition = new Vector3(0.29f, -0.26f, 0.55f);
            root.transform.localRotation = Quaternion.Euler(2f, -2f, 0f);

            CreateCube("Receiver", root.transform, new Vector3(0f, 0f, 0f), new Vector3(0.18f, 0.14f, 0.62f), new Color(0.055f, 0.06f, 0.065f));
            CreateCube("Top Rail", root.transform, new Vector3(0f, 0.095f, 0f), new Vector3(0.12f, 0.035f, 0.54f), new Color(0.025f, 0.026f, 0.028f));
            CreateCube("Magazine", root.transform, new Vector3(0f, -0.18f, -0.07f), new Vector3(0.13f, 0.28f, 0.18f), new Color(0.035f, 0.035f, 0.04f));
            CreateCube("Grip", root.transform, new Vector3(0f, -0.17f, -0.31f), new Vector3(0.1f, 0.28f, 0.11f), new Color(0.025f, 0.025f, 0.03f)).transform.localRotation = Quaternion.Euler(-17f, 0f, 0f);
            CreateCube("Stock", root.transform, new Vector3(0f, -0.02f, -0.47f), new Vector3(0.17f, 0.12f, 0.28f), new Color(0.035f, 0.038f, 0.042f));
            CreateCube("Barrel", root.transform, new Vector3(0f, 0.02f, 0.51f), new Vector3(0.055f, 0.055f, 0.5f), new Color(0.025f, 0.026f, 0.028f));
            CreateCube("Front Sight", root.transform, new Vector3(0f, 0.12f, 0.54f), new Vector3(0.065f, 0.14f, 0.035f), new Color(0.02f, 0.02f, 0.022f));

            Transform muzzle = CreateMuzzlePoint(root.transform, new Vector3(0f, 0.02f, 0.82f));
            GameObject flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flash.name = "MuzzleFlashVisual";
            flash.transform.SetParent(muzzle, false);
            flash.transform.localPosition = Vector3.zero;
            flash.transform.localScale = Vector3.one * 0.15f;
            flash.GetComponent<Renderer>().material = MakeMaterial(new Color(1f, 0.33f, 0.02f));
            Object.Destroy(flash.GetComponent<Collider>());
            flash.SetActive(false);
            return muzzle;
        }

        public static ZombieVisualAnimator CreateZombieVisual(Transform root, int variant)
        {
            GameObject prefab = Resources.Load<GameObject>("Models/Zombies/Zombie_" + variant) ?? Resources.Load<GameObject>("Models/Zombies/Zombie");
            if (prefab != null)
            {
                GameObject model = Object.Instantiate(prefab, root);
                model.name = "Imported Zombie Model";
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = Vector3.one;
                EnsureHeadHitbox(root);
                ZombieVisualAnimator importedAnimator = root.gameObject.AddComponent<ZombieVisualAnimator>();
                importedAnimator.ConfigureFromChildren(root);
                return importedAnimator;
            }

            Color skin = variant == 0 ? new Color(0.18f, 0.36f, 0.16f) : variant == 1 ? new Color(0.32f, 0.33f, 0.21f) : variant == 2 ? new Color(0.42f, 0.28f, 0.22f) : new Color(0.2f, 0.28f, 0.38f);
            Color cloth = variant == 0 ? new Color(0.23f, 0.05f, 0.04f) : variant == 1 ? new Color(0.05f, 0.08f, 0.16f) : variant == 2 ? new Color(0.11f, 0.11f, 0.11f) : new Color(0.25f, 0.19f, 0.08f);

            Transform body = CreateCube("Body", root, new Vector3(0, 1.05f, 0), new Vector3(0.72f, 1.03f, 0.42f), cloth).transform;
            Transform chestBlood = CreateCube("Chest Blood", root, new Vector3(0.08f, 1.14f, -0.215f), new Vector3(0.28f, 0.28f, 0.018f), new Color(0.3f, 0.005f, 0.005f)).transform;
            Transform head = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            head.name = "Head_Hitbox";
            head.SetParent(root, false);
            head.localPosition = new Vector3(0, 1.72f, 0);
            head.localScale = Vector3.one * 0.52f;
            head.GetComponent<Renderer>().material = MakeMaterial(skin);

            CreateCube("Left Eye", head, new Vector3(-0.12f, 0.08f, -0.24f), new Vector3(0.06f, 0.04f, 0.018f), new Color(0.95f, 0.9f, 0.65f));
            CreateCube("Right Eye", head, new Vector3(0.12f, 0.08f, -0.24f), new Vector3(0.06f, 0.04f, 0.018f), new Color(0.95f, 0.9f, 0.65f));
            CreateCube("Mouth", head, new Vector3(0f, -0.11f, -0.245f), new Vector3(0.18f, 0.04f, 0.02f), new Color(0.06f, 0.005f, 0.005f));

            Transform leftArm = CreateCube("LeftArm", root, new Vector3(-0.54f, 1.05f, -0.02f), new Vector3(0.2f, 0.88f, 0.2f), skin).transform;
            Transform rightArm = CreateCube("RightArm", root, new Vector3(0.54f, 1.05f, -0.02f), new Vector3(0.2f, 0.88f, 0.2f), skin).transform;
            leftArm.localRotation = Quaternion.Euler(58f, 0, 9f);
            rightArm.localRotation = Quaternion.Euler(58f, 0, -9f);

            Transform leftLeg = CreateCube("LeftLeg", root, new Vector3(-0.19f, 0.36f, 0), new Vector3(0.25f, 0.74f, 0.27f), new Color(0.045f, 0.047f, 0.05f)).transform;
            Transform rightLeg = CreateCube("RightLeg", root, new Vector3(0.19f, 0.36f, 0), new Vector3(0.25f, 0.74f, 0.27f), new Color(0.045f, 0.047f, 0.05f)).transform;

            GameObject animatorHost = root.gameObject;
            ZombieVisualAnimator visual = animatorHost.AddComponent<ZombieVisualAnimator>();
            visual.Configure(body, head, leftArm, rightArm, leftLeg, rightLeg, chestBlood);
            return visual;
        }

        public static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            material.SetFloat("_Glossiness", 0.08f);
            return material;
        }

        private static Transform CreateMuzzlePoint(Transform parent, Vector3 localPosition)
        {
            GameObject muzzle = new GameObject("Muzzle");
            muzzle.transform.SetParent(parent, false);
            muzzle.transform.localPosition = localPosition;
            return muzzle.transform;
        }

        private static void EnsureHeadHitbox(Transform root)
        {
            Transform head = FindDeepChild(root, "Head_Hitbox") ?? FindDeepChild(root, "Head") ?? FindDeepChild(root, "head");
            if (head != null)
            {
                head.name = "Head_Hitbox";
                if (head.GetComponent<Collider>() == null)
                {
                    SphereCollider sc = head.gameObject.AddComponent<SphereCollider>();
                    sc.radius = 0.28f;
                    sc.center = Vector3.zero;
                }
                return;
            }

            GameObject fallback = new GameObject("Head_Hitbox");
            fallback.transform.SetParent(root, false);
            fallback.transform.localPosition = new Vector3(0, 1.72f, 0);
            SphereCollider collider = fallback.AddComponent<SphereCollider>();
            collider.radius = 0.3f;
        }

        private static Transform FindDeepChild(Transform parent, string name)
        {
            foreach (Transform child in parent)
            {
                if (child.name == name) return child;
                Transform result = FindDeepChild(child, name);
                if (result != null) return result;
            }
            return null;
        }

        private static GameObject CreateCube(string name, Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().material = MakeMaterial(color);
            if (!name.Contains("Head")) Object.Destroy(obj.GetComponent<Collider>());
            return obj;
        }
    }
}
