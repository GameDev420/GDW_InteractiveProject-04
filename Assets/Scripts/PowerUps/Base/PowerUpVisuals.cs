using UnityEngine;

public class PowerUpVisuals : MonoBehaviour
{
    [SerializeField] Vector3 baseLocalOffset = new(0.0f, 1.25f, 0.0f);
    PowerUpInstance instance;
    Transform model;
    ParticleSystem sparkParticles;

    int initFrameCount;

    public virtual void Init(PowerUpInstance Instance)
    {
        instance = Instance;
        initFrameCount = Time.frameCount;

        model = Instantiate(instance.Data.PickUpModel, instance.Data.PickUpModel.transform.position + transform.TransformPoint(baseLocalOffset), instance.Data.PickUpModel.transform.rotation, transform).transform;
        if (instance.Data.SparkParticlePrefab != null)
        {
            var main = instance.Data.SparkParticlePrefab.main;
            main.playOnAwake = false;

            sparkParticles = Instantiate(instance.Data.SparkParticlePrefab, transform);
            sparkParticles.transform.SetLocalPositionAndRotation(instance.Data.SparkParticlePrefab.transform.position, instance.Data.SparkParticlePrefab.transform.rotation);
        }
    }

    public void SetVisibility(bool visible)
    {
        // Toggle the visibility of the power-up model
        if (model != null && model.gameObject.activeSelf != visible) model.gameObject.SetActive(visible);

        // Emit spark particles if the power-up is being hidden and the spark particle system is available
        if (!visible && sparkParticles != null && instance.Data.EmitSparkOnVisibilityDisabled && initFrameCount < Time.frameCount)
        {
            sparkParticles.Emit((int)instance.Data.SparkParticlePrefab.emission.GetBurst(0).count.Evaluate(0.0f, Random.value));
        }
    }
}
