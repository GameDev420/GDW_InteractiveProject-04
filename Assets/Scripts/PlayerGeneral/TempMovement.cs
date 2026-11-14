using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class TempMovement : MonoBehaviour
{
    [System.Serializable]
    public struct SpeedMultiplierData
    {
        public float Multiplier;
        public float EndTime; // using scaled time

        public SpeedMultiplierData(float _Multiplier, float _EndTime)
        {
            Multiplier = _Multiplier;
            EndTime = _EndTime;
        }
    }


    [SerializeField] bool horizontalOnly = true;
    [SerializeField] float moveSpeed = 5.0f;
    Vector2 moveInput;

    /*readonly*/
    public List<SpeedMultiplierData> speedMultipliers;

    private void Awake()
    {
        speedMultipliers = new List<SpeedMultiplierData>();
    }

    public void OnMoveInput(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        // Camera-relative movement, not used now since we want it to be global axis-restricted
        //var movement = Camera.main.transform.TransformDirection(moveInput.x, 0.0f, horizontalOnly ? 0.0f : moveInput.y);
        //movement = moveSpeed * multiplier * Time.deltaTime * Vector3.ProjectOnPlane(movement, Vector3.up).normalized;

        var movement = moveSpeed * SpeedMultiplierNow() * Time.deltaTime * new Vector3(moveInput.x, 0.0f, horizontalOnly ? 0.0f : moveInput.y).normalized;
        transform.Translate(movement);
    }

    public void AddSpeedMultiplier(float multiplier, float duration)
    {
        speedMultipliers.Add(new(multiplier, Time.time + duration));
    }

    #region lets BlobController use speed boosts while this script is switched off
    // same averaging as Update above, and it clears out boosts that have run out
    public float SpeedMultiplierNow()
    {
        float total = 1.0f;
        
        for (int i = 0; i < speedMultipliers.Count; i++)
        {
            var data = speedMultipliers[i];

            if (data.EndTime - Time.time <= 0.0f)
            {
                speedMultipliers.RemoveAt(i);
                i--;
            }
            else total *= data.Multiplier;
        }

        if (speedMultipliers.Count == 0) return 1f;
        return total;
    }
    #endregion
}
