using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using EniGUI.LowLevel;
using Unity.Mathematics;
using UnityEngine.Assertions;
using UnityEngine.Rendering;
using UIVertex = EniGUI.LowLevel.UIVertex;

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

            [Conditional("UNITY_ASSERTIONS")]
            public static void PolylinePoints(int count, [CallerMemberName] string caller = null)
            {
                if(count < 2)
                    Fail("Polyline must contain at least two points.", caller);
            }
            
            [Conditional("UNITY_ASSERTIONS")]
            public static void PolylinePointColorsCountUniform(int pointsCount, int colorCount, [CallerMemberName] string caller = null)
            {
                if (pointsCount != colorCount)
                    Fail("Points and colors must have the same length.", caller);
            }
            
            [Conditional("UNITY_ASSERTIONS")]
            public static void BezierSegmentCount(int count, [CallerMemberName] string caller = null)
            {
                if(count <= 0)
                    Fail("Bezier must contain at least one segment.", caller);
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

        private static class GeometryBuffer
        {
            public static UIVertex[] Vertices = new UIVertex[64];
            public static uint[] Indices = new uint[96];

            public static void EnsureCapacity(int vertexCount, int indexCount)
            {
                if (Vertices.Length < vertexCount)
                    Array.Resize(ref Vertices, vertexCount);

                if (Indices.Length < indexCount)
                    Array.Resize(ref Indices, indexCount);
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
            GUILowLevel.DrawQuad(rect, 0, 1);
            GUILowLevel.UnbindTexture();
            
            GUILowLevel.PopID();
            
            return Hit.Clicked(hash);
        }

        public static void Text(
            UIRect rect, 
            ReadOnlySpan<char> text,
            GUIFontAsset font, 
            Vector2 size,
            uint color,
            ReadOnlySpan<Vector2> scales,
            ReadOnlySpan<Vector2> offsets,
            ReadOnlySpan<float> rotations,
            ReadOnlySpan<uint> colors,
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
                var colorsSlice = colors.Length > 0 ? colors.Slice(line.Offset, line.Length) : default;
                
                GUILowLevel.DrawText(
                    rect.X + (rect.Width - line.Size.x) * horizontalAlignment, 
                    baseline + baselineOffset,
                    text.Slice(line.Offset, line.Length),
                    font,
                    size,
                    color,
                    scalesSlice,
                    offsetSlice,
                    rotationSlice,
                    colorsSlice,
                    characterSpacing,
                    wordSpacing);
                
                baselineOffset += line.Size.y;
            }
            
            s_Context.TextLineSet.Clear();
        }
        
        public static void Image(UIRect rect, float rotation, Texture texture, uint color)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.BindTexture(texture);
            GUILowLevel.DrawQuad(rect, EniGUIUtility.EncodeRotation(rotation), color);
            GUILowLevel.UnbindTexture();
        }
        
        public static void RoundedImagePixels(
            UIRect rect, 
            float rotation, 
            Texture texture,
            uint color, 
            float topLeft, 
            float topRight, 
            float bottomRight, 
            float bottomLeft)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.BindTexture(texture);
            
            GUILowLevel.DrawRoundedQuad(
                rect, 
                EniGUIUtility.EncodeRotation(rotation), 
                color,
                EniGUIUtility.EncodeRadiiPixels(
                    topLeft,
                    topRight,
                    bottomRight,
                    bottomLeft,
                    Mathf.Min(rect.Width, rect.Height) / 2)
            );
            
            GUILowLevel.UnbindTexture();
        }
        
        public static void RoundedImage(
            UIRect rect, 
            float rotation, 
            Texture texture,
            uint color, 
            float topLeft, 
            float topRight, 
            float bottomRight, 
            float bottomLeft)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.BindTexture(texture);
            
            GUILowLevel.DrawRoundedQuad(
                rect, 
                EniGUIUtility.EncodeRotation(rotation), 
                color, 
                EniGUIUtility.EncodeRadii(
                    topLeft,  
                    topRight, 
                    bottomRight, 
                    bottomLeft)
            );
            
            GUILowLevel.UnbindTexture();
        }
        
        public static void RoundedImage(UIRect rect, float rotation, Texture texture, uint color, uint radii)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.BindTexture(texture);
            
            GUILowLevel.DrawRoundedQuad(
                rect, 
                EniGUIUtility.EncodeRotation(rotation), 
                color, 
                radii);
            
            GUILowLevel.UnbindTexture();
        }
        
        public static void Quad(UIRect rect, float rotation, uint color)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.DrawQuad(rect, EniGUIUtility.EncodeRotation(rotation), color);
        }
        
        public static void RoundedQuadPixels(
            UIRect rect, 
            float rotation, 
            uint color, 
            float topLeft, 
            float topRight, 
            float bottomRight, 
            float bottomLeft)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.DrawRoundedQuad(
                rect, 
                EniGUIUtility.EncodeRotation(rotation), 
                color,
                EniGUIUtility.EncodeRadiiPixels(
                    topLeft,
                    topRight,
                    bottomRight,
                    bottomLeft,
                    Mathf.Min(rect.Width, rect.Height) / 2)
            );
        }
        
        public static void RoundedQuad(
            UIRect rect, 
            float rotation, 
            uint color, 
            float topLeft, 
            float topRight, 
            float bottomRight, 
            float bottomLeft)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.DrawRoundedQuad(
                rect, 
                EniGUIUtility.EncodeRotation(rotation), 
                color, 
                EniGUIUtility.EncodeRadii(
                    topLeft,  
                    topRight, 
                    bottomRight, 
                    bottomLeft)
            );
        }
        
        public static void RoundedQuad(UIRect rect, float rotation, uint color, uint radii)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.DrawRoundedQuad(
                rect, 
                EniGUIUtility.EncodeRotation(rotation), 
                color, 
                radii);
        }
        
        public static void Line(
            float2 startPoint, float2 endPoint, 
            Color32 startColor, Color32 endColor, 
            float thickness)
        {
            Polyline(
                stackalloc float2[] { startPoint, endPoint }, 
                stackalloc Color32[] { startColor, endColor}, 
                thickness);
        }
        
        public static void Bezier(
            float2 startPoint, float2 startControl, float2 endControl, float2 endPoint, int segmentCount,
            ReadOnlySpan<Color32> colors, float thickness)
        {
            Guard.BezierSegmentCount(segmentCount);
            
            Span<float2> points = stackalloc float2[segmentCount + 1];
            
            for (var i = 0; i <= segmentCount; i++)
            {
                var t = (float)i / segmentCount;
                
                points[i] = EniGUIUtility.EvaluateBezier(startPoint, startControl, endControl, endPoint, t);
            }
            
            Polyline(points, colors, thickness);
        }
        
        public static void Bezier(
            float2 startPoint, float2 startControl, float2 endControl, float2 endPoint, int segmentCount,
            Color32 startColor, Color32 endColor, float thickness)
        {
            Guard.BezierSegmentCount(segmentCount);
            
            Span<float2> points = stackalloc float2[segmentCount + 1];
            Span<Color32> colors = stackalloc Color32[segmentCount + 1];
            
            for (var i = 0; i <= segmentCount; i++)
            {
                var t = (float)i / segmentCount;
                
                points[i] = EniGUIUtility.EvaluateBezier(startPoint, startControl, endControl, endPoint, t);
                colors[i] = Color.Lerp(startColor, endColor, t);
            }
            
            Polyline(points, colors, thickness);
        }
        
        public static void Polyline(ReadOnlySpan<float2> points, ReadOnlySpan<Color32> colors, float thickness)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            Guard.PolylinePoints(points.Length);
            Guard.PolylinePointColorsCountUniform(points.Length, colors.Length);

            var pointsCount = points.Length * 2;
            var indexCount = (points.Length - 1) * 6;
            
            GeometryBuffer.EnsureCapacity(pointsCount, indexCount);
            
            unsafe
            {
                fixed (float2* pointPtr = points) 
                fixed (Color32* colorPtr = colors)
                fixed (UIVertex* vertexPtr = GeometryBuffer.Vertices)
                fixed (uint* indexPtr = GeometryBuffer.Indices)
                {
                    for (var i = 0; i < points.Length; i++)
                    {
                        var direction = float2.zero;
                        
                        if(i == points.Length - 1)
                            direction = pointPtr[i] - pointPtr[i - 1];
                        else
                            direction = pointPtr[i + 1] - pointPtr[i];
                        
                        var perpendicular = math.normalize(new float2(-direction.y, direction.x));
                        var offset = perpendicular * (thickness * 0.5f);
                        
                        var vertexIndex = i * 2;
                        
                        vertexPtr[vertexIndex].Position = pointPtr[i] + offset;
                        vertexPtr[vertexIndex].Color = colorPtr[i];
                        
                        vertexPtr[vertexIndex + 1].Position = pointPtr[i] - offset;
                        vertexPtr[vertexIndex + 1].Color = colorPtr[i];
                        
                        if (i < points.Length - 1)
                        {
                            var index = i * 6;
                            
                            indexPtr[index]     = (uint)vertexIndex;
                            indexPtr[index + 1] = (uint)(vertexIndex + 1);
                            indexPtr[index + 2] = (uint)(vertexIndex + 2);
                            
                            indexPtr[index + 3] = (uint)(vertexIndex + 1);
                            indexPtr[index + 4] = (uint)(vertexIndex + 3);
                            indexPtr[index + 5] = (uint)(vertexIndex + 2);
                        }
                    }
                }
            }
            
            GUILowLevel.DrawGeometry(
                GeometryBuffer.Vertices.AsSpan(0, pointsCount), 
                GeometryBuffer.Indices.AsSpan(0, indexCount));
        }
        
        public static void Geometry(ReadOnlySpan<UIVertex> vertexes, ReadOnlySpan<uint> indices)
        {
            Guard.ActiveState(s_Context, s_LayersPass.Layer);
            
            GUILowLevel.DrawGeometry(vertexes, indices);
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
