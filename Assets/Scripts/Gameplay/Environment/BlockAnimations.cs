using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Collider))]
public class BlockAnimations : MonoBehaviour
{
    [SerializeField] bool allowAnyDirection = false;
    [SerializeField] SkinnedMeshRenderer meshRenderer;
    [SerializeField] Animator anim;
    [SerializeField] string playerCountParameterName = "PlayerCount";
    [SerializeField] LayerMask playerLayer;
    /*[Space]
    [SerializeField] int squashedIndex;
    [SerializeField] [Range(0.0f, 100.0f)] float squashedMaxWeight = 10.0f;
    [SerializeField] SmoothedValueConfig squashSmoothing = new() { SmoothTime = 0.1f, MaxSmoothSpeed = Mathf.Infinity };
    
    [SerializeField] int strechedIndex;
    [SerializeField] [Range(0.0f, 100.0f)] float strechedMaxWeight = 10.0f;
    [SerializeField] SmoothedValueConfig stretchSmoothing = new() { SmoothTime = 0.1f, MaxSmoothSpeed = Mathf.Infinity };
    [Space]
    SmoothedFloat squashWeight;
    SmoothedFloat stretchWeight;*/
    readonly List<Collider> playerColliders = new();

    Collider m_Collider;
    int playerCountHash;

    private void OnValidate()
    {
        if (Application.isEditor && !Application.isPlaying)
        {
            if (meshRenderer == null) TryGetComponent(out meshRenderer);
            if (anim == null) TryGetComponent(out anim);
        }
    }

    private void Awake()
    {
        playerColliders.Clear();
        /*squashWeight = new(squashSmoothing);
        stretchWeight = new(stretchSmoothing);*/

        m_Collider = GetComponent<Collider>();
        playerCountHash = Animator.StringToHash(playerCountParameterName);
    }

    /*void Update()
    {
        squashWeight.TargetValue = playerColliders.Count > 0 ? squashedMaxWeight : 0f;
        squashWeight.Smooth(Time.deltaTime);
        if (meshRenderer != null) meshRenderer.SetBlendShapeWeight(squashedIndex, squashWeight.SmoothedValue);
    }*/

    void OnTriggerEnter(Collider other)
    {
        if (IsInLayerMask(other.gameObject.layer, playerLayer) && !playerColliders.Contains(other) && (allowAnyDirection || IsPlayerAbove(other)))
        {
            playerColliders.Add(other);
            if (anim != null) anim.SetInteger(playerCountHash, playerColliders.Count);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (playerColliders.Contains(other))
        {
            playerColliders.Remove(other);
            if (anim != null) anim.SetInteger(playerCountHash, playerColliders.Count);
        }
    }

    static bool IsInLayerMask(int layer, LayerMask layerMask)
    {
        return (layerMask.value & (1 << layer)) > 0;
    }

    bool IsPlayerAbove(Collider playerCollider)
    {
        return playerCollider.bounds.min.y > m_Collider.bounds.max.y;
    }
}
