using UnityEngine;

namespace Kukuruznik
{
    public sealed class PlaneHud : MonoBehaviour
    {
        public PlaneController plane;
        private Vector3 cameraVelocity;
        private GUIStyle label;
        private static readonly Color Dark = new Color(0.055f, 0.09f, 0.095f, 0.96f);
        private static readonly Color Cream = new Color(1f, 0.95f, 0.82f);
        private static readonly Color Muted = new Color(0.65f, 0.77f, 0.73f);
        private static readonly Color Yellow = new Color(1f, 0.75f, 0.33f);
        private static readonly Color Red = new Color(1f, 0.34f, 0.24f);
        private bool cockpit;

        private void LateUpdate()
        {
            Transform craft = plane.transform;
            if (plane.Cockpit)
            {
                transform.SetPositionAndRotation(craft.TransformPoint(new Vector3(0f, 1.34f, 0.80f)), craft.rotation);
                cockpit = true;
                return;
            }

            Vector3 heading = Vector3.ProjectOnPlane(craft.forward, Vector3.up);
            if (heading.sqrMagnitude < 0.01f) heading = Vector3.forward;
            Quaternion follow = Quaternion.LookRotation(heading.normalized, Vector3.up);
            Vector3 target = craft.position + follow * new Vector3(3.6f, 3.1f, -11.6f);
            target.y = Mathf.Max(2.8f, target.y);
            transform.position = cockpit ? target : Vector3.SmoothDamp(transform.position, target, ref cameraVelocity, 0.21f);
            cockpit = false;
            transform.LookAt(craft.position + heading.normalized * 7f + Vector3.up * 0.8f);
        }

        private void OnGUI()
        {
            label ??= new GUIStyle(GUI.skin.label);
            Matrix4x4 previous = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            float height = Screen.height / scale;
            Vector3 velocity = plane.Body.linearVelocity;
            Vector3 angles = plane.transform.eulerAngles;
            float pitch = -Mathf.DeltaAngle(0f, angles.x);
            float roll = Mathf.DeltaAngle(0f, angles.z);

            Fill(24, 23, 286, 161, Dark);
            Fill(24, 23, 286, 3, Yellow);
            Write(40, 35, 254, "KUKURUZNIK    /    FLIGHT TEST", 16, Yellow);
            Write(40, 63, 254, $"{velocity.magnitude * 3.6f:0} km/h   {velocity.magnitude:0.0} m/s", 25, Cream);
            Write(40, 103, 254, $"VERT SPEED   {velocity.y:+0.0;-0.0;0.0} m/s", 16, Muted);
            Write(40, 128, 254, $"ALT   {plane.Body.position.y:0.0} m     LOAD   {plane.LoadFactor:0.00} g", 16, Muted);
            Write(40, 152, 254, $"AOA   {plane.AngleOfAttack:+0.0;-0.0;0.0}°", 16, plane.Stalled ? Red : Muted);

            float right = width - 287;
            Fill(right, 23, 263, 161, Dark);
            Fill(right, 23, 263, 3, plane.Stalled ? Red : Yellow);
            Write(right + 16, 34, 231, plane.Stalled ? "STALL  /  LOWER NOSE" : "ENGINE  /  ATTITUDE", 16, plane.Stalled ? Red : Yellow);
            Write(right + 16, 64, 231, $"{plane.engine.Thrust / 1000:0.00} kN     {plane.Throttle:P0}", 23, Cream);
            Fill(right + 17, 103, 229, 4, Muted * 0.5f);
            Fill(right + 17, 103, 229 * plane.Throttle, 4, Yellow);
            Write(right + 16, 119, 231, $"PITCH {pitch:+0;-0;0}°     ROLL {roll:+0;-0;0}°", 16, Muted);
            Write(right + 16, 148, 231, $"HDG {angles.y:000}°", 16, Muted);

            Fill(24, height - 62, width - 48, 38, Dark);
            Write(40, height - 54, width - 80,
                "S / W  Pull / Push     A / D  Roll     Q / E  Rudder     SHIFT / CTRL  Throttle     C  View     R  Restart", 17, Cream);
            GUI.matrix = previous;
        }

        private void Write(float x, float y, float width, string value, int size, Color color)
        {
            label.fontSize = size;
            label.normal.textColor = color;
            GUI.Label(new Rect(x, y, width, size + 8), value, label);
        }

        private static void Fill(float x, float y, float width, float height, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
