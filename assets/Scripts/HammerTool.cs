using UnityEngine;

public class HammerTool : MonoBehaviour
{
    public float breakForceThreshold = 2.0f;

    void OnCollisionEnter(Collision collision)
    {
        // Check if we hit a phoneme block with enough force
        if (collision.relativeVelocity.magnitude > breakForceThreshold)
        {
            WordManager manager = FindObjectOfType<WordManager>();
            if (manager != null)
            {
                manager.BreakWord();
            }
        }
    }
}