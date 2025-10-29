using UnityEngine;

public enum PowerupType
{
    None,
    BigPaddle,
    MultiBall,
    ExtraLife,
    SmallPaddle,
}

public class Powerup : MonoBehaviour
{

    public PowerupType whichType;
    public float fallSpeed = 3f;


    private void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * fallSpeed;
        Destroy(gameObject, 8f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var manager = FindFirstObjectByType<GameManager>();
        manager.PowerUpActivated(whichType);
        Destroy(gameObject);
    }

}
