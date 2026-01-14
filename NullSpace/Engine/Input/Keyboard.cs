using System.Diagnostics;
using Microsoft.Xna.Framework.Input;

namespace NullSpace
{
    public partial class NullSpace
    {
        public enum InputType
        {
            Up, Down, Left, Right, Party, Squad, Escape, AutoExplore, DoActivity, ToggleUI,
            Shift, Debug1, Debug2, Debug3, Debug4, Debug5, Debug6, Quit, Wiki, Pause,
            Rotate, PlantTree, PlantWheat, One, Two, Three, Four, Five, Six, Seven, Eight, Nine,
        }

        public class Control
        {
            public InputType Input;
            public Keys Key1 = Keys.None;
            public Keys Key2 = Keys.None;
            // when you initially press
            public bool KeyPressCheck;
            // while its down
            public bool KeyHoldCheck;
            // when you release the key
            public bool KeyReleaseCheck;
            // modifier
            public bool ShiftCheck = false;
            // modifier
            public bool CtrlCheck = false;
            // modifier
            public bool AltCheck = false;
        }

        public static List<Control> Controls = new List<Control>
        {
            new Control { KeyPressCheck = true,  KeyHoldCheck = true,  KeyReleaseCheck = false, Input = InputType.Up,             Key1 = Keys.W,          Key2 = Keys.Up          },
            new Control { KeyPressCheck = true,  KeyHoldCheck = true,  KeyReleaseCheck = false, Input = InputType.Down,           Key1 = Keys.S,          Key2 = Keys.Down        },
            new Control { KeyPressCheck = true,  KeyHoldCheck = true,  KeyReleaseCheck = false, Input = InputType.Left,           Key1 = Keys.A,          Key2 = Keys.Left        },
            new Control { KeyPressCheck = true,  KeyHoldCheck = true,  KeyReleaseCheck = false, Input = InputType.Right,          Key1 = Keys.D,          Key2 = Keys.Right       },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Party,          Key1 = Keys.E,          Key2 = Keys.I           },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Squad,          Key1 = Keys.Q                                   },
            new Control { KeyPressCheck = true,  KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Rotate,         Key1 = Keys.R                                   },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.PlantTree,      Key1 = Keys.T                                   },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.PlantWheat,     Key1 = Keys.Y                                   },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Escape,         Key1 = Keys.Escape,     Key2 = Keys.Back        },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.AutoExplore,    Key1 = Keys.O                                   },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Pause,          Key1 = Keys.P                                   },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.DoActivity,     Key1 = Keys.Space                               },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.ToggleUI,       Key1 = Keys.Tab,        Key2 = Keys.M           },
            new Control { KeyPressCheck = true,  KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Shift,          Key1 = Keys.LeftShift,  Key2 = Keys.RightShift  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Quit,           Key1 = Keys.F10                                 },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Wiki,           Key1 = Keys.F8                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Debug1,         Key1 = Keys.F1                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Debug2,         Key1 = Keys.F2                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Debug3,         Key1 = Keys.F3                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Debug4,         Key1 = Keys.F4                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Debug5,         Key1 = Keys.F5                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Debug6,         Key1 = Keys.F6                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.One,            Key1 = Keys.D1                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Two,            Key1 = Keys.D2                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Three,          Key1 = Keys.D3                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Four,           Key1 = Keys.D4                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Five,           Key1 = Keys.D5                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Six,            Key1 = Keys.D6                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Seven,          Key1 = Keys.D7                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Eight,          Key1 = Keys.D8                                  },
            new Control { KeyPressCheck = false, KeyHoldCheck = false, KeyReleaseCheck = true,  Input = InputType.Nine,           Key1 = Keys.D9                                  },
        };

        public static List<Control> BackupControls = new List<Control>();

        void BackupControlSettings()
        {
            BackupControls = new List<Control>();

            foreach (Control control in Controls)
                BackupControls.Add(new Control { 
                    Input = control.Input, 
                    Key1 = control.Key1, 
                    Key2 = control.Key2, 
                    KeyPressCheck = control.KeyPressCheck,
                    KeyHoldCheck = control.KeyHoldCheck,
                    KeyReleaseCheck = control.KeyReleaseCheck,
                });
        }

        void RestoreControlSettings()
        {
            // if we applied settings, empty this out and don't do it
            if (BackupControls.Count == 0)
                return;

            Controls = new List<Control>();

            foreach (Control control in BackupControls)
                Controls.Add(new Control
                {
                    Input = control.Input,
                    Key1 = control.Key1,
                    Key2 = control.Key2,
                    KeyPressCheck = control.KeyPressCheck,
                    KeyHoldCheck = control.KeyHoldCheck,
                    KeyReleaseCheck = control.KeyReleaseCheck,
                });
        }

        string GetFullInputName(InputType input)
        {
            switch (input)
            {
                case InputType.Up: return "Move Up";
                case InputType.Down: return "Move Down";
                case InputType.Left: return "Move Left";
                case InputType.Right: return "Move Right";
                case InputType.Party: return "View Party";
                case InputType.Squad: return "View Squad";
                case InputType.Rotate: return "Rotate";
                case InputType.Escape: return "Settings/ Exit";
                case InputType.AutoExplore: return "Auto Explore";
                case InputType.DoActivity: return "Continue";
                case InputType.ToggleUI: return "Show/ Hide UI";
                case InputType.Wiki: return "Show/ Hide Help";
                case InputType.Shift: return "View Full Description";
                case InputType.Quit: return "Exit Game";
            }

            return "";
        }

        static List<Keys> KeyReleaseEvents = new List<Keys>();
        static List<Keys> KeyPressEvents = new List<Keys>();
        static Keys KeyHold = Keys.None;
        void KeyboardHandler()
        {
            if (!isActive)
            {
                if (LeftUpEvent || LeftDownEvent || LeftDraggingEvent ||
                    RightUpEvent || RightDownEvent || RightDraggingEvent ||
                    MiddleDownEvent || MiddleUpEvent || MiddleDraggingEvent)
                {
                    IntPtr WindowPtr = IntPtr.Zero;
                    if (WindowPtr == IntPtr.Zero)
                    {
                        IntPtr ActiveWindow = GetForegroundWindow();
                        WindowPtr = Process.GetCurrentProcess().MainWindowHandle;

                        isActive = ActiveWindow == WindowPtr;
                    }
                }
            }

            if (!isActive)
                return;

            if (INCUTSCENE)
            {
                WASINCUTSCENE = INCUTSCENE;
                return;
            }

            // return all the keys that are up now that were down previously
            Keys[] prevPressedKeys = PreviousKeyboardState.GetPressedKeys();
            Keys[] currPressedKeys = CurrentKeyboardState.GetPressedKeys();

            KeyReleaseEvents = prevPressedKeys.Except(currPressedKeys).ToList();
            KeyPressEvents = currPressedKeys.Except(prevPressedKeys).ToList();

            foreach (Control control in Controls)
            {
                if (control.Key1 != Keys.None)
                {
                    if (control.KeyPressCheck && KeyPressEvents.Contains(control.Key1))
                    {
                        Keyboard_HandleInputPressEvent(control.Input);
                        continue;
                    }
                    if (control.KeyHoldCheck && currPressedKeys.Contains(control.Key1) && prevPressedKeys.Contains(control.Key1))
                    {
                        Keyboard_HandleInputHold(control.Input);
                        continue;
                    }
                    if (control.KeyReleaseCheck && KeyReleaseEvents.Contains(control.Key1))
                    {
                        Keyboard_HandleInputReleaseEvent(control.Input);
                        continue;
                    }
                }
                if (control.Key2 != Keys.None)
                {
                    if (control.KeyPressCheck && KeyPressEvents.Contains(control.Key2))
                    {
                        Keyboard_HandleInputPressEvent(control.Input);
                        continue;
                    }
                    if (control.KeyHoldCheck && currPressedKeys.Contains(control.Key2) && prevPressedKeys.Contains(control.Key2))
                    {
                        Keyboard_HandleInputHold(control.Input);
                        continue;
                    }
                    if (control.KeyReleaseCheck && KeyReleaseEvents.Contains(control.Key2))
                    {
                        Keyboard_HandleInputReleaseEvent(control.Input);
                        continue;
                    }
                }
            }

            // input key hold detection
            foreach (Keys key in KeyPressEvents)
            {
                KeyHold = key;
            }

            foreach (Keys key in KeyReleaseEvents)
            {
                if (key == KeyHold)
                    KeyHold = Keys.None;
            }

            WASINCUTSCENE = INCUTSCENE;
        }

        public class InputEvent
        {
            public bool Consumed = false;
            public InputType InputType;
        }
        
        void Keyboard_HandleInputPressEvent(InputType input)
        {
            InputEvent inputEvent = new InputEvent();
            inputEvent.InputType = input;
            
            Root.Keyboard_HandleInputPress(inputEvent);
        }
        
        void Keyboard_HandleInputHold(InputType input)
        {
            InputEvent inputEvent = new InputEvent();
            inputEvent.InputType = input;
            
            Root.Keyboard_HandleInputHold(inputEvent);
        }
        
        void Keyboard_HandleInputReleaseEvent(InputType input)
        {
            InputEvent inputEvent = new InputEvent();
            inputEvent.InputType = input;
            
            Root.Keyboard_HandleInputRelease(inputEvent);
        }
    }
}
