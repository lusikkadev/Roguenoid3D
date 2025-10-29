using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    private Transform camTransform;
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0.7f;
    private float dampingSpeed = 1.0f;
    Vector3 initialPosition;
    public Transform startingPosition;
    Transform playerBall;

    private Coroutine zoomCoroutine;
    private float zoomDuration = 0.5f;

    private void Awake()
    {
        if (camTransform == null)
        {
            camTransform = GetComponent(typeof(Transform)) as Transform;
        }
    }

    private void OnEnable()
    {
        initialPosition = camTransform.localPosition;
    }

    void Update()
    {
        if (shakeDuration > 0)
        {
            camTransform.localPosition = initialPosition + Random.insideUnitSphere * shakeMagnitude;
            shakeDuration -= Time.deltaTime * dampingSpeed;
        }
        else
        {
            shakeDuration = 0f;
            camTransform.localPosition = initialPosition;
        }
    }

    public void TriggerShake(float duration, float magnitude)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
    }

    public void ZoomAtPlayer()
    {
        playerBall = GameObject.FindGameObjectWithTag("Player").transform;
        Vector3 targetPos = new Vector3(playerBall.position.x, playerBall.position.y, transform.position.z);
        StartSmoothZoom(2f, targetPos);
    }

    public void ResetZoom()
    {
        StartSmoothZoom(5f, startingPosition.position);
    }

    private void StartSmoothZoom(float targetSize, Vector3 targetPosition)
    {
        if (zoomCoroutine != null)
            StopCoroutine(zoomCoroutine);
        zoomCoroutine = StartCoroutine(SmoothZoom(targetSize, targetPosition));
    }

    private IEnumerator SmoothZoom(float targetFOV, Vector3 targetPosition)
    {
        Camera cam = Camera.main;
        float startFOV = cam.fieldOfView;
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < zoomDuration)
        {
            cam.fieldOfView = Mathf.Lerp(startFOV, targetFOV, elapsed / zoomDuration);
            transform.position = Vector3.Lerp(startPos, targetPosition, elapsed / zoomDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        cam.fieldOfView = targetFOV;
        transform.position = targetPosition;
    }
}
