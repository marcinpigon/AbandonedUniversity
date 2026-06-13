using UnityEngine;

public class FirstPersonHeadHider : MonoBehaviour
{
    [Tooltip("Drag the head bone of your 3D character model here")]
    public Transform headBone;

    void LateUpdate()
    {
        if (headBone != null)
        {
            // Shrink the head down to zero every frame after animations play.
            // This prevents the camera from clipping into the teeth and eyeballs!
            headBone.localScale = Vector3.zero;
        }
    }
}