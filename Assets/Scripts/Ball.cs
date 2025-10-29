using System;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    // Stats
    public float currentSpeed;
    public float startSpeed = 10f;
    public float baseSpeed = 8f;
    public float minAngle = 15f;
    public int maxHitPoints = 10;
    public int hitPoints = 10;
    public int damageAmount = 1;
    public int matchMultiplier = 2;

    float tickTime = 1f;
    float timer = 0f;
    [SerializeField] float speedAddition = 0.5f;

    public Vector3 launchDir = Vector3.forward;
    Vector3 previousVelocity;
    public Transform startingPos;

    // Refs
    GameManager gameManager;
    AudioManager sfx;
    GameObject mainCamera;
    Rigidbody rb;
    ParticleSystem particleSystemFX;
    UIManager uiManager;
    public GameObject fxTrail;

    public bool launched = false;
    public bool fire;

    // Color
    public Color ballColor;
    public ColorID ballColorID;
    public Color[] possibleColors;
    public MatchChecker matchChecker;
    Renderer meshRenderer;

    // Paddle hit guard
    float lastPaddleHitTime = -10f;
    const float paddleHitCooldown = 0.1f;

    // Animations to be done
    Animator playerAnim;

    // --- Prevent duplicate enemy processing in the same physics step ---
    HashSet<EnemyUnit> enemiesHitThisFixed = new HashSet<EnemyUnit>();

    void Awake()
    {
        sfx = FindFirstObjectByType<AudioManager>();
        gameManager = FindFirstObjectByType<GameManager>();
        meshRenderer = GetComponentInChildren<Renderer>();
        uiManager = FindFirstObjectByType<UIManager>();
        rb = GetComponent<Rigidbody>();
        mainCamera = GameObject.Find("Main Camera");
        particleSystemFX = GetComponentInChildren<ParticleSystem>();
        transform.position = startingPos.position;
    }

    void Start()
    {
        PickBallColor();
    }

    void PickBallColor()
    {
        if (possibleColors != null && possibleColors.Length > 0)
        {
            int index = UnityEngine.Random.Range(0, possibleColors.Length);
            ballColor = possibleColors[index];
            ballColorID = (ColorID)index;

            if (meshRenderer != null && meshRenderer.material != null)
                meshRenderer.material.color = ballColor;
        }
    }

    private void FixedUpdate()
    {
        // clear processed enemies once per physics step
        enemiesHitThisFixed.Clear();

        if (rb != null)
            previousVelocity = rb.linearVelocity;
    }

    void Update()
    {
        bool fireInput = false;

        if (PlayerControls.Instance != null)
            fireInput = PlayerControls.Instance.FireThisFrame;
        else
            fireInput = Input.GetButtonDown("Fire1");

        if (!launched)
        {
            transform.position = startingPos.position;
        }

        if (fireInput && !launched)
        {
            launched = true;
   
            launchDir = startingPos.forward.normalized;
            rb.linearVelocity = launchDir * baseSpeed;
            ShowFxTrail();
        }

        if (launched)
        {
            timer += Time.deltaTime;

            while (timer > tickTime)
            {
                print("tick");
                baseSpeed += speedAddition;
                timer -= tickTime;
            }
        }

        currentSpeed = rb != null ? rb.linearVelocity.magnitude : 0f;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!launched)
        {
            return;
        }

        sfx.PlaySound("hitSound");
        mainCamera.GetComponent<CameraShake>().TriggerShake(0.1f, 0.2f);

        if (Time.time - lastPaddleHitTime > paddleHitCooldown)
        {
            lastPaddleHitTime = Time.time;
            CheckHitPoints();
        }


        if (collision.gameObject.TryGetComponent<EnemyUnit>(out EnemyUnit enemy) && launched)
        {

            if (!enemiesHitThisFixed.Add(enemy))
                return;

            matchChecker.CheckMatch(enemy, ballColorID);
            return;
        }

        // Handle paddle hit on enter and guard with a short cooldown to avoid double-decrements
        //if (collision.gameObject.CompareTag("Paddle"))
        //{
        //    if (Time.time - lastPaddleHitTime > paddleHitCooldown)
        //    {
        //        lastPaddleHitTime = Time.time;
        //        CheckHitPoints();
        //    }
        //}
    }

    private void CheckHitPoints()
    {
        if (hitPoints > 0)
        {
            hitPoints -= 1;
            uiManager.UpdateUI();
        }
        else
        {
            gameManager.BallLost();
        }
    }

    void OnCollisionExit(Collision collision)
    {

        Vector3 velocity = rb.linearVelocity;
        Vector3 planarVelocity = new Vector3(velocity.x, 0f, velocity.z);

        bool wasGoingForward = (previousVelocity.z > 0);
        bool wasGoingLeft = (previousVelocity.x < 0);

        if (collision.gameObject.CompareTag("Paddle")){
            return;
        }

        if (planarVelocity.sqrMagnitude < 0.0001f)
        {
            planarVelocity = new Vector3(startingPos.forward.x, 0f, startingPos.forward.z).normalized * baseSpeed;
        }

        float minAxisComponent = Mathf.Sin(minAngle * Mathf.Deg2Rad);

        Vector3 norm = planarVelocity.normalized;
        float nx = norm.x;
        float nz = norm.z;

        if (Mathf.Approximately(nx, 0f))
            nx = wasGoingLeft ? -minAxisComponent : minAxisComponent;
        if (Mathf.Approximately(nz, 0f))
            nx = nx == 0f ? minAxisComponent : nx;

        if (Mathf.Abs(nx) < minAxisComponent)
        {
            float xSign = Mathf.Sign(nx);
            if (xSign == 0f) xSign = wasGoingLeft ? -1f : 1f;
            nx = xSign * minAxisComponent;
            float zSign = Mathf.Sign(nz);
            if (zSign == 0f) zSign = wasGoingForward ? 1f : -1f;
            nz = zSign * Mathf.Sqrt(Mathf.Clamp01(1f - nx * nx));
        }

        if (Mathf.Abs(nz) < minAxisComponent)
        {
            float zSign = Mathf.Sign(nz);
            if (zSign == 0f) zSign = wasGoingForward ? 1f : -1f;
            nz = zSign * minAxisComponent;
            float xSign = Mathf.Sign(nx);
            if (xSign == 0f) xSign = wasGoingLeft ? -1f : 1f;
            nx = xSign * Mathf.Sqrt(Mathf.Clamp01(1f - nz * nz));
        }

        Vector3 adjustedPlanar = new Vector3(nx, 0f, nz).normalized * baseSpeed;

        rb.linearVelocity = new Vector3(adjustedPlanar.x, 0f, adjustedPlanar.z);
    }

    public void ResetBall()
    {
        launched = false;
        baseSpeed = startSpeed;
        if (rb != null) rb.linearVelocity = Vector3.zero;
        transform.position = startingPos.position;
        PickBallColor();
        hitPoints = maxHitPoints;
        HideFxTrail();
    }

    public void ShowFxTrail()
    {
        fxTrail.SetActive(true);
    }

    public void HideFxTrail()
    {
        fxTrail.SetActive(false);
    }
}