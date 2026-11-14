using UnityEngine;

// TODO: make custom editor to allow multi-object editing (just for base class properties)
public abstract class PowerUpData : ScriptableObject
{
    [Header("General")]
    public string DisplayName;
    public float Duration = 5.0f;

    [Header("Cosmetic")]
    public GameObject PickUpModel;
    public PlayableSFXObject SFX;
    [Space]
    [Tooltip("Optional. Spawn a visual effect when the power-up is collected.")]
    public GameObject VFXPrefab; // for particles and such
    [Space]
    public bool EmitSparkOnVisibilityDisabled = true;
    public ParticleSystem SparkParticlePrefab;

    // Probably not the best way to do this, but simple enough for the project.
    public abstract PowerUpInstance CreatePowerUpInstance();
}