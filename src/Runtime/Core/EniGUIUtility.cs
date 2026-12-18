using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

namespace EniGUI.LowLevel
{
    public static class EniGUIUtility
    {
        private const int COORDINATE_MIN = -(1 << 25);
        private const int COORDINATE_MAX = (1 << 25) - 1;
        private const uint COORDINATE_MASK = 0x3FFFFFFu;

        private const float ROTATION_FULL_CIRCLE = 360f;
        private const float ROTATION_HALF_CIRCLE = 180f;
        private const int ROTATION_BIT_COUNT = 12;
        private const int ROTATION_STEPS = 1 << ROTATION_BIT_COUNT;
        
        public static void EncodePosition(float value, out short low, out uint high)
        {
            EncodePosition(Mathf.RoundToInt(value), out low, out high);
        }
        
        public static void EncodePosition(int value, out short low, out uint high)
        {
            if(value < COORDINATE_MIN || value > COORDINATE_MAX)
                throw new ArgumentOutOfRangeException(nameof(value));
            
            uint bits = unchecked((uint)value) & 0x3FFFFFFu;

            low = unchecked((short)(bits & 0xFFFFu));
            high = (bits >> 16) & 0x3FFu;
        }

        public static uint EncodeRotation(float angle)
        {
            return (uint)Mathf.RoundToInt(
                Mathf.Repeat(angle + ROTATION_HALF_CIRCLE,
                    ROTATION_FULL_CIRCLE) *
                (ROTATION_STEPS / ROTATION_FULL_CIRCLE)
            ) & UIElementLayout.ROTATION_MASK;
        }
        
        public static uint EncodeColor(Color color)
        {
            var r = (uint)Mathf.RoundToInt(Mathf.Clamp01(color.r) * 31f);
            var g = (uint)Mathf.RoundToInt(Mathf.Clamp01(color.g) * 63f);
            var b = (uint)Mathf.RoundToInt(Mathf.Clamp01(color.b) * 31f);
            var a = (uint)Mathf.RoundToInt(Mathf.Clamp01(color.a) * 15f);

            return (r << 15) | (g << 9) | (b << 4) | a;
        }
        
        public static uint EncodeRadiiPixels(float topLeft, float topRight, float bottomRight, float bottomLeft, float maxRadius)
        {
            var inv = maxRadius > 0f ? 1f / maxRadius : 0f;
            return EncodeRadii(
                topLeft * inv,
                topRight * inv,
                bottomRight * inv,
                bottomLeft  * inv);
        }
        
        public static uint EncodeRadii(float topLeft, float topRight, float bottomRight, float bottomLeft)
        {
            var tl = (byte)Mathf.RoundToInt(Mathf.Clamp01(topLeft)     * 255f);
            var tr = (byte)Mathf.RoundToInt(Mathf.Clamp01(topRight)    * 255f);
            var br = (byte)Mathf.RoundToInt(Mathf.Clamp01(bottomRight) * 255f);
            var bl = (byte)Mathf.RoundToInt(Mathf.Clamp01(bottomLeft)  * 255f);
            
            return ((uint)tl << UIElementLayout.META2_TOP_LEFT_SHIFT)
                   | ((uint)tr << UIElementLayout.META2_TOP_RIGHT_SHIFT)
                   | ((uint)br << UIElementLayout.META2_BOTTOM_RIGHT_SHIFT)
                   | ((uint)bl << UIElementLayout.META2_BOTTOM_LEFT_SHIFT);
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float2 EvaluateBezier(
            float2 p0,
            float2 p1,
            float2 p2,
            float2 p3,
            float t)
        {
            float u = 1f - t;

            return
                u * u * u * p0 +
                3f * u * u * t * p1 +
                3f * u * t * t * p2 +
                t * t * t * p3;
        }
    }
}