using System.Runtime.CompilerServices;
using UnityEngine;

namespace EniGUI
{
    public sealed class LegacyRuntimeGUIInputHandler : IStateHandler<GUIInputTracker.Input>
    {
        private static readonly KeyCode[] s_KeyCodes =
        {
            KeyCode.Backspace,
            KeyCode.Tab,
            KeyCode.Clear,
            KeyCode.Return,
            KeyCode.Pause,
            KeyCode.Escape,
            KeyCode.Space,

            KeyCode.Exclaim,
            KeyCode.DoubleQuote,
            KeyCode.Hash,
            KeyCode.Dollar,
            KeyCode.Percent,
            KeyCode.Ampersand,
            KeyCode.Quote,
            KeyCode.LeftParen,
            KeyCode.RightParen,
            KeyCode.Asterisk,
            KeyCode.Plus,
            KeyCode.Comma,
            KeyCode.Minus,
            KeyCode.Period,
            KeyCode.Slash,
            KeyCode.Colon,
            KeyCode.Semicolon,
            KeyCode.Less,
            KeyCode.Equals,
            KeyCode.Greater,
            KeyCode.Question,
            KeyCode.At,
            KeyCode.LeftBracket,
            KeyCode.Backslash,
            KeyCode.RightBracket,
            KeyCode.Caret,
            KeyCode.Underscore,
            KeyCode.BackQuote,
            KeyCode.LeftCurlyBracket,
            KeyCode.Pipe,
            KeyCode.RightCurlyBracket,
            KeyCode.Tilde,

            KeyCode.Alpha0,
            KeyCode.Alpha1,
            KeyCode.Alpha2,
            KeyCode.Alpha3,
            KeyCode.Alpha4,
            KeyCode.Alpha5,
            KeyCode.Alpha6,
            KeyCode.Alpha7,
            KeyCode.Alpha8,
            KeyCode.Alpha9,

            KeyCode.A,
            KeyCode.B,
            KeyCode.C,
            KeyCode.D,
            KeyCode.E,
            KeyCode.F,
            KeyCode.G,
            KeyCode.H,
            KeyCode.I,
            KeyCode.J,
            KeyCode.K,
            KeyCode.L,
            KeyCode.M,
            KeyCode.N,
            KeyCode.O,
            KeyCode.P,
            KeyCode.Q,
            KeyCode.R,
            KeyCode.S,
            KeyCode.T,
            KeyCode.U,
            KeyCode.V,
            KeyCode.W,
            KeyCode.X,
            KeyCode.Y,
            KeyCode.Z,

            KeyCode.Delete,

            KeyCode.Keypad0,
            KeyCode.Keypad1,
            KeyCode.Keypad2,
            KeyCode.Keypad3,
            KeyCode.Keypad4,
            KeyCode.Keypad5,
            KeyCode.Keypad6,
            KeyCode.Keypad7,
            KeyCode.Keypad8,
            KeyCode.Keypad9,
            KeyCode.KeypadPeriod,
            KeyCode.KeypadDivide,
            KeyCode.KeypadMultiply,
            KeyCode.KeypadMinus,
            KeyCode.KeypadPlus,
            KeyCode.KeypadEnter,
            KeyCode.KeypadEquals,

            KeyCode.UpArrow,
            KeyCode.DownArrow,
            KeyCode.RightArrow,
            KeyCode.LeftArrow,
            KeyCode.Insert,
            KeyCode.Home,
            KeyCode.End,
            KeyCode.PageUp,
            KeyCode.PageDown,

            KeyCode.F1,
            KeyCode.F2,
            KeyCode.F3,
            KeyCode.F4,
            KeyCode.F5,
            KeyCode.F6,
            KeyCode.F7,
            KeyCode.F8,
            KeyCode.F9,
            KeyCode.F10,
            KeyCode.F11,
            KeyCode.F12,
            KeyCode.F13,
            KeyCode.F14,
            KeyCode.F15,
            KeyCode.F16,
            KeyCode.F17,
            KeyCode.F18,
            KeyCode.F19,
            KeyCode.F20,
            KeyCode.F21,
            KeyCode.F22,
            KeyCode.F23,
            KeyCode.F24,

            KeyCode.Numlock,
            KeyCode.CapsLock,
            KeyCode.ScrollLock,
            KeyCode.RightShift,
            KeyCode.LeftShift,
            KeyCode.RightControl,
            KeyCode.LeftControl,
            KeyCode.RightAlt,
            KeyCode.LeftAlt,
            KeyCode.RightCommand,
            KeyCode.LeftCommand,
            KeyCode.LeftWindows,
            KeyCode.RightWindows,
            KeyCode.AltGr,
            KeyCode.Help,
            KeyCode.Print,
            KeyCode.SysReq,
            KeyCode.Break,
            KeyCode.Menu,

            KeyCode.JoystickButton0,
            KeyCode.JoystickButton1,
            KeyCode.JoystickButton2,
            KeyCode.JoystickButton3,
            KeyCode.JoystickButton4,
            KeyCode.JoystickButton5,
            KeyCode.JoystickButton6,
            KeyCode.JoystickButton7,
            KeyCode.JoystickButton8,
            KeyCode.JoystickButton9,
            KeyCode.JoystickButton10,
            KeyCode.JoystickButton11,
            KeyCode.JoystickButton12,
            KeyCode.JoystickButton13,
            KeyCode.JoystickButton14,
            KeyCode.JoystickButton15,
            KeyCode.JoystickButton16,
            KeyCode.JoystickButton17,
            KeyCode.JoystickButton18,
            KeyCode.JoystickButton19
        };
        
        public GUIInputTracker.Input Handle()
        {
            var input = new GUIInputTracker.Input();
            
            UpdateMouseInputs(ref input);
            UpdateKeyInputs(ref input);
            
            return input;
        }

        private void UpdateMouseInputs(ref GUIInputTracker.Input input)
        {
            input.Pointer = Input.mousePosition;
            input.PointerDelta = Input.mousePositionDelta;
            input.Scroll = Input.mouseScrollDelta;
            
            UpdateMouseButtonState(ref input, 0, GUIKeyCode.Mouse0);
            UpdateMouseButtonState(ref input, 1, GUIKeyCode.Mouse1);
            UpdateMouseButtonState(ref input, 2, GUIKeyCode.Mouse2);
            UpdateMouseButtonState(ref input, 3, GUIKeyCode.Mouse3);
            UpdateMouseButtonState(ref input, 4, GUIKeyCode.Mouse4);
            UpdateMouseButtonState(ref input, 5, GUIKeyCode.Mouse5);
            UpdateMouseButtonState(ref input, 6, GUIKeyCode.Mouse6);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void UpdateKeyInputs(ref GUIInputTracker.Input input)
        {
            foreach (var key in s_KeyCodes)
                UpdateKeyState(ref input, key);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void UpdateMouseButtonState(ref GUIInputTracker.Input input, int button, GUIKeyCode key)
        {
            if(Input.GetMouseButtonDown(button)) 
                input.Held.Set(key);

            if (Input.GetMouseButton(button))
                input.Pressed.Set(key);
            
            if (Input.GetMouseButtonUp(button))
            {
                input.Held.Remove(key);
                input.Pressed.Remove(key);
                input.Released.Set(key);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void UpdateKeyState(ref GUIInputTracker.Input input, KeyCode key)
        {
            var guiKey = GUIKeyMap.Resolve(key);
            
            if (Input.GetKeyDown(key))
                input.Held.Set(guiKey);

            if (Input.GetKey(key))
                input.Pressed.Set(guiKey);

            if (Input.GetKeyUp(key))
            {
                input.Held.Remove(guiKey);
                input.Pressed.Remove(guiKey);
                input.Released.Set(guiKey);
            }
        }
    }
}