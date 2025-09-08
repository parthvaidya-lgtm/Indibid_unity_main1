using UnityEngine;
namespace com.indibid.runner
{
    public class CoinAnimator : MonoBehaviour
    {
        [SerializeField] private int m_PlayerHeightOffset = 1;
        public AnimationCurve movementCurve;  // Animation curve for movement
        public float movementDuration = 3.0f; // Duration of the movement

        private Vector3 startPosition;
        private Transform targetPosition;
        private float movementSpeed;
        private bool isMoving = false;
        private float elapsedTime = 0f;

        void Update()
        {
            if (isMoving)
            {
                MoveTowardsTarget();
            }
        }

        // Method to initiate the movement
        public void StartMoving(Transform target, float speed)
        {
            if (isMoving)
            {
                return;
            }
            startPosition = transform.position;
            targetPosition = target;
            movementSpeed = speed;
            isMoving = true;
            elapsedTime = 0f;
        }

        // Method that handles the actual movement
        private void MoveTowardsTarget()
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / (movementDuration / movementSpeed);
            float curveValue = movementCurve.Evaluate(t);
            transform.position = Vector3.Lerp(startPosition, new Vector3(targetPosition.position.x, targetPosition.position.y + m_PlayerHeightOffset, targetPosition.position.z), curveValue);
            // Stop moving when reaching the target position
            if (t >= 1f)
            {
                isMoving = false;
                Destroy(gameObject);
            }
        }
    }
}
