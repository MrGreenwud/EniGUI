using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EniGUI
{
    internal static class HitContextExtension
    {
        public static HitContext Accumulate(in this HitContext context,
            GUIHitTracker.Hit hit, Layer targetLayer)
        {
            var hover = Resolve(hit.Hover, targetLayer, context.Hit.Hover, context.HoverLayer);
            var active = Resolve(hit.Active, targetLayer, context.Hit.Active, context.ActiveLayer);
            var focus = Resolve(hit.Focus, targetLayer, context.Hit.Focus, context.FocusLayer);
            var clicked = Resolve(hit.Clicked, targetLayer, context.Hit.Clicked, context.ClickLayer);

            return new(
                new(hover.Item1, active.Item1, focus.Item1, clicked.Item1),
                hover.Item2, active.Item2, focus.Item2, clicked.Item2);
        }

        public static void MarkDirtyLayersIfChanged(in HitContext previous, in HitContext current)
        {
            MarkDirtyLayerIfChanged(previous.Hit.Hover, previous.HoverLayer, current.Hit.Hover, current.HoverLayer);
            MarkDirtyLayerIfChanged(previous.Hit.Active, previous.ActiveLayer, current.Hit.Active, current.ActiveLayer);
            MarkDirtyLayerIfChanged(previous.Hit.Focus, previous.FocusLayer, current.Hit.Focus, current.FocusLayer);
            MarkDirtyLayerIfChanged(previous.Hit.Clicked, previous.ClickLayer, current.Hit.Clicked, current.ClickLayer);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void MarkDirtyLayerIfChanged(uint previousID, Layer previousLayer, uint currentID, Layer currentLayer)
        {
            if (previousID == currentID)
                return;
            
            Debug.Log($"{previousID}, {currentID}");
            
            if(previousLayer.Valid) 
                previousLayer.MarkDirty();
                
            if(currentLayer.Valid) 
                currentLayer.MarkDirty();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ValueTuple<uint, Layer> Resolve(
            uint incomingId, Layer targetLayer,
            uint accumulatedId, Layer accumulatedLayer)
        {
            return incomingId != accumulatedId 
                ? new (incomingId, targetLayer)
                : new (accumulatedId, accumulatedLayer);
        }
    }
}