using System.Collections.Generic;
using EniGUI.Internal;
using UnityEngine;

namespace EniGUI.LowLevel
{
    public sealed class DrawCommandSet
    {
        private readonly List<DrawCommand> m_Commands = new();

        public IReadOnlyList<DrawCommand> Commands => m_Commands;

        public void Add(TextureBindings textures, Matrix4x4 camera, Material material, int batchOffset, int batchCount)
        {
            m_Commands.Add(new DrawCommand(textures, camera, material, batchOffset, batchCount));
        }

        public void Clear()
        {
            m_Commands.Clear();
        }
    }
}