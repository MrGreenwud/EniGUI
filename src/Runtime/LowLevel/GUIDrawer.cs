using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using EniGUI.LowLevel;
using Unity.Collections;
using UnityEngine.Rendering;

namespace EniGUI.Internal
{
    internal static class GUIDrawer
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EmitTextures(CommandBuffer cmd, ReadOnlySpan<Texture> textures)
        {
            for (int i = 0; i < textures.Length; i++)
                cmd.SetGlobalTexture($"TEX{i}", textures[i]);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EmitDrawCommands(
            ComputeBuffer buffer,
            CommandBuffer cmd,
            RenderTargetIdentifier[] MRT,
            RenderTexture dummyDepth,
            Matrix4x4 camera,
            ReadOnlySpan<Batch> batches,
            NativeArray<UIElement> elements)
        {
            if (batches.Length == 0)
                return;

            //cmd.SetRenderTarget(MRT, dummyDepth);
            cmd.SetGlobalBuffer("ELEMENTS", buffer);

            for (int i = 0; i < batches.Length; i++)
            {
                var batch = batches[i];

                cmd.SetBufferData(buffer, elements, batch.Offset, 0, batch.Count);
                cmd.DrawProcedural(camera, batch.Material, 0, MeshTopology.Triangles, batch.Count * 6);
            }
        }
    }
}
