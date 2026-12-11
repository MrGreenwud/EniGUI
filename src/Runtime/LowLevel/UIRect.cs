using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.TextCore;

namespace EniGUI.LowLevel
{   
    public readonly struct UIRect
    {
        public readonly short X;
        public readonly short Y;
        public readonly short Width;
        public readonly short Height;
        
        public readonly uint Areas;

        public short MinX => X;
        public short MinY => Y;
        public short MaxX => (short)Mathf.Clamp(X + Width, short.MinValue, short.MaxValue);
        public short MaxY => (short)Mathf.Clamp(Y + Height, short.MinValue, short.MaxValue);

        public UIRect(int x, int y, int width, int height)
        {
            EniGUIUtility.EncodePosition(x, out X, out var areaX);
            EniGUIUtility.EncodePosition(y, out Y, out var areaY);
            
            Width = (short)width;
            Height = (short)height;
            
            Areas = (areaX << UIElementLayout.AREA_X_SHIFT) |
                    (areaY << UIElementLayout.AREA_Y_SHIFT);
        }
        public UIRect(float x, float y, float width, float height)
        {
            EniGUIUtility.EncodePosition(Mathf.RoundToInt(x), out X, out var areaX);
            EniGUIUtility.EncodePosition(Mathf.RoundToInt(y), out Y, out var areaY);
            
            Width = (short)width;
            Height = (short)height;
            
            Areas = (areaX << UIElementLayout.AREA_X_SHIFT) |
                    (areaY << UIElementLayout.AREA_Y_SHIFT);
        }
        
        public UIRect(short x, short y, short width, short height, uint areas)
        {
            X = x;
            Y = y; 
            Width = width; 
            Height = height;
            Areas = areas;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Width, Height, Areas);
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
