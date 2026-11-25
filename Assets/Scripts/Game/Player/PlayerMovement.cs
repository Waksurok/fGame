using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    [Header("Road Tiles")]
    [SerializeField] private Tilemap roadTilemap;
    [SerializeField] private Tilemap WaterTilemap;
    [SerializeField] private float roadSpeedMultiplier = 1.5f;
    [SerializeField] private float waterSpeedMultiplier = 0.5f;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction sprintAction;
    private Vector2 moveInput;
    private bool canMove = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddBinding("<Gamepad>/rightStick");

        sprintAction = new InputAction("Sprint", InputActionType.Button);
        sprintAction.AddBinding("<Keyboard>/leftShift");
        sprintAction.AddBinding("<Gamepad>/leftStickPress");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        sprintAction.Enable();
    }
    private void OnDisable()
    {
        moveAction.Disable();
        sprintAction.Disable();
    }

    private void Update()
    {
        moveInput = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        if (!canMove && moveAction.enabled) moveAction.Disable();
        if (canMove && !moveAction.enabled) moveAction.Enable();
    }

    private void FixedUpdate()
    {
        float baseSpeed = sprintAction.IsPressed() ? sprintSpeed : moveSpeed;

        rb.linearVelocity = moveInput * baseSpeed * GetSurfaceMultiplier();
    }

    private float GetSurfaceMultiplier()
    {
        if (!(roadTilemap == null) && !(WaterTilemap == null))
        {
            Vector3Int cell = roadTilemap.WorldToCell(transform.position);

            if (roadTilemap.HasTile(cell)) return roadSpeedMultiplier;
            else if (WaterTilemap.HasTile(cell)) return waterSpeedMultiplier;
            else return 1f;
        }
        else
        {
            return 1f;
        }

    }
    public void ChangeMoveAble(bool canMove)
    {
        this.canMove = canMove;
    }
    public bool GetMoveAble()
    {
        return canMove;
    }
}