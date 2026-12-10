using UnityEngine;

namespace Kukuruznik
{
    public sealed class AeroSurface : MonoBehaviour
    {
        [SerializeField] private Rigidbody body;
        [SerializeField] private float area = 9f;
        [SerializeField] private float liftSlope = 5.3f;
        [SerializeField] private float zeroLiftAngle = -4f;
        [SerializeField] private float profileDrag = 0.032f;
        [SerializeField] private float inducedDrag = 0.065f;
        [SerializeField] private float stallAngle = 15f;

        public float Deflection { get; set; }
        public float AngleOfAttack { get; private set; }
        public bool Stalled { get; private set; }
        public Vector3 LastForce { get; private set; }

        public void Configure(Rigidbody aircraft, float surfaceArea, float slope, float zero, float drag, float criticalAngle)
        {
            body = aircraft;
            area = surfaceArea;
            liftSlope = slope;
            zeroLiftAngle = zero;
            profileDrag = drag;
            stallAngle = criticalAngle;
        }

        public static float LiftCoefficient(float angle, float slope, float stall)
        {
            float magnitude = Mathf.Abs(angle);
            float peak = slope * stall * Mathf.Deg2Rad;
            if (magnitude <= stall) return slope * angle * Mathf.Deg2Rad;

            // Lose lift after the peak, then fade to zero with the surface edge-on or reversed.
            float drop = Mathf.Exp(-(magnitude - stall) / 15f);
            float fade = 1f - Mathf.InverseLerp(55f, 90f, magnitude);
            return Mathf.Sign(angle) * peak * (0.18f + 0.82f * drop) * fade;
        }

        private void FixedUpdate()
        {
            Vector3 point = transform.position;
            Vector3 velocity = body.GetPointVelocity(point);
            Vector3 chordFlow = Vector3.ProjectOnPlane(velocity, transform.right);
            if (chordFlow.sqrMagnitude < 0.01f)
            {
                AngleOfAttack = 0f;
                Stalled = false;
                LastForce = Vector3.zero;
                return;
            }

            Vector3 direction = chordFlow.normalized;
            AngleOfAttack = Mathf.Atan2(-Vector3.Dot(direction, transform.up),
                Vector3.Dot(direction, transform.forward)) * Mathf.Rad2Deg;
            float effective = Mathf.DeltaAngle(0f, AngleOfAttack + Deflection - zeroLiftAngle);
            Stalled = Mathf.Abs(effective) > stallAngle;
            float lift = LiftCoefficient(effective, liftSlope, stallAngle);
            float separation = Mathf.InverseLerp(stallAngle, 62f, Mathf.Abs(effective));
            float dragLift = Stalled ? liftSlope * stallAngle * Mathf.Deg2Rad : lift;
            float drag = profileDrag + inducedDrag * dragLift * dragLift + 0.35f * separation
                + 1.15f * separation * separation;
            float pressureArea = 0.5f * 1.225f * velocity.sqrMagnitude * area;
            Vector3 liftDirection = Vector3.Cross(velocity.normalized, transform.right).normalized;
            LastForce = pressureArea * (lift * liftDirection - drag * velocity.normalized);
            body.AddForceAtPosition(LastForce, point, ForceMode.Force);
        }
    }
}
