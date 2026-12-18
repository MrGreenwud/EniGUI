using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EniGUI.Internal
{
    public readonly struct DrawCommand
    {
        public readonly TextureBindings Textures;
        public readonly Matrix4x4 Camera;
        public readonly Material Material;
        
        public readonly int BatchOffset;
        public readonly int BatchCount;
        
        public DrawCommand(
            TextureBindings textures, 
            Matrix4x4 camera, 
            Material material, 
            int batchOffset, 
            int batchCount)
        {
            Textures = textures;
            Camera = camera;
            Material = material;
            
            BatchOffset = batchOffset;
            BatchCount = batchCount;
        }
    }
    
    public readonly struct TextureBindings
    {
        public readonly Texture T0;
        public readonly Texture T1;
        public readonly Texture T2;
        public readonly Texture T3;
        public readonly Texture T4;
        public readonly Texture T5;
        public readonly Texture T6;
        public readonly Texture T7;

        public TextureBindings(
            Texture t0,
            Texture t1,
            Texture t2,
            Texture t3,
            Texture t4,
            Texture t5,
            Texture t6,
            Texture t7)
        {
            T0 = t0;
            T1 = t1;
            T2 = t2;
            T3 = t3;
            T4 = t4;
            T5 = t5;
            T6 = t6;
            T7 = t7;
        }
    }
    
    public sealed class TextureSet
    {
        private const int TEXTURE_SLOT_COUNT = 8;
        private const int TEXTURE_EMPTY_SLOT_ID = 8;

        private EntityId[] m_IDs = new EntityId[TEXTURE_SLOT_COUNT];
        private Texture[] m_Textures = new Texture[TEXTURE_SLOT_COUNT];

        private EntityId m_CurrentID;

        public byte CurrentSlot { get; private set; } = TEXTURE_EMPTY_SLOT_ID;
        public int Count { get; private set; }

        public ReadOnlySpan<Texture> Textures => m_Textures.AsSpan(0, Count);

        public bool TryBind(Texture texture)
        {
            var id = texture.GetEntityId();

            if (m_CurrentID == id || TrySelect(id))
                return true;

            if (Count >= TEXTURE_SLOT_COUNT)
                return false;

            Add(texture, id);
            return true;
        }

        public void Unbind()
        {
            CurrentSlot = TEXTURE_EMPTY_SLOT_ID;
            m_CurrentID = 0;
        }

        public TextureBindings CaptureBindings()
        {
            return new(
                m_Textures[0],
                m_Textures[1],
                m_Textures[2],
                m_Textures[3],
                m_Textures[4],
                m_Textures[5],
                m_Textures[6],
                m_Textures[7]);
        }
        
        public void Clear()
        {
            Unbind();
            Count = 0;

            unsafe
            {
                fixed (EntityId* p = m_IDs)
                {
                    for (int i = 0; i < m_IDs.Length; i++)
                        p[i] = 0;
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private unsafe bool TrySelect(EntityId id)
        {
            fixed (EntityId* IDs = m_IDs)
            {
                for (int i = 0; i < Count; i++)
                {
                    if (IDs[i] == id)
                    {
                        m_CurrentID = id;
                        CurrentSlot = (byte)i;
                        return true;
                    }
                }
            }

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Add(Texture texture, EntityId id)
        {
            m_IDs[Count] = id;
            m_Textures[Count] = texture;
            CurrentSlot = (byte)Count;
            Count++;
        }
    }
}