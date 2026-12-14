using System;
using System.Runtime.CompilerServices;
using EniGUI.LowLevel;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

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
            UIRect rect,
            uint rotation,
            UVRect uvRect,
            byte type,
            byte effects,
            uint id,
            ushort clip,
            ushort texture,
            uint color,
            uint meta2)
        {
            if (Count >= RawElements.Length)
                Grow();
            
            unsafe
            {
                var x = unchecked((ushort)rect.X);
                var width = unchecked((ushort)rect.Width);
                var y = unchecked((ushort)rect.Y);
                var height = unchecked((ushort)rect.Height);

                UIElement* e = (UIElement*)RawElements.GetUnsafePtr() + Count;
                
                e->Position =
                    ((uint)x << UIElementLayout.POSITION_X_SHIFT) |
                    ((uint)y << UIElementLayout.POSITION_Y_SHIFT);
                
                e->Size =
                    ((uint)width << UIElementLayout.SIZE_WIDTH_SHIFT) |
                    ((uint)height << UIElementLayout.SIZE_HEIGHT_SHIFT);
                
                e->Transform = rect.Areas | ((rotation & UIElementLayout.ROTATION_MASK) << UIElementLayout.ROTATION_SHIFT);

                e->UVMax =
                    ((uint)uvRect.vMax << UIElementLayout.UV_MAX_V_SHIFT) |
                    ((uint)uvRect.uMax << UIElementLayout.UV_MAX_U_SHIFT);

                e->UVMin =
                    ((uint)uvRect.vMin << UIElementLayout.UV_MIN_V_SHIFT) |
                    ((uint)uvRect.uMin << UIElementLayout.UV_MIN_U_SHIFT);

                e->Meta0 =
                    (((uint)type & UIElementLayout.META0_TYPE_MASK) << UIElementLayout.META0_TYPE_SHIFT) |
                    ((0u & UIElementLayout.META0_EFFECTS_MASK) << UIElementLayout.META0_EFFECTS_SHIFT) |
                    ((uint)id & UIElementLayout.META0_ID_MASK);
                
                e->Meta1 =
                    (((uint)clip & UIElementLayout.META1_CLIPS_MASK) << UIElementLayout.META1_CLIPS_SHIFT) |
                    (((uint)texture & UIElementLayout.META1_TEXTURE_MASK) << UIElementLayout.META1_TEXTURE_SHIFT) |
                    ((uint)color & UIElementLayout.META1_COLOR_MASK);
                
                e->Meta2 = meta2;
                e->Meta3 = 0; // unused
                e->Meta4 = 0; // unused
                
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