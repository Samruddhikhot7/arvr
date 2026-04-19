using UnityEngine;
using TMPro;

public class PhonemeBlock : MonoBehaviour
{
    public TextMeshPro textLabel;
    public AudioSource audioSource;
    public AudioClip phonemeClip;
    public int sequenceIndex; // 0 for /f/, 1 for /l/, 2 for /ai/, 3 for /t/
    
    [Header("Snap Settings")]
    public float snapDistance = 0.5f;
    private bool isSnapped = false;

    public void Setup(string text, AudioClip clip, Color color, int index)
    {
        textLabel.text = text;
        phonemeClip = clip;
        GetComponent<Renderer>().material.color = color;
        sequenceIndex = index;
    }

    public void PlaySound() => audioSource.PlayOneShot(phonemeClip);

    void Update()
    {
        // Only try to snap if the word has been broken
        if (!isSnapped) { CheckForNeighbors(); }
    }

    void CheckForNeighbors()
    {
        // Find all other blocks
        PhonemeBlock[] allBlocks = FindObjectsOfType<PhonemeBlock>();
        foreach (var other in allBlocks)
        {
            if (other == this) continue;

            // Check if this is the logical "Next" block (e.g., FL looking for IGH)
            if (other.sequenceIndex == this.sequenceIndex + 1)
            {
                float dist = Vector3.Distance(transform.position, other.transform.position);
                if (dist < snapDistance)
                {
                    SnapTo(other.gameObject);
                }
            }
        }
    }

    void SnapTo(GameObject neighbor)
    {
        isSnapped = true;
        // Position this block exactly to the left of the neighbor
        transform.position = neighbor.transform.position - new Vector3(1.1f, 0, 0);
        transform.rotation = neighbor.transform.rotation;
        
        // Physically join them
        FixedJoint fj = gameObject.AddComponent<FixedJoint>();
        fj.connectedBody = neighbor.GetComponent<Rigidbody>();
        
        PlaySound();
        FindObjectOfType<WordManager>().CheckCompletion();
    }
}