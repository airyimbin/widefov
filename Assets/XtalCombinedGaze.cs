using UnityEngine;

// Replace 'MyXtalHMDClass' and 'VRgEyeTrackingResult' with the actual
// classes/structs from the XTAL (VRgineers) Unity SDK.
public class XtalCombinedGaze : MonoBehaviour
{
    [Header("References")]
    public Camera mainCamera;         // The XR main camera
    public GameObject combinedMarker; // A small sphere or reticle for combined gaze
    private VrgHmd myXtalHMD;  // The XTAL HMD interface

    [Header("Raycast Settings")]
    public float maxDistance = 5f;    
    public LayerMask raycastLayers = ~0; // Default: all layers

    void Start()
    {
        if (myXtalHMD != null)
        {
            myXtalHMD = GetComponent<VrgHmd>();
            // Enable eye tracking at startup
            myXtalHMD.RunAutoInterpupillaryDistance();
            myXtalHMD.EnableEyeTracking(enabled);
        }
    }

    void Update()
    {
        // If references are missing, abort
        if (myXtalHMD == null || mainCamera == null || combinedMarker == null)
            return;

        // Retrieve left and right eye results
        VRgEyeTrackingResult leftEye, rightEye;
        myXtalHMD.GetEyeTrackingRays(out leftEye, out rightEye);

        // Transform local positions/directions into world space
        Vector3 leftPosWorld  = mainCamera.transform.TransformPoint(leftEye.EyePosition);
        Vector3 rightPosWorld = mainCamera.transform.TransformPoint(rightEye.EyePosition);
        Vector3 leftDirWorld  = mainCamera.transform.TransformDirection(leftEye.EyeRay);
        Vector3 rightDirWorld = mainCamera.transform.TransformDirection(rightEye.EyeRay);

        // Combine (average) the positions
        Vector3 combinedPos = (leftPosWorld + rightPosWorld) * 0.5f;

        // Combine (average) the directions, then normalize
        Vector3 combinedDir = leftDirWorld + rightDirWorld;
        combinedDir *= 0.5f;
        combinedDir.Normalize(); // Ensure it's a unit vector

        // Perform a raycast from the combined position along the combined direction
        if (Physics.Raycast(combinedPos, combinedDir, out RaycastHit hit, maxDistance, raycastLayers))
        {
            // Place the marker at the hit point
            combinedMarker.transform.position = hit.point;
        }
        else
        {
            // If no hit, place the marker at a fallback distance
            combinedMarker.transform.position = combinedPos + combinedDir * maxDistance;
        }
    }
}
