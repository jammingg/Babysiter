using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private InputActionReference playerMovement;
    [SerializeField] private InputActionReference point;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private Transform playerMesh;
    [SerializeField] private Animator animator;

    private const string SpeedParam = "Speed";

    private Vector3 targetPosition;

    private void OnEnable()
    {
        playerMovement.action.Enable();
        point.action.Enable();
    }

    private void OnDisable()
    {
        playerMovement.action.Disable();
        point.action.Disable();
    }
    private void Start()
    {
        targetPosition = transform.position;
    }

    private void Update()
    {
        if (playerMovement.action.WasPressedThisFrame())
        {
            Vector2 mousePosition = point.action.ReadValue<Vector2>();

            Ray ray = Camera.main.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
            {
                targetPosition = hit.point;
                targetPosition.y = transform.position.y;
            }
        }

        Rotate();
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        UpdateAnimation();
    }

    private void Rotate()
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        playerMesh.rotation = Quaternion.RotateTowards(
            playerMesh.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
    private void UpdateAnimation()
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        bool isMoving = direction.sqrMagnitude > 0.001f;

        animator.SetFloat(SpeedParam, isMoving ? moveSpeed : 0f, 0.1f, Time.deltaTime);
    }
}
