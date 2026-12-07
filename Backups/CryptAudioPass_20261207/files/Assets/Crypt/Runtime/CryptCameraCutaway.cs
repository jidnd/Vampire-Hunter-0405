using UnityEngine;

namespace VampireHunter.Crypt
{
    [DefaultExecutionOrder(300)]
    public sealed class CryptCameraCutaway : MonoBehaviour
    {
        public Transform target;
        public Renderer[] vaultRibs;
        public Renderer[] survivorOccluders;
        [System.NonSerialized] public bool showSurvivorDetails;
        void LateUpdate()
        {
            if(!target)return;
            Vector3 aim=target.position+Vector3.up, ray=transform.position-aim;
            float length=ray.magnitude;Vector3 direction=ray.normalized;
            foreach(var renderer in vaultRibs)
            {
                if(!renderer)continue;
                if(CryptCameraObstruction.Handles(renderer))continue;
                float along=Vector3.Dot(renderer.bounds.center-aim,direction);
                Vector3 sample=aim+direction*Mathf.Clamp(along,0,length);
                renderer.forceRenderingOff=along>0 && along<length && Vector3.Distance(renderer.bounds.ClosestPoint(sample),sample)<1;
            }
            if(survivorOccluders!=null)foreach(var renderer in survivorOccluders)
            {
                if(!renderer)continue;
                if(CryptCameraObstruction.Handles(renderer))continue;
                float along=Vector3.Dot(renderer.bounds.center-aim,direction);Vector3 sample=aim+direction*Mathf.Clamp(along,0,length);
                renderer.forceRenderingOff=showSurvivorDetails && along>0 && along<length && Vector3.Distance(renderer.bounds.ClosestPoint(sample),sample)<.6f;
            }
        }
        void OnDisable(){if(vaultRibs!=null)foreach(var renderer in vaultRibs)if(renderer)renderer.forceRenderingOff=false;if(survivorOccluders!=null)foreach(var renderer in survivorOccluders)if(renderer)renderer.forceRenderingOff=false;}
    }
}
