using System;
using System.Security.Cryptography;
using UnityEngine;

namespace SlotMachineGame
{
    public sealed class SlotRng : IDisposable
    {
        private readonly byte[] buffer = new byte[4];
        private readonly RandomNumberGenerator generator;

        public SlotRng()
        {
            generator = RandomNumberGenerator.Create();
        }

        public int Next(int exclusiveMax)
        {
            if (exclusiveMax <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax), "Max must be greater than zero.");
            }

            uint max = (uint)exclusiveMax;
            ulong range = (ulong)uint.MaxValue + 1UL;
            ulong limit = range - (range % max);
            uint value;

            do
            {
                value = NextUInt32();
            }
            while ((ulong)value >= limit);

            return (int)(value % max);
        }

        public float Range(float minInclusive, float maxInclusive)
        {
            if (maxInclusive <= minInclusive)
            {
                return minInclusive;
            }

            const float divisor = uint.MaxValue;
            return minInclusive + (NextUInt32() / divisor) * (maxInclusive - minInclusive);
        }

        public void Dispose()
        {
            generator.Dispose();
        }

        private uint NextUInt32()
        {
            try
            {
                generator.GetBytes(buffer);
                return BitConverter.ToUInt32(buffer, 0);
            }
            catch (Exception exception) when (exception is CryptographicException || exception is NotSupportedException)
            {
                // WebGL platforms can vary by Unity version. Keep the game playable if the crypto provider is unavailable.
                return unchecked((uint)UnityEngine.Random.Range(int.MinValue, int.MaxValue));
            }
        }
    }
}
