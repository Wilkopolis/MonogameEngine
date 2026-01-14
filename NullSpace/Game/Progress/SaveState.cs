using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.ComponentModel;
using System.Globalization;
using System.Text.Json.Nodes;
using static NullSpace.NullSpace;

namespace NullSpace;

public partial class NullSpace
{

    public static float TotalVim = 0;
    public static float MaxVim = 300;

    public static string SaveFilePath = "savegame.sav";

    public class SaveState
    {
        public float TotalVim = 0;
        public float MaxVim = 0;
    }

    static void State_SaveState()
    {
        try
        {
            // serialize our current state
            SaveState saveState = new SaveState();
            saveState.TotalVim = TotalVim;
            saveState.MaxVim = MaxVim;

            // save it to disk
            string saveData = JsonConvert.SerializeObject(saveState, Formatting.Indented,
            new JsonSerializerSettings
            {
                PreserveReferencesHandling = PreserveReferencesHandling.Objects
            });

            System.IO.File.WriteAllText(SaveFilePath, saveData);

            SaveFlags();
        }
        catch (Exception e)
        {
            Console.WriteLine("Error saving game: " + e.Message);
        }
    }

    bool State_DoesStateExists()
    {
        return System.IO.File.Exists(SaveFilePath);
    }

    void State_LoadState()
    {
        try
        {
            string saveData = System.IO.File.ReadAllText(SaveFilePath);

            SaveState saveState = JsonConvert.DeserializeObject<SaveState>(saveData,
                new JsonSerializerSettings
                {
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects
                }
            );

            TotalVim = saveState.TotalVim;
            MaxVim = saveState.MaxVim;

            //Screens.Game.Game_OnLoad();
        }
        catch (Exception e)
        {
            Console.WriteLine("Error loading game: " + e.Message);
        }
    }

    public class Vector2IJsonConverter : JsonConverter<Vector2I>
    {
        public override Vector2I ReadJson(JsonReader reader, Type objectType, Vector2I existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var s = (string)reader.Value;
            // expected format: "(x,y)"
            if (string.IsNullOrWhiteSpace(s)) return default;
            s = s.Trim(' ', '(', ')');
            var parts = s.Split(',');
            if (parts.Length != 2) throw new JsonSerializationException($"Invalid Vector2I '{s}'");
            int x = int.Parse(parts[0], CultureInfo.InvariantCulture);
            int y = int.Parse(parts[1], CultureInfo.InvariantCulture);
            return new Vector2I(x, y);
        }

        public override void WriteJson(JsonWriter writer, Vector2I value, JsonSerializer serializer)
        {
            writer.WriteValue($"({value.X},{value.Y})");
        }
    }
}
