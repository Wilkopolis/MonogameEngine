namespace NullSpace;

public partial class NullSpace
{
    public void TestRotation()
    {
        Root.RemoveAllElements();

        // in place
        Sprite item1 = new Sprite(0, 0, Textures["zones/finale/frame_pieces/1"], .75f, 1f);
        Sprite item2 = new Sprite(0, 0, Textures["zones/finale/frame_pieces/1"], .75f, 1f);
        Sprite item3 = new Sprite(0, 0, Textures["zones/finale/frame_pieces/1"], .75f, 1f);
        Sprite item4 = new Sprite(0, 0, Textures["zones/finale/frame_pieces/1"], .4f, 1f);
        Sprite item5 = new Sprite(0, 0, Textures["zones/finale/frame_pieces/1"], .4f, 1f);
        Sprite item6 = new Sprite(0, 0, Textures["zones/finale/frame_pieces/1"], .4f, 1f);
        item1.Key = "item1";
        item2.Key = "item2";
        item3.Key = "item3";
        item4.Key = "item4";
        item5.Key = "item5";
        item6.Key = "item6";
        item1.Center(new Vector2(.3f * WIDTH, .4f * HEIGHT));
        item2.Center(new Vector2(.5f * WIDTH, .4f * HEIGHT));
        item3.Center(new Vector2(.7f * WIDTH, .4f * HEIGHT));
        item4.Center(new Vector2(.3f * WIDTH, .6f * HEIGHT));
        item5.Center(new Vector2(.5f * WIDTH, .6f * HEIGHT));
        item6.Center(new Vector2(.7f * WIDTH, .6f * HEIGHT));
        Root.Elements[item1.Key] = item1;
        Root.Elements[item2.Key] = item2;
        Root.Elements[item3.Key] = item3;
        Root.Elements[item4.Key] = item4;
        Root.Elements[item5.Key] = item5;
        Root.Elements[item6.Key] = item6;
        item1.RotationStyle = RotationStyle.InPlace;
        item2.RotationStyle = RotationStyle.InPlace;
        item3.RotationStyle = RotationStyle.InPlace;
        item4.RotationStyle = RotationStyle.InPlace;
        item5.RotationStyle = RotationStyle.InPlace;
        item6.RotationStyle = RotationStyle.InPlace;
        item1.Origin = new Vector2(0, 0);
        item2.Origin = new Vector2(item2.Width / 2f / item2.Scale, item2.Height / 2f / item2.Scale);
        item3.Origin = new Vector2(item3.Width, item3.Height);
        item4.Origin = new Vector2(0, 0);
        item5.Origin = new Vector2(item5.Width / 2f / item5.Scale, item5.Height / 2f / item5.Scale);
        item6.Origin = new Vector2(item6.Width, item6.Height);

        Box debug1 = new Box(3, 3, Color.Red, 2f);
        debug1.Center(item1.ScreenPos());
        debug1.Key = "debug1";
        Root.Elements[debug1.Key] = debug1;
        Box debug2 = new Box(3, 3, Color.Red, 2f);
        debug2.Center(item2.ScreenPos());
        debug2.Key = "debug2";
        Root.Elements[debug2.Key] = debug2;
        Box debug3 = new Box(3, 3, Color.Red, 2f);
        debug3.Center(item3.ScreenPos());
        debug3.Key = "debug3";
        Root.Elements[debug3.Key] = debug3;
        Box debug4 = new Box(3, 3, Color.Red, 2f);
        debug4.Center(item4.ScreenPos());
        debug4.Key = "debug4";
        Root.Elements[debug4.Key] = debug4;
        Box debug5 = new Box(3, 3, Color.Red, 2f);
        debug5.Center(item5.ScreenPos());
        debug5.Key = "debug5";
        Root.Elements[debug5.Key] = debug5;
        Box debug6 = new Box(3, 3, Color.Red, 2f);
        debug6.Center(item6.ScreenPos());
        debug6.Key = "debug6";
        Root.Elements[debug6.Key] = debug6;

        Box debug21 = new Box(3, 3, Color.Purple, 2f);
        debug21.Center(item1.GetCenter());
        debug21.Key = "debug21";
        Root.Elements[debug21.Key] = debug21;
        Box debug22 = new Box(3, 3, Color.Purple, 2f);
        debug22.Center(item2.GetCenter());
        debug22.Key = "debug22";
        Root.Elements[debug22.Key] = debug22;
        Box debug23 = new Box(3, 3, Color.Purple, 2f);
        debug23.Center(item3.GetCenter());
        debug23.Key = "debug23";
        Root.Elements[debug23.Key] = debug23;
        Box debug24 = new Box(3, 3, Color.Purple, 2f);
        debug24.Center(item4.GetCenter());
        debug24.Key = "debug24";
        Root.Elements[debug24.Key] = debug24;
        Box debug25 = new Box(3, 3, Color.Purple, 2f);
        debug25.Center(item5.GetCenter());
        debug25.Key = "debug25";
        Root.Elements[debug25.Key] = debug25;
        Box debug26 = new Box(3, 3, Color.Purple, 2f);
        debug26.Center(item6.GetCenter());
        debug26.Key = "debug26";
        Root.Elements[debug26.Key] = debug26;

        Box debug31 = new Box(3, 3, Color.Blue, 2f);
        debug31.Center(item1.ScreenPos() + (item1.Origin));
        debug31.Key = "debug31";
        Root.Elements[debug31.Key] = debug31;
        Box debug32 = new Box(3, 3, Color.Blue, 2f);
        debug32.Center(item2.ScreenPos() + (item2.Origin));
        debug32.Key = "debug32";
        Root.Elements[debug32.Key] = debug32;
        Box debug33 = new Box(3, 3, Color.Blue, 2f);
        debug33.Center(item3.ScreenPos() + (item3.Origin));
        debug33.Key = "debug33";
        Root.Elements[debug33.Key] = debug33;
        Box debug34 = new Box(3, 3, Color.Blue, 2f);
        debug34.Center(item4.ScreenPos() + (item4.Origin));
        debug34.Key = "debug34";
        Root.Elements[debug34.Key] = debug34;
        Box debug35 = new Box(3, 3, Color.Blue, 2f);
        debug35.Center(item5.ScreenPos() + (item5.Origin));
        debug35.Key = "debug35";
        Root.Elements[debug35.Key] = debug35;
        Box debug36 = new Box(3, 3, Color.Blue, 2f);
        debug36.Center(item6.ScreenPos() + (item6.Origin));
        debug36.Key = "debug36";
        Root.Elements[debug36.Key] = debug36;

        // remote
        Root.Animations["test"] = new CustomAnimation(0, delegate
        {
            item1.Rotation += .001f;
            item2.Rotation += .001f;
            item3.Rotation += .001f;
            item4.Rotation += .001f;
            item5.Rotation += .001f;
            item6.Rotation += .001f;
        });

        // fixed
    }
}