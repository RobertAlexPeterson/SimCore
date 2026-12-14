using System;
using UnityEngine;
using SimCore.Interfaces;

namespace SimCore.Core
{
    [DisallowMultipleComponent]
    public class SimClock : MonoBehaviour, ISimResettable
    {
        private SimManager simManager;

        private float prevFixedDeltaTime;
        private float prevTimeScale;
        private SimulationMode prevSimMode;

        private int lastDecisionStep = -1;

        public bool IsInitialized { get; private set; }

        public bool IsStepping { get; private set; }  // Is physics step currently being processed

        public int CurrentStep { get; private set; }

        public float PhysicsTimeStep { get; private set; }

        public int DecisionIntervalSteps { get; private set; }

        public int MaxEpisodeSteps { get; private set; }

        public float SimSpeed { get; private set; }

        public double ElapsedSimTime => CurrentStep * (double)PhysicsTimeStep;

        public event Action<int> OnPhysicsStep;
        public event Action<int> OnDecisionRequired;


        public bool Initialize(SimManager manager, SimSettings settings)
        {
            if (IsInitialized)
                return false;

            if (manager == null || settings == null)
            {
                Debug.LogError(
                    "Clock initialization requires a manager" +
                    "and simulation settings.",
                    this
                );

                return false;
            }

            if (settings.PhysicsStepsPerSecond < 1 ||
                settings.DecisionIntervalSteps < 1 ||
                settings.MaxEpisodeSteps < 1 ||
                settings.SimSpeed < 0.1f ||
                settings.SimSpeed > 10f ||
                float.IsNaN(settings.SimSpeed))
            {
                Debug.LogError("Invalid simulation timing configuration.", this);

                return false;
            }

            simManager = manager;

            PhysicsTimeStep = settings.PhysicsTimeStep;

            DecisionIntervalSteps = settings.DecisionIntervalSteps;

            MaxEpisodeSteps = settings.MaxEpisodeSteps;

            SimSpeed = settings.SimSpeed;

            prevFixedDeltaTime = Time.fixedDeltaTime;
            prevTimeScale = Time.timeScale;
            prevSimMode = Physics.simulationMode;

            Time.fixedDeltaTime = PhysicsTimeStep;

            Time.timeScale = SimSpeed;
            Physics.simulationMode = SimulationMode.Script;

            CurrentStep = 0;
            lastDecisionStep = -1;

            IsInitialized = true;

            simManager.RegisterResettable(this, SimResetOrder.Clock);

            Debug.Log(
                $"Simulation clock initialized. " +
                $"Physics: {settings.PhysicsStepsPerSecond} Hz, " +
                $"Decision interval: {DecisionIntervalSteps}, " +
                $"Speed: {SimSpeed}x",
                this
                );

            return true;
        }

        private void FixedUpdate()
        {
            if (!IsInitialized ||
                IsStepping ||
                simManager == null ||
                !simManager.isActiveAndEnabled ||
                simManager.CurrentState != SimState.Running)
            {
                return;
            }

            IsStepping = true;

            try
            {
                AdvanceStep();
            }
            catch (Exception exception)
            {
                simManager.ReportFault(exception);
            }
            finally
            {
                IsStepping = false;
            }

            if (simManager.CurrentState == SimState.Running &&
                CurrentStep >= MaxEpisodeSteps)
            {
                simManager.CompleteSim();
            }
            
        }

        private void AdvanceStep()
        {

            if (CurrentStep % DecisionIntervalSteps == 0 &&
                lastDecisionStep != CurrentStep)
            {
                lastDecisionStep = CurrentStep;

                OnDecisionRequired?.Invoke(CurrentStep);
            }

            Physics.Simulate(PhysicsTimeStep);

            CurrentStep++;

            OnPhysicsStep?.Invoke(CurrentStep);
        }

        public void SetSimSpeed(float speed)
        {
            if (!IsInitialized)
                return;

            if (float.IsNaN(speed) ||
                float.IsInfinity(speed))
            {
                Debug.LogWarning("Simulation speed must be finite.", this);

                return;
            }

            SimSpeed = Mathf.Clamp(speed, 0.1f, 10f);

            Time.timeScale = SimSpeed;
        }

        public void ResetSim()
        {
            CurrentStep = 0;
            lastDecisionStep = -1;
        }

        private void OnDestroy()
        {
            if (!IsInitialized)
                return;

            if (simManager != null)
                simManager.UnregisterResettable(this);

            Time.fixedDeltaTime = prevFixedDeltaTime;
            Time.timeScale = prevTimeScale;
            Physics.simulationMode = prevSimMode;

            OnPhysicsStep = null;
            OnDecisionRequired = null;

            IsInitialized = false;
        }
    }
}

