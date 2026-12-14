using System;

namespace SimCore.Core
{
    public sealed class SimRandom
    {
        private Random random;

        public int BaseSeed { get; }

        public int CurrentSeed{ get; private set; }

        public int CurrentEpisode { get; private set; }

        public SimRandom(int baseSeed)
        {
            BaseSeed = baseSeed;

            BeginEpisode(1);
        }

        public void BeginEpisode(int episodeNumber)
        {
            if (episodeNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(episodeNumber));

            CurrentEpisode = episodeNumber;

            CurrentSeed = unchecked(BaseSeed + episodeNumber - 1);

            random = new Random(CurrentSeed);
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            return random.Next(minInclusive, maxExclusive);
        }

        public float Range(float minInclusive, float maxInclusive)
        {
            if (float.IsNaN(minInclusive) ||
                float.IsNaN(maxInclusive) ||
                float.IsInfinity(minInclusive) ||
                float.IsInfinity(minInclusive) ||
                minInclusive > maxInclusive)
            {
                throw new ArgumentException("Invalid floating-point random range.");
            }

            double sample = random.NextDouble();

            return (float)(
                minInclusive +
                ((double)maxInclusive - minInclusive) *
                sample
            );
        }

        public double NextDouble()
        {
            return random.NextDouble();
        }
            
    }    
}
