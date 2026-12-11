using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace EniGUI.LowLevel
{
    public sealed class IDStack
    {
        private static class Guard
        {
            [Conditional("UNITY_ASSERTIONS")]
            public static void CanPop(int depth, int scope)
            {
                if (depth == 0)
                {
                    throw new InvalidOperationException(
                        "IDStack.Pop: the stack is empty. " +
                        "There is no active layer, so there is nothing to pop.");
                }

                if (depth <= scope)
                {
                    throw new InvalidOperationException(
                        "IDStack.Pop: more PopID calls than PushID calls in this layer. " +
                        "The layer's own ID scope can only be closed by EndLayer.");
                }
            }

            [Conditional("UNITY_ASSERTIONS")]
            public static void Balanced(int depth, int scope)
            {
                if (depth > scope)
                {
                    throw new InvalidOperationException(
                        $"IDStack.EndScope: {depth - scope} PushID call(s) without matching PopID in this layer.");
                }
            }
        }
        
        private uint[] m_Stack = new uint[32];
        private int m_Depth;
        private int m_Base;

        public uint Current
        {
            get
            {
                if (m_Depth == 0 || m_Depth == m_Base)
                    return 0;
                
                var hash = m_Stack[m_Depth];
                hash = (hash ^ (hash >> 12)) & 0xFFFFFu;
                return hash == 0 ? 1u : hash;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint Push(uint id)
        {
            if (m_Depth + 1 == m_Stack.Length)
                Array.Resize(ref m_Stack, m_Stack.Length * 2);

            uint hash = (m_Stack[m_Depth] ^ id) * 0x9E3779B1u;
            hash ^= hash >> 15;
            hash *= 0x85EBCA6Bu;
            hash ^= hash >> 13;

            m_Stack[++m_Depth] = hash;

            return Current;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Pop()
        {
            Guard.CanPop(m_Depth, m_Base);
            m_Depth--;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void BeginScope(uint seed)
        {
            m_Depth = 0;
            m_Base = 0;
            Push(seed);
            m_Base = m_Depth;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void EndScope()
        {
            Guard.Balanced(m_Depth, m_Base);
            
            m_Depth = 0;
            m_Base = 0;
        }
        
        public void Reset()
        {
            m_Depth = 0;
        }
    }
}