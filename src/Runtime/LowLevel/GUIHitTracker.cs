namespace EniGUI
{
    public sealed class GUIHitTracker : RingedHistory<GUIHitTracker.Hit>
    {
        public readonly struct Hit
        {
            public readonly uint Hover;
            public readonly uint Active;
            public readonly uint Focus;
            public readonly uint Clicked;

            public Hit(
                uint hover, 
                uint active,
                uint focus,
                uint clicked)
            {
                Hover = hover;
                Active = active;
                Focus = focus;
                Clicked = clicked;
            }
        }

        private const int HISTORY_SIZE = 4;

        public GUIHitTracker() : base(HISTORY_SIZE) { }
    }
}