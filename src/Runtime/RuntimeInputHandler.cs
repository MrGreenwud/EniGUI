namespace EniGUI
{
    public static class RuntimeInputHandler
    {
        public enum Backend
        {
            Legacy,
            New
        }
        
        public static IStateHandler<GUIInputTracker.Input> Create(Backend backend)
        {
            return backend == Backend.Legacy 
                ? new LegacyRuntimeGUIInputHandler() 
                : new NewInputRuntimeGUIInputHandler();
        }
    }
}