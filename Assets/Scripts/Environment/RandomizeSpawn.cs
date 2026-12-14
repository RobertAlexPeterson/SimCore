using UnityEngine;
using SimCore.Core;
using SimCore.Interfaces;

namespace SimCore.Environment
{
    [DisallowMultipleComponent]
    public class RandomizedSpawn : MonoBehaviour, ISimResettable
    {
        [SerializeField] private SimManager simManager;

        [Header("Spawn Bounds")]

        [SerializeField] private Vector2 xRange = new Vector2(-5f, 5f);

        [SerializeField] private Vector2 zRange = new Vector2(-5f, 5f);

        [SerializeField] private bool randomizeRotation = true;

        [SerializeField] private bool logSpawn = true;
        
        private Rigidbody body;

        private float initialHeight;

        private Quaternion initialRotation;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();

            initialHeight = transform.position.y;

            initialRotation = transform.rotation;
        }

        private void OnEnable()
        {
            if (simManager == null)
            {
                Debug.LogError("SimManager reference is missing.", this);

                return;
            }

            simManager.RegisterResettable(this, SimResetOrder.Environment);
        }

        private void OnDisable()
        {
            if (simManager != null)            
                simManager.UnregisterResettable(this);            
        }

        public void ResetSim()
        {
            SimRandom random = simManager.Random;

            float x = random.Range(
                Mathf.Min(xRange.x, xRange.y),
                Mathf.Max(xRange.x, xRange.y)
            );

            float z = random.Range(
                Mathf.Min(zRange.x, zRange.y),
                Mathf.Max(zRange.x, zRange.y)
            );

            Vector3 spawnPosition = new Vector3(x, initialHeight, z);

            Quaternion spawnRotation = initialRotation;

            if (randomizeRotation)
            {
                float yaw = random.Range(0f, 360f);

                spawnRotation = Quaternion.AngleAxis(yaw, Vector3.up) * initialRotation;
            }

            // Update the visible Transform pose
            transform.SetPositionAndRotation(spawnPosition, spawnRotation);

            // Update the physical Rigidbody pose, if present
            if (body != null)
            {
                body.position = spawnPosition;
                body.rotation = spawnRotation;
            }

            if (logSpawn)
            {
                Debug.Log(
                    $"{name} spawned at " +
                    $"({x:F3}, {initialHeight:F3}, {z:F3}). " +
                    $"Seed: {random.CurrentSeed}",
                    this
                );
            }
        }

        private void OnDrawGizmosSelected()
        {
            float centerX = (xRange.x + xRange.y) * 0.5f;
            float centerZ = (zRange.x + zRange.y) * 0.5f;

            Vector3 center = new Vector3(
                centerX,
                transform.position.y,
                centerZ
            );

            Vector3 size = new Vector3(
                Mathf.Abs(xRange.y - xRange.x),
                0.05f,
                Mathf.Abs(zRange.y - zRange.x)
            );

            Gizmos.color = Color.cyan;

            Gizmos.DrawWireCube(center, size);
        }
    }
}

