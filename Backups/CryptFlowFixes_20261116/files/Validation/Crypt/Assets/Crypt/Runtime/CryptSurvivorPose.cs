using UnityEngine;

namespace VampireHunter.Crypt
{
    [DefaultExecutionOrder(350)]
    public sealed class CryptSurvivorPose : MonoBehaviour
    {
        public Animator animator;
        void LateUpdate()
        {
            if(!animator || !animator.isHuman)return;
            var spine=animator.GetBoneTransform(HumanBodyBones.Spine);var head=animator.GetBoneTransform(HumanBodyBones.Head);
            if(spine)spine.localRotation*=Quaternion.Euler(12,0,7);
            if(head)head.localRotation*=Quaternion.Euler(10,-10,5);
        }
    }
}
