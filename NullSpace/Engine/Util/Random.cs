using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace NullSpace
{
    public static class RandomExtensions
    {
        public static JsonSerializerSettings SerializerSettings;

        static RandomExtensions()
        {
            SerializerSettings = new JsonSerializerSettings { ContractResolver = new ContractResolver() };
        }

        /// <summary>
        /// Create a new random instance which is a deep copy of the instance provided.
        /// </summary>
        /// <param name="random">Object to clone.</param>
        /// <returns>New random instance.</returns>
        public static Random Clone(this Random random)
        {
            return Deserialize(random.Serialize());
        }

        /// <summary>
        /// Deserializes a string into a <see cref="Random" /> object.
        /// </summary>
        /// <param name="state">State to deserialize.</param>
        /// <returns>Random object.</returns>
        public static Random Deserialize(string state)
        {
            return JsonConvert.DeserializeObject<Random>(state, SerializerSettings);
        }

        /// <summary>
        /// Serializes a <see cref="Random" /> object.
        /// </summary>
        /// <param name="random">Object to serialize.</param>
        /// <returns>String representing the state of the Random object.</returns>
        public static string Serialize(this Random random)
        {
            return JsonConvert.SerializeObject(random, SerializerSettings);
        }

        public class ContractResolver : DefaultContractResolver
        {
            protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
            {
                List<JsonProperty> properties = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    .Select(p => base.CreateProperty(p, memberSerialization))
                    .Union(type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                        .Select(f => base.CreateProperty(f, memberSerialization)))
                    .ToList();

                properties.ForEach(p => { p.Writable = true; p.Readable = true; });

                return properties;
            }
        }
    }

    public partial class NullSpace
    {
        // stuff like vending items falling, enemies changing direction
        public static DTRandom Random = new DTRandom();
        // only to be used during combat, not to be interrupted by dungeon events
        public static DTRandom CombatRandom = new DTRandom();
        public static string CombatRandomSnapShot = "";
        // deterministic dungeon generation
        public static DTRandom DungeonRandom = new DTRandom();
        // deterministic actions/items
        public static DTRandom LootRandom = new DTRandom();

        public class DTRandom
        {
            public Random LocalRandom;

            public DTRandom()
            {
                LocalRandom = new Random();
            }

            public DTRandom(int seed)
            {
                LocalRandom = new Random(seed);
            }

            public DTRandom(string state)
            {
                LocalRandom = RandomExtensions.Deserialize(state);
            }

            public int Next()
            {
                string debug = "";
                if (this != Random)
                    debug = LocalRandom.Serialize();

                return LocalRandom.Next();
            }

            public int Next(int p1)
            {
                string debug = "";
                if (this != Random)
                    debug = LocalRandom.Serialize();

                return LocalRandom.Next(p1);
            }

            public int Next(int p1, int p2)
            {
                string debug = "";
                if (this != Random)
                    debug = LocalRandom.Serialize();

                return LocalRandom.Next(p1, p2);
            }

            public double NextDouble()
            {
                string debug = "";
                if (this != Random)
                    debug = LocalRandom.Serialize();

                return LocalRandom.NextDouble();
            }

            public string Serialize()
            {
                return LocalRandom.Serialize();
            }
        }
    }
}
