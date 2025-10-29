using System;
using UnityEngine;
using UnityEngine.InputSystem;
[SelectionBase]
public class Paddle : MonoBehaviour
{
    public float speed = 5f;
    public float rotateSpeed = 20f;
    public float maxX;
    public float minX;

    public float bigPaddleScale = 1.5f;
    float normalPaddleWidth;
    float halfPaddleWidth;

    Vector3 initialPosition;
    Vector3 initialScale;

    public bool isRotating = false;
    Ball ball;
    Rigidbody rb;

    public GameObject leftBorder;
    public GameObject rightBorder;

    PowerupType currentPowerup = PowerupType.None;
    float timer = 0f;
    float powerupDuration = 5f;

    // Controls
    Vector2 moveInput;
    Vector2 rotateInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ball = FindFirstObjectByType<Ball>();
        initialPosition = transform.position;
        initialScale = transform.localScale;
        normalPaddleWidth = GetComponentInChildren<Renderer>().bounds.size.x;
        halfPaddleWidth = normalPaddleWidth / 2f;
        if (leftBorder == null || rightBorder == null)
        {
            leftBorder = GameObject.Find("BorderLeft");
            rightBorder = GameObject.Find("BorderRight");
        }
    }
    void Start()
    {
        //
    }

    //void OnMove(InputValue value)
    //{

    //    moveInput = value.Get<Vector2>();
    //}

    void FixedUpdate()
    {
        PlayerMovement();
        PlayerRotate();

        if (currentPowerup != PowerupType.None)
        {
            timer += Time.deltaTime;
            if (timer >= powerupDuration)
            {
                EndPowerUp(currentPowerup);
                currentPowerup = PowerupType.None;
                timer = 0f;
            }
        }
    }

    private void PlayerMovement()
    {
        minX = leftBorder.transform.position.x + halfPaddleWidth;
        maxX = rightBorder.transform.position.x - halfPaddleWidth;

        float input = 0f;
        if (PlayerControls.Instance != null)
            input = PlayerControls.Instance.Move.x;
        else if (moveInput != Vector2.zero)
            input = moveInput.x;
        else
            input = Input.GetAxisRaw("Horizontal");

        transform.position += input * speed * Time.deltaTime * Vector3.right;
        Vector3 newPosition = transform.position;
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        transform.position = newPosition;
    }

    private void PlayerRotate()
    {
        var launched = ball.launched;

        float rotate = 0f;
        if (PlayerControls.Instance != null)
        {
            rotate = PlayerControls.Instance.Rotate;
        }
        else
        {
            rotate = Input.GetAxisRaw("Mouse X");
        }

        if (rotate != 0f)
        {
            isRotating = true;
            transform.Rotate(Vector3.up, rotate * speed * Time.deltaTime * rotateSpeed, Space.Self);
        }
        else
        {
            isRotating = false;
        }
    }

    public void ResetPaddle()
    {
        var currentposition = transform.position;
        float time = 0f;
        while (time < 4f)
        {
            transform.position = Vector3.Lerp(currentposition, initialPosition, time);
            time += Time.deltaTime * 2f;
        }
        transform.position = initialPosition;
    }

    public void PowerUpActivated(PowerupType whichType)
    {
        print("Powerup activated: " + whichType);
        EndPowerUp(currentPowerup);
        StartPowerup(whichType);
        currentPowerup = whichType;
    }

    void StartPowerup(PowerupType whichType)
    {
        if (whichType == PowerupType.BigPaddle)
        {
            var scale = transform.localScale;
            scale.x = normalPaddleWidth * 1.5f;
            transform.localScale = scale;
            halfPaddleWidth = scale.x / 2f;
        }
        if (whichType == PowerupType.SmallPaddle)
        {
            var scale = transform.localScale;
            scale.x = halfPaddleWidth;
            transform.localScale = scale;
            halfPaddleWidth = scale.x / 2f;
        }
    }

    void EndPowerUp(PowerupType whichType)
    {
        transform.localScale = initialScale;
        halfPaddleWidth = normalPaddleWidth / 2f;
    }
}
