using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public sealed class PlayerDash : MonoBehaviour
{
    [SerializeField] private TMP_Text dashText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private float dashSpeed = 10f;
    [SerializeField] private float duration = 0.28f;
    [SerializeField] private float cooldown = 3f;

    private Rigidbody body;
    private Vector3 direction = Vector3.forward;
    private Vector3 boostDirection;
    private float boostEndsAt;
    private float startingSpeed;
    private float boostAmount;
    private float readyAt;
    private bool dashQueued;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    public void OnMove(InputValue value)
    {
        Vector2 movement = value.Get<Vector2>();
        if (movement.sqrMagnitude > 0.01f)
            direction = new Vector3(movement.x, 0f, movement.y).normalized;
    }

    public void OnDash(InputValue value)
    {
        if (value.isPressed && !resultText.gameObject.activeSelf && Time.time >= readyAt)
            dashQueued = true;
    }

    private void FixedUpdate()
    {
        if (resultText.gameObject.activeSelf)
            return;

        if (dashQueued)
        {
            boostDirection = direction;
            startingSpeed = Vector3.Dot(body.linearVelocity, boostDirection);
            boostAmount = Mathf.Max(0f, dashSpeed - startingSpeed);
            body.AddForce(boostDirection * boostAmount, ForceMode.VelocityChange);
            boostEndsAt = Time.time + duration;
            readyAt = Time.time + cooldown;
            dashQueued = false;
        }

        if (boostAmount > 0f && Time.time >= boostEndsAt)
        {
            float speed = Vector3.Dot(body.linearVelocity, boostDirection);
            float remainingBoost = Mathf.Clamp(speed - Mathf.Max(0f, startingSpeed), 0f, boostAmount);
            body.AddForce(-boostDirection * remainingBoost, ForceMode.VelocityChange);
            boostAmount = 0f;
        }
    }

    private void Update()
    {
        if (resultText.gameObject.activeSelf)
        {
            dashText.gameObject.SetActive(false);
            return;
        }

        float remaining = readyAt - Time.time;
        dashText.text = remaining > 0f ? $"Dash: {remaining:0.0}s" : "Space: Dash Ready";
    }

    private void OnDestroy()
    {
        if (dashText != null)
            dashText.gameObject.SetActive(false);
    }
}
