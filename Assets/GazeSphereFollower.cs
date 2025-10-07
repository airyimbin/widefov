using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(VrgHmd))]
public class GazeSphereFollower : MonoBehaviour
{
    //public Transform sphere;      // Assign your 3D sphere in the Inspector
    public UnityEngine.UI.RawImage centerDot;
    public bool useRightEye = false;
    //public TMPro.TextMeshProUGUI displayText;
    private VrgHmd hmd;
    private Vector3 centerPoint = new Vector3(0, 0, 1); // The fixed center in world space
    private float radiusThreshold = 0.2f;


    void Start()
    {
        // Get the VrgHmd component
        hmd = GetComponent<VrgHmd>();
        hmd. RunAutoInterpupillaryDistance();
        // Enable eye tracking (make sure it's already calibrated)
        hmd.EnableEyeTracking(true);
    }

    void Update()
    {
        // Get left and right eye tracking results
        VRgEyeTrackingResult leftEye;
        VRgEyeTrackingResult rightEye;
        hmd.GetEyeTrackingRays(out leftEye, out rightEye);

        // Pick which eye to use (left or right)
        VRgEyeTrackingResult activeEye = useRightEye ? rightEye : leftEye;

        // Calculate the world position of the chosen eye
        Vector3 eyeWorldPos = hmd.transform.position + activeEye.EyePosition;

        // EyeRay is presumably a normalized direction vector
        // so if you want the sphere exactly 1 meter from the eye:
        Vector3 direction = activeEye.EyeRay.normalized; // Usually already normalized
        float distance    = 1f;

        // Final position: eye pos + direction * distance
        //sphere.position = eyeWorldPos + direction * distance;

        //displayText.text = $"X={direction.x:F2},\nY={direction.y:F2},\nZ={direction.z:F2}";

        float distanceFromCenter = Vector3.Distance(direction, centerPoint);

        // 2) If distance > 0.2, the gaze has left the center
        if (distanceFromCenter > radiusThreshold)
        {
            // Turn sphere red (or do any other action)
            centerDot.color = Color.red;
            // Print to console once per frame, or conditionally if needed
            //Debug.Log("Gaze left the center!");
        }
        else
        {
            // Inside the center region => reset color (for example)
            centerDot.color = Color.white;
        }
    }
}
