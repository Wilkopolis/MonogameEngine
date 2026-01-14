using System.Diagnostics;
using Microsoft.Xna.Framework.Input;

#pragma warning disable IDE0017 // Simplify object initialization
#pragma warning disable IDE0019 // Use pattern matching

namespace NullSpace
{
    public partial class NullSpace
    {
        public static KeyboardState PreviousKeyboardState;
        public static KeyboardState CurrentKeyboardState;
        public static DTMouseState PreviousMouseState = new DTMouseState(Mouse.GetState());
        public static DTMouseState CurrentMouseState = new DTMouseState(Mouse.GetState());

        public static Element DraggingElement;
        public static Vector2 InitialDragPosition;
        static bool LeftDownEvent, LeftUpEvent, LeftDraggingEvent;
        static DTMouseState OnLeftClickMouseState = new DTMouseState(Mouse.GetState());
        static DTMouseState OnRightClickMouseState = new DTMouseState(Mouse.GetState());
        static DTMouseState OnMiddleClickMouseState = new DTMouseState(Mouse.GetState());
        static DateTime OnLeftClickTime;
        static DateTime OnRightClickTime;
        static DateTime OnMiddleClickTime;
        static bool RightDownEvent, RightUpEvent, RightDraggingEvent;
        static bool MiddleDownEvent, MiddleUpEvent, MiddleDraggingEvent;
        public static List<Element> MouseOverElements = [];
        public static List<Element> LastMouseOverElements = [];
        public static List<Element> DragTargets = [];

        Vector2 ScrollBarPos = Vector2.Zero;

        // mouse scrolling
        public static int PreviousScrollWheelValue;

        public class DTMouseState
        {
            public int X;
            public int Y;
            public ButtonState LeftButton = ButtonState.Released;
            public ButtonState MiddleButton = ButtonState.Released;
            public ButtonState RightButton = ButtonState.Released;
            public int ScrollWheelValue;

            public DTMouseState(MouseState input)
            {
                X = input.X;
                Y = input.Y;
                LeftButton = input.LeftButton;
                MiddleButton = input.MiddleButton;
                RightButton = input.RightButton;
                ScrollWheelValue = input.ScrollWheelValue;
            }

            public Vector2 ToVector()
            {
                return new Vector2(X, Y);
            }
        }

        void MouseHandler()
        {
            // apply the mouse state to any buttons
            LeftDownEvent = CurrentMouseState.LeftButton == ButtonState.Pressed && PreviousMouseState.LeftButton == ButtonState.Released;
            LeftUpEvent = CurrentMouseState.LeftButton == ButtonState.Released && PreviousMouseState.LeftButton == ButtonState.Pressed;
            RightDownEvent = CurrentMouseState.RightButton == ButtonState.Pressed && PreviousMouseState.RightButton == ButtonState.Released;
            RightUpEvent = CurrentMouseState.RightButton == ButtonState.Released && PreviousMouseState.RightButton == ButtonState.Pressed;
            MiddleDownEvent = CurrentMouseState.MiddleButton == ButtonState.Pressed && PreviousMouseState.MiddleButton == ButtonState.Released;
            MiddleUpEvent = CurrentMouseState.MiddleButton == ButtonState.Released && PreviousMouseState.MiddleButton == ButtonState.Pressed;
            LeftDraggingEvent = false;
            RightDraggingEvent = false;
            MiddleDraggingEvent = false;

            // check if this is a mouse dragging event
            if (CurrentMouseState.LeftButton == ButtonState.Pressed)
            {
                bool DragDistance = Math.Abs(OnLeftClickMouseState.X - CurrentMouseState.X) + Math.Abs(OnLeftClickMouseState.Y - CurrentMouseState.Y) > 5;
                bool TimePressed = (DateTime.Now - OnLeftClickTime).TotalMilliseconds > 10;
                LeftDraggingEvent = DragDistance && TimePressed && !LeftDownEvent;
            }
            if (CurrentMouseState.RightButton == ButtonState.Pressed)
            {
                bool DragDistance = Math.Abs(OnRightClickMouseState.X - CurrentMouseState.X) + Math.Abs(OnRightClickMouseState.Y - CurrentMouseState.Y) > 5;
                bool TimePressed = (DateTime.Now - OnRightClickTime).TotalMilliseconds > 10;
                RightDraggingEvent = DragDistance && TimePressed && !RightDownEvent;
            }
            if (CurrentMouseState.MiddleButton == ButtonState.Pressed)
            {
                bool DragDistance = Math.Abs(OnMiddleClickMouseState.X - CurrentMouseState.X) + Math.Abs(OnMiddleClickMouseState.Y - CurrentMouseState.Y) > 5;
                bool TimePressed = (DateTime.Now - OnMiddleClickTime).TotalMilliseconds > 10;
                MiddleDraggingEvent = DragDistance && TimePressed && !MiddleDownEvent;
            }

            if (MiddleDownEvent)
            {
                OnMiddleClickMouseState = CurrentMouseState;
                OnMiddleClickTime = DateTime.Now;
            }

            // reset this every frame
            TargetCursor = CursorType.Arrow;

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

            if (!INCUTSCENE)
            {
                // scrolling up
                if (CurrentMouseState.ScrollWheelValue < PreviousScrollWheelValue)
                    OnScrollUp();
                // scrolling down
                else if (CurrentMouseState.ScrollWheelValue > PreviousScrollWheelValue)
                    OnScrollDown();
                PreviousScrollWheelValue = CurrentMouseState.ScrollWheelValue;
            }

            // update mouseover for our draggables and buttons
            List<Element> interactables = [];
            if (!INCUTSCENE)
                interactables = Root.GetAllInteractables();

            Vector2 MousePos = CurrentMouseState.ToVector();
            
            // on mouse depart            
            foreach (Element element in LastMouseOverElements)
            {
                if (!element.IsVisible() || !element.IsOnScreen() || !element.IsMouseOver(MousePos))
                {
                    element.OnMouseLeave();
                }
            }

            // every run recalc if we are mousing over an element
            MouseOverElements = [];
            foreach (Element element in interactables)
            {
                if (!element.IsVisible() || !element.IsOnScreen())
                    continue;

                bool mouseOver = element.IsMouseOver(MousePos);
                if (mouseOver)
                {
                    if (!LastMouseOverElements.Contains(element))
                        element.OnMouseOver();

                    MouseOverElements.Add(element);
                }
            }
            LastMouseOverElements = MouseOverElements;

            Vector2 mousePos = new Vector2(CurrentMouseState.X, CurrentMouseState.Y);
            // sort mouse over elements by center distance to cursor
            //MouseOverElements.Sort(delegate (Element a, Element b)
            //{
            //    float distanceA = (a.GetCenter() - mousePos).Length();
            //    float distanceB = (b.GetCenter() - mousePos).Length();

            //    return distanceA.CompareTo(distanceB);
            //});
            MouseOverElements.Sort(delegate (Element a, Element b)
            {
                return a.GetzIndex().CompareTo(b.GetzIndex());
            });

            // check if we should be dragging the element
            if (LeftDraggingEvent || RightDraggingEvent)
            {
                // sort mouse over elements by center distance to cursor
                //DragTargets.Sort(delegate (Element a, Element b)
                //{
                //    float distanceA = (a.GetCenter() - mousePos).Length();
                //    float distanceB = (b.GetCenter() - mousePos).Length();

                //    return distanceA.CompareTo(distanceB);
                //});
                DragTargets.Sort(delegate (Element a, Element b)
                {
                    return a.GetzIndex().CompareTo(b.GetzIndex());
                });

                if (DragTargets.Count > 0 && DragTargets[0].Draggable)
                    DragTargets[0].OnDrag(LeftDraggingEvent);

                DragTargets = [];
            }

            // check if we start clicking a button or dragging a dragable
            if (LeftDownEvent)
            {
                OnLeftClickMouseState = CurrentMouseState;
                OnLeftClickTime = DateTime.Now;

                // if its a button or a draggable, mark it as pressed
                foreach (Element element in MouseOverElements)
                {
                    // set mouse down on a target for potential dragging later
                    if (element.Draggable)
                        DragTargets.Add(element);
                }
                // only do the first OnMouseDown
                foreach (Element element in MouseOverElements)
                {
                    if (element.Clickable)
                    {
                        element.OnMouseDown(true);
                        break;
                    }
                }
            }

            if (RightDownEvent)
            {
                OnRightClickMouseState = CurrentMouseState;
                OnRightClickTime = DateTime.Now;

                // if its a button or a draggable, mark it as pressed
                foreach (Element element in MouseOverElements)
                {
                    // set mouse down on a target for potential dragging later
                    if (element.Draggable)
                        DragTargets.Add(element);
                }
                // only do the first OnMouseDown
                foreach (Element element in MouseOverElements)
                {
                    element.OnMouseDown(false);
                    break;
                }
            }

            // check if we are targeting AFTER describe stuff -> before handling buttons
            if ((LeftUpEvent || RightUpEvent) && CurrentTarget != null)
                HandleTargetingClick();

            // check if we click any buttons or release any dragged element
            if (LeftUpEvent)
            {
                // if we are clicking on a button, do its handler
                foreach (Element element in MouseOverElements)
                {
                    if (element.IsMouseOver(MousePos))
                        element.OnMouseUp(true);
                }

                // if we are dragging an item, handle its release
                if (DraggingElement != null)
                {
                    DraggingElement.OnDragRelease(true);

                    if (DraggingElement != null)
                    {
                        DraggingElement.Unload();
                        DraggingElement = null;
                    }
                }

                // reset the pressed states
                foreach (Element element in interactables)
                {
                    if (element.Pressed)
                        element.Pressed = false;
                }

                DragTargets = [];
            }

            // check if we click any buttons or release any dragged element
            if (RightUpEvent)
            {
                // if we are clicking on a button, do its handler
                foreach (Element element in MouseOverElements)
                {
                    if (element.IsMouseOver(MousePos))
                        element.OnMouseUp(false);
                }

                // if we are dragging an item, handle its release
                if (DraggingElement != null)
                {
                    DraggingElement.OnDragRelease(false);

                    if (DraggingElement != null)
                    {
                        DraggingElement.Unload();
                        DraggingElement = null;
                    }
                }

                // reset the pressed states
                foreach (Element element in interactables)
                {
                    if (element.Pressed)
                        element.Pressed = false;
                }
                DragTargets = [];
            }

            // do this after setting cursor cause we might change it up    
            // items and elements that can be described
            List<Element> descOver = [];
            foreach (Element element in MouseOverElements)
            {
                bool mouseOver = element.IsMouseOver(MousePos);
                if (mouseOver && element.Describable)
                {
                    descOver.Add(element);
                }
            }

            // Screens.UI_Description.Describe(descOver);

            // Set the appropriate cursor
            if (DraggingElement == null)
            {
                foreach (Element element in MouseOverElements)
                {
                    if (element.Cursor != CursorType.Arrow && (element.Clickable || element.Draggable))
                    {
                        TargetCursor = element.Cursor;
                    }
                }
            }

            // tooltips
            //Element tooltip = null;
            //foreach (Element element in interactables)
            //{
            //    if (element.ToolTip != "" && element.IsMouseOver(MousePos))
            //        tooltip = element;
            //}

            //Screens.UI.Tooltip(tooltip);

            if (TargetCursor == CursorType.Grab && CurrentMouseState.LeftButton == ButtonState.Pressed)
                TargetCursor = CursorType.Hold;

            if (DraggingElement != null)
                TargetCursor = CursorType.Hold;
        }

        static void EndMouseInputEvents()
        {
            // put down anything we are dragging
            if (DraggingElement != null)
            {
                DraggingElement.OnDragRelease(false);
                DraggingElement.Unload();
                DraggingElement = null;
                return;
            }
        
            if (CurrentTarget != null)
            {
                RightUpEvent = true;
                HandleTargetingClick();
                RightUpEvent = false;
            }
        }
    }
}
