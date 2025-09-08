using Cinemachine;
using UnityEngine;
namespace com.indibid.runner.Core
{
    public class CinemachineEngine : MonoBehaviour
    {
        public CinemachineVirtualCamera initialCamera;
        public CinemachineVirtualCamera defaultCamera;

        void Start()
        {
            // Set the initial camera with a higher priority
            initialCamera.Priority = 11;
            defaultCamera.Priority = 10;

            // Optionally, switch to default view after some time or an event
            Invoke("SwitchToDefaultView", 5); // Switch after 5 seconds
        }

        void SwitchToDefaultView()
        {
            initialCamera.Priority = 10;
            defaultCamera.Priority = 11; // This makes the default camera take over
        }
    }
}
