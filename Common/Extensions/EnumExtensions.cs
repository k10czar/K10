using System;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Rogue.Helpers
{
    public static class EnumExtensions
    {
        public static T AddClamped<T>(this T value, int add, T max) where T : unmanaged, Enum
            => (T)(object) Mathf.Min((int)(object) value + add, (int)(object)max);

        public static bool Is<T>(this T value, int mask) where T : unmanaged, Enum
            => value.ToInt().MasksIntersect(mask);

        public static bool Is<T>(this T value, T mask) where T : unmanaged, Enum
            => Is(value, mask.ToInt());

        public static bool IsOnly<T>(this T value, int mask) where T : unmanaged, Enum
        {
            Debug.Assert(typeof(T).IsDefined(typeof(FlagsAttribute), false), $"Checking mask of non Flags enum: {typeof(T)}");
            return value.ToInt().MaskContainsOnly(mask);
        }

        public static bool IsOnly<T>(this T value, T mask) where T : unmanaged, Enum
            => IsOnly(value, mask.ToInt());

        public static bool IsAll<T>(this T value, int mask) where T : unmanaged, Enum
        {
            Debug.Assert(typeof(T).IsDefined(typeof(FlagsAttribute), false), $"Checking mask of non Flags enum: {typeof(T)}");
            return value.ToInt().MaskContainsAll(mask);
        }

        public static bool IsAll<T>(this T value, T mask) where T : unmanaged, Enum
            => IsAll(value, mask.ToInt());

        public static bool IsSingleValue<T>(this T value) where T : unmanaged, Enum
            => value.ToInt().HasAtMostASingleBitSet();

        public static int GetFlagIndex<T>(this T mask) where T : unmanaged, Enum
            => mask.ToInt().GetBitMaskIndex();

        public static int CountFlagsSet<T>(this T mask) where T : unmanaged, Enum
            => mask.ToInt().CountBitsSet();

        public static IEnumerable<T> IterateOnMask<T>(this T mask) where T : unmanaged, Enum
        {
            var maskValue = mask.ToInt();
            for (var i = 0; i < EnumMetaData<T>.Values.Length; i++)
            {
                var value = EnumMetaData<T>.Values[i];
                var enumValue = value.ToInt();
                if ((maskValue & enumValue) != 0)
                    yield return value;
            }
        }

        public static int ValidCount<T>(this T _) where T : unmanaged, Enum
            => EnumMetaData<T>.ValidCount;

        public static List<T> SplitMask<T>(this T mask) where T : unmanaged, Enum
            => mask.ToInt().SplitMask<T>(mask.ValidCount());

        public static string DebugMask<T>(this T mask) where T : unmanaged, Enum
            => mask.ToInt().DebugMask<T>(mask.ValidCount());

        public static int ToInt<T>(this T value) where T : unmanaged, Enum
            => UnsafeUtility.As<T, int>(ref value);
    }

    public static class EnumMetaData<T> where T : unmanaged, Enum
    {
        public static readonly T[] Values;
        public static readonly int[] IntValues;
        public static readonly int ValidCount;

        static EnumMetaData()
        {
            Values = (T[])Enum.GetValues(typeof(T));
            IntValues = new int[Values.Length];

            for (var i = 0; i < Values.Length; i++)
            {
                var v = Values[i];
                IntValues[i] = UnsafeUtility.As<T, int>(ref v);
                ValidCount |= IntValues[i];
            }
        }
    }
}