// =====================================================================
// MenuCameraSway.cs
// ---------------------------------------------------------------------
// Makes the main menu feel alive: the camera slowly turns left and right
// (and very slightly up and down) around the angle it was placed at.
// Add it to the MainMenu scene's Main Camera. Nothing else changes.
// =====================================================================
using UnityEngine;

public class MenuCameraSway : MonoBehaviour
{
    [Tooltip("How far it turns left and right, in degrees.")]
    [SerializeField] private float sideAngle = 4f;
    [Tooltip("How far it tilts up and down, in degrees.")]
    [SerializeField] private float upAngle = 1f;
    [Tooltip("Seconds for one full left-right-left sway.")]
    [SerializeField] private float secondsPerSway = 20f;

    private Quaternion startRotation;
    private float time;

    private void Start()
    {
        startRotation = transform.rotation;
    }

    private void Update()
    {
        time += Time.unscaledDeltaTime;
        float phase = time / secondsPerSway * Mathf.PI * 2f;

        float yaw = Mathf.Sin(phase) * sideAngle;
        float pitch = Mathf.Sin(phase * 2f) * upAngle;   // twice as fast, so the path is not a straight line

        // yaw around the world's up axis keeps the horizon level
        transform.rotation = Quaternion.AngleAxis(yaw, Vector3.up) * startRotation * Quaternion.Euler(pitch, 0f, 0f);
    }
}
