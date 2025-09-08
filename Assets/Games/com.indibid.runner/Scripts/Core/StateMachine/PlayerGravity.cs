using Dreamteck.Forever;
using UnityEngine;

public class PlayerGravity : MonoBehaviour
{
    public LaneRunner laneRunner; // Reference to the LaneRunner component
    public float gravity = 9.8f; // Gravity acceleration (meters per second squared)
    public float terminalVelocity = -20f; // Maximum falling speed
    public float groundThreshold = 0.05f; // How close the player needs to be to the ground before stopping the fall

    private Vector3 velocity; // Player velocity
    private bool isGrounded; // Whether the player is grounded
    private float initialYOffset; // Stored initial Y offset value

    void Start()
    {
        // Store the initial Y offset value from LaneRunner
        initialYOffset = laneRunner.motion.offset.y;
    }

    void Update()
    {
        // Check if the player is close enough to the "ground" based on initial Y offset
        if (laneRunner.motion.offset.y <= initialYOffset + groundThreshold)
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }

        // If the player is grounded, reset the downward velocity and lock the Y offset to initialYOffset
        if (isGrounded)
        {
            velocity.y = 0;
            laneRunner.motion.offset = new Vector2(
                laneRunner.motion.offset.x,
                initialYOffset // Keep the player at the initial Y offset (ground level)
            );
        }
        else
        {
            // Apply gravity if the player is not grounded
            velocity.y -= gravity * Time.deltaTime;

            // Limit the downward velocity to terminal velocity
            if (velocity.y < terminalVelocity)
            {
                velocity.y = terminalVelocity;
            }

            // Update the Y offset according to gravity
            laneRunner.motion.offset = new Vector2(
                laneRunner.motion.offset.x,
                laneRunner.motion.offset.y + velocity.y * Time.deltaTime
            );
        }
    }
}
