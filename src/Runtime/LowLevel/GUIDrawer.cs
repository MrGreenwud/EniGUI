using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Unity.Mathematics;
using EniGUI.LowLevel;
using Unity.Collections;
using UnityEngine.Rendering;
using UIVertex = EniGUI.LowLevel.UIVertex;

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
            ComputeBuffer elementBuffer,
            ComputeBuffer vertexBuffer,
            ComputeBuffer indexBuffer,
            ComputeBuffer clipBuffer,
            CommandBuffer cmd,
            Matrix4x4 camera,
            Material material,
            ReadOnlySpan<Batch> elementBatches,
            ReadOnlySpan<Batch> vertexBatches,
            ReadOnlySpan<Batch> indexBatches,
            NativeArray<UIElement> elements,
            NativeArray<UIVertex> vertices,
            NativeArray<UIIndex> indexes,
            int4[] clips)
        {
            if (elementBatches.Length == 0)
                return;
            
            cmd.SetGlobalBuffer("ELEMENTS", elementBuffer);
            cmd.SetGlobalBuffer("CLIPS", clipBuffer);
            cmd.SetGlobalBuffer("VERTEXES", vertexBuffer);
            cmd.SetGlobalBuffer("INDEXES", indexBuffer);
            
            cmd.SetBufferData(clipBuffer, clips);
            
            for (int i = 0; i < elementBatches.Length; i++)
            {
                var elementBatch = elementBatches[i];
                var vertexBatch = vertexBatches[i];
                var indexBatch = indexBatches[i];
                
                var isGeometry = indexBatch.Count > 0;
                
                cmd.SetBufferData(elementBuffer, elements, elementBatch.Offset, 0, elementBatch.Count);
                var vertexCount = elementBatch.Count * 6;
                var shaderPass = 0;
                
                if (isGeometry)
                {
                    cmd.SetBufferData(vertexBuffer, vertices, vertexBatch.Offset, 0, vertexBatch.Count);
                    cmd.SetBufferData(indexBuffer, indexes, indexBatch.Offset, 0, indexBatch.Count);

                    vertexCount = indexBatch.Count;
                    shaderPass = 1;
                }
                
                cmd.DrawProcedural(camera, material, shaderPass, MeshTopology.Triangles, vertexCount);
            }
        }
    }
}
