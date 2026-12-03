using UnityEngine;

public class ControllerCollisionNotifier : MonoBehaviour
{
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider == null) return;

        var mainObj = hit.rigidbody != null ? hit.rigidbody.gameObject : hit.gameObject;
        
        IControllerHitListener listener = mainObj.GetComponentInChildren<IControllerHitListener>();
        if (listener != null) listener.OnHitByController(hit);
    }
}
