using UnityEngine;

namespace EniGUI
{
    public struct TextLine
    {
        public readonly int Offset;
        public readonly  int Length;

        public readonly Vector2 Size;

        public TextLine(int offset, int length, Vector2 size)
        {
            Offset = offset;
            Length = length;
            Size = size;
        }
    }
}