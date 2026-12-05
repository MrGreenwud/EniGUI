using System;
using System.Runtime.CompilerServices;
using EniGUI.LowLevel;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

namespace EniGUI.Internal
{
    public sealed class ElementSet : IDisposable
    {
        private const int ELEMENTS_COPACITY = 1024;

        internal NativeArray<UIElement> RawElements;

        public int Count { get; private set; }
        public ReadOnlySpan<UIElement> Elements => RawElements;
        
        public ElementSet()
        {
            RawElements = new(ELEMENTS_COPACITY, Allocator.Persistent);
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(
            ShortRect rect,
            UVRect uvRect,
            byte type,
            byte effects,
            uint id,
            ushort clip,
            ushort texture,
            ushort color)
        {
            if (Count >= RawElements.Length)
                Grow();
            
            unsafe
            {
                var posXMin = unchecked((ushort)rect.MinX);
                var posXMax = unchecked((ushort)rect.MaxX);
                var posYMin = unchecked((ushort)rect.MinY);
                var posYMax = unchecked((ushort)rect.MaxY);

                UIElement* e = (UIElement*)RawElements.GetUnsafePtr() + Count;

                e->PosMin = ((uint)posXMin << 16) | posYMin;
                e->PosMax = ((uint)posXMax << 16) | posYMax;

                e->UVMax = ((uint)uvRect.vMax << 16) | uvRect.uMax;
                e->UVMin = ((uint)uvRect.vMin << 16) | uvRect.uMin;

                e->Meta0 = ((uint)type & 0xF) << 28 | 0u << 20 | id & 0xFFFFF;
                e->Meta1 = ((uint)clip & 0xFFu) << 24 | ((uint)texture & 0xFFu) << 20 | color & 0xFFFFFu;
                e->Meta2 = 0; //unused
                e->Meta3 = 0; //unused
                e->Meta4 = 0; //unused

                Count++;
            }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Grow()
        {
            var temp = new NativeArray<UIElement>(RawElements.Length * 2, Allocator.Persistent);

            NativeArray<UIElement>.Copy(RawElements, temp, Count);

            RawElements.Dispose();
            RawElements = temp;
        }

        public void Clear()
        {
            Count = 0;
        }

        public void Dispose()
        {
            RawElements.Dispose();
        }
    }
}