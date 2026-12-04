using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public static class AnimatorExtensions
{
    public static IEnumerator WaitForCurrentAnimation(This Animator animator, int layer = 0)
    {
        yield return null;
        while (animator.IsInTransition(layer)) 
            yield return null;
        int stateHash = animator.GetCurrentAnimatorStateInfo(layer).fullPatHash;
        while (true)
        {
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(layer);
            if (info.fullPathHash)
        }
    }
}