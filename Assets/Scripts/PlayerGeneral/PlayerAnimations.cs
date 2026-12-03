using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimations : MonoBehaviour
{
    [SerializeField] float referenceMaxSpeed = 5.0f;
    [SerializeField] string moveSpeedParameterName = "MoveSpeed";
    [SerializeField] string airborneParameterName = "IsInAir";
    [SerializeField] Animator anim;
    [SerializeField] LayerMask groundMask;

    BlobController blob;
    Vector3 prevPos;

    int moveSpeedParameterHash;
    int airborneParameterHash;

    float xMove;

    private void Awake()
    {
        TryGetComponent(out blob);

        moveSpeedParameterHash = Animator.StringToHash(moveSpeedParameterName);
        airborneParameterHash = Animator.StringToHash(airborneParameterName);
    }

    private void Update()
    {
        var posDelta = transform.position - prevPos;

        anim.SetFloat(moveSpeedParameterHash, Mathf.Max(Mathf.Abs(posDelta.x / (Time.deltaTime * referenceMaxSpeed)), xMove));
        
        if (blob != null) anim.SetBool(airborneParameterHash, !blob.IsGrounded);
        else anim.SetBool(airborneParameterHash, !IsGrounded());

        prevPos = transform.position;
    }

    public void MoveInput(InputAction.CallbackContext context)
    {
        xMove = Mathf.Abs(context.ReadValue<Vector2>().x);
    }

    bool IsGrounded() => Physics.Raycast(transform.position, Vector3.down, 0.1f, groundMask);
}
