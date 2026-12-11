using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using EniGUI.Internal;
using Unity.Mathematics;

namespace EniGUI.LowLevel
{
    public static class GUILowLevel
    {
        private static GUIDrawContext s_Context;

        private static ElementSet s_ElementSet;
        private static TextureSet s_TextureSet;
        private static BatchSet s_BatchSet;

        private static CommandBuffer s_CommandBuffer;

        private static ClipSet s_ClipSet;
        private static IDStack s_IDStack;

        private static Matrix4x4 s_Camera;
        private static Material s_Material;

        private static DrawCommandSet s_DrawCommandSet;
        
        public static void Begin(in GUIDrawContext context)
        {
            s_Context = context;

            s_CommandBuffer = context.CommandBuffer;
            
            s_ElementSet = context.ElementSet;
            s_TextureSet = context.TextureSet;
            s_BatchSet = context.BatchSet;
            s_DrawCommandSet = context.DrawCommandSet;

            s_ClipSet = context.ClipSet;
            s_IDStack = context.IDStack;
            
            s_CommandBuffer.SetRenderTarget(s_Context.MultipleTexture, s_Context.DummyDepth);
            s_CommandBuffer.SetGlobalMatrix("GUI_MATRIX_VP", context.ViewProjection);

            s_Camera = Matrix4x4.identity;
            s_Material = null;
        }
        public static void End()
        {
            Flush();
            
            var batches = s_BatchSet.Batches;
            var elements = s_ElementSet.RawElements;
            
            foreach (var command in s_DrawCommandSet.Commands)
            {
                GUIDrawer.EmitTextures(s_CommandBuffer, command.Textures);

                GUIDrawer.EmitDrawCommands(
                    s_Context.ElementComputeBuffer,
                    s_Context.ClipsComputeBuffer,
                    s_CommandBuffer,
                    command.Camera,
                    command.Material,
                    batches.Slice(
                        command.BatchOffset, 
                        command.BatchCount),
                    elements,
                    s_ClipSet.RawClips);
            }
            
            s_ElementSet.Clear();
            s_TextureSet.Clear();
            s_BatchSet.Clear();
            s_DrawCommandSet.Clear();
            
            s_ClipSet.Reset();
            s_IDStack.Reset();
            
            s_ElementSet = null;
            s_TextureSet = null;
            s_BatchSet = null;
            s_ClipSet = null;
            s_IDStack = null;
            s_CommandBuffer = null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void BindTexture(Texture texture)
        {
            if (s_TextureSet.TryBind(texture))
                return;

            Flush();
            s_TextureSet.TryBind(texture);
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void UnbindTexture() => s_TextureSet.Unbind();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void BeginIDScope(uint seed) => s_IDStack.BeginScope(seed);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EndIDScope() => s_IDStack.EndScope();
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PushClip(int4 rect) => s_ClipSet.Push(rect);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PopClip() => s_ClipSet.Pop();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint PushID(uint id) => s_IDStack.Push(id);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PopID() => s_IDStack.Pop();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ResetID() => s_IDStack.Reset();

        public static void SetCamera(Matrix4x4 camera)
        {
            Flush();
            s_Camera = camera;
        }

        public static void SetMaterial(Material material)
        {
            if(s_Material == null)
                s_Material = material;
            
            if (s_Material == material)
                return;
            
            Flush();
            s_Material = material;
        }

        public static void DrawQuad(UIRect rect, uint rotation)
        {
            s_ElementSet.Add(
                rect,
                rotation,
                UVRect.One,
                0,
                0,
                s_IDStack.Current,
                s_ClipSet.Current,
                s_TextureSet.CurrentSlot,
                0);
        }
        
        public static void DrawRoundedQuad(UIRect rect, uint rotation)
        {
            s_ElementSet.Add(
                rect,
                rotation,
                UVRect.One,
                1,
                0,
                s_IDStack.Current,
                (byte)s_ClipSet.Current,
                s_TextureSet.CurrentSlot,
                0);
        }
        
        public static void DrawText(
            float x, float baselineY, 
            ReadOnlySpan<char> text, 
            GUIFontAsset font,
            Vector2 size,
            float characterSpacing,
            float wordSpacing)
        {
            DrawText(x, baselineY, text, font, size, default, default, default, characterSpacing, wordSpacing);
        }
        
        public static void DrawText(
            float x, float baselineY, 
            ReadOnlySpan<char> text, 
            GUIFontAsset font,
            Vector2 size,
            ReadOnlySpan<float> rotations,
            float characterSpacing,
            float wordSpacing)
        {
            DrawText(x, baselineY, text, font, size, default, default, rotations, characterSpacing, wordSpacing);
        }
        
        public static void DrawText(
            float x, float baselineY, 
            ReadOnlySpan<char> text, 
            GUIFontAsset font,
            Vector2 size,
            ReadOnlySpan<Vector2> offsets,
            ReadOnlySpan<float> rotations,
            float characterSpacing,
            float wordSpacing)
        {
            DrawText(x, baselineY, text, font, size, default, offsets, rotations, characterSpacing, wordSpacing);
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawText(
            float x, float baselineY, 
            ReadOnlySpan<char> text, 
            GUIFontAsset font, 
            Vector2 size, 
            ReadOnlySpan<Vector2> scales, 
            ReadOnlySpan<Vector2> offsets,
            ReadOnlySpan<float> rotations,
            float characterSpacing,
            float wordSpacing)
        {
            var xPos = x;

            var spaceAdvance = 
                font.TextCoreFontAsset.characterLookupTable
                    .TryGetValue(' ', out var space) 
                ? space.glyph.metrics.horizontalAdvance 
                : 0;
            
            var textCoreFontAsset = font.TextCoreFontAsset;
            var pointSize = textCoreFontAsset.faceInfo.pointSize;
            
            for(var i = 0; i < text.Length; i++)
            {
                var character = text[i];
                
                var glyphValueRecord = 
                    i + 1 < text.Length 
                        ? font.GetGlyphPairAdjustmentRecord(text[i], text[i + 1]).firstAdjustmentRecord.glyphValueRecord
                        : default;
                
                var characterSize = scales.Length == 0 ? size : size * scales[i];
                var characterOffset = offsets.Length == 0 ? Vector2.zero : offsets[i];
                var characterRotation = EniGUIUtility.EncodeRotation(rotations.Length == 0 ? 0f : rotations[i]);
                
                var scaleX = characterSize.x / pointSize;
                var scaleY = characterSize.y / pointSize;
                var scaleXNormal = size.x / pointSize;
                
                if (character == ' ')
                {
                    xPos += (spaceAdvance + glyphValueRecord.xAdvance) * scaleXNormal + wordSpacing;
                    continue;
                }
                
                if(!font.TextCoreFontAsset.characterLookupTable.TryGetValue(character, out var entry))
                    continue;
                
                var glyph = entry.glyph;
                
                var metrics = glyph.metrics;
                var atlas = font.TextCoreFontAsset.atlasTextures[glyph.atlasIndex];
                
                var glyphUV = glyph.glyphRect.ToUVRect(atlas.width, atlas.height);
                
                BindTexture(atlas);
                
                var glyphRect = new UIRect(
                    xPos + metrics.horizontalBearingX * scaleX + characterOffset.x, 
                    baselineY - metrics.horizontalBearingY * scaleY + characterOffset.y,
                    metrics.width * scaleX, 
                    metrics.height * scaleY);
                
                s_ElementSet.Add(
                    glyphRect,
                    characterRotation,
                    glyphUV,
                    2,
                    0,
                    s_IDStack.Current,
                    s_ClipSet.Current,
                    s_TextureSet.CurrentSlot,
                    0);
                
                UnbindTexture();
                
                xPos += (metrics.horizontalAdvance + glyphValueRecord.xAdvance) * scaleXNormal + characterSpacing;
            }
        }
        
        public static void DrawLine(UIRect rect)
        {
            s_ElementSet.Add(
                rect,
                0,
                UVRect.One,
                3,
                0,
                s_IDStack.Current,
                s_ClipSet.Current,
                s_TextureSet.CurrentSlot,
                0);
        }
        public static void DrawBezier(UIRect rect)
        {
            s_ElementSet.Add(
                rect,
                0,
                UVRect.One,
                4,
                0,
                s_IDStack.Current,
                s_ClipSet.Current,
                s_TextureSet.CurrentSlot,
                0);
        }

        public static uint PickID(Vector2 pointer)
        {
            var id = s_Context.ID;

            var x = (int)pointer.x;
            var y = id.height - 1 - (int)pointer.y;

            if ((uint)x >= (uint)id.width || (uint)y >= (uint)id.height)
                return 0;

            var request = AsyncGPUReadback.Request(id, 0, x, 1, y, 1, 0, 1);
            request.WaitForCompletion();

            if(request.hasError)
                return 0;

            return request.GetData<uint>()[0] & 0xFFFFFu;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Flush()
        {
            if (s_ElementSet.Count == 0)
                return;

            var batchOffset = s_BatchSet.Count;
            s_BatchSet.Split(s_ElementSet.Count);

            var textures = s_TextureSet.CaptureBindings();
            s_TextureSet.Clear();
            
            s_DrawCommandSet.Add(
                textures, 
                s_Camera, 
                s_Material, 
                batchOffset,
                s_BatchSet.Count - batchOffset);
        }
    }
}
