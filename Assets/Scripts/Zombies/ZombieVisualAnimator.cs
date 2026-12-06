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
        private Animator animator;
        private bool procedural;
        private bool moving;
        private bool dead;
        private float attackTimer;
        private float seed;

        public bool HasDeathAnimation { get; private set; }

        public void Configure(Transform bodyRef, Transform headRef, Transform leftArmRef, Transform rightArmRef, Transform leftLegRef, Transform rightLegRef, Transform accentRef)
        {
            body = bodyRef;
            head = headRef;
            leftArm = leftArmRef;
            rightArm = rightArmRef;
            leftLeg = leftLegRef;
            rightLeg = rightLegRef;
            accent = accentRef;
            procedural = true;
            seed = Random.Range(0f, 10f);
        }

        // Imported models: drive the Unity Animator if one exists. Bones are never rotated by code,
        // so the AI rotation of the root and the model's own animations do not fight each other.
        public void ConfigureFromChildren(Transform root)
        {
            procedural = false;
            animator = root.GetComponentInChildren<Animator>();
            if (animator != null)
            {
                animator.applyRootMotion = false;
                HasDeathAnimation = HasParam("Die", AnimatorControllerParameterType.Trigger) || HasParam("Dead", AnimatorControllerParameterType.Bool);
            }
        }

        public void SetMoving(bool value)
        {
            moving = value;
            if (animator == null) return;
            if (HasParam("Speed", AnimatorControllerParameterType.Float)) animator.SetFloat("Speed", value ? 1f : 0f);
            if (HasParam("IsWalking", AnimatorControllerParameterType.Bool)) animator.SetBool("IsWalking", value);
        }

        public void TriggerAttack()
        {
            attackTimer = 0.28f;
            if (animator != null && HasParam("Attack", AnimatorControllerParameterType.Trigger)) animator.SetTrigger("Attack");
        }

        public void SetDead()
        {
            dead = true;
            moving = false;
            if (animator == null) return;
            if (HasParam("Die", AnimatorControllerParameterType.Trigger)) animator.SetTrigger("Die");
            if (HasParam("Dead", AnimatorControllerParameterType.Bool)) animator.SetBool("Dead", true);
        }

        private bool HasParam(string name, AnimatorControllerParameterType type)
        {
            if (animator == null || animator.runtimeAnimatorController == null) return false;
            foreach (AnimatorControllerParameter p in animator.parameters)
                if (p.name == name && p.type == type) return true;
            return false;
        }

        private void Update()
        {
            if (dead || !procedural) return;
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
            if (accent != null) accent.localScale = new Vector3(0.28f, 0.28f, 0.018f) * (1f + Mathf.Sin(Time.time * 9f + seed) * 0.035f);

            if (attackTimer > 0f) attackTimer -= Time.deltaTime;
        }
    }
}
