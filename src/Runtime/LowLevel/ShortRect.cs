using System;
using UnityEngine.TextCore;

namespace EniGUI.LowLevel
{   
    public readonly struct ShortRect
    {
        public readonly short X; 
        public readonly short Y;
        public readonly short Width;
        public readonly short Height;

        public short MinX => X;
        public short MinY => Y;
        public short MaxX => (short)Math.Clamp(X + Width, short.MinValue, short.MaxValue);
        public short MaxY => (short)Math.Clamp(Y + Height, short.MinValue, short.MaxValue);

        public ShortRect(short x, short y, short width, short height)
        {
            X = x;
            Y = y; 
            Width = width; 
            Height = height;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Width, Height);
        }
    }

    public readonly struct UVRect
    {
        public readonly ushort uMin; 
        public readonly ushort vMin;
        public readonly ushort uMax;
        public readonly ushort vMax;
        
        public static readonly UVRect Zero = new UVRect(0, 0, 0, 0);
        public static readonly UVRect One = new UVRect(0, 256, 256, 0);

        public UVRect(ushort uMin, ushort vMin, ushort uMax, ushort vMax)
        {
            this.uMin = uMin;
            this.vMin = vMin;
            this.uMax = uMax;
            this.vMax = vMax;
        }
    }
    
    public static class UVRectExtensions
    {
        public static UVRect ToUVRect(this GlyphRect rect, float textureWidth, float textureHeight)
        {
            var x = rect.x;
            var y = rect.y;
            var w = rect.width;
            var h = rect.height;
            
            var invTextureWidth = 1f / textureWidth;
            var invTextureHeight = 1f / textureHeight;

            return new UVRect(
                (ushort)(y * invTextureHeight * 256f),
                (ushort)((x + w) * invTextureWidth * 256f),
                (ushort)((y + h) * invTextureHeight * 256f),
                (ushort)(x * invTextureWidth * 256f));
        }
    }
}
