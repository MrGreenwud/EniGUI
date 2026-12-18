using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace EniGUI
{
    public sealed class NewInputRuntimeGUIInputHandler : IStateHandler<GUIInputTracker.Input>
    {
        public GUIInputTracker.Input Handle()
        {
            var input = new GUIInputTracker.Input();
            
            foreach (var device in InputSystem.devices)
            {
                if(device is Mouse mouse)
                    UpdateMouseInputs(mouse, ref input);

                if (device is Keyboard keyboard)
                    UpdateKeyboardInputs(keyboard, ref input);

                if (device is Gamepad gamepad)
                    UpdateGamepadInputs(gamepad, ref input);
            }
            
            return input;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void UpdateMouseInputs(Mouse mouse, ref GUIInputTracker.Input input)
        {
            input.Pointer = new (
                mouse.position.ReadValue().x, 
                Screen.height - mouse.position.ReadValue().y);
            
            input.PointerDelta = mouse.position.ReadValue();
            input.Scroll = mouse.scroll.ReadValue();
            
            UpdateButtonState(mouse.leftButton, GUIKeyCode.Mouse0, ref input);
            UpdateButtonState(mouse.rightButton, GUIKeyCode.Mouse1, ref input);
            UpdateButtonState(mouse.middleButton, GUIKeyCode.Mouse2, ref input);
            UpdateButtonState(mouse.backButton, GUIKeyCode.Mouse3, ref input);
            UpdateButtonState(mouse.forwardButton, GUIKeyCode.Mouse4, ref input);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void UpdateKeyboardInputs(Keyboard keyboard, ref GUIInputTracker.Input input)
        {
            var keys = keyboard.allKeys;

            foreach (var key in keys)
                UpdateButtonState(key, GUIKeyMap.Resolve(key.keyCode), ref input);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void UpdateGamepadInputs(Gamepad gamepad, ref GUIInputTracker.Input input)
        {
            UpdateButtonState(gamepad.buttonSouth, GUIKeyCode.JoystickButton0, ref input);
            UpdateButtonState(gamepad.buttonEast, GUIKeyCode.JoystickButton1, ref input);
            UpdateButtonState(gamepad.buttonWest, GUIKeyCode.JoystickButton2, ref input);
            UpdateButtonState(gamepad.buttonNorth, GUIKeyCode.JoystickButton3, ref input);
            
            UpdateButtonState(gamepad.leftShoulder, GUIKeyCode.JoystickButton4, ref input);
            UpdateButtonState(gamepad.rightShoulder, GUIKeyCode.JoystickButton5, ref input);
            
            UpdateButtonState(gamepad.selectButton, GUIKeyCode.JoystickButton6, ref input);
            UpdateButtonState(gamepad.startButton, GUIKeyCode.JoystickButton7, ref input);
            
            UpdateButtonState(gamepad.leftStickButton, GUIKeyCode.JoystickButton8, ref input);
            UpdateButtonState(gamepad.rightStickButton, GUIKeyCode.JoystickButton9, ref input);
            
            UpdateButtonState(gamepad.leftTrigger, GUIKeyCode.JoystickButton10, ref input);
            UpdateButtonState(gamepad.rightTrigger, GUIKeyCode.JoystickButton11, ref input);
            
            UpdateButtonState(gamepad.dpad.up, GUIKeyCode.JoystickButton12, ref input);
            UpdateButtonState(gamepad.dpad.down, GUIKeyCode.JoystickButton13, ref input);
            UpdateButtonState(gamepad.dpad.left, GUIKeyCode.JoystickButton14, ref input);
            UpdateButtonState(gamepad.dpad.right, GUIKeyCode.JoystickButton15, ref input);
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void UpdateButtonState(ButtonControl button, GUIKeyCode key, ref GUIInputTracker.Input input)
        {
            if (button.wasPressedThisFrame) 
                input.Held.Set(key);
            
            if (button.isPressed)
                input.Pressed.Set(key);
            
            if (button.wasReleasedThisFrame)
            {
                input.Held.Remove(key);
                input.Pressed.Remove(key);
                input.Released.Set(key);
            }
        }
    }
}