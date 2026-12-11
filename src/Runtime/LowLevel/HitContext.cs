namespace EniGUI
{
    internal readonly struct HitContext
    {
        public readonly GUIHitTracker.Hit Hit;
        
        public readonly Layer HoverLayer;
        public readonly Layer ActiveLayer;
        public readonly Layer FocusLayer;
        public readonly Layer ClickLayer;
        
        public static readonly HitContext Empty = new(
            new(0, 0, 0, 0), 
            Layer.Empty, Layer.Empty, Layer.Empty, Layer.Empty);
        
        public HitContext(
            GUIHitTracker.Hit hit, 
            Layer hoverLayer,
            Layer activeLayer,
            Layer focusLayer,
            Layer clickLayer)
        {
            Hit = hit;
            
            HoverLayer = hoverLayer;
            ActiveLayer = activeLayer;
            FocusLayer = focusLayer;
            ClickLayer = clickLayer;
        }

        public static Layer LayerOf(
            uint id,
            uint hoverID, 
            Layer hoverLayer, 
            in HitContext previous)
        {
            if (id == hoverID)              return hoverLayer;
            if (id == previous.Hit.Hover)   return previous.HoverLayer;
            if (id == previous.Hit.Active)  return previous.ActiveLayer;
            if (id == previous.Hit.Focus)   return previous.FocusLayer;
            if (id == previous.Hit.Clicked) return previous.ClickLayer;
            
            return Layer.Empty;
        }
    }
}