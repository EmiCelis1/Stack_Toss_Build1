using System;
using UnityEngine;

public class LoseLife : MonoBehaviour
{
    [SerializeField] private string blockTag = "Block";

    public event Action<GameObject> OnBlockFallen;
    private GameObject lastProcessedBlock;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(blockTag)) return;

        GameObject block = collision.attachedRigidbody != null
            ? collision.attachedRigidbody.gameObject
            : collision.gameObject;

        // Ignorar la torre congelada y el bloque aún sujeto a la garra
        if (block.TryGetComponent<BlockFreezer>(out var freezer) && (freezer.IsFrozen || !freezer.IsReleased))
            return;

        if (block == lastProcessedBlock) return;
        lastProcessedBlock = block;

        OnBlockFallen?.Invoke(block);
        Destroy(block);
    }
}