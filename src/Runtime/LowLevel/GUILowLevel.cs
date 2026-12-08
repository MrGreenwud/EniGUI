using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using EniGUI.Internal;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;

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

    [CreateAssetMenu(menuName = "EniGUI/GUI Font Asset")]
    public sealed class GUIFontAsset : ScriptableObject
    {
        [SerializeField] private FontAsset m_TextCoreFontAsset;

        private static readonly FieldInfo s_LookupField = typeof(FontFeatureTable)
            .GetField("m_GlyphPairAdjustmentRecordLookup", BindingFlags.NonPublic | BindingFlags.Instance); 
        
        private static readonly MethodInfo s_ReadDefinitionMethod = typeof(FontAsset).GetMethod(
            "ReadFontAssetDefinition",
            BindingFlags.NonPublic | BindingFlags.Instance );
        
        [NonSerialized] private bool m_IsInitialized;
        [NonSerialized] private Dictionary<uint, GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords;
        
        public FontAsset TextCoreFontAsset => m_TextCoreFontAsset;

        public GlyphPairAdjustmentRecord GetGlyphPairAdjustmentRecord(char first, char second)
        {
            var charTable = m_TextCoreFontAsset.characterLookupTable;

            if (charTable != null &&
                charTable.TryGetValue(first, out var firstChar) &&
                charTable.TryGetValue(second, out var secondChar))
            {
                uint pairKey = (secondChar.glyphIndex << 16) | (firstChar.glyphIndex & 0xFFFF);
                return GetGlyphPairAdjustmentRecord(pairKey);
            }

            return default;
        }
        
        public GlyphPairAdjustmentRecord GetGlyphPairAdjustmentRecord(uint pair)
        {
            Init();

            if (!m_GlyphPairAdjustmentRecords.TryGetValue(pair, out GlyphPairAdjustmentRecord record))
                record = default;
            
            return record;
        }

        private void Init()
        {
            if(m_IsInitialized)
                return;

            m_IsInitialized = true;
            
            if(m_TextCoreFontAsset == null)
                return;
            
            if(s_LookupField == null)
                return;
            
            if(m_TextCoreFontAsset.fontFeatureTable == null)
                s_ReadDefinitionMethod?.Invoke(m_TextCoreFontAsset, null);

            m_GlyphPairAdjustmentRecords = m_TextCoreFontAsset.fontFeatureTable != null
                ? s_LookupField.GetValue(m_TextCoreFontAsset.fontFeatureTable)
                    as Dictionary<uint, GlyphPairAdjustmentRecord>
                : new();
        }
    }
    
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
                    s_Context.ComputeBuffer,
                    s_CommandBuffer,
                    command.Camera,
                    command.Material,
                    batches.Slice(
                        command.BatchOffset, 
                        command.BatchCount),
                    elements);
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
        public static void PushClip(Rect rect) => s_ClipSet.Push(rect);
        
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

        public static void DrawQuad(ShortRect rect)
        {
            s_ElementSet.Add(
                rect,
                UVRect.One,
                0,
                0,
                s_IDStack.Current,
                s_ClipSet.Current,
                s_TextureSet.CurrentSlot,
                0);
        }
        
        public static void DrawRoundedQuad(ShortRect rect)
        {
            s_ElementSet.Add(
                rect,
                UVRect.One,
                1,
                0,
                s_IDStack.Current,
                (byte)s_ClipSet.Current,
                s_TextureSet.CurrentSlot,
                0);
        }
        
        public static void DrawText(
            short x, short baselineY, 
            ReadOnlySpan<char> text, 
            GUIFontAsset font,
            Vector2 scale,
            float characterSpacing,
            float wordSpacing)
        {
            DrawText(x, baselineY, text, font, scale, default, default, characterSpacing, wordSpacing);
        }
        
        public static void DrawText(
            short x, short baselineY, 
            ReadOnlySpan<char> text, 
            GUIFontAsset font,
            Vector2 scale,
            ReadOnlySpan<Vector2> offsets,
            float characterSpacing,
            float wordSpacing)
        {
            DrawText(x, baselineY, text, font, scale, default, offsets, characterSpacing, wordSpacing);
        }
        
        public static void DrawText(
            short x, short baselineY,
            ReadOnlySpan<char> text, 
            GUIFontAsset font,
            ReadOnlySpan<Vector2> scales,
            ReadOnlySpan<Vector2> offsets,
            float characterSpacing,
            float wordSpacing)
        {
            DrawText(x, baselineY, text, font, default, scales, offsets, characterSpacing, wordSpacing);
        }
        
        public static void DrawLine(ShortRect rect)
        {
            s_ElementSet.Add(
                rect,
                UVRect.One,
                3,
                0,
                s_IDStack.Current,
                s_ClipSet.Current,
                s_TextureSet.CurrentSlot,
                0);
        }
        public static void DrawBezier(ShortRect rect)
        {
            s_ElementSet.Add(
                rect,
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
        private static void DrawText(
            short x, short baselineY, 
            ReadOnlySpan<char> text, 
            GUIFontAsset font, 
            Vector2 scale, 
            ReadOnlySpan<Vector2> scales, 
            ReadOnlySpan<Vector2> offsets,
            float characterSpacing,
            float wordSpacing)
        {
            var xPos = (float)x;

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
                
                var characterScale = scales.Length == 0 ? scale : scales[i];
                var characterOffset = offsets.Length == 0 ? Vector2.zero : offsets[i];
                
                var scaleX = characterScale.x / pointSize;
                var scaleY = characterScale.y / pointSize;
                
                if (character == ' ')
                {
                    xPos += (spaceAdvance + glyphValueRecord.xAdvance) * scaleX + wordSpacing;
                    continue;
                }
                
                if(!font.TextCoreFontAsset.characterLookupTable.TryGetValue(character, out var entry))
                    continue;

                var glyph = entry.glyph;
                
                var metrics = glyph.metrics;
                var atlas = font.TextCoreFontAsset.atlasTextures[glyph.atlasIndex];
                
                var glyphUV = glyph.glyphRect.ToUVRect(atlas.width, atlas.height);
                
                BindTexture(atlas);
                
                var glyphRect = new ShortRect(
                    (short)(xPos + metrics.horizontalBearingX * scaleX + characterOffset.x), 
                    (short)(baselineY - metrics.horizontalBearingY * scaleY + characterOffset.y),
                    (short)(metrics.width * scaleX), 
                    (short)(metrics.height * scaleY));
                
                s_ElementSet.Add(
                    glyphRect,
                    glyphUV,
                    2,
                    0,
                    s_IDStack.Current,
                    s_ClipSet.Current,
                    s_TextureSet.CurrentSlot,
                    0);
                
                UnbindTexture();
                
                xPos += (metrics.horizontalAdvance + glyphValueRecord.xAdvance) * scaleX + characterSpacing;
            }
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
