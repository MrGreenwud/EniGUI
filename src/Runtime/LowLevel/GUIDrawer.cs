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
        public static void EmitTextures(CommandBuffer cmd, TextureBindings textures)
        {
            cmd.SetGlobalTexture($"TEX{0}", textures.T0);
            cmd.SetGlobalTexture($"TEX{1}", textures.T1);
            cmd.SetGlobalTexture($"TEX{2}", textures.T2);
            cmd.SetGlobalTexture($"TEX{3}", textures.T3);
            cmd.SetGlobalTexture($"TEX{4}", textures.T4);
            cmd.SetGlobalTexture($"TEX{5}", textures.T5);
            cmd.SetGlobalTexture($"TEX{6}", textures.T6);
            cmd.SetGlobalTexture($"TEX{7}", textures.T7);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EmitDrawCommands(
            ComputeBuffer buffer,
            CommandBuffer cmd,
            Matrix4x4 camera,
            Material material,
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
                cmd.DrawProcedural(camera, material, 0, MeshTopology.Triangles, batch.Count * 6);
            }
        }
    }
}
