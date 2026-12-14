using System;
using UnityEngine;
using SimCore.Interfaces;


namespace SimCore.Core
{
    [RequireComponent(typeof(SimClock))]
    [DisallowMultipleComponent]
    public class SimManager : MonoBehaviour
    {
        [SerializeField] private SimSettings settings;

        // Store resettable objects in a HashSet to avoid duplicates
        private readonly SimResetRegistry resetRegistry = new SimResetRegistry();

        private bool isChangingState;

        public SimState CurrentState { get; private set; } 
            = SimState.Initializing;

        public SimSettings Settings => settings;

        public SimClock Clock { get; private set; }

        public SimRandom Random { get; private set; }

        public int CurrentEpisode { get; private set; }

        public int RegisteredResettableCount =>
            resetRegistry.Count;

        public event Action<SimState, SimState> OnStateChanged;


        private void Awake()
        {
            if (settings == null)
            {
                Debug.LogError("SimSettings has not been assigned.", this);

                TransitionTo(SimState.Faulted);

                enabled = false;
                return;
            }

            Random = new SimRandom(settings.RandomSeed);

            Clock = GetComponent<SimClock>();

            if (Clock == null || !Clock.Initialize(this, settings))           
            { 
                Debug.LogError("SimClock initialization failed.", this);

                TransitionTo(SimState.Faulted);

                enabled = false;
                return;
            }   

            CurrentEpisode = 0;
        }

        private void Start()
        {
            if (CurrentState != SimState.Initializing)
                return;

            PrepareNextEpisode();

            if (CurrentState == SimState.Ready)
                Debug.Log("SimCore initialized successfully.", this);
        }

        public void StartSim()
        {
            if (!CanChangeLifecycle())
                return;

            if (CurrentState != SimState.Ready)
            {
                Debug.LogWarning("Simulation can only start from Ready state.", this);
                return;
            }

            CurrentEpisode++;

            TransitionTo(SimState.Running);

            Debug.Log(
                $"Episode {CurrentEpisode} started." +
                $"Seed: {Random.CurrentSeed}",
                this);
        }

        public void PauseSim()
        {
            if (!CanChangeLifecycle())
                return;

            if (CurrentState != SimState.Running)
            {
                Debug.LogWarning("Only a running simulation can be paused.", this);

                return;
            }

            TransitionTo(SimState.Paused);
        }


        public void ResumeSim()
        {
            if (!CanChangeLifecycle())
                return;

            if (CurrentState != SimState.Paused)
            {
                Debug.LogWarning("Only a paused simulation can be resumed", this);

                return;
            }

            TransitionTo(SimState.Running);
        }


        public void CompleteSim()
        {
            if (!CanChangeLifecycle())
                return;

            if (CurrentState != SimState.Running)
            {
                Debug.LogWarning("Only a running sim can be completed.", this);

                return;
            }

            TransitionTo(SimState.Completed);

            Debug.Log(
                $"Episode {CurrentEpisode} completed." +
                $"Steps: {Clock.CurrentStep}, " +
                $"Simulation time: " +
                $"{Clock.ElapsedSimTime:F3}s",
                this
            );
        }


        public void ResetSim()
        {
            if (!CanChangeLifecycle())
                return;
                
            if (CurrentState == SimState.Initializing ||
                CurrentState == SimState.Resetting)
            {
                Debug.LogWarning(
                    "Simulation cannot be reset " +
                    "in its current state.", 
                    this);

                return;
            }

            if (Clock == null ||
                !Clock.IsInitialized ||
                Random == null)
            {
                Debug.LogError(
                    "Simulation initialization is incomplete. " +
                    "Correct the configuration and restart.", 
                    this);

                return;
            }

            PrepareNextEpisode();
        }

        
        private void PrepareNextEpisode()
        {
            TransitionTo(SimState.Resetting);

            try
            {
                int nextEpisode = CurrentEpisode + 1;

                Random.BeginEpisode(nextEpisode);

                resetRegistry.ResetAll(Physics.SyncTransforms);

                TransitionTo(SimState.Ready);

                Debug.Log(
                    $"Prepared episode {nextEpisode}. " +
                    $"Seed: {Random.CurrentSeed}. " +
                    $"Registered objects: " +
                    $"{RegisteredResettableCount}",
                    this
                );
            }
            catch (Exception exception)
            {
                ReportFault(exception);
            }
        }


        public void RegisterResettable(ISimResettable resettable, 
            int order = SimResetOrder.PhysicalState)
        {
            resetRegistry.Register(
                resettable,
                order
            );            
        }

        public void UnregisterResettable(ISimResettable resettable)
        {
            resetRegistry.Unregister(resettable);
        }

        private bool CanChangeLifecycle()
        {
            if (!isActiveAndEnabled)
                return false;

            if (isChangingState || (Clock != null && Clock.IsStepping))
            {
                Debug.LogWarning(
                    "Lifecycle changes are not allowed " +
                    "during a physics step or state notification.",
                    this
                );
                
                return false;
            }

            return true;
        }


        internal void ReportFault(Exception exception)
        {
            Debug.LogException(exception, this);

            if (CurrentState != SimState.Faulted)
                TransitionTo(SimState.Faulted);
        }


        private void TransitionTo(SimState newState)
        {
            SimState prevState = CurrentState;

            if (!IsTransitionAllowed(prevState, newState))
            {
                Debug.LogWarning(
                    $"Invalid simulation transition: " +
                    $"{prevState}->{newState}",
                    this
                );

                return;
            }

            CurrentState = newState;

            isChangingState = true;

            try
            {
                NotifyStateChanged(prevState, newState);
            }
            finally
            {
                isChangingState = false;
            }

            Debug.Log(
                $"Simulation state: " +
                $"{prevState} -> {newState}",
                this
            );
        }


        private void NotifyStateChanged(SimState prevState, SimState newState)
        {
            if (OnStateChanged == null)
                return;

                foreach (Delegate subscriber in OnStateChanged.GetInvocationList())
            {
                try
                {
                    var handler = (Action<SimState, SimState>)subscriber;

                    handler(prevState, newState);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception, this);
                }
            }
        }


        private bool IsTransitionAllowed(SimState current, SimState next)
        {
            if (next == SimState.Faulted)
                return current != SimState.Faulted;

            switch (current)
            {
                case SimState.Initializing:
                    return next == SimState.Resetting;

                case SimState.Ready:
                    return next == SimState.Running ||
                        next == SimState.Resetting;

                case SimState.Running:
                    return next == SimState.Paused ||
                        next == SimState.Completed ||
                        next == SimState.Resetting;

                case SimState.Paused:
                    return next == SimState.Running ||
                        next == SimState.Resetting;

                case SimState.Completed:
                    return next == SimState.Resetting;

                case SimState.Resetting:
                    return next == SimState.Ready;

                case SimState.Faulted:
                    return next == SimState.Resetting;

                default:
                    return false;
            }
        }

        private void OnDestroy()
        {
            OnStateChanged = null;
            
            resetRegistry.Clear();
        }
    }

}