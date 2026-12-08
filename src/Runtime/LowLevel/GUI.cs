using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using EniGUI.LowLevel;
using UnityEngine.Assertions;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;
using Debug = UnityEngine.Debug;

namespace EniGUI
{
    public enum HorizontalAlignment : byte
    {
        Left,
        Center,
        Right
    }

    public enum VerticalAlignment : byte
    {
        Top,
        Middle,
        Bottom
    }
    
    public struct TextLine
    {
        public readonly int Offset;
        public readonly  int Length;

        public readonly Vector2 Size;

        public TextLine(int offset, int length, Vector2 size)
        {
            Offset = offset;
            Length = length;
            Size = size;
        }
    }
    
    public sealed class TextLineSet
    {
        private TextLine[] m_Lines = new TextLine[128];

        public int Count { get; private set; }
        public ReadOnlySpan<TextLine> Lines => m_Lines.AsSpan(0, Count);
        
        public void Add(TextLine line)
        {
            if (Count >= m_Lines.Length)
                Array.Resize(ref m_Lines, m_Lines.Length * 2);
            
            m_Lines[Count++] = line;
        }
        
        public void Clear()
        {
            Count = 0;
        }
    }
    
    public static class GUITextUtility
    {
        public static Vector2 CalculateTextLayout(
            short width,
            ReadOnlySpan<char> text,
            GUIFontAsset font,
            Vector2 scale,
            float characterSpacing,
            float wordSpacing,
            float lineSpacing,
            float paragraphSpacing,
            bool wrapping,
            TextLineSet set)
        {
            var lineOffset = 0;
            var wordOffset = 0;
            
            var textCoreFontAsset = font.TextCoreFontAsset;
            
            var scaleX = scale.x / textCoreFontAsset.faceInfo.pointSize;
            var scaleY = scale.y / textCoreFontAsset.faceInfo.pointSize;
            
            var lineHeight = font.TextCoreFontAsset.faceInfo.lineHeight * scaleY + lineSpacing;
            
            var lineSize = Vector2.zero;
            var textSize = Vector2.zero;
            var wordSize = new Vector2(wordSpacing, lineHeight);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            void commitLine(int end)
            {
                textSize.x = Mathf.Max(textSize.x, lineSize.x);
                textSize.y += lineSize.y;
                
                set.Add(new TextLine(
                    lineOffset,
                    end - lineOffset,
                    lineSize
                ));
                
                lineOffset = end;
                lineSize = Vector2.zero;
            }
            
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            void expandLineSize()
            {
                lineSize.x += wordSize.x - wordSpacing;
                lineSize.y = Mathf.Max(lineSize.y, wordSize.y);
            }
            
            for (int i = 0; i < text.Length; i++)
            {
                var character = text[i];
                
                if (textCoreFontAsset.characterLookupTable.TryGetValue(character, out var entry))
                {
                    var glyphValueRecord = 
                        i + 1 < text.Length 
                            ? font.GetGlyphPairAdjustmentRecord(character, text[i + 1])
                                .firstAdjustmentRecord.glyphValueRecord
                            : default;
                    
                    var glyph = entry.glyph;
                    var metrics = glyph.metrics;
                    
                    wordSize.x += (metrics.horizontalAdvance + glyphValueRecord.xAdvance) * scaleX + characterSpacing;
                }

                if (character == ' ' || character == '\n' || character == '\r')
                {
                    wordSize.x -= characterSpacing;
                    
                    if (wrapping && lineSize.x > 0 && lineSize.x + wordSize.x > width)
                        commitLine(wordOffset);
                    
                    expandLineSize();
                    
                    wordOffset = i + 1;
                    wordSize = new Vector2(wordSpacing, lineHeight);
                    
                    if (character == '\n' 
                        || (character == '\r' && text.Length > i + 1 && text[i + 1] == '\n'))
                    {
                        lineSize.y += paragraphSpacing;
                        commitLine(wordOffset);
                    }
                }
            }

            if (lineOffset < text.Length)
            {
                expandLineSize();
                commitLine(text.Length);
            }
            
            textSize.y -= lineSpacing;
            return textSize;
        }
    }
    
    public static class GUI
    {
        private static class Guard
        {
            [Conditional("UNITY_ASSERTIONS")]
            public static void ActiveState(GUIContext context, Layer layer, [CallerMemberName] string caller = null)
            {
                ContextActive(context, caller);
                LayerActive(layer, caller);
            }
            
            [Conditional("UNITY_ASSERTIONS")]
            public static void ContextArgumentValid(GUIContext context, [CallerMemberName] string caller = null)
            {
                if (context == null)
                    Fail("context is null.", caller);
            }
            [Conditional("UNITY_ASSERTIONS")]
            public static void NoActiveContext(GUIContext context, [CallerMemberName] string caller = null)
            {
                if (context != null)
                {
                    Fail(
                        "a frame is already active. " +
                        "Nested contexts are not supported, " +
                        "call GUI.EndFrame() first.", 
                        caller);
                }
            }
            [Conditional("UNITY_ASSERTIONS")]
            public static void ContextActive(GUIContext context, [CallerMemberName] string caller = null)
            {
                if (context == null)
                    Fail("no active context. Call GUI.BeginFrame(context) first.", caller);
            }
            
            [Conditional("UNITY_ASSERTIONS")]
            public static void LayerArgumentValid(Layer layer, [CallerMemberName] string caller = null)
            {
                if (!layer.Valid)
                    Fail("layer is invalid (default, released, or from another context).", caller);
            }
            [Conditional("UNITY_ASSERTIONS")]
            public static void NoActiveLayer(Layer layer, [CallerMemberName] string caller = null)
            {
                if (layer.Valid)
                {
                    Fail(
                        "a layer is already active. " +
                         "Nested layers are not supported, " +
                         "call GUI.EndLayer() first.", 
                        caller);
                }
            }
            [Conditional("UNITY_ASSERTIONS")]
            public static void LayerActive(Layer layer, [CallerMemberName] string caller = null)
            {
                if (!layer.Valid)
                    Fail("no active layer. Call it between GUI.BeginLayer and GUI.EndLayer.", caller);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private static void Fail(string message, string caller)
            {
                throw new InvalidOperationException($"GUI.{caller}: {message}");
            }
        }

        private readonly struct LayerPass
        {
            public readonly Layer Layer;
            public readonly bool WasDirty;
            
            public static LayerPass Empty => new(Layer.Empty, false);
            
            public LayerPass(Layer layer, bool wasDirty)
            {
                Layer = layer;
                WasDirty = wasDirty;
            }
        }

        private static GUIContext s_Context = null;

        private static LayerPass s_LayersPass;
        private static HitContext s_HitContext;
        
        public static InputState Input
        {
            get
            {
                Guard.ContextActive(s_Context);
                return new(s_Context.InputTracker.Current);
            }
        }
        public static HitState Hit
        {
            get
            {
                Guard.ContextActive(s_Context);
                
                return new(
                    s_Context.HitTracker.Current, 
                    s_Context.HitTracker.Ago(1));
            }
        }
        
        public static Material CreateDefaultMaterial()
        {
            var shader = Shader.Find("EniGUI/Default");
            Assert.IsNotNull(shader, "Shader EniGUI/Default not found");
            
            return new Material(shader) 
            { 
                hideFlags = HideFlags.HideAndDontSave 
            };
        }

        public static void BeginFrame(GUIContext context)
        {
            Guard.ContextArgumentValid(context);
            Guard.NoActiveContext(s_Context);
            
            s_Context = context;
            
            var dummpyBuffer = s_Context.DummpyBuffer;
            
            dummpyBuffer.SetRenderTarget(context.MultipleTexture, context.DummyDepth);
            dummpyBuffer.ClearRenderTarget(true, true, Color.clear);
            
            Graphics.ExecuteCommandBuffer(dummpyBuffer);
            
            s_Context.InputTracker.Push(s_Context.InputHandler.Handle());

            s_LayersPass = LayerPass.Empty;
            s_HitContext = HitContext.Empty;
        }
        public static void EndFrame()
        {
            Guard.ContextActive(s_Context);
            
            HitContextExtension.MarkDirtyLayersIfChanged(
                s_HitContext, 
                s_Context.PreviousHitContext);
            
            s_Context.PreviousHitContext = s_HitContext;
            
            s_Context.HitTracker.Push(s_Context.PreviousHitContext.Hit);

            s_Context.Clear();
            s_Context = null;
        }

        public static bool BeginLayer(Layer layer)
        {
            Guard.ContextActive(s_Context);
            
            s_LayersPass = new(layer, layer.Dirty);
            
            if (!s_LayersPass.WasDirty)
                return false;
            
            layer.Buffer.Clear();
            GUILowLevel.Begin(s_Context.DrawContext(layer));
            GUILowLevel.BeginIDScope((uint)layer.Index);
            
            return true;
        }
        public static void EndLayer()
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);

            if(s_LayersPass.WasDirty)
            {
                GUILowLevel.EndIDScope();
                GUILowLevel.End();
            }
            
            Graphics.ExecuteCommandBuffer(s_LayersPass.Layer.Buffer);

            var hit = s_Context.HitHandler.Handle();
            s_HitContext = s_HitContext.Accumulate(hit, s_LayersPass.Layer);
            
            s_LayersPass.Layer.MarkClear();
            s_LayersPass = LayerPass.Empty;
        }

        private static void RepaintAllLayers()
        {
            Guard.ContextActive(s_Context);
            s_Context.MarkAllDirty();
        }
        
        public static void Button(ShortRect rect, Texture texture)
        {
            Button(rect, texture, (uint)rect.GetHashCode());
        }
        
        public static bool Button(ShortRect rect, Texture texture, uint id)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            var hash = GUILowLevel.PushID(id);
            
            GUILowLevel.BindTexture(texture);
            GUILowLevel.DrawQuad(rect);
            GUILowLevel.UnbindTexture();
            
            GUILowLevel.PopID();
            
            return Hit.Clicked(hash);
        }

        public static void Text(
            ShortRect rect, 
            ReadOnlySpan<char> text,
            GUIFontAsset font, 
            float scale,
            float characterSpacing,
            float wordSpacing,
            float lineSpacing,
            float paragraphSpacing,
            bool wrapping,
            float horizontalAlignment,
            float verticalAlignment)
        {
            var textSize = GUITextUtility.CalculateTextLayout(
                rect.Width, text, font,
                Vector2.one * scale, characterSpacing, wordSpacing, lineSpacing, paragraphSpacing,
                wrapping, s_Context.TextLineSet);
            
            var faceInfo = font.TextCoreFontAsset.faceInfo;
            var ascent = faceInfo.ascentLine * (scale / faceInfo.pointSize);
            
            var lines = s_Context.TextLineSet.Lines;
            var baseline = rect.Y + (rect.Height - textSize.y) * verticalAlignment + ascent;
            
            var baselineOffset = 0f;
            
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                
                GUILowLevel.DrawText(
                    (short)(rect.X + (rect.Width - line.Size.x) * horizontalAlignment), 
                    (short)(baseline + baselineOffset),
                    text.Slice(line.Offset, line.Length),
                    font,
                    Vector2.one * scale,
                    characterSpacing,
                    wordSpacing);
                
                baselineOffset += line.Size.y;
            }
            
            s_Context.TextLineSet.Clear();
        }
        
        public static void Image(ShortRect rect, Texture texture)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.BindTexture(texture);
            GUILowLevel.DrawQuad(rect);
            GUILowLevel.UnbindTexture();
        }

        public static void PushID(uint id)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            GUILowLevel.PushID(id);
        }

        public static void PopID()
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            GUILowLevel.PopID();
        }

        public static uint PickID(Vector2 pointer)
        {
            var id = s_Context.ID;

            var x = (int)pointer.x;
            var y = (int)pointer.y;

            if ((uint)x >= (uint)id.width || (uint)y >= (uint)id.height)
                return 0;
            
            var request = AsyncGPUReadback.Request(
                id, 0, 
                x, 1, 
                y, 1, 
                0, 1);
            
            request.WaitForCompletion();
            
            if(request.hasError)
                return 0;

            return request.GetData<uint>()[0] & 0xFFFFFu;
        }
    }
}
