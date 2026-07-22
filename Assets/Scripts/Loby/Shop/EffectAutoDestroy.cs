using UnityEngine;

public class EffectAutoDestroy : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float fallbackLifeTime = 1f; // dùng nếu không tìm được Animator/Clip

    void Start()
    {
        float duration = GetAnimationLength();
        Destroy(gameObject, duration > 0 ? duration : fallbackLifeTime);
    }

    float GetAnimationLength()
    {
        if (animator == null) return 0f;

        AnimatorClipInfo[] clips = animator.GetCurrentAnimatorClipInfo(0);
        if (clips.Length > 0)
            return clips[0].clip.length;

        return 0f;
    }
}