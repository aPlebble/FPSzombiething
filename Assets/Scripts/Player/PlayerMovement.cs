using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    private float speed;
    public float walkSpeed;
    public float sprintSpeed;
    public float gravity = -9.81f;
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrainRate = 10f; // How fast stamina drains when sprinting
    public float staminaRegenRate = 5f; // How fast stamina regenerates
    public float staminaRegenDelay = 2f; // Delay before stamina regenerates after sprinting
    private float staminaRegenTimer;  // Timer tracking delay before regenerating stamina
    public float speedstat;
    public MovementState state;
    public enum MovementState
    {
        walking,
        sprinting,
        air
    }
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    bool isGrounded;
    public float jumpHeight = 3f;
    Vector3 velocity;

    [Header("Keybinds")]
    public KeyCode sprintKey = KeyCode.LeftShift;
    private void Start()
    {
        currentStamina = maxStamina;
        speedstat = (sprintSpeed + walkSpeed) / 2;
    }

    private void StateHandler()
    {
        // Sprinting mode
        if (isGrounded && Input.GetKey(sprintKey) && currentStamina > 0)
        {
            state = MovementState.sprinting;
            speed = sprintSpeed;
            currentStamina -= staminaDrainRate * Time.deltaTime;
            staminaRegenTimer = 0f; // Reset regen timer when sprinting
        }
        // Walking mode
        else if (isGrounded)
        {
            state = MovementState.walking;
            speed = walkSpeed;

            // Regenerate stamina if not sprinting
            if (currentStamina < maxStamina)
            {
                staminaRegenTimer += Time.deltaTime;
                if (staminaRegenTimer >= staminaRegenDelay)
                {
                    currentStamina += staminaRegenRate * Time.deltaTime;
                }
            }
        }
        // Air
        else
        {
            state = MovementState.air;
            speed = walkSpeed;
        }

        // Clamp stamina between 0 and maxStamina
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }

    void Update()
    {
        StateHandler();
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        controller.Move(move * speed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2 * gravity);
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}