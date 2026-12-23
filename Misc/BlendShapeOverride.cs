using UnityEngine;

public class BlendShapeOverride : MonoBehaviour
{
    [SerializeField] private SkinnedMeshRenderer meshRenderer;
    [SerializeField] private int blendShapeIndex = 0;
    [Range(0f, 100f)] public float targetWeight;

    private void LateUpdate()
    {
        if (meshRenderer == null)
            return;
        meshRenderer.SetBlendShapeWeight(blendShapeIndex, targetWeight);
    }
}
