using UnityEngine;
using SimCore.Core;
using SimCore.Interfaces;

namespace SimCore.Environment
{
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class ResettableRigidbody : MonoBehaviour, ISimResettable
    {
        [SerializeField] private SimManager simManager;

        [SerializeField] private bool logResets = false;

        private Rigidbody body;

        private Vector3 initialPosition;

        private Quaternion initialRotation;

        private Vector3 initialLinearVelocity;

        private Vector3 initialAngularVelocity;

        private bool initialSleepingState;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();

            CaptureInitialState();
        }

        private void OnEnable()
        {
            if (simManager == null)
            {
                Debug.LogError("SimManager reference is missing.", this);

                return;
            }
            
            simManager.RegisterResettable(this, SimResetOrder.PhysicalState);
        }

        private void OnDisable()
        {
            if (simManager != null)
                simManager.UnregisterResettable(this);
        }

        public void CaptureInitialState()
        {
            initialPosition = body.position;

            initialRotation = body.rotation;

            initialLinearVelocity = body.linearVelocity;

            initialAngularVelocity = body.angularVelocity;

            initialSleepingState = body.IsSleeping();
        }

        public void ResetSim()
        {
            // Restore the visible transform pose
            transform.SetPositionAndRotation(initialPosition, initialRotation);

            // Restore the physical Rigidbody pose
            body.position = initialPosition;
            body.rotation = initialRotation;

            // Restore dynamic physical state
            if (!body.isKinematic)
            {
                body.linearVelocity = initialLinearVelocity;

                body.angularVelocity = initialAngularVelocity;

                if (initialSleepingState)
                    body.Sleep();                
                else
                    body.WakeUp();                
            }
            
            if (logResets)
                Debug.Log($"{name} physical state restored.", this);

            Debug.Log(
                $"Initial position: {initialPosition}\n" +
                $"Rigidbody position: {body.position}\n" +
                $"Transform position: {transform.position}\n" +
                $"Linear velocity: {body.linearVelocity}\n" +
                $"Angular velocity: {body.angularVelocity}",
                this
            );
        }        
    }
}


