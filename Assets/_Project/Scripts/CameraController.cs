using UnityEngine;

namespace SubwayRunner
{
    public class CameraController : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 3.8f, -6.5f);
        public float followXSpeed = 10f;
        public float lookDownAngle = 18f;

        private float currentX = 0f;
        private float shakeTime = 0f;
        private float shakeIntensity = 0f;

        private void Start()
        {
            if (target != null)
            {
                currentX = target.position.x;
                transform.position = new Vector3(currentX, target.position.y + offset.y, target.position.z + offset.z);
            }
            transform.rotation = Quaternion.Euler(lookDownAngle, 0f, 0f);
        }

        private void LateUpdate()
        {
            if (target == null) return;

            // Smoothly track horizontal lane shifts
            currentX = Mathf.Lerp(currentX, target.position.x, Time.deltaTime * followXSpeed);

            Vector3 targetPos = new Vector3(
                currentX,
                target.position.y + offset.y,
                target.position.z + offset.z
            );

            // Screen shake
            if (shakeTime > 0f)
            {
                targetPos += Random.insideUnitSphere * shakeIntensity;
                shakeTime -= Time.deltaTime;
            }

            transform.position = targetPos;
        }

        public void TriggerShake(float duration = 0.35f, float intensity = 0.4f)
        {
            shakeTime = duration;
            shakeIntensity = intensity;
        }
    }
}
