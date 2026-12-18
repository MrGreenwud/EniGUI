using System;
using UnityEngine;
using UnityEngine.Rendering;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Assertions;
using EniLife;
using EniGUI.Internal;
using EniGUI.LowLevel;
using UIVertex = EniGUI.LowLevel.UIVertex;

namespace EniGUI
{
    public readonly struct Layer
    {
        public static readonly Layer Empty = new(null, -1);

        private readonly LayerSet m_Set;
        internal readonly int Index;

        internal CommandBuffer Buffer => m_Set[Index];
        
        public bool Valid => m_Set != null && m_Set.Used(Index);
        public bool Dirty => m_Set.Dirty(Index);

        public Layer(LayerSet set, int index)
        {
            m_Set = set;
            Index = index;
        }

        public void MarkDirty() => m_Set.MarkDirty(Index);
        public void MarkClear() => m_Set.MarkClear(Index);
        public void Release() => m_Set.Release(Index);

        public bool Equals(Layer other)
        {
            return ReferenceEquals(m_Set, other.m_Set)
                   && Index == other.Index;
        }
    }
    
    public sealed class LayerSet : IDisposable
    {
        public const int CAPACITY = 64;
        
        private readonly CommandBuffer[] m_Layers = new CommandBuffer[CAPACITY];

        private ulong m_Used;
        private ulong m_Dirty = ulong.MaxValue;

        public CommandBuffer this[int layer]
        {
            get
            {
                Assert.IsTrue(Used(layer), "Layer is not allocated");
                return m_Layers[layer];
            }
        }

        public int Acquire()
        {
            var free = ~m_Used;
            
            if (free == 0)
                return -1;

            var layer = 0;

            while (((free >> layer) & 1UL) == 0)
                layer++;
            
            m_Used |= 1UL << layer;
            m_Dirty |= 1UL << layer;
            m_Layers[layer] ??= new CommandBuffer {  name = $"EniGUI Layer {layer}" };
            return layer;
        }
        public void Release(int layer)
        {   
            Assert.IsTrue(Used(layer), "Layer is not allocated");
            
            m_Layers[layer].Clear();
            m_Used &= ~(1UL << layer);
            m_Dirty &= ~(1UL << layer);
        }

        public bool Used(int layer) => ((m_Used >> layer) & 1UL) != 0;
        public bool Dirty(int layer) => ((m_Dirty >> layer) & 1UL) != 0;
        
        public void MarkDirty(int layer) => m_Dirty |= 1UL << layer;
        public void MarkClear(int layer) => m_Dirty &= ~(1UL << layer);
        public void MarkAllDirty() => m_Dirty = ulong.MaxValue;

        public void Dispose()
        {
            foreach (var layer in m_Layers)
                layer?.Dispose();
            
            m_Used = 0;
        }
    }
    
    public sealed class GUIContext : IDisposable
    {
        internal Matrix4x4 ViewProjection { get; private set; }

        internal readonly RenderTargetIdentifier[] MultipleTexture;

        internal readonly LayerSet LayerSet;
        internal readonly CommandBuffer DummpyBuffer;
        
        internal readonly ComputeBuffer ElementComputeBuffer;
        internal readonly ComputeBuffer VertexComputeBuffer;
        internal readonly ComputeBuffer IndexComputeBuffer;
        internal readonly ComputeBuffer ClipComputeBuffer;
        
        internal readonly ElementSet ElementSet;
        internal readonly GeometrySet GeometrySet;
        internal readonly TextureSet TextureSet;
        internal readonly TextLineSet TextLineSet;
        
        internal readonly BatchSet ElementBatchSet;
        internal readonly BatchSet VertexBatchSet;
        internal readonly BatchSet IndexBatchSet;
        
        internal readonly DrawCommandSet DrawCommandSet;
        
        internal readonly IDStack IDStack;
        internal readonly ClipSet ClipSet;

        internal readonly GUIInputTracker InputTracker;
        internal readonly GUIHitTracker HitTracker;

        internal readonly IStateHandler<GUIInputTracker.Input> InputHandler;
        internal readonly IStateHandler<GUIHitTracker.Hit> HitHandler;
        
        internal HitContext PreviousHitContext; 
        
        internal RenderTexture DummyDepth { get; private set; }

        public RenderTexture Color { get; private set; }
        public RenderTexture ID { get; private set; }

        internal GUIDrawContext DrawContext(Layer layer) => new(
            ViewProjection,
            MultipleTexture, 
            Color,
            ID,
            DummyDepth, 
            ElementComputeBuffer, 
            VertexComputeBuffer,
            IndexComputeBuffer,
            ClipComputeBuffer,
            layer.Buffer,
            ElementSet, 
            GeometrySet,
            TextureSet,
            ElementBatchSet,
            VertexBatchSet,
            IndexBatchSet,
            DrawCommandSet,
            ClipSet,
            IDStack);

        public GUIContext(
            Matrix4x4 viewProjection, 
            uint width, 
            uint height,
            int maxElementPerBatch,
            int maxVertexPerBatch,
            int maxIndexPerBatch,
            IStateHandler<GUIInputTracker.Input> inputHandler,
            IStateHandler<GUIHitTracker.Hit> hitHandler)
        {
            MultipleTexture = new RenderTargetIdentifier[2];
            
            LayerSet = new();
            DummpyBuffer = new CommandBuffer {  name = $"EniGUI Dummpy Buffer" };
            
            ElementComputeBuffer = new(maxElementPerBatch, UnsafeUtility.SizeOf<UIElement>());
            VertexComputeBuffer = new(maxVertexPerBatch, UnsafeUtility.SizeOf<UIVertex>());
            IndexComputeBuffer = new(maxIndexPerBatch, UnsafeUtility.SizeOf<UIIndex>());
            ClipComputeBuffer = new(ClipSet.MAX_COUNT, sizeof(int) * 4);
            
            TextLineSet = new();
            ElementSet = new();
            GeometrySet = new();
            TextureSet = new();
            
            ElementBatchSet = new(maxElementPerBatch);
            VertexBatchSet = new(maxVertexPerBatch);
            IndexBatchSet = new(maxIndexPerBatch);
            
            DrawCommandSet = new();
            
            IDStack = new();
            ClipSet = new();

            InputTracker = new();
            HitTracker = new();
            
            InputHandler = inputHandler;
            HitHandler = hitHandler;
            
            Resize(viewProjection, width, height);
        }

        public Layer AcquireLayer() => new(LayerSet, LayerSet.Acquire());
        public void MarkAllDirty() => LayerSet.MarkAllDirty();

        public void Resize(uint width, uint height)
        {
            Matrix4x4 viewProjection = new();
            viewProjection.m00 = 2f / width;
            viewProjection.m11 = 2f / height;
            viewProjection.m22 = 1f;
            viewProjection.m33 = 1f;
            viewProjection.m03 = -1f;
            viewProjection.m13 = -1f;

            Resize(viewProjection, width, height);
        }

        public void Resize(Matrix4x4 viewProjection, uint width, uint height)
        {
            Color?.Dispose();
            ID?.Dispose();
            DummyDepth?.Dispose();

            Color = new((int)width, (int)height, 0, RenderTextureFormat.ARGB32);
            ID = new((int)width, (int)height, 0, RenderTextureFormat.RG32);
            DummyDepth = new((int)width, (int)height, 0, RenderTextureFormat.R16);

            Color.hideFlags = HideFlags.DontSave;
            ID.hideFlags = HideFlags.DontSave;
            DummyDepth.hideFlags = HideFlags.DontSave;

            MultipleTexture[0] = Color;
            MultipleTexture[1] = ID;

            ViewProjection = viewProjection;
            LayerSet.MarkAllDirty();
        }

        public void Clear()
        {
            ElementSet.Clear();
            GeometrySet.Clear();
            IndexBatchSet.Clear();
            TextureSet.Clear();
            DummpyBuffer.Clear();
            
            IDStack.Reset();
            ClipSet.Reset();
        }

        public void Dispose()
        {
            MultipleTexture[0] = default;
            MultipleTexture[1] = default;

            Color.Dispose();
            ID.Dispose();
            DummyDepth.Dispose();

            LayerSet.Dispose();
            
            DummpyBuffer.Release();
            
            ElementComputeBuffer.Release();
            VertexComputeBuffer.Release();
            IndexComputeBuffer.Release();
            
            ClipComputeBuffer.Release();
            
            ElementSet.Dispose();
            GeometrySet.Dispose();
        }
    }
}

namespace EniGUI.LowLevel
{
    public readonly struct GUIDrawContext
    {
        public readonly Matrix4x4 ViewProjection;
        
        public readonly RenderTargetIdentifier[] MultipleTexture;
        public readonly RenderTexture Color;
        public readonly RenderTexture ID;
        public readonly RenderTexture DummyDepth;
        
        public readonly ComputeBuffer ElementComputeBuffer;
        public readonly ComputeBuffer VertexComputeBuffer;
        public readonly ComputeBuffer IndexComputeBuffer;
        public readonly ComputeBuffer ClipsComputeBuffer;
        public readonly CommandBuffer CommandBuffer;
        
        public readonly ElementSet ElementSet;
        public readonly GeometrySet GeometrySet;
        public readonly TextureSet TextureSet;
        
        public readonly BatchSet ElementBatchSet;
        public readonly BatchSet VertexBatchSet;
        public readonly BatchSet IndexBatchSet;
        
        public readonly DrawCommandSet DrawCommandSet;

        public readonly ClipSet ClipSet;
        public readonly IDStack IDStack;

        public GUIDrawContext(
            Matrix4x4 viewProjection, 
            RenderTargetIdentifier[] multipleTexture,
            RenderTexture color,
            RenderTexture id,
            RenderTexture dummyDepth,
            ComputeBuffer elementComputeBuffer,
            ComputeBuffer vertexComputeBuffer,
            ComputeBuffer indexComputeBuffer,
            ComputeBuffer clipsComputeBuffer,
            CommandBuffer commandBuffer,
            ElementSet elementSet,
            GeometrySet geometrySet,
            TextureSet textureSet,
            BatchSet elementBatchSet,
            BatchSet vertexBatchSet,
            BatchSet indexBatchSet,
            DrawCommandSet drawCommandSet, 
            ClipSet clipSet,
            IDStack idStack)
        {
            ViewProjection = viewProjection; 
            
            MultipleTexture = multipleTexture;
            Color = color;
            ID = id;
            DummyDepth = dummyDepth;
            
            ElementComputeBuffer = elementComputeBuffer;
            VertexComputeBuffer = vertexComputeBuffer;
            IndexComputeBuffer = indexComputeBuffer;
            ClipsComputeBuffer = clipsComputeBuffer;
            CommandBuffer = commandBuffer;
            
            ElementSet = elementSet;
            GeometrySet = geometrySet;
            TextureSet = textureSet;
            
            ElementBatchSet = elementBatchSet;
            VertexBatchSet = vertexBatchSet;
            IndexBatchSet = indexBatchSet;
            
            DrawCommandSet = drawCommandSet;
            
            ClipSet = clipSet;
            IDStack = idStack;
        }
    }
}
