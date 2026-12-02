using UnityEngine;

[RequireComponent(typeof(BlobController))]
public class BlobSquash : MonoBehaviour
{
    
    public Transform Juicemodel; 
    public float stretchamount = 0.02f; 
    public float maxstretch = 1.3f; 
    public float landsquash = 0.025f; 
    public float maxsquash = 0.65f; 
    public float springiness = 300f; 
    public float wobble = 14f; 
   

    BlobController blob;
    Vector3 normalscale;
    float height = 1f; 
    float heightspeed; 
    float fallspeed; 
    bool wasgrounded;

    void Start()
    {
        blob = GetComponent<BlobController>();
        if (Juicemodel != null) normalscale = Juicemodel.localScale;
        wasgrounded = blob.IsGrounded;
    }
    void LateUpdate()
    {
        if (Juicemodel == null || Time.deltaTime <= 0f) return;

        bool grounded = blob.IsGrounded;
        float upspeed = blob.Velocity.y;

        // in the air, stretch with speed, on the ground, aim for normal
        float wanted = 1f;
        if (!grounded) wanted = Mathf.Min(1f + Mathf.Abs(upspeed) * stretchamount, maxstretch);

        // the moment you land, squash flat harder landings squash more
        if (grounded && !wasgrounded)
        {
            height = Mathf.Max(1f - fallspeed * landsquash, maxsquash);
            heightspeed = 0f;
        }

        // spring towards the wanted height, little so it wobbles
        heightspeed += (wanted - height) * springiness * Time.deltaTime;
        heightspeed -= heightspeed * wobble * Time.deltaTime;
        height += heightspeed * Time.deltaTime;

        //taller means thinner and flatter means wider
        float width = 1f / Mathf.Sqrt(Mathf.Max(height, 0.1f));
        Juicemodel.localScale = new Vector3(normalscale.x * width, normalscale.y * height, normalscale.z * width);

        if (!grounded) fallspeed = Mathf.Max(0f, -upspeed);
        wasgrounded = grounded;
    }
}
