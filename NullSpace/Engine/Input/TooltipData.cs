namespace NullSpace;

public partial class NullSpace
{
    public partial class DescriptionScreen
    {
        public void Tooltip(Element tooltip)
        {
            // if there is a tooltip, draw its tooltip
            if (tooltip == null)
                HideTooltip();
            else
                ShowTooltip(tooltip);
        }
        
        public void HideTooltip()
        {
            if (!Elements.ContainsKey("tooltip"))
                return;

            Animations.Remove("tooltip");
            Remove("tooltip");
        }

        public void ShowTooltip(Element target)
        {
            if (target.ToolTip == "")
                return;

            if (Elements.ContainsKey("tooltip"))
            {
                if (Elements["tooltip"].ToolTip == target.ToolTip)
                {
                    Element existingTip = Elements["tooltip"];

                    // position it
                    existingTip.Position = new Vector2(CurrentMouseState.X, CurrentMouseState.Y);
                    existingTip.Position += new Vector2(-3, -3 - existingTip.Height);
                    existingTip.Position.X += 6;

                    // make sure its on screen
                    if (existingTip.AnyPointOffScreen())
                    {
                        existingTip.Position += new Vector2(-existingTip.Width, 0);
                        // try top right
                        if (existingTip.AnyPointOffScreen())
                        {
                            // try bot right
                            existingTip.Position += new Vector2(0, existingTip.Height + 6);
                            if (existingTip.AnyPointOffScreen())
                            {
                                // try bot left
                                existingTip.Position += new Vector2(-existingTip.Width + -6, 0);
                            }
                        }
                    }

                    return;
                }
            }

            // make the tooltip element
            CompoundElement tooltip = new CompoundElement();
            tooltip.zIndex = 99f;

            ParagraphParams @params = new ParagraphParams();
            @params.MaxWidth = 500;
            @params.DefaultFont = SDFFonts.Candara;
            @params.DefaultColor = COLORS.text_bright_2;
            @params.DefaultFont.FontSize = 18;
            @params.LineHeight = 18;
            @params.Shadow = true;
            @params.ShadowAlpha = .5f;
            @params.ShadowOffset = new Vector2(2, 2);

            Element text = CreateParagraph(target.ToolTip, @params);
            text.Position.X = 8;
            text.Position.Y = 7;
            tooltip.Add(text);

            Box bg = new Box(text.Width + 16, text.Height + 12, new Color(30 / 255f, 30 / 255f, 30 / 255f), 0, 0, .5f);
            tooltip.Add(bg);
            Box bgBorder = MakeBorder(bg, 1, new Color(.6f, .58f, .62f) * .75f);
            tooltip.Add(bgBorder);
            tooltip.Resize();

            tooltip.Key = "tooltip";
            tooltip.ToolTip = target.ToolTip;

            // position it
            tooltip.Position = new Vector2(CurrentMouseState.X, CurrentMouseState.Y);
            tooltip.Position += new Vector2(-3, -3 - tooltip.Height);
            tooltip.Position.X += 6;

            // make sure its on screen
            if (tooltip.AnyPointOffScreen())
            {
                tooltip.Position += new Vector2(-tooltip.Width, 0);
                // try top right
                if (tooltip.AnyPointOffScreen())
                {
                    // try bot right
                    tooltip.Position += new Vector2(0, tooltip.Height + 6);
                    if (tooltip.AnyPointOffScreen())
                    {
                        // try bot left
                        tooltip.Position += new Vector2(-tooltip.Width + -6, 0);
                    }
                }
            }

            // add it
            Elements[tooltip.Key] = tooltip;
        }
    }

    public class TooltipData
    {
        public string Title = "";
        public string Body = "";
        public Color TitleColor = new Color(59 / 255f, 54 / 255f, 54 / 255f);
        public Color BGColor = new Color(49 / 255f, 44 / 255f, 44 / 255f);
        public Color BorderColor = new Color(30 / 255f, 30 / 255f, 30 / 255f);

        public TooltipData(string title, string body)
        {
            Title = title;
            Body = body;
        }
    }

    static Element MakeTooltip(TooltipData tooltip)
    {
        CompoundElement result = new CompoundElement();

        // title
        Text title = new Text(tooltip.Title, Spritefonts.CatamaranLight18, 24, -20);
        result.Add(title);

        // title backdrop
        Box back = new Box(title.Width + 18, 36, tooltip.TitleColor, 14, -18, .6f);
        result.Add(back);

        Box backBorder = new Box(title.Width + 22, 40, tooltip.BorderColor, 12, -20, .59f);
        result.Add(backBorder);

        // body
        ParagraphParams @params = new ParagraphParams();
        @params.MaxWidth = 360;
        @params.DefaultFont = Spritefonts.K2DMedium12;
        @params.LineHeight = 26;
        @params.Flatten = true;
        @params.Shadow = true;
        @params.ShadowAlpha = .5f;
        @params.ShadowOffset = new Vector2(1, 1);

        CompoundElement desc = CreateParagraph(tooltip.Body, @params);
        desc.Position.X = 12;
        desc.Position.Y = 26;
        result.Add(desc);

        Box bg = new Box(desc.Width + 24, desc.Height + 32, tooltip.BGColor, 0, 0, .5f);
        bg.AddBorderRadius(EffectType.BorderRadius, 2);
        Box backBorder3 = new Box(desc.Width + 28, desc.Height + 36, tooltip.BorderColor, -2, -2, .48f);
        backBorder3.AddBorderRadius(EffectType.BorderRadius, 4);
        result.Add(backBorder3);
        result.Add(bg);
        bg.Resize();
        result.Resize();

        return result;
    }
}