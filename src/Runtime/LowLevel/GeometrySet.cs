using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace EniGUI.LowLevel
{
    public sealed class GeometrySet : IDisposable
    {
        private const int VERTEXES_COPACITY = 1024;
        private const int INDEXES_COPACITY = 1024;
        
        private NativeArray<UIVertex> m_VertexBuffer;
        private NativeArray<UIIndex> m_IndexBuffer;
        
        internal NativeArray<UIVertex> RawVertexBuffer => m_VertexBuffer;
        internal NativeArray<UIIndex> RawIndexBuffer => m_IndexBuffer;
        
        public int VertexCount { get; private set; }
        public int IndexCount { get; private set; }
        
        public GeometrySet()
        {
            m_VertexBuffer = new(VERTEXES_COPACITY, Allocator.Persistent);
            m_IndexBuffer = new(INDEXES_COPACITY, Allocator.Persistent);
        }
        
        public void Add(int elementIndex, ReadOnlySpan<UIVertex> vertexes, ReadOnlySpan<uint> indexes)
        {
            if (VertexCount + vertexes.Length > m_VertexBuffer.Length)
                m_VertexBuffer = GrowBuffer(m_VertexBuffer, VertexCount, vertexes.Length);
            
            if (IndexCount + indexes.Length > m_IndexBuffer.Length)
                m_IndexBuffer = GrowBuffer(m_IndexBuffer, IndexCount, indexes.Length);
            
            unsafe
            {
                fixed (UIVertex* verticesPtr = vertexes)
                fixed (uint* indexPtr  = indexes)
                {
                    UIVertex* vertex = (UIVertex*)m_VertexBuffer.GetUnsafePtr() + VertexCount;

                    for (int i = 0; i < vertexes.Length; i++)
                        vertex[i] = verticesPtr[i];

                    for (int i = 0; i < indexes.Length; i++)
                    {
                        UIIndex* index = (UIIndex*)m_IndexBuffer.GetUnsafePtr() + IndexCount + i;
                        
                        index->Index = (uint)VertexCount + indexPtr[i];
                        index->ElementIndex = elementIndex;
                    }
                }
            }
            
            VertexCount += vertexes.Length;
            IndexCount += indexes.Length;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private NativeArray<T> GrowBuffer<T>(NativeArray<T> buffer, int count, int growCount) where T : struct
        {
            var temp = new NativeArray<T>(Mathf.Max(buffer.Length, buffer.Length + growCount) * 2, Allocator.Persistent);

            NativeArray<T>.Copy(buffer, temp, count);

            buffer.Dispose();
            return temp;
        }
        
        public void Clear()
        {
            VertexCount = 0;
            IndexCount = 0;
        }
        
        public void Dispose()
        {
            m_VertexBuffer.Dispose();
            m_IndexBuffer.Dispose();
        }
    }
}