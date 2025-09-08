using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dreamteck.Forever;
using com.indibid.runner.Events;

namespace com.indibid.runner.Core
{
    public class CameraController : MonoBehaviour
    {
        public LaneRunner m_LaneRunner;  // Reference to the player
        Transform trs;
        public float cameraDistance = 10f;  // Distance of the camera behind the player
        public float cameraHeight = 5f;  // Height of the camera above the player
        public float cameraAngle = 10f;  // Angle of the camera looking down
        public float followSpeed = 5f;  // Speed of the camera follow
        public float rotationLerpSpeed = 2f;  // Speed of rotation smoothing
        public bool shouldNotFollowVertically = false;
        private float defaultPlayerHeight;
        private Quaternion rotationSmooth = Quaternion.identity;
        // StateManager m_playerStateManager;

        private float fixedYPosition; // Store the fixed Y position

        void Awake()
        {
            trs = transform;
        }

        void OnEnable()
        {
            FloatingOrigin.onOriginOffset += OnOriginReset;  // Subscribe to the origin reset event
            GSEventHandler.RegisterEvent<LaneRunner>(GameEvents.k_OnCharacterReady, OnCharacterReady);
        }

        private void OnCharacterReady(LaneRunner runner)
        {
            m_LaneRunner = runner;
            trs = transform;
            defaultPlayerHeight = m_LaneRunner.transform.position.y;  // Store the default height of the player at the start
                                                                      // m_playerStateManager = m_LaneRunner.GetComponent<StateManager>();
        }

        void OnDisable()
        {
            FloatingOrigin.onOriginOffset -= OnOriginReset;  // Unsubscribe from the origin reset event
        }

        private void FixedUpdate()
        {
            if (m_LaneRunner == null) return;

            RunLogic();
        }

        private void RunLogic()
        {
            Vector3 desiredPosition;
            if (shouldNotFollowVertically)
            {
                // Capture the fixed Y position only once when shouldNotFollowVertically is first set to true
                if (fixedYPosition == 0f)
                {
                    fixedYPosition = trs.position.y;
                }

                // Maintain the fixed Y position while following the player horizontally
                desiredPosition = new Vector3(m_LaneRunner.transform.position.x, fixedYPosition, m_LaneRunner.transform.position.z - cameraDistance);
            }
            else
            {
                // Reset the Y position and follow the player normally
                fixedYPosition = 0f;
                desiredPosition = m_LaneRunner.transform.position - m_LaneRunner.transform.forward * cameraDistance;
                desiredPosition += Vector3.up * cameraHeight;
            }

            // Smoothly move the camera to the desired position
            trs.position = Vector3.Lerp(trs.position, desiredPosition, followSpeed * Time.deltaTime);

            // Smoothly rotate the camera to align with the player's movement and maintain the camera angle
            rotationSmooth = Quaternion.Slerp(rotationSmooth, m_LaneRunner.transform.rotation, rotationLerpSpeed * Time.deltaTime);
            trs.rotation = rotationSmooth * Quaternion.AngleAxis(cameraAngle, Vector3.right);
        }

        private void OnOriginReset(Vector3 delta)
        {
            // Instantly update the camera's position when the origin is reset
            trs.position -= delta;
        }
    }
}
