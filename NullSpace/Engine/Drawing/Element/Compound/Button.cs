#pragma warning disable IDE0017 // Simplify object initialization

namespace NullSpace
{
    public partial class NullSpace
    {
        public class Button : CompoundElement
        {
            public Offset PushedOffset = new Offset(1, 2);

            public override string ToString()
            {
                return "Button " + Key;
            }
            
            public Button()
            {
                Cursor = CursorType.Pointer;
                HitBoxType = HitBoxType.Compound;
                MouseOverCheck = true;
                Clickable = true;
            }

            public override List<Element> GetAllInteractables()
            {
                // for all buttons, every child is ignored for all mouse interaction
                // if you have a button where some children have tooltips, dont do it?

                return [];
            }

            public override void Add(Element element)
            {
                Children.Add(element);
                element.Parent = this;

                element.SetMouseOverCheck(MouseOverCheck);
            }

            public override void Draw(bool cursor = false)
            {
                if (Pressed)
                    Offsets["pushed"] += PushedOffset;

                base.Draw(cursor);
                
                if (Pressed)
                    Offsets["pushed"] = new Offset();
            }
        }
    }
}
