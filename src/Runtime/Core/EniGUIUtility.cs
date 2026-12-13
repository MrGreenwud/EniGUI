using System;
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
    }
}