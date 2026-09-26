using UnityEngine;

public class HazardMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector2 movementDirection = Vector2.right;
    [SerializeField] private float movementDistance = 2f;
    [SerializeField] private float movementSpeed = 1f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 0f;

    private Vector3 startingPosition;

    private void Start()
    {
        startingPosition = transform.position;
        movementDirection.Normalize();
    }

    private void Update()
    {
        float movement =
            Mathf.Sin(Time.time * movementSpeed) * movementDistance;

        transform.position =
            startingPosition +
            (Vector3)(movementDirection * movement);

        transform.Rotate(
            0f,
            0f,
            rotationSpeed * Time.deltaTime
        );
    }
}