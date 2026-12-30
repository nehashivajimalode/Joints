using UnityEngine;

public class ChangeOnHit : MonoBehaviour
{
    public Material hitMaterial;
    public float revertDelay = 0.3f;

    Renderer rend;
    Material originalMaterial;
    bool isHit, touchingPlayer;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        originalMaterial = rend.sharedMaterial;
    }

    void OnCollisionEnter(Collision collision)
    {
        bool byPlayer = collision.gameObject.CompareTag("Player");
        bool byHitObject = collision.gameObject.TryGetComponent(out ChangeOnHit other) && other.isHit;
        if (!byPlayer && !byHitObject) return;

        if (byPlayer) touchingPlayer = true;

        CancelInvoke(nameof(Restore));
        isHit = true;
        rend.sharedMaterial = hitMaterial;

        if (!touchingPlayer) Invoke(nameof(Restore), revertDelay);
    }

    void OnCollisionExit(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        touchingPlayer = false;
        Invoke(nameof(Restore), revertDelay);
    }

    void Restore()
    {
        isHit = false;
        rend.sharedMaterial = originalMaterial;
    }
}