using System;
using System.Collections.Generic;
using SimCore.Core;
using SimCore.Interfaces;

namespace SimCore.Core
{
    public sealed class SimResetRegistry
    {
        private sealed class ResetEntry
        {
            public ISimResettable Target { get; }

            public int Order { get; }

            public long Sequence { get; }

            public ResetEntry(
                ISimResettable target,
                int order,
                long sequence)
            {
                Target = target;
                Order = order;
                Sequence = sequence;
            }
        }

        private readonly Dictionary<ISimResettable, ResetEntry> entries = 
            new Dictionary<ISimResettable, ResetEntry>();

        private long nextSequence;

        public int Count => entries.Count;

        public bool Register(ISimResettable target, int order)
        {
            if (!IsValidTarget(target))
                return false;

            if (entries.ContainsKey(target))
                return false;

            entries.Add(
                target,
                new ResetEntry(
                    target,
                    order,
                    nextSequence++
                )
            );

            return true;
        }

        public bool Unregister(ISimResettable target)
        {   
            if (ReferenceEquals(target, null))
                return false;
                
            return entries.Remove(target);
        }


            

        public void ResetAll(Action syncPhysics)
        {
            if (syncPhysics == null)
            {
                throw new ArgumentNullException(nameof(syncPhysics));
            }

            List<ResetEntry> snapshot = new List<ResetEntry>(entries.Values);

            snapshot.Sort(CompareEntries);

            bool physicsSynchronized = false;

            foreach (ResetEntry entry in snapshot)
            {
                if (!IsValidTarget(entry.Target))
                {
                    entries.Remove(entry.Target);
                    continue;
                }

                if (!entries.TryGetValue(
                    entry.Target, out ResetEntry currentEntry) ||
                    !ReferenceEquals(currentEntry, entry))
                {
                    continue;
                }

                if (!physicsSynchronized &&
                    entry.Order >= SimResetOrder.PhysicsSynchronization)
                {
                    syncPhysics();

                    physicsSynchronized = true;
                }

                try
                {
                    entry.Target.ResetSim();
                }
                catch (Exception exception)
                {
                    throw new InvalidOperationException(
                        $"Reset failed for " +
                        $"{entry.Target.GetType().Name}. " +
                        $"Reset order: {entry.Order}.",
                        exception
                    );
                }
            }

            if (!physicsSynchronized)
            {
                syncPhysics();
            }
        }

        public void Clear()
        {
            entries.Clear();
            
            nextSequence = 0;
        }

        private static int CompareEntries(ResetEntry first, ResetEntry second)
        {
            int orderComparison = first.Order.CompareTo(second.Order);

            if (orderComparison != 0)
                return orderComparison;

            return first.Sequence.CompareTo(second.Sequence);
        }

        private static bool IsValidTarget(ISimResettable target)
        {
            if (ReferenceEquals(target, null))
                return false;

            if (target is UnityEngine.Object unityObject)
                return unityObject != null;

            return true;
        }
    }
    
}

