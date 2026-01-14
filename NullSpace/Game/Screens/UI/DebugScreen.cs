using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace NullSpace;

public partial class NullSpace
{
    public class DebugScreen : Screen
    {
        public DebugScreen(int width, int height) : base(width, height)
        {
            this.UpdateHandler = UpdateDebugScreen;

            this.CreateInitialUI();
        }

        public void CreateInitialUI()
        {
            CreateOrderCombo();
            //CreateNPCCombo();
            CreateItemCombo();
            CreateMiscCombo();
        }

        void CreateOrderCombo()
        {
            //CompoundElement orderCombo = new CompoundElement();
            //this.Add("orderCombo", orderCombo);

            //CompoundElement orderHeader = new CompoundElement();
            //orderCombo.Add(orderHeader);

            //int x = 4;
            //int y = 0;
            //const int padding = 3;
            //const int spacing = 3;

            //string[] columns = new[] { "Id", "Worker", "PartCount", "TimeAdded", "Operation", "Location" };

            //// Track the maximum height of header elements so we can place the rows container below
            //int headerMaxHeight = 0;

            //foreach (var col in columns)
            //{
            //    Text colText = new Text(col, Spritefonts.RobotoMono12, x, y);
            //    orderHeader.Add(colText);

            //    int bgWidth = colText.Width + padding * 2;
            //    int bgHeight = colText.Height + padding * 2;
            //    Box colBg = new Box(bgWidth, bgHeight, Color.Black, x - padding, y - padding, 0.9f);
            //    colBg.Alpha = 0.8f;
            //    orderHeader.Add(colBg);

            //    headerMaxHeight = Math.Max(headerMaxHeight, bgHeight);

            //    // advance x for next column
            //    x += bgWidth + spacing;
            //}

            //// Create a rows container below the header for future order entries
            //int rowsY = y + headerMaxHeight + 6; // small margin between header and rows
            //CompoundElement rowsContainer = new CompoundElement();
            //rowsContainer.Key = "rowsContainer";
            //rowsContainer.Position.Y = 20;

            //orderCombo.Add(rowsContainer);
            //orderCombo.Resize();
        }

        void CreateMiscCombo()
        {
            //CompoundElement orderCombo = new CompoundElement();
            //this.Add("miscCombo", orderCombo);

            //CompoundElement orderHeader = new CompoundElement();
            //orderCombo.Add(orderHeader);

            //int x = 4;
            //int y = 0;
            //const int padding = 3;
            //const int spacing = 3;

            //string[] columns = new[] { "Misc" };

            //// Track the maximum height of header elements so we can place the rows container below
            //int headerMaxHeight = 0;

            //foreach (var col in columns)
            //{
            //    Text colText = new Text(col, Spritefonts.RobotoMono12, x, y);
            //    orderHeader.Add(colText);

            //    int bgWidth = colText.Width + padding * 2;
            //    int bgHeight = colText.Height + padding * 2;
            //    Box colBg = new Box(bgWidth, bgHeight, Color.Black, x - padding, y - padding, 0.9f);
            //    colBg.Alpha = 0.8f;
            //    orderHeader.Add(colBg);

            //    headerMaxHeight = Math.Max(headerMaxHeight, bgHeight);

            //    // advance x for next column
            //    x += bgWidth + spacing;
            //}

            //// Create a rows container below the header for future order entries
            //int rowsY = y + headerMaxHeight + 6; // small margin between header and rows
            //CompoundElement rowsContainer = new CompoundElement();
            //rowsContainer.Key = "rowsContainer";
            //rowsContainer.Position.Y = 20;

            //orderCombo.Add(rowsContainer);
            //orderCombo.Resize();
        }

        void CreateNPCCombo()
        {
            //CompoundElement npcCombo = new CompoundElement();
            //this.Add("npcCombo", npcCombo);

            //CompoundElement npcHeader = new CompoundElement();
            //npcCombo.Add(npcHeader);

            //int x = 4;
            //int y = 0;
            //const int padding = 3;
            //const int spacing = 12;
            //int fontSize = 12;

            //string[] columns = new[] { "Id", "Type", "Operation", "Destination", "Inventory" };

            //// Track the maximum height of header elements so we can place the rows container below
            //int headerMaxHeight = 0;

            //foreach (var col in columns)
            //{
            //    Text colText = new Text(col, Spritefonts.RobotoMono12, x, y);
            //    npcHeader.Add(colText);

            //    int bgWidth = colText.Width + padding * 2;
            //    int bgHeight = colText.Height + padding * 2;
            //    Box colBg = new Box(bgWidth, bgHeight, Color.Black, x - padding, y - padding, 0.9f);
            //    colBg.Alpha = 0.4f;
            //    npcHeader.Add(colBg);

            //    headerMaxHeight = Math.Max(headerMaxHeight, bgHeight);

            //    // advance x for next column
            //    x += bgWidth + spacing;
            //}

            //// Create a rows container below the header for future npc entries
            //int rowsY = y + headerMaxHeight + 6; // small margin between header and rows
            //CompoundElement rowsContainer = new CompoundElement();
            //rowsContainer.Key = "rowsContainer";
            //rowsContainer.Position.Y = rowsY;

            //npcCombo.Add(rowsContainer);
            //npcCombo.Resize();

            //npcCombo.Position.X = WIDTH - npcCombo.Width;
        }

        void CreateItemCombo()
        {
            //CompoundElement itemCombo = new CompoundElement();
            //this.Add("itemCombo", itemCombo);

            //CompoundElement itemHeader = new CompoundElement();
            //itemCombo.Add(itemHeader);

            //int x = 4;
            //int y = 0;
            //const int padding = 3;
            //const int spacing = 12;

            //// Track the maximum height of header elements so we can place the rows container below
            //Text colText = new Text("Items", Spritefonts.RobotoMono12, x, y);
            //itemHeader.Add(colText);

            //Box colBg = new Box(150, 20, Color.Black, x - padding, y - padding, 0.9f);
            //colBg.Alpha = 0.8f;
            //itemHeader.Add(colBg);

            //// Create a rows container below the header for future npc entries
            //CompoundElement rowsContainer = new CompoundElement();
            //rowsContainer.Key = "rowsContainer";
            //rowsContainer.Position.Y = 20;

            //itemCombo.Add(rowsContainer);
            //itemCombo.Resize();

            //itemCombo.Position.Y = HEIGHT - itemCombo.Height;
        }

        public void UpdateDebugScreen(float delta)
        {
            // update the orders
            UpdateOrderCombo();

            // update the npcs

            // update the items
            UpdateItemCombo();

            // update misc information
            UpdateMiscCombo();
        }

        public void UpdateOrderCombo()
        {
            // get the order combo
            //CompoundElement orderCombo = (CompoundElement)this.Elements["orderCombo"];

            //// get the row container child
            //CompoundElement container = (CompoundElement)orderCombo.GetChild("rowsContainer");

            //// remove all row container children
            //container.Unload();

            //int y = 0;
            //foreach (Order order in Orders)
            //{
            //    // make order entry for each active order
            //    CompoundElement orderSummary = CreateOrderSummary(order);
            //    orderSummary.Position.Y = y;

            //    y += 20;

            //    // add the order entry to the row container
            //    container.Add(orderSummary);
            //}
        }

        //CompoundElement CreateOrderSummary(Order order)
        //{
        //    // make an order summary compound element
        //    CompoundElement row = new CompoundElement();

        //    // add an order 
        //    int x = 10;
        //    int y = 0;
        //    int width = Elements["orderCombo"].Width;

        //    Text orderId = new Text(order.Id.ToString(), Spritefonts.RobotoMono10, x, y, 1f);
        //    orderId.Alpha = .8f;
        //    row.Add(orderId);

        //    x = 60;

        //    string workerString = order.AssignedWorker == null ? "-" : order.AssignedWorker.Id.ToString();
        //    Text workerId = new Text(workerString, Spritefonts.RobotoMono10, x, y, 1f);
        //    workerId.Alpha = .8f;
        //    row.Add(workerId);

        //    x = 140;

        //    Text partCount = new Text(order.Parts.Count.ToString(), Spritefonts.RobotoMono10, x, y, 1f);
        //    partCount.Alpha = .8f;
        //    row.Add(partCount);

        //    x = 210;

        //    Text timeAdded = new Text(order.AddTime.ToString("HH:mm:ss"), Spritefonts.RobotoMono10, x, y, 1f);
        //    timeAdded.Alpha = .8f;
        //    row.Add(timeAdded);

        //    x = 300;

        //    OrderPart currentPart = order.Parts[order.CurrentOrderPart];

        //    Text operation = new Text(currentPart.Operation.ToString(), Spritefonts.RobotoMono10, x, y, 1f);
        //    operation.Alpha = .8f;
        //    row.Add(operation);

        //    x = 420;

        //    Text location = new Text(currentPart.Location.ToString(), Spritefonts.RobotoMono10, x, y, 1f);
        //    location.Alpha = .8f;
        //    row.Add(location);

        //    Box bg = new Box(width, 16, Color.Black, 0, 0, 0.5f);
        //    bg.Alpha = .8f;
        //    row.Add(bg);

        //    return row;
        //}

        public void UpdateItemCombo()
        {
            // get the order combo
            //CompoundElement itemCombo = (CompoundElement)this.Elements["itemCombo"];

            //// get the row container child
            //CompoundElement container = (CompoundElement)itemCombo.GetChild("rowsContainer");

            //// remove all row container children
            //container.Unload();

            //int x = 0; int y = 0;
            //foreach (var key in ItemCount)
            //{
            //    var type = key.Key;
            //    int count = key.Value.Count();
            //    // make order entry for each active order
            //    CompoundElement itemSummary = CreateItemSummary(type, count);
            //    itemSummary.Position.X = x;
            //    itemSummary.Position.Y = y;

            //    x += 50;

            //    if (x > 250)
            //    {
            //        x = 0;
            //        y += 20;
            //    }

            //    // add the order entry to the row container
            //    container.Add(itemSummary);
            //}

            //itemCombo.Resize();
            //itemCombo.Position.Y = HEIGHT - itemCombo.Height;
        }

        //public CompoundElement CreateItemSummary(ObjectType objectType, int count)
        //{
        //    CompoundElement result = new CompoundElement();

        //    Sprite itemSprite = new Sprite(0, 0, Textures[Game_GetObjectTypeArtPath(objectType)], 1f, 1f);
        //    itemSprite.Fit(20);
        //    result.Add(itemSprite);

        //    Text itemCount = new Text("x" + count, Spritefonts.RobotoMono10, 24, 0);
        //    result.Add(itemCount);

        //    Box bg = new Box(50, 20, Color.Black, 0, 0, 0f);
        //    bg.Alpha = .7f;
        //    result.Add(bg);

        //    return result;
        //}

        public void UpdateMiscCombo()
        {
            // get the misc combo
            //CompoundElement miscCombo = (CompoundElement)this.Elements["miscCombo"];
            //// get the row container child
            //CompoundElement container = (CompoundElement)miscCombo.GetChild("rowsContainer");
            //// remove all row container children
            //container.Unload();
            //int y = 0;

            //Text unlockedtiles = new Text("Vim: " + TotalVim, Spritefonts.RobotoMono10, 0, y);
            //container.Add(unlockedtiles);

            //miscCombo.Resize();
            
            //Box bg = new Box(container.Width, container.Height, Color.Black, 0, 0, 0.5f);
            //bg.Alpha = .8f;
            //container.Add(bg);

            //miscCombo.Position.X = WIDTH - miscCombo.Width;
        }
    }
}

