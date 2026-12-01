using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EniGUI
{
    public static class GUIKeyMap
    {
        private const int KEY_CODE_COUNT = 680;
        
        private static GUIKeyCode[] s_LegacyKeyMap;
        private static GUIKeyCode[] s_NewKeyMap;

        public static GUIKeyCode Resolve(KeyCode key)
        {
            s_LegacyKeyMap ??= BuildLegacyKeyMap();

            var index = (int)key;
            
            if ((uint)index >= (uint)s_LegacyKeyMap.Length)
                return GUIKeyCode.None;
            
            return s_LegacyKeyMap[index];
        }
        public static GUIKeyCode Resolve(Key key)
        {
            s_NewKeyMap ??= BuildNewKeyMap();

            var index = (int)key;
            
            if ((uint)index >= (uint)s_NewKeyMap.Length)
                return GUIKeyCode.None;
            
            return s_NewKeyMap[index];
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static GUIKeyCode[] BuildLegacyKeyMap()
        {
            GUIKeyCode[] map = new GUIKeyCode[KEY_CODE_COUNT];

            // --- None ---
            map[(int)KeyCode.None] = GUIKeyCode.None;

            // --- ����������� / ��������� ---
            map[(int)KeyCode.Backspace] = GUIKeyCode.Backspace;
            map[(int)KeyCode.Tab] = GUIKeyCode.Tab;
            map[(int)KeyCode.Clear] = GUIKeyCode.Clear;
            map[(int)KeyCode.Return] = GUIKeyCode.Return;
            map[(int)KeyCode.Pause] = GUIKeyCode.Pause;
            map[(int)KeyCode.Escape] = GUIKeyCode.Escape;
            map[(int)KeyCode.Space] = GUIKeyCode.Space;

            // --- ������� ---
            map[(int)KeyCode.Exclaim] = GUIKeyCode.Exclaim;
            map[(int)KeyCode.DoubleQuote] = GUIKeyCode.DoubleQuote;
            map[(int)KeyCode.Hash] = GUIKeyCode.Hash;
            map[(int)KeyCode.Dollar] = GUIKeyCode.Dollar;
            map[(int)KeyCode.Percent] = GUIKeyCode.Percent;
            map[(int)KeyCode.Ampersand] = GUIKeyCode.Ampersand;
            map[(int)KeyCode.Quote] = GUIKeyCode.Quote;
            map[(int)KeyCode.LeftParen] = GUIKeyCode.LeftParen;
            map[(int)KeyCode.RightParen] = GUIKeyCode.RightParen;
            map[(int)KeyCode.Asterisk] = GUIKeyCode.Asterisk;
            map[(int)KeyCode.Plus] = GUIKeyCode.Plus;
            map[(int)KeyCode.Comma] = GUIKeyCode.Comma;
            map[(int)KeyCode.Minus] = GUIKeyCode.Minus;
            map[(int)KeyCode.Period] = GUIKeyCode.Period;
            map[(int)KeyCode.Slash] = GUIKeyCode.Slash;
            map[(int)KeyCode.Colon] = GUIKeyCode.Colon;
            map[(int)KeyCode.Semicolon] = GUIKeyCode.Semicolon;
            map[(int)KeyCode.Less] = GUIKeyCode.Less;
            map[(int)KeyCode.Equals] = GUIKeyCode.Equals;
            map[(int)KeyCode.Greater] = GUIKeyCode.Greater;
            map[(int)KeyCode.Question] = GUIKeyCode.Question;
            map[(int)KeyCode.At] = GUIKeyCode.At;
            map[(int)KeyCode.LeftBracket] = GUIKeyCode.LeftBracket;
            map[(int)KeyCode.Backslash] = GUIKeyCode.Backslash;
            map[(int)KeyCode.RightBracket] = GUIKeyCode.RightBracket;
            map[(int)KeyCode.Caret] = GUIKeyCode.Caret;
            map[(int)KeyCode.Underscore] = GUIKeyCode.Underscore;
            map[(int)KeyCode.BackQuote] = GUIKeyCode.BackQuote;
            map[(int)KeyCode.LeftCurlyBracket] = GUIKeyCode.LeftCurlyBracket;
            map[(int)KeyCode.Pipe] = GUIKeyCode.Pipe;
            map[(int)KeyCode.RightCurlyBracket] = GUIKeyCode.RightCurlyBracket;
            map[(int)KeyCode.Tilde] = GUIKeyCode.Tilde;

            // --- ����� �������� ���� ---
            map[(int)KeyCode.Alpha0] = GUIKeyCode.Alpha0;
            map[(int)KeyCode.Alpha1] = GUIKeyCode.Alpha1;
            map[(int)KeyCode.Alpha2] = GUIKeyCode.Alpha2;
            map[(int)KeyCode.Alpha3] = GUIKeyCode.Alpha3;
            map[(int)KeyCode.Alpha4] = GUIKeyCode.Alpha4;
            map[(int)KeyCode.Alpha5] = GUIKeyCode.Alpha5;
            map[(int)KeyCode.Alpha6] = GUIKeyCode.Alpha6;
            map[(int)KeyCode.Alpha7] = GUIKeyCode.Alpha7;
            map[(int)KeyCode.Alpha8] = GUIKeyCode.Alpha8;
            map[(int)KeyCode.Alpha9] = GUIKeyCode.Alpha9;

            // --- ����� ---
            map[(int)KeyCode.A] = GUIKeyCode.A;
            map[(int)KeyCode.B] = GUIKeyCode.B;
            map[(int)KeyCode.C] = GUIKeyCode.C;
            map[(int)KeyCode.D] = GUIKeyCode.D;
            map[(int)KeyCode.E] = GUIKeyCode.E;
            map[(int)KeyCode.F] = GUIKeyCode.F;
            map[(int)KeyCode.G] = GUIKeyCode.G;
            map[(int)KeyCode.H] = GUIKeyCode.H;
            map[(int)KeyCode.I] = GUIKeyCode.I;
            map[(int)KeyCode.J] = GUIKeyCode.J;
            map[(int)KeyCode.K] = GUIKeyCode.K;
            map[(int)KeyCode.L] = GUIKeyCode.L;
            map[(int)KeyCode.M] = GUIKeyCode.M;
            map[(int)KeyCode.N] = GUIKeyCode.N;
            map[(int)KeyCode.O] = GUIKeyCode.O;
            map[(int)KeyCode.P] = GUIKeyCode.P;
            map[(int)KeyCode.Q] = GUIKeyCode.Q;
            map[(int)KeyCode.R] = GUIKeyCode.R;
            map[(int)KeyCode.S] = GUIKeyCode.S;
            map[(int)KeyCode.T] = GUIKeyCode.T;
            map[(int)KeyCode.U] = GUIKeyCode.U;
            map[(int)KeyCode.V] = GUIKeyCode.V;
            map[(int)KeyCode.W] = GUIKeyCode.W;
            map[(int)KeyCode.X] = GUIKeyCode.X;
            map[(int)KeyCode.Y] = GUIKeyCode.Y;
            map[(int)KeyCode.Z] = GUIKeyCode.Z;

            map[(int)KeyCode.Delete] = GUIKeyCode.Delete;

            // --- Numpad ---
            map[(int)KeyCode.Keypad0] = GUIKeyCode.Keypad0;
            map[(int)KeyCode.Keypad1] = GUIKeyCode.Keypad1;
            map[(int)KeyCode.Keypad2] = GUIKeyCode.Keypad2;
            map[(int)KeyCode.Keypad3] = GUIKeyCode.Keypad3;
            map[(int)KeyCode.Keypad4] = GUIKeyCode.Keypad4;
            map[(int)KeyCode.Keypad5] = GUIKeyCode.Keypad5;
            map[(int)KeyCode.Keypad6] = GUIKeyCode.Keypad6;
            map[(int)KeyCode.Keypad7] = GUIKeyCode.Keypad7;
            map[(int)KeyCode.Keypad8] = GUIKeyCode.Keypad8;
            map[(int)KeyCode.Keypad9] = GUIKeyCode.Keypad9;
            map[(int)KeyCode.KeypadPeriod] = GUIKeyCode.KeypadPeriod;
            map[(int)KeyCode.KeypadDivide] = GUIKeyCode.KeypadDivide;
            map[(int)KeyCode.KeypadMultiply] = GUIKeyCode.KeypadMultiply;
            map[(int)KeyCode.KeypadMinus] = GUIKeyCode.KeypadMinus;
            map[(int)KeyCode.KeypadPlus] = GUIKeyCode.KeypadPlus;
            map[(int)KeyCode.KeypadEnter] = GUIKeyCode.KeypadEnter;
            map[(int)KeyCode.KeypadEquals] = GUIKeyCode.KeypadEquals;

            // --- ��������� ---
            map[(int)KeyCode.UpArrow] = GUIKeyCode.UpArrow;
            map[(int)KeyCode.DownArrow] = GUIKeyCode.DownArrow;
            map[(int)KeyCode.RightArrow] = GUIKeyCode.RightArrow;
            map[(int)KeyCode.LeftArrow] = GUIKeyCode.LeftArrow;
            map[(int)KeyCode.Insert] = GUIKeyCode.Insert;
            map[(int)KeyCode.Home] = GUIKeyCode.Home;
            map[(int)KeyCode.End] = GUIKeyCode.End;
            map[(int)KeyCode.PageUp] = GUIKeyCode.PageUp;
            map[(int)KeyCode.PageDown] = GUIKeyCode.PageDown;

            // --- �������������� ---
            map[(int)KeyCode.F1] = GUIKeyCode.F1;
            map[(int)KeyCode.F2] = GUIKeyCode.F2;
            map[(int)KeyCode.F3] = GUIKeyCode.F3;
            map[(int)KeyCode.F4] = GUIKeyCode.F4;
            map[(int)KeyCode.F5] = GUIKeyCode.F5;
            map[(int)KeyCode.F6] = GUIKeyCode.F6;
            map[(int)KeyCode.F7] = GUIKeyCode.F7;
            map[(int)KeyCode.F8] = GUIKeyCode.F8;
            map[(int)KeyCode.F9] = GUIKeyCode.F9;
            map[(int)KeyCode.F10] = GUIKeyCode.F10;
            map[(int)KeyCode.F11] = GUIKeyCode.F11;
            map[(int)KeyCode.F12] = GUIKeyCode.F12;
            map[(int)KeyCode.F13] = GUIKeyCode.F13;
            map[(int)KeyCode.F14] = GUIKeyCode.F14;
            map[(int)KeyCode.F15] = GUIKeyCode.F15;
            map[(int)KeyCode.F16] = GUIKeyCode.F16;
            map[(int)KeyCode.F17] = GUIKeyCode.F17;
            map[(int)KeyCode.F18] = GUIKeyCode.F18;
            map[(int)KeyCode.F19] = GUIKeyCode.F19;
            map[(int)KeyCode.F20] = GUIKeyCode.F20;
            map[(int)KeyCode.F21] = GUIKeyCode.F21;
            map[(int)KeyCode.F22] = GUIKeyCode.F22;
            map[(int)KeyCode.F23] = GUIKeyCode.F23;
            map[(int)KeyCode.F24] = GUIKeyCode.F24;

            // --- ������������ / ��������� ---
            map[(int)KeyCode.Numlock] = GUIKeyCode.Numlock;
            map[(int)KeyCode.CapsLock] = GUIKeyCode.CapsLock;
            map[(int)KeyCode.ScrollLock] = GUIKeyCode.ScrollLock;
            map[(int)KeyCode.RightShift] = GUIKeyCode.RightShift;
            map[(int)KeyCode.LeftShift] = GUIKeyCode.LeftShift;
            map[(int)KeyCode.RightControl] = GUIKeyCode.RightControl;
            map[(int)KeyCode.LeftControl] = GUIKeyCode.LeftControl;
            map[(int)KeyCode.RightAlt] = GUIKeyCode.RightAlt;
            map[(int)KeyCode.LeftAlt] = GUIKeyCode.LeftAlt;
            map[(int)KeyCode.RightCommand] = GUIKeyCode.RightCommand;
            map[(int)KeyCode.LeftCommand] = GUIKeyCode.LeftCommand;
            map[(int)KeyCode.LeftWindows] = GUIKeyCode.LeftWindows;
            map[(int)KeyCode.RightWindows] = GUIKeyCode.RightWindows;
            map[(int)KeyCode.AltGr] = GUIKeyCode.AltGr;
            map[(int)KeyCode.Help] = GUIKeyCode.Help;
            map[(int)KeyCode.Print] = GUIKeyCode.Print;
            map[(int)KeyCode.SysReq] = GUIKeyCode.SysReq;
            map[(int)KeyCode.Break] = GUIKeyCode.Break;
            map[(int)KeyCode.Menu] = GUIKeyCode.Menu;

            // --- ������ ���� ---
            map[(int)KeyCode.Mouse0] = GUIKeyCode.Mouse0;
            map[(int)KeyCode.Mouse1] = GUIKeyCode.Mouse1;
            map[(int)KeyCode.Mouse2] = GUIKeyCode.Mouse2;
            map[(int)KeyCode.Mouse3] = GUIKeyCode.Mouse3;
            map[(int)KeyCode.Mouse4] = GUIKeyCode.Mouse4;
            map[(int)KeyCode.Mouse5] = GUIKeyCode.Mouse5;
            map[(int)KeyCode.Mouse6] = GUIKeyCode.Mouse6;

            // --- ������� (����, 20 ������) ---
            map[(int)KeyCode.JoystickButton0] = GUIKeyCode.JoystickButton0;
            map[(int)KeyCode.JoystickButton1] = GUIKeyCode.JoystickButton1;
            map[(int)KeyCode.JoystickButton2] = GUIKeyCode.JoystickButton2;
            map[(int)KeyCode.JoystickButton3] = GUIKeyCode.JoystickButton3;
            map[(int)KeyCode.JoystickButton4] = GUIKeyCode.JoystickButton4;
            map[(int)KeyCode.JoystickButton5] = GUIKeyCode.JoystickButton5;
            map[(int)KeyCode.JoystickButton6] = GUIKeyCode.JoystickButton6;
            map[(int)KeyCode.JoystickButton7] = GUIKeyCode.JoystickButton7;
            map[(int)KeyCode.JoystickButton8] = GUIKeyCode.JoystickButton8;
            map[(int)KeyCode.JoystickButton9] = GUIKeyCode.JoystickButton9;
            map[(int)KeyCode.JoystickButton10] = GUIKeyCode.JoystickButton10;
            map[(int)KeyCode.JoystickButton11] = GUIKeyCode.JoystickButton11;
            map[(int)KeyCode.JoystickButton12] = GUIKeyCode.JoystickButton12;
            map[(int)KeyCode.JoystickButton13] = GUIKeyCode.JoystickButton13;
            map[(int)KeyCode.JoystickButton14] = GUIKeyCode.JoystickButton14;
            map[(int)KeyCode.JoystickButton15] = GUIKeyCode.JoystickButton15;
            map[(int)KeyCode.JoystickButton16] = GUIKeyCode.JoystickButton16;
            map[(int)KeyCode.JoystickButton17] = GUIKeyCode.JoystickButton17;
            map[(int)KeyCode.JoystickButton18] = GUIKeyCode.JoystickButton18;
            map[(int)KeyCode.JoystickButton19] = GUIKeyCode.JoystickButton19;

            return map;
        }

        private static GUIKeyCode[] BuildNewKeyMap()
        {
            GUIKeyCode[] map = new GUIKeyCode[KEY_CODE_COUNT];

            // --- None ---
            map[(int)Key.None] = GUIKeyCode.None;

            // --- Main keys ---
            map[(int)Key.Space] = GUIKeyCode.Space;
            map[(int)Key.Enter] = GUIKeyCode.Return;
            map[(int)Key.Tab] = GUIKeyCode.Tab;
            map[(int)Key.Escape] = GUIKeyCode.Escape;
            map[(int)Key.Pause] = GUIKeyCode.Pause;
            map[(int)Key.Backspace] = GUIKeyCode.Backspace;
            map[(int)Key.Delete] = GUIKeyCode.Delete;

            // --- Simbol ---
            map[(int)Key.Backquote] = GUIKeyCode.BackQuote;
            map[(int)Key.Quote] = GUIKeyCode.Quote;
            map[(int)Key.Semicolon] = GUIKeyCode.Semicolon;
            map[(int)Key.Comma] = GUIKeyCode.Comma;
            map[(int)Key.Period] = GUIKeyCode.Period;
            map[(int)Key.Slash] = GUIKeyCode.Slash;
            map[(int)Key.Backslash] = GUIKeyCode.Backslash;
            map[(int)Key.LeftBracket] = GUIKeyCode.LeftBracket;
            map[(int)Key.RightBracket] = GUIKeyCode.RightBracket;
            map[(int)Key.Minus] = GUIKeyCode.Minus;
            map[(int)Key.Equals] = GUIKeyCode.Equals;

            // --- Numbers ---
            map[(int)Key.Digit0] = GUIKeyCode.Alpha0;
            map[(int)Key.Digit1] = GUIKeyCode.Alpha1;
            map[(int)Key.Digit2] = GUIKeyCode.Alpha2;
            map[(int)Key.Digit3] = GUIKeyCode.Alpha3;
            map[(int)Key.Digit4] = GUIKeyCode.Alpha4;
            map[(int)Key.Digit5] = GUIKeyCode.Alpha5;
            map[(int)Key.Digit6] = GUIKeyCode.Alpha6;
            map[(int)Key.Digit7] = GUIKeyCode.Alpha7;
            map[(int)Key.Digit8] = GUIKeyCode.Alpha8;
            map[(int)Key.Digit9] = GUIKeyCode.Alpha9;

            // --- Laters ---
            map[(int)Key.A] = GUIKeyCode.A;
            map[(int)Key.B] = GUIKeyCode.B;
            map[(int)Key.C] = GUIKeyCode.C;
            map[(int)Key.D] = GUIKeyCode.D;
            map[(int)Key.E] = GUIKeyCode.E;
            map[(int)Key.F] = GUIKeyCode.F;
            map[(int)Key.G] = GUIKeyCode.G;
            map[(int)Key.H] = GUIKeyCode.H;
            map[(int)Key.I] = GUIKeyCode.I;
            map[(int)Key.J] = GUIKeyCode.J;
            map[(int)Key.K] = GUIKeyCode.K;
            map[(int)Key.L] = GUIKeyCode.L;
            map[(int)Key.M] = GUIKeyCode.M;
            map[(int)Key.N] = GUIKeyCode.N;
            map[(int)Key.O] = GUIKeyCode.O;
            map[(int)Key.P] = GUIKeyCode.P;
            map[(int)Key.Q] = GUIKeyCode.Q;
            map[(int)Key.R] = GUIKeyCode.R;
            map[(int)Key.S] = GUIKeyCode.S;
            map[(int)Key.T] = GUIKeyCode.T;
            map[(int)Key.U] = GUIKeyCode.U;
            map[(int)Key.V] = GUIKeyCode.V;
            map[(int)Key.W] = GUIKeyCode.W;
            map[(int)Key.X] = GUIKeyCode.X;
            map[(int)Key.Y] = GUIKeyCode.Y;
            map[(int)Key.Z] = GUIKeyCode.Z;

            // --- Numpad ---
            map[(int)Key.Numpad0] = GUIKeyCode.Keypad0;
            map[(int)Key.Numpad1] = GUIKeyCode.Keypad1;
            map[(int)Key.Numpad2] = GUIKeyCode.Keypad2;
            map[(int)Key.Numpad3] = GUIKeyCode.Keypad3;
            map[(int)Key.Numpad4] = GUIKeyCode.Keypad4;
            map[(int)Key.Numpad5] = GUIKeyCode.Keypad5;
            map[(int)Key.Numpad6] = GUIKeyCode.Keypad6;
            map[(int)Key.Numpad7] = GUIKeyCode.Keypad7;
            map[(int)Key.Numpad8] = GUIKeyCode.Keypad8;
            map[(int)Key.Numpad9] = GUIKeyCode.Keypad9;
            map[(int)Key.NumpadPeriod] = GUIKeyCode.KeypadPeriod;
            map[(int)Key.NumpadDivide] = GUIKeyCode.KeypadDivide;
            map[(int)Key.NumpadMultiply] = GUIKeyCode.KeypadMultiply;
            map[(int)Key.NumpadMinus] = GUIKeyCode.KeypadMinus;
            map[(int)Key.NumpadPlus] = GUIKeyCode.KeypadPlus;
            map[(int)Key.NumpadEnter] = GUIKeyCode.KeypadEnter;
            map[(int)Key.NumpadEquals] = GUIKeyCode.KeypadEquals;

            // --- Navigation ---
            map[(int)Key.UpArrow] = GUIKeyCode.UpArrow;
            map[(int)Key.DownArrow] = GUIKeyCode.DownArrow;
            map[(int)Key.RightArrow] = GUIKeyCode.RightArrow;
            map[(int)Key.LeftArrow] = GUIKeyCode.LeftArrow;
            map[(int)Key.Insert] = GUIKeyCode.Insert;
            map[(int)Key.Home] = GUIKeyCode.Home;
            map[(int)Key.End] = GUIKeyCode.End;
            map[(int)Key.PageUp] = GUIKeyCode.PageUp;
            map[(int)Key.PageDown] = GUIKeyCode.PageDown;

            // --- Func ---
            map[(int)Key.F1] = GUIKeyCode.F1;
            map[(int)Key.F2] = GUIKeyCode.F2;
            map[(int)Key.F3] = GUIKeyCode.F3;
            map[(int)Key.F4] = GUIKeyCode.F4;
            map[(int)Key.F5] = GUIKeyCode.F5;
            map[(int)Key.F6] = GUIKeyCode.F6;
            map[(int)Key.F7] = GUIKeyCode.F7;
            map[(int)Key.F8] = GUIKeyCode.F8;
            map[(int)Key.F9] = GUIKeyCode.F9;
            map[(int)Key.F10] = GUIKeyCode.F10;
            map[(int)Key.F11] = GUIKeyCode.F11;
            map[(int)Key.F12] = GUIKeyCode.F12;
            map[(int)Key.F13] = GUIKeyCode.F13;
            map[(int)Key.F14] = GUIKeyCode.F14;
            map[(int)Key.F15] = GUIKeyCode.F15;
            map[(int)Key.F16] = GUIKeyCode.F16;
            map[(int)Key.F17] = GUIKeyCode.F17;
            map[(int)Key.F18] = GUIKeyCode.F18;
            map[(int)Key.F19] = GUIKeyCode.F19;
            map[(int)Key.F20] = GUIKeyCode.F20;
            map[(int)Key.F21] = GUIKeyCode.F21;
            map[(int)Key.F22] = GUIKeyCode.F22;
            map[(int)Key.F23] = GUIKeyCode.F23;
            map[(int)Key.F24] = GUIKeyCode.F24;

            // --- Системные / модификаторы ---
            map[(int)Key.NumLock] = GUIKeyCode.Numlock;
            map[(int)Key.CapsLock] = GUIKeyCode.CapsLock;
            map[(int)Key.ScrollLock] = GUIKeyCode.ScrollLock;
            map[(int)Key.LeftShift] = GUIKeyCode.LeftShift;
            map[(int)Key.RightShift] = GUIKeyCode.RightShift;
            map[(int)Key.LeftCtrl] = GUIKeyCode.LeftControl;
            map[(int)Key.RightCtrl] = GUIKeyCode.RightControl;
            map[(int)Key.LeftAlt] = GUIKeyCode.LeftAlt;
            map[(int)Key.RightAlt] = GUIKeyCode.RightAlt;
            map[(int)Key.LeftMeta] = GUIKeyCode.LeftCommand;
            map[(int)Key.RightMeta] = GUIKeyCode.RightCommand;
            map[(int)Key.ContextMenu] = GUIKeyCode.Menu;
            map[(int)Key.PrintScreen] = GUIKeyCode.Print;

            return map;
        }
    }
}