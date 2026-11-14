using UnityEngine;
using System.Collections;
using static PowerUpInstance;

public class PowerUpComponent : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] PowerUpVisuals visuals;
    [SerializeField] Collider trigger;
    [SerializeField] PowerUpData powerUpData;
    [SerializeField] LayerMask playerLayer;
    PowerUpInstance powerUpInstance;

    [Header("Single Player")]
    [SerializeField] bool enableInSinglePlayer = true;
    [SerializeField] bool requireActivationInSinglePlayer = false;
    
    /// <summary>
    /// Determines whether the power up can be obtained by players.
    /// Only activates once a player goes over it once, then deactivates when the next player interacts with it.
    /// </summary>
    bool activated = false;

    [SerializeField] float respawntime = 10f;

    private void Awake()
    {
        powerUpInstance = powerUpData.CreatePowerUpInstance();

        if (visuals == null)
        {
            visuals = GetComponentInChildren<PowerUpVisuals>();
            if (visuals == null)
            {
                Debug.LogError("PowerUpComponent: No PowerUpVisuals assigned or found in children.", this);
                return;
            }
        }

        visuals.Init(powerUpInstance);
        visuals.SetVisibility(false);
    }

    #region Single Player Check

    // Checking for single player, which we can only do once the game has started (hence the need for the callback)
    private void OnEnable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnGameStart += OnGameStart;
    }
    private void OnDisable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnGameStart -= OnGameStart;
    }
    void OnGameStart()
    {
        // Finally, disable the power-up if it's not meant to be enabled in single player mode
        if (!enableInSinglePlayer && PlayerManager.IsSinglePlayer) enabled = false;
        else if (!requireActivationInSinglePlayer)
        {
            // Enable visuals if the power-up doesn't require activation in single player mode
            visuals.SetVisibility(true);
        }
    }

    #endregion

    private void OnTriggerEnter(Collider other)
    {
        if (playerLayer == (playerLayer | (1 << other.gameObject.layer)))
        {
            // Only allow activation in multiplayer if the power-up hasn't been activated yet. In single player, we can always activate it.
            if (!activated && (!PlayerManager.IsSinglePlayer || requireActivationInSinglePlayer))
            {
                Activate();
                return;
            }

            var player = other.GetComponentInParent<PlayerController>();

            if (player != null && !powerUpInstance.CanPickup(new PowerUpArgs(player))) return;

            if (player != null) Pickup(player);
        }
    }

    void Pickup(PlayerController player)
    {
        PowerUpInstance instance = powerUpData.CreatePowerUpInstance();
        instance.Pickup(new PowerUpArgs(player));

        StartCoroutine(WaitToRemovePowerUp(instance, player));
        StartCoroutine(WaitToRespawn());

        trigger.enabled = false;
        visuals.SetVisibility(false);
        Deactivate();
    }

    IEnumerator WaitToRemovePowerUp(PowerUpInstance instance, PlayerController player)
    {
        var args = new PowerUpArgs(player);
        yield return new WaitUntil(() => instance.CanRemovePowerUp(args));
        instance.RemovePowerUp(args);
    }

    IEnumerator WaitToRespawn()
    {
        yield return new WaitForSeconds(respawntime);

        trigger.enabled = true;
        visuals.SetVisibility(true);
    }

    void Activate()
    {
        activated = true;
        visuals.SetVisibility(true);
    }

    void Deactivate()
    {
        activated = false;
    }
}