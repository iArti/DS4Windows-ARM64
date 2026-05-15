using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;

namespace FakerInputWrapper
{
    public class AbsoluteMouseReport
    {
        private MouseButton buttons;
        private readonly HashSet<MouseButton> heldButtons = new HashSet<MouseButton>();

        public MouseButton Buttons => buttons;
        public HashSet<MouseButton> HeldButtons => heldButtons;
        public ushort MouseX { get; set; }
        public ushort MouseY { get; set; }
        public byte WheelPosition { get; set; }
        public byte HWheelPosition { get; set; }

        public void ResetMousePos()
        {
            MouseX = 0;
            MouseY = 0;
            WheelPosition = 0;
            HWheelPosition = 0;
        }

        public void Reset()
        {
            ResetMousePos();
            buttons = 0;
            heldButtons.Clear();
        }

        public void ButtonDown(MouseButton button)
        {
            buttons |= button;
            heldButtons.Add(button);
        }

        public void ButtonUp(MouseButton button)
        {
            buttons &= (MouseButton)(byte)~(int)button;
            heldButtons.Remove(button);
        }
    }

    public enum EnhancedKey : uint
    {
        None = 0,
        MyComputer = 1,
        Calculator = 2,
        WWWSearch = 4,
        WWWHome = 8,
        WWWBack = 0x10,
        WWWForward = 0x20,
        MediaSelect = 0x40,
        Mail = 0x80,
        ScanNextTrack = 0x100,
        ScanPreviousTrack = 0x200,
        Stop = 0x400,
        PlayPause = 0x800,
        Mute = 0x1000,
        VolumeDown = 0x2000,
        VolumeUp = 0x4000,
        Eject = 0x8000,
        ACStop = 0x10000,
        ACRefresh = 0x20000,
        ACBookmarks = 0x40000,
        FastForward = 0x80000,
        Rewind = 0x100000,
    }

    [SuppressUnmanagedCodeSecurity]
    public class FakerInput
    {
        private IntPtr deviceHandle;
        private bool connected;

        [DllImport("FakerInputDll.dll")]
        public static extern IntPtr fakerinput_alloc();

        [DllImport("FakerInputDll.dll")]
        public static extern void fakerinput_free(IntPtr vmulti);

        [DllImport("FakerInputDll.dll")]
        public static extern bool fakerinput_connect(IntPtr vmulti);

        [DllImport("FakerInputDll.dll")]
        public static extern void fakerinput_disconnect(IntPtr vmulti);

        [DllImport("FakerInputDll.dll")]
        public static extern bool fakerinput_update_keyboard(IntPtr vmulti, byte shiftKeyFlags, byte[] keyCodes);

        [DllImport("FakerInputDll.dll")]
        public static extern bool fakerinput_update_keyboard_enhanced(IntPtr vmulti, byte mediaKeys, byte enhancedKeys);

        [DllImport("FakerInputDll.dll")]
        public static extern bool fakerinput_update_relative_mouse(IntPtr clientHandle, byte button, short x, short y, byte wheelPosition, byte hWheelPosition);

        [DllImport("FakerInputDll.dll")]
        public static extern bool fakerinput_update_absolute_mouse(IntPtr clientHandle, byte button, ushort x, ushort y, byte wheelPosition, byte hWheelPosition);

        public FakerInput()
        {
            deviceHandle = fakerinput_alloc();
        }

        public bool IsConnected()
        {
            return connected;
        }

        public bool Connect()
        {
            return connected = fakerinput_connect(deviceHandle);
        }

        public void Disconnect()
        {
            if (connected)
            {
                fakerinput_disconnect(deviceHandle);
            }
        }

        public void Free()
        {
            if (deviceHandle != IntPtr.Zero)
            {
                fakerinput_free(deviceHandle);
                deviceHandle = IntPtr.Zero;
            }
        }

        public bool UpdateKeyboard(KeyboardReport report)
        {
            return connected && fakerinput_update_keyboard(deviceHandle, report.GetRawShiftKeyFlags(), report.GetRawKeyCodes());
        }

        public bool UpdateKeyboardEnhanced(KeyboardEnhancedReport report)
        {
            return connected && fakerinput_update_keyboard_enhanced(deviceHandle, (byte)(report.EnhancedKeysUInt >> 8), (byte)report.EnhancedKeys);
        }

        public bool UpdateRelativeMouse(RelativeMouseReport report)
        {
            return connected && fakerinput_update_relative_mouse(deviceHandle, (byte)report.Buttons, report.MouseX, report.MouseY, report.WheelPosition, report.HWheelPosition);
        }

        public bool UpdateAbsoluteMouse(AbsoluteMouseReport report)
        {
            return connected && fakerinput_update_absolute_mouse(deviceHandle, (byte)report.Buttons, report.MouseX, report.MouseY, report.WheelPosition, report.HWheelPosition);
        }
    }

    public class KeyboardEnhancedReport
    {
        public EnhancedKey EnhancedKeys { get; set; }
        public uint EnhancedKeysUInt
        {
            get => (uint)EnhancedKeys;
            set => EnhancedKeys = (EnhancedKey)value;
        }

        public void KeyDown(EnhancedKey enhancedKey)
        {
            EnhancedKeys |= enhancedKey;
        }

        public void KeyUp(EnhancedKey enhancedKey)
        {
            EnhancedKeys &= ~enhancedKey;
        }

        public void Reset()
        {
            EnhancedKeys = EnhancedKey.None;
        }
    }

    public enum KeyboardKey : byte
    {
        A = 4,
        B,
        C,
        D,
        E,
        F,
        G,
        H,
        I,
        J,
        K,
        L,
        M,
        N,
        O,
        P,
        Q,
        R,
        S,
        T,
        U,
        V,
        W,
        X,
        Y,
        Z,
        Number1,
        Number2,
        Number3,
        Number4,
        Number5,
        Number6,
        Number7,
        Number8,
        Number9,
        Number0,
        Enter,
        Escape,
        Backspace,
        Tab,
        Spacebar,
        Subtract,
        Equals,
        OpenBrace,
        CloseBrace,
        Backslash,
        Hash,
        Semicolon,
        Quote,
        Tilde,
        Comma,
        Dot,
        ForwardSlash,
        CapsLock,
        F1,
        F2,
        F3,
        F4,
        F5,
        F6,
        F7,
        F8,
        F9,
        F10,
        F11,
        F12,
        PrintScreen,
        ScrollLock,
        Pause,
        Insert,
        Home,
        PageUp,
        Delete,
        End,
        PageDown,
        RightArrow,
        LeftArrow,
        DownArrow,
        UpArrow,
        NumLock,
        KeypadDivide,
        KeypadMultiply,
        KeypadSubtract,
        KeypadAdd,
        KeypadEnter,
        Keypad1,
        Keypad2,
        Keypad3,
        Keypad4,
        Keypad5,
        Keypad6,
        Keypad7,
        Keypad8,
        Keypad9,
        Keypad0,
        KeypadDecimal,
        KeypadSeparator,
        KeypadApplication,
        F13 = 104,
        F14,
        F15,
        F16,
        F17,
        F18,
        F19,
        F20,
        F21,
        F22,
        F23,
        F24,
    }

    public enum KeyboardModifier : byte
    {
        LControl = 1,
        LShift = 2,
        LAlt = 4,
        LWin = 8,
        RControl = 0x10,
        RShift = 0x20,
        RAlt = 0x40,
        RWin = 0x80,
    }

    public class KeyboardReport
    {
        private const byte KbdKeyCodes = 6;
        private readonly HashSet<KeyboardModifier> modifiers = new HashSet<KeyboardModifier>();
        private readonly HashSet<KeyboardKey> pressedKeys = new HashSet<KeyboardKey>();

        public void KeyDown(KeyboardModifier modifier)
        {
            modifiers.Add(modifier);
        }

        public void KeyDown(KeyboardKey key)
        {
            pressedKeys.Add(key);
        }

        public void KeyUp(KeyboardModifier modifier)
        {
            modifiers.Remove(modifier);
        }

        public void KeyUp(KeyboardKey key)
        {
            pressedKeys.Remove(key);
        }

        public byte GetRawShiftKeyFlags()
        {
            byte flags = 0;
            foreach (KeyboardModifier modifier in modifiers)
            {
                flags = (byte)(flags | (byte)modifier);
            }

            return flags;
        }

        public byte[] GetRawKeyCodes()
        {
            byte[] keyCodes = new byte[KbdKeyCodes];
            byte index = 0;
            foreach (KeyboardKey key in pressedKeys)
            {
                if (index >= KbdKeyCodes)
                {
                    break;
                }

                keyCodes[index] = (byte)key;
                index++;
            }

            return keyCodes;
        }
    }

    public enum MouseButton : byte
    {
        LeftButton = 1,
        MiddleButton = 4,
        RightButton = 2,
        XButton1 = 8,
        XButton2 = 0x10,
    }

    public class RelativeMouseReport
    {
        private MouseButton buttons;
        private readonly HashSet<MouseButton> heldButtons = new HashSet<MouseButton>();

        public MouseButton Buttons => buttons;
        public HashSet<MouseButton> HeldButtons => heldButtons;
        public short MouseX { get; set; }
        public short MouseY { get; set; }
        public byte WheelPosition { get; set; }
        public byte HWheelPosition { get; set; }

        public void ResetMousePos()
        {
            MouseX = 0;
            MouseY = 0;
            WheelPosition = 0;
            HWheelPosition = 0;
        }

        public void Reset()
        {
            ResetMousePos();
            buttons = 0;
            heldButtons.Clear();
        }

        public void ButtonDown(MouseButton button)
        {
            buttons |= button;
            heldButtons.Add(button);
        }

        public void ButtonUp(MouseButton button)
        {
            buttons &= (MouseButton)(byte)~(int)button;
            heldButtons.Remove(button);
        }
    }
}
