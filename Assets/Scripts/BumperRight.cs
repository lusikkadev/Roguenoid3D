using UnityEngine;


public class BumperRight : MonoBehaviour
{
    public bool opening = false;
    [Range(0, 1)] public float howOpen = 0;
    public float speed = 15; // how many percent opening / second
    public float maxRotation = 90f;

    Quaternion initialLocalRot;
    Quaternion targetLocalRot;
    Rigidbody rb;

    // Hit impulse
    public float hitImpulse = 2f;

    void Awake()
    {
        initialLocalRot = transform.localRotation;

        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogWarning($"{name}: no Rigidbody found on bumper — adding one (isKinematic=true).");
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void Open()
    {
        opening = true;
    }
    public void Close()
    {
        opening = false;
    }
    void Update()
    {
        bool inputOpen = false;
        if (PlayerControls.Instance != null)
            inputOpen = PlayerControls.Instance.BumperRight;
        else
            inputOpen = Input.GetKey(KeyCode.Space);

        if (inputOpen)
            Open();
        else
            Close();

        howOpen += Time.deltaTime * speed * (opening ? 1 : -1);
        howOpen = Mathf.Clamp01(howOpen);
        var rot = Quaternion.AngleAxis(howOpen * maxRotation, Vector3.up);
        targetLocalRot = Quaternion.AngleAxis(howOpen * maxRotation, Vector3.up) * initialLocalRot;
    }

    void FixedUpdate()
    {
        Quaternion worldTarget = (transform.parent != null) ? transform.parent.rotation * targetLocalRot : targetLocalRot;
        rb.MoveRotation(worldTarget);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody otherRb = collision.rigidbody;
        if (otherRb != null && otherRb.gameObject.CompareTag("Player"))
        {
            ContactPoint contact = collision.GetContact(0);
            Vector3 impulseDir = contact.point - transform.position;
            impulseDir.y = 0f;
            if (impulseDir.sqrMagnitude < 0.001f)
                impulseDir = transform.forward;
            impulseDir = impulseDir.normalized;
            otherRb.AddForce(impulseDir * hitImpulse, ForceMode.Impulse);
        }
    }

}