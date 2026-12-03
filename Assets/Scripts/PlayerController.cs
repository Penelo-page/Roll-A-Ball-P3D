using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private TMP_Text winText;
    [SerializeField] private GameObject enemy;

    private Rigidbody body;
    private Vector2 movement;
    private int count;

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winText.gameObject.SetActive(false);
    }

    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        body.AddForce(new Vector3(movement.x, 0f, movement.y) * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PickUp"))
            return;

        other.gameObject.SetActive(false);
        count++;
        SetCountText();
    }

    private void SetCountText()
    {
        countText.text = "Count: " + count;
        if (count >= 12)
        {
            winText.gameObject.SetActive(true);
            Destroy(enemy);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("Enemy") || count >= 12)
            return;

        Destroy(gameObject);
        winText.gameObject.SetActive(true);
        winText.text = "You Lose!";
    }
}
