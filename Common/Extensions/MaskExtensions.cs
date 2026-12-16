using System;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Rogue.Helpers
{
    public static class MaskExtensions
    {
        public static bool FitsMask(this int value, int mask) => ((1 << value) & mask) != 0;
        public static bool MasksIntersect(this int mask1, int mask2) => (mask1 & mask2) != 0;
        public static bool MaskContainsAll(this int mask, int mustHaveMask) => (mask & mustHaveMask) == mustHaveMask;
        public static bool MaskContainsOnly(this int value, int exclusiveMask)
            => ((value & exclusiveMask) != 0 && (value & ~exclusiveMask) == 0);

        public static bool HasAtMostASingleBitSet(this int mask) => (mask & (mask - 1)) == 0;

        public static int GetBitMaskIndex(this int mask)
        {
            Debug.Assert(mask.HasAtMostASingleBitSet(), "Calling GetMaskBitIndex on a multi bit mask!");

            for (var i = 0; i < 32; i++)
            {
                if ((mask & (1 << i)) != 0)
                    return i;
            }

            return -1;
        }

        public static int CountBitsSet(this int mask)
        {
            var bitsSet = 0;

            for (var tmp = mask; tmp != 0; tmp >>= 1)
                bitsSet += tmp & 1;

            return bitsSet;
        }

        public static int ToMaskWithFirstXSet(this int setCount) => (1 << setCount) - 1;

        public static List<int> ExtractMaskIndexes(this uint mask)
        {
            var flagged = new List<int>();

            for (var i = 0; i < 32; i++)
            {
                if ((mask & (1 << i)) != 0) flagged.Add(i);
            }

            return flagged;
        }

        public static List<int> SplitMask(this int mask, int validCount=-1)
        {
            var flagged = new List<int>();
            mask &= validCount;

            while (mask != 0)
            {
                var bit = mask & -mask;
                flagged.Add(bit);
                mask &= mask - 1;
            }

            return flagged;
        }

        public static List<T> SplitMask<T>(this int mask, int validCount=-1) where T : Enum
        {
            var flagged = new List<T>();
            mask &= validCount;

            while (mask != 0)
            {
                var bit = mask & -mask;
                flagged.Add(UnsafeUtility.As<int, T>(ref bit));
                mask &= mask - 1;
            }

            return flagged;
        }

        public static string DebugMask<T>(this int mask, int validCount=-1) where T : unmanaged, Enum
        {
            Debug.Assert(typeof(T).GetCustomAttributes(typeof(FlagsAttribute), false) != null, $"Checking mask of non Flags enum: {typeof(T)}");
            return string.Join(", ", SplitMask<T>(mask, validCount));
        }

        public static string DebugMask(this int mask) => mask == -1 ? "FULL MASK" : string.Join(", ", SplitMask(mask));
    }
}