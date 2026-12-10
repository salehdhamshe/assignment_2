using UnityEngine;

public class UtilityFunctions : MonoBehaviour
{
    public static bool IsAnimationFinished(Animator animator, string animationName)
    {
        if (animator == null) return true;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName(animationName))
        {
            return stateInfo.normalizedTime >= 1.0f;
        }

        return true;
    }

    public static void FaceDirection(Transform target, float direction)
    {
        if (target == null) return;

        Vector3 scale = target.localScale;
        float size = Mathf.Abs(scale.x);

        if (direction > 0)
        {
            scale.x = size;
        }
        else if (direction < 0)
        {
            scale.x = -size;
        }

        target.localScale = scale;
    }
}