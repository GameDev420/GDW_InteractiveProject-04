using UnityEngine;

public class SwitchToSkinnedMesh : MonoBehaviour
{
    [ContextMenu("Switch to Skinned Mesh")]
    void Switch()
    {
        if (!TryGetComponent(out MeshFilter filter))
        {
            Debug.LogError("Failed to get MeshFilter component.", this);
            return;
        }
        if (!TryGetComponent(out MeshRenderer meshRenderer))
        {
            Debug.LogError("Failed to get MeshRenderer component.", this);
            return;
        }

        var mesh = filter.sharedMesh != null ? filter.sharedMesh : filter.mesh;
        var mats = meshRenderer.sharedMaterials;

        if (Application.isEditor)
        {
            DestroyImmediate(filter);
            DestroyImmediate(meshRenderer);
        }
        else
        {
            Destroy(filter);
            Destroy(meshRenderer);
        }

        var skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
        skinnedMeshRenderer.sharedMesh = mesh;
        skinnedMeshRenderer.sharedMaterials = mats;
    }
}
