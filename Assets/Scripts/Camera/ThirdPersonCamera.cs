using UnityEngine;

namespace Cheprasov.Gameplay
{
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.2f, -6.5f);
        [SerializeField] private float followSharpness = 8f;
        [SerializeField] private float lookHeight = 1.4f;

        public void SetTarget(Transform value) => target = value;

        private void LateUpdate()
        {
            if (!target) return;
            Vector3 desired = target.position + target.TransformDirection(offset);
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
            transform.LookAt(target.position + Vector3.up * lookHeight);
        }
    }
}
