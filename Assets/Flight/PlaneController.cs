using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Kukuruznik
{
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlaneController : MonoBehaviour
    {
        public InputActionAsset controls;
        public AeroSurface leftWing;
        public AeroSurface rightWing;
        public AeroSurface leftTip;
        public AeroSurface rightTip;
        public AeroSurface tail;
        public AeroSurface fin;
        public Transform elevator;
        public Transform rudder;
        public Transform leftAileron;
        public Transform rightAileron;
        public PlaneEngine engine;

        public Rigidbody Body { get; private set; }
        public float Throttle { get; private set; }
        public float LoadFactor { get; private set; } = 1f;
        public bool Cockpit { get; private set; }
        public float AngleOfAttack => 0.5f * (leftWing.AngleOfAttack + rightWing.AngleOfAttack);
        public bool Stalled => Body.linearVelocity.magnitude > 9f && (leftWing.Stalled || rightWing.Stalled);
        private InputActionMap map;
        private InputAction pitch;
        private InputAction roll;
        private InputAction yaw;
        private InputAction throttle;
        private Vector3 previousVelocity;

        private void Awake()
        {
            Body = GetComponent<Rigidbody>();
            Body.centerOfMass = new Vector3(0f, -0.12f, 0f);
            Body.inertiaTensorRotation = Quaternion.identity;
            Body.inertiaTensor = new Vector3(1400f, 3250f, 2650f);
            previousVelocity = Body.linearVelocity;
            map = controls.FindActionMap("Plane", true);
            pitch = map.FindAction("Pitch", true);
            roll = map.FindAction("Roll", true);
            yaw = map.FindAction("Yaw", true);
            throttle = map.FindAction("Throttle", true);
        }

        private void OnEnable() => map.Enable();
        private void OnDisable() => map.Disable();

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.rKey.wasPressedThisFrame) SceneManager.LoadScene(gameObject.scene.name);
            if (keyboard.cKey.wasPressedThisFrame) Cockpit = !Cockpit;
        }

        private void FixedUpdate()
        {
            float pitchInput = pitch.ReadValue<float>();
            float rollInput = roll.ReadValue<float>();
            float yawInput = yaw.ReadValue<float>();
            Throttle = Mathf.Clamp01(Throttle + 0.55f * throttle.ReadValue<float>() * Time.fixedDeltaTime);
            engine.Lever = Throttle;

            // Pulling the stick commands negative tail lift, raising the nose.
            tail.Deflection = -13f * pitchInput;
            leftWing.Deflection = -7f * rollInput;
            rightWing.Deflection = 7f * rollInput;
            leftTip.Deflection = leftWing.Deflection;
            rightTip.Deflection = rightWing.Deflection;
            fin.Deflection = 10f * yawInput;

            elevator.localRotation = Quaternion.Euler(19f * pitchInput, 0f, 0f);
            rudder.localRotation = Quaternion.Euler(0f, -21f * yawInput, 0f);
            leftAileron.localRotation = Quaternion.Euler(14f * rollInput, 0f, 0f);
            rightAileron.localRotation = Quaternion.Euler(-14f * rollInput, 0f, 0f);

            Vector3 velocity = Body.linearVelocity;
            Vector3 proper = (velocity - previousVelocity) / Time.fixedDeltaTime - Physics.gravity;
            previousVelocity = velocity;
            float verticalG = Vector3.Dot(proper, Body.rotation * Vector3.up) / Physics.gravity.magnitude;
            LoadFactor = Mathf.Lerp(LoadFactor, Mathf.Clamp(verticalG, -12f, 12f), 0.18f);
        }
    }
}
