using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using EniGUI.LowLevel;
using Unity.Mathematics;
using UnityEngine.Assertions;
using UnityEngine.Rendering;

namespace EniGUI
{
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
        
        public static void Button(UIRect rect, Texture texture)
        {
            Button(rect, texture, (uint)rect.GetHashCode());
        }
        
        public static bool Button(UIRect rect, Texture texture, uint id)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            var hash = GUILowLevel.PushID(id);
            
            GUILowLevel.BindTexture(texture);
            GUILowLevel.DrawQuad(rect, 0);
            GUILowLevel.UnbindTexture();
            
            GUILowLevel.PopID();
            
            return Hit.Clicked(hash);
        }

        public static void Text(
            UIRect rect, 
            ReadOnlySpan<char> text,
            GUIFontAsset font, 
            Vector2 size,
            ReadOnlySpan<Vector2> offsets,
            float characterSpacing,
            float wordSpacing,
            float lineSpacing,
            float paragraphSpacing,
            bool wrapping,
            HorizontalAlignment horizontalAlignment,
            VerticalAlignment verticalAlignment)
        {
            var alignment = Alignment(horizontalAlignment, verticalAlignment);
            
            Text(
                rect, 
                text, 
                font, 
                size, 
                default,
                offsets,
                default,
                characterSpacing, 
                wordSpacing, 
                lineSpacing, 
                paragraphSpacing, 
                wrapping, 
                alignment.x, 
                alignment.y);
        }
        
        public static void Text(
            UIRect rect, 
            ReadOnlySpan<char> text,
            GUIFontAsset font, 
            Vector2 size,
            ReadOnlySpan<Vector2> offsets,
            ReadOnlySpan<float> rotations,
            float characterSpacing,
            float wordSpacing,
            float lineSpacing,
            float paragraphSpacing,
            bool wrapping,
            HorizontalAlignment horizontalAlignment,
            VerticalAlignment verticalAlignment)
        {
            var alignment = Alignment(horizontalAlignment, verticalAlignment);
            
            Text(
                rect, 
                text, 
                font, 
                size, 
                default,
                offsets,
                rotations,
                characterSpacing, 
                wordSpacing, 
                lineSpacing, 
                paragraphSpacing, 
                wrapping, 
                alignment.x, 
                alignment.y);
        }
        
        public static void Text(
            UIRect rect, 
            ReadOnlySpan<char> text,
            GUIFontAsset font, 
            ReadOnlySpan<Vector2> scales,
            float characterSpacing,
            float wordSpacing,
            float lineSpacing,
            float paragraphSpacing,
            bool wrapping,
            HorizontalAlignment horizontalAlignment,
            VerticalAlignment verticalAlignment)
        {
            var alignment = Alignment(horizontalAlignment, verticalAlignment);
            
            Text(
                rect, 
                text, 
                font, 
                default, 
                scales,
                default,
                default,
                characterSpacing, 
                wordSpacing, 
                lineSpacing, 
                paragraphSpacing, 
                wrapping, 
                alignment.x, 
                alignment.y);
        }
        
        public static void Text(
            UIRect rect, 
            ReadOnlySpan<char> text,
            GUIFontAsset font, 
            ReadOnlySpan<Vector2> scales,
            ReadOnlySpan<float> rotations,
            float characterSpacing,
            float wordSpacing,
            float lineSpacing,
            float paragraphSpacing,
            bool wrapping,
            HorizontalAlignment horizontalAlignment,
            VerticalAlignment verticalAlignment)
        {
            var alignment = Alignment(horizontalAlignment, verticalAlignment);
            
            Text(
                rect, 
                text, 
                font, 
                default, 
                scales,
                default,
                rotations,
                characterSpacing, 
                wordSpacing, 
                lineSpacing, 
                paragraphSpacing, 
                wrapping, 
                alignment.x, 
                alignment.y);
        }
        
        public static void Text(
            UIRect rect, 
            ReadOnlySpan<char> text,
            GUIFontAsset font, 
            Vector2 size,
            float characterSpacing,
            float wordSpacing,
            float lineSpacing,
            float paragraphSpacing,
            bool wrapping,
            HorizontalAlignment horizontalAlignment,
            VerticalAlignment verticalAlignment)
        {
            var alignment = Alignment(horizontalAlignment, verticalAlignment);
            
            Text(
                rect, 
                text, 
                font, 
                size, 
                default,
                default,
                default,
                characterSpacing, 
                wordSpacing, 
                lineSpacing, 
                paragraphSpacing, 
                wrapping, 
                alignment.x, 
                alignment.y);
        }
        
        public static void Text(
            UIRect rect, 
            ReadOnlySpan<char> text,
            GUIFontAsset font, 
            Vector2 size,
            ReadOnlySpan<float> rotations,
            float characterSpacing,
            float wordSpacing,
            float lineSpacing,
            float paragraphSpacing,
            bool wrapping,
            HorizontalAlignment horizontalAlignment,
            VerticalAlignment verticalAlignment)
        {
            var alignment = Alignment(horizontalAlignment, verticalAlignment);
            
            Text(
                rect, 
                text, 
                font, 
                size, 
                default,
                default,
                rotations,
                characterSpacing, 
                wordSpacing, 
                lineSpacing, 
                paragraphSpacing, 
                wrapping, 
                alignment.x, 
                alignment.y);
        }
        
        public static void Text(
            UIRect rect, 
            ReadOnlySpan<char> text,
            GUIFontAsset font, 
            Vector2 size,
            ReadOnlySpan<Vector2> scales,
            ReadOnlySpan<Vector2> offsets,
            ReadOnlySpan<float> rotations,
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
                size, characterSpacing, wordSpacing, lineSpacing, paragraphSpacing,
                wrapping, s_Context.TextLineSet);
            
            var faceInfo = font.TextCoreFontAsset.faceInfo;
            var ascent = faceInfo.ascentLine * (size / faceInfo.pointSize);
            
            var lines = s_Context.TextLineSet.Lines;
            var baseline = rect.Y + (rect.Height - textSize.y) * verticalAlignment + ascent.y;
            
            var baselineOffset = 0f;
            
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                
                var scalesSlice = scales.Length > 0 ? scales.Slice(line.Offset, line.Length) : default;
                var offsetSlice = offsets.Length > 0 ? offsets.Slice(line.Offset, line.Length) : default;
                var rotationSlice = rotations.Length > 0 ? rotations.Slice(line.Offset, line.Length) : default;
                
                GUILowLevel.DrawText(
                    rect.X + (rect.Width - line.Size.x) * horizontalAlignment, 
                    baseline + baselineOffset,
                    text.Slice(line.Offset, line.Length),
                    font,
                    size,
                    scalesSlice,
                    offsetSlice,
                    rotationSlice,
                    characterSpacing,
                    wordSpacing);
                
                baselineOffset += line.Size.y;
            }
            
            s_Context.TextLineSet.Clear();
        }
        
        public static void Image(UIRect rect, float rotation, Texture texture)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.BindTexture(texture);
            GUILowLevel.DrawQuad(rect, EniGUIUtility.EncodeRotation(rotation));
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

        public static void PushClip(int4 rect)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            GUILowLevel.PushClip(rect);
        }
        public static void PopClip()
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            GUILowLevel.PopClip();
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

        private static Vector2 Alignment(HorizontalAlignment horizontalAlignment, VerticalAlignment verticalAlignment)
        {
            var alignment = Vector2.zero;

            alignment.y = horizontalAlignment switch
            {
                HorizontalAlignment.Left => 1f,
                HorizontalAlignment.Center => 0.5f,
                HorizontalAlignment.Right => 0,
                _ => throw new ArgumentOutOfRangeException(nameof(horizontalAlignment), horizontalAlignment, null)
            };

            alignment.x = verticalAlignment switch
            {
                VerticalAlignment.Top => 0,
                VerticalAlignment.Middle => 0.5f,
                VerticalAlignment.Bottom => 1,
                _ => throw new ArgumentOutOfRangeException(nameof(verticalAlignment), verticalAlignment, null)
            };
            
            return alignment;
        }
    }
}
