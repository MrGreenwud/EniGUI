namespace EniGUI
{
    public sealed class GUIHitHandler : IStateHandler<GUIHitTracker.Hit>
    {
        public GUIHitTracker.Hit Handle()
        {
            var previousHit = GUI.Hit.Current;
            var inputState = GUI.Input;
            
            var hover = GUI.PickID(inputState.Pointer);
            var active = previousHit.Active;
            var focus = previousHit.Focus;
            
            uint clicked = 0;

            if (inputState.Held(GUIKeyCode.Mouse0) || inputState.Held(GUIKeyCode.Mouse1))
                active = hover;
            
            if (inputState.Released(GUIKeyCode.Mouse0) || inputState.Released(GUIKeyCode.Mouse1))
            {
                focus = hover;
                clicked = active == hover ? hover : 0;
                active = 0;
            }
            
            return new(hover, active, focus, clicked);
        }
    }
}