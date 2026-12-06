using UnityEngine;

namespace ZombieSurvival
{
    public class ZombieVisualAnimator : MonoBehaviour
    {
        private Transform body;
        private Transform head;
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private Transform accent;
        private bool moving;
        private bool dead;
        private float attackTimer;
        private float seed;

        public void Configure(Transform bodyRef, Transform headRef, Transform leftArmRef, Transform rightArmRef, Transform leftLegRef, Transform rightLegRef, Transform accentRef)
        {
            body = bodyRef;
            head = headRef;
            leftArm = leftArmRef;
            rightArm = rightArmRef;
            leftLeg = leftLegRef;
            rightLeg = rightLegRef;
            accent = accentRef;
            seed = Random.Range(0f, 10f);
        }

        public void ConfigureFromChildren(Transform root)
        {
            body = FindByPartial(root, "body") ?? root;
            head = FindByPartial(root, "head");
            leftArm = FindByPartial(root, "leftarm") ?? FindByPartial(root, "arm_l");
            rightArm = FindByPartial(root, "rightarm") ?? FindByPartial(root, "arm_r");
            leftLeg = FindByPartial(root, "leftleg") ?? FindByPartial(root, "leg_l");
            rightLeg = FindByPartial(root, "rightleg") ?? FindByPartial(root, "leg_r");
            seed = Random.Range(0f, 10f);
        }

        public void SetMoving(bool value)
        {
            moving = value;
        }

        public void TriggerAttack()
        {
            attackTimer = 0.28f;
        }

        public void SetDead()
        {
            dead = true;
            moving = false;
        }

        private void Update()
        {
            if (dead) return;
            float t = Time.time * 5.5f + seed;
            float walk = moving ? Mathf.Sin(t) : 0f;
            float sway = moving ? Mathf.Sin(t * 0.5f) : Mathf.Sin(Time.time * 1.2f + seed) * 0.08f;

            if (body != null) body.localRotation = Quaternion.Euler(0f, sway * 4f, walk * 2f);
            if (head != null) head.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 1.7f + seed) * 5f, sway * 12f, 0f);

            float attackLean = attackTimer > 0f ? 36f : 0f;
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(58f + attackLean + walk * 13f, 0f, 9f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(58f + attackLean - walk * 13f, 0f, -9f);
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(walk * 12f, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(-walk * 12f, 0f, 0f);
            if (accent != null) accent.localScale = Vector3.one + Vector3.one * (Mathf.Sin(Time.time * 9f + seed) * 0.035f);

            if (attackTimer > 0f) attackTimer -= Time.deltaTime;
        }

        private Transform FindByPartial(Transform root, string text)
        {
            string needle = text.ToLowerInvariant();
            foreach (Transform child in root.GetComponentsInChildren<Transform>())
            {
                if (child.name.ToLowerInvariant().Contains(needle)) return child;
            }
            return null;
        }
    }
}
