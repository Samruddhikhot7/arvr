using UnityEngine;
using System.Collections.Generic;

public class WordManager : MonoBehaviour
{
    public GameObject blockPrefab;
    public List<AudioClip> clips; 
    public GameObject successEffect; // Drag a Particle System or 3D Model here
    private List<GameObject> activeBlocks = new List<GameObject>();
    private bool isBroken = false;

    void Start() { SpawnWord("FLIGHT"); }

    void SpawnWord(string word)
    {
        string[] parts = { "/f/", "/l/", "/ai/", "/t/" };
        Color[] colors = { Color.cyan, Color.magenta, Color.yellow, Color.green };

        for (int i = 0; i < parts.Length; i++)
        {
            GameObject go = Instantiate(blockPrefab, transform.position + new Vector3(i * 1.1f, 0, 0), Quaternion.identity);
            PhonemeBlock pb = go.GetComponent<PhonemeBlock>();
            pb.Setup(parts[i], clips[i], colors[i], i); // Pass index
            
            if (i > 0)
            {
                FixedJoint joint = go.AddComponent<FixedJoint>();
                joint.connectedBody = activeBlocks[i - 1].GetComponent<Rigidbody>();
            }
            activeBlocks.Add(go);
        }
    }

    public void BreakWord()
    {
        if (isBroken) return;
        isBroken = true;
        foreach (var block in activeBlocks)
        {
            Destroy(block.GetComponent<FixedJoint>());
            block.GetComponent<Rigidbody>().AddExplosionForce(300f, transform.position, 2f);
            block.GetComponent<PhonemeBlock>().PlaySound();
        }
    }

    public void CheckCompletion()
    {
        // Logic: If the number of joints in the scene is blocks.length - 1, word is rebuilt
        int jointCount = 0;
        foreach (var block in activeBlocks)
        {
            if (block.GetComponent<FixedJoint>() != null) jointCount++;
        }

        if (jointCount == activeBlocks.Count - 1)
        {
            OnWordCompleted();
        }
    }

    void OnWordCompleted()
    {
        Debug.Log("Word Rebuilt Successfully!");
        if (successEffect != null) Instantiate(successEffect, transform.position, Quaternion.identity);
        // Play full word audio
    }
}