using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Mathematics;

namespace EniGUI.LowLevel
{
    public sealed class ClipSet
    {
        public const int MAX_COUNT = 256;
        
        private static readonly int4 s_DefaultClip = new( 
            int.MinValue,
            int.MinValue,
            int.MaxValue,
            int.MaxValue
        );
        
        private readonly Stack<ushort> m_PreviousClips = new();
        private readonly Stack<int2> m_PreviousOrigin = new();
        
        private readonly int4[] m_Clips = new int4[MAX_COUNT];
        
        public ushort Current { get; private set; }
        public int2 Origin { get; private set; }
        
        public int4[] RawClips => m_Clips;

        public ClipSet()
        {
            m_Clips[0] = s_DefaultClip;
        }
        
        public void Push(int4 rect)
        {
            var current = m_Clips[Current];
            
            var clip = new int4(
                Origin.x + rect.x,
                Origin.y + rect.y,
                Origin.x + rect.x + rect.z,
                Origin.y + rect.y + rect.w);
            
            clip.x = Mathf.Max(clip.x, current.x);
            clip.y = Mathf.Max(clip.y, current.y);
            clip.z = Mathf.Min(clip.z, current.z);
            clip.w = Mathf.Min(clip.w, current.w);
            
            m_PreviousClips.Push(Current);
            m_PreviousOrigin.Push(Origin);

            m_Clips[++Current] = clip;
            
            Origin += new int2(rect.x, rect.y);
        }
        public void Pop()
        {
            Origin = m_PreviousOrigin.Pop();
            Current = m_PreviousClips.Pop();
        }

        public void Reset()
        {
            m_PreviousClips.Clear();
            m_PreviousOrigin.Clear();

            Current = 0;
            Origin = new(0, 0);
        }
    }
}