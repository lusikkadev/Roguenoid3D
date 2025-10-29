using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    public static PlayerControls Instance { get; private set; }

    InputAction moveAction;
    InputAction rotateAction;
    InputAction fireAction;
    InputAction bumperLeftAction;
    InputAction bumperRightAction;
    InputAction resetAction;

    GameManager gameManager;

    Vector2 moveValue = Vector2.zero;
    float rotateValue = 0f;
    bool bumperLeftValue = false;
    bool bumperRightValue = false;

    public Vector2 Move => moveValue;
    public float Rotate => rotateValue;
    public bool FireThisFrame { get; private set; }
    public bool BumperLeft => bumperLeftValue;
    public bool BumperRight => bumperRightValue;
    public bool ResetThisFrame { get; private set; }

private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else
            Instance = this;

        gameManager = gameObject.GetComponent<GameManager>();
    }


    private void OnEnable()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rotateAction = InputSystem.actions.FindAction("Rotate");
        fireAction = InputSystem.actions.FindAction("Fire");
        bumperLeftAction = InputSystem.actions.FindAction("BumperLeft");
        bumperRightAction = InputSystem.actions.FindAction("BumperRight");
        resetAction = InputSystem.actions.FindAction("Reset");

        moveAction?.Enable();
        rotateAction?.Enable();
        fireAction?.Enable();
        bumperLeftAction?.Enable();
        bumperRightAction?.Enable();
        resetAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        rotateAction?.Disable();
        fireAction?.Disable();
        bumperLeftAction?.Disable();
        bumperRightAction?.Disable();
        resetAction.Disable();
    }

    private void Update()
    {   

        moveValue = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;

        if (rotateAction != null)
        {
            try
            {
                Vector2 r2 = rotateAction.ReadValue<Vector2>();
                rotateValue = r2.x;
            }
            catch
            {
                rotateValue = rotateAction.ReadValue<float>();
            }
        }
        else
        {
            rotateValue = 0f;
        }

        FireThisFrame = fireAction != null && fireAction.triggered;


        if (resetAction.triggered)
        {
            gameManager.ResetGame();
        }

        // bumperit ei käytössä
        if (bumperLeftAction != null)
        {
            try
            {
                float v = bumperLeftAction.ReadValue<float>();
                bumperLeftValue = v > 0.5f;
            }
            catch
            {
                bumperLeftValue = bumperLeftAction.triggered;
            }
        }
        else
        {
            bumperLeftValue = false;
        }

        if (bumperRightAction != null)
        {
            try
            {
                float v = bumperRightAction.ReadValue<float>();
                bumperRightValue = v > 0.5f;
            }
            catch
            {
                bumperRightValue = bumperRightAction.triggered;
            }
        }
        else
        {
            bumperRightValue = false;
        }
    }
}