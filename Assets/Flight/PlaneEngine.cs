using UnityEngine;

namespace Kukuruznik
{
    public sealed class PlaneEngine : MonoBehaviour
    {
        [SerializeField] private Rigidbody body;
        [SerializeField] private float maxThrust = 3700f;
        [SerializeField] private float response = 0.85f;
        public float Lever { get; set; }
        public float Power { get; private set; }
        public float Thrust { get; private set; }
        private float propellerAngle;

        public void Configure(Rigidbody aircraft) => body = aircraft;

        private void FixedUpdate()
        {
            Power = Mathf.MoveTowards(Power, Mathf.Clamp01(Lever), response * Time.fixedDeltaTime);
            Vector3 forward = body.rotation * Vector3.forward;
            float speed = Mathf.Max(0f, Vector3.Dot(body.linearVelocity, forward));
            Thrust = Power * maxThrust * Mathf.Lerp(1f, 0.19f, Mathf.InverseLerp(0f, 63f, speed));
            body.AddForce(forward * Thrust, ForceMode.Force);
        }

        private void Update()
        {
            propellerAngle = Mathf.Repeat(propellerAngle + 2600f * Power * Time.deltaTime, 360f);
            transform.localRotation = Quaternion.AngleAxis(propellerAngle, Vector3.forward);
        }
    }
}
