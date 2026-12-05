using UnityEngine;

namespace EniGUI.Internal
{
    public readonly struct Batch
    {
        public readonly int Offset;
        public readonly int Count;

        public Batch(int offset, int count)
        {
            Offset = offset;
            Count = count;
        }
    }
}