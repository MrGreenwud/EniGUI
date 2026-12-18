using System;
using UnityEngine.Assertions;

namespace EniGUI.Internal
{
    public sealed class BatchSet
    {
        private readonly int m_MaxCountPerBatch;

        private Batch[] m_Batches = new Batch[32];
        
        public ReadOnlySpan<Batch> Batches => m_Batches.AsSpan(0, Count);
        public int Count { get; private set; }

        public BatchSet() : this(5000) { }

        public BatchSet(int maxCountPerBatch)
        {
            m_MaxCountPerBatch = maxCountPerBatch;
        }

        public void Add(int offset, int count)
        {
            Assert.IsTrue(count > 0, "");
            Assert.IsTrue(offset >= 0, "");
            
            if (Count + 1 > m_Batches.Length)
                Graw(1);
            
            m_Batches[Count++] = new(offset, count);
        }

        public void PadTo(int count)
        {
            if (Count + count > m_Batches.Length)
                Graw(count);
            
            for (var i = 0; i < count; i++)
                m_Batches[Count++] = new(0, 0);
        }

        public int Split(int offset, int count)
        {
            Assert.IsTrue(count > 0, "");
            
            var batchCount = (count + m_MaxCountPerBatch - 1) / m_MaxCountPerBatch;

            if (Count + batchCount > m_Batches.Length)
                Graw(batchCount);
            
            for (var i = 0; i < batchCount; i++)
            {
                var batchSize = Math.Min(m_MaxCountPerBatch, count);
                m_Batches[Count++] = new(offset, batchSize);
                offset += batchSize;
                count -= batchSize;
            }

            return batchCount;
        }

        public bool Fits(int count)
        {
            return count <= m_MaxCountPerBatch;
        }

        public void Clear()
        {
            Count = 0;
        }

        private void Graw(int count)
        {
            Array.Resize(ref m_Batches, Math.Max(m_Batches.Length * 2, (Count + count) * 2));
        }
    }
}