namespace NullSpace
{
    public partial class NullSpace
    {
        // public static void AnimationPause(string pattern)
        // {
        //     var keys5 = new List<string>(Animations.Keys);
        //     foreach (string key in keys5)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Animations[key].Pause();
        //         }
        //     }
        // }
        //
        // public static void AnimationResume(string pattern)
        // {
        //     var keys5 = new List<string>(Animations.Keys);
        //     foreach (string key in keys5)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Animations[key].Unpause();
        //         }
        //     }
        // }
        //
        // public static void RemoveByPattern(List<string> patterns)
        // {
        //     if (patterns == null || patterns.Count == 0)
        //         return;
        //
        //     var keys = new List<string>(Elements.Keys);
        //     foreach (string key in keys)
        //     {
        //         if (patterns.Any(pat => key.IndexOf(pat) >= 0) && Elements.ContainsKey(key))
        //         {
        //             Remove(Elements[key]);
        //         }
        //     }
        //
        //     var keyss = new List<string>(Elements.Keys);
        //     foreach (string key in keyss)
        //     {
        //         if (patterns.Any(pat => key.IndexOf(pat) >= 0) && Elements.ContainsKey(key))
        //         {
        //             Remove(Elements[key]);
        //         }
        //     }
        //
        //     var keys2 = new List<string>(Elements.Keys);
        //     foreach (string key in keys2)
        //     {
        //         if (patterns.Any(pat => key.IndexOf(pat) >= 0) && Elements.ContainsKey(key))
        //         {
        //             Remove(Elements[key]);
        //         }
        //     }
        //
        //     var keys3 = new List<string>(Describables.Keys);
        //     foreach (string key in keys3)
        //     {
        //         if (patterns.Any(pat => key.IndexOf(pat) >= 0) && Describables.ContainsKey(key))
        //         {
        //             Remove(key);
        //         }
        //     }
        //
        //     var keys4 = new List<string>(Draggables.Keys);
        //     foreach (string key in keys4)
        //     {
        //         if (patterns.Any(pat => key.IndexOf(pat) >= 0) && Draggables.ContainsKey(key))
        //         {
        //             Remove(key);
        //         }
        //     }
        //
        //     var keys5 = new List<string>(Animations.Keys);
        //     foreach (string key in keys5)
        //     {
        //         if (patterns.Any(pat => key.IndexOf(pat) >= 0))
        //         {
        //             Animations.Remove(key);
        //         }
        //     }
        // }
        //
        // public static void RemoveByPattern(string pattern)
        // {
        //     if (pattern == null)
        //         return;
        //
        //     var keys = new List<string>(Elements.Keys);
        //     foreach (string key in keys)
        //     {
        //         if (key.IndexOf(pattern) >= 0 && Elements.ContainsKey(key))
        //         {
        //             Remove(Elements[key]);
        //         }
        //     }
        //
        //     var keyss = new List<string>(Elements.Keys);
        //     foreach (string key in keyss)
        //     {
        //         if (key.IndexOf(pattern) >= 0 && Elements.ContainsKey(key))
        //         {
        //             Remove(Elements[key]);
        //         }
        //     }
        //
        //     var keysss = new List<string>(Elements3.Keys);
        //     foreach (string key in keysss)
        //     {
        //         if (key.IndexOf(pattern) >= 0 && Elements3.ContainsKey(key))
        //         {
        //             Remove(Elements3[key]);
        //         }
        //     }
        //
        //     var keys2 = new List<string>(Buttons.Keys);
        //     foreach (string key in keys2)
        //     {
        //         if (key.IndexOf(pattern) >= 0 && Buttons.ContainsKey(key))
        //         {
        //             Remove(Elements[key]);
        //         }
        //     }
        //
        //     var keys3 = new List<string>(Describables.Keys);
        //     foreach (string key in keys3)
        //     {
        //         if (key.IndexOf(pattern) >= 0 && Describables.ContainsKey(key))
        //         {
        //             Remove(key);
        //         }
        //     }
        //
        //     var keys4 = new List<string>(Draggables.Keys);
        //     foreach (string key in keys4)
        //     {
        //         if (key.IndexOf(pattern) >= 0 && Draggables.ContainsKey(key))
        //         {
        //             Remove(key);
        //         }
        //     }
        //
        //     var keys5 = new List<string>(Animations.Keys);
        //     foreach (string key in keys5)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Animations.Remove(key);
        //         }
        //     }
        // }
        //
        // public static void HideByPattern(string pattern)
        // {
        //     var keys = new List<string>(Elements.Keys);
        //     foreach (string key in keys)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Elements[key].Visible = false;
        //         }
        //     }
        // }
        //
        // public static void ShowByPattern(string pattern)
        // {
        //     var keys = new List<string>(Elements.Keys);
        //     foreach (string key in keys)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Elements[key].Visible = true;
        //         }
        //     }
        // }

        // public static List<Element> GetElementsByPattern(string pattern)
        // {
        //     List<Element> result = [];
        //
        //     var keys = new List<string>(Elements.Keys);
        //     foreach (string key in keys)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             result.Add(Elements[key]);
        //         }
        //     }
        //
        //     return result;
        // }

        // public static List<Button> GetButtonsByPattern(string pattern)
        // {
        //     List<Button> result = new List<Button>();
        //
        //     var keys = new List<string>(Buttons.Keys);
        //     foreach (string key in keys)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             result.Add(Elements[key]);
        //         }
        //     }
        //
        //     return result;
        // }

        // public static List<Element> GetDescribablesByPattern(string pattern)
        // {
        //     List<Element> result = [];
        //
        //     var keys = new List<string>(Describables.Keys);
        //     foreach (string key in keys)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             result.Add(Describables[key]);
        //         }
        //     }
        //
        //     return result;
        // }

        // public static void SetInteractiveByPattern(string pattern, bool click, bool describe, bool drag)
        // {
        //     var keys2 = new List<string>(Buttons.Keys);
        //     foreach (string key in keys2)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Elements[key].Clickable = click;
        //             Elements[key].Describable = describe;
        //             Elements[key].Draggable = drag;
        //         }
        //     }
        //     var keys3 = new List<string>(Describables.Keys);
        //     foreach (string key in keys3)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Describables[key].Clickable = click;
        //             Describables[key].Describable = describe;
        //             Describables[key].Draggable = drag;
        //         }
        //     }
        //     var keys4 = new List<string>(Draggables.Keys);
        //     foreach (string key in keys4)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Draggables[key].Clickable = click;
        //             Draggables[key].Describable = describe;
        //             Draggables[key].Draggable = drag;
        //         }
        //     }
        // }

        // public static void EnableDescribe(string pattern)
        // {
        //     var keys2 = new List<string>(Buttons.Keys);
        //     foreach (string key in keys2)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Elements[key].Describable = true;
        //             Elements[key].Clickable = true;
        //         }
        //     }
        //     var keys3 = new List<string>(Describables.Keys);
        //     foreach (string key in keys3)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Describables[key].Describable = true;
        //             Describables[key].Clickable = true;
        //         }
        //     }
        //     var keys4 = new List<string>(Draggables.Keys);
        //     foreach (string key in keys4)
        //     {
        //         if (key.IndexOf(pattern) >= 0)
        //         {
        //             Draggables[key].Describable = true;
        //             Draggables[key].Clickable = true;
        //         }
        //     }
        // }

        // public static void RemoveAllElements()
        // {
        //     // unload them
        //     List<string> keys = Elements.Keys.ToList();
        //     while (keys.Count > 0)
        //     {
        //         Remove(keys[0]);
        //         keys.RemoveAt(0);
        //     }
        //     keys = Buttons.Keys.ToList();
        //     while (keys.Count > 0)
        //     {
        //         Remove(keys[0]);
        //         keys.RemoveAt(0);
        //     }
        //     keys = Describables.Keys.ToList();
        //     while (keys.Count > 0)
        //     {
        //         Remove(keys[0]);
        //         keys.RemoveAt(0);
        //     }
        //     keys = Draggables.Keys.ToList();
        //     while (keys.Count > 0)
        //     {
        //         Remove(keys[0]);
        //         keys.RemoveAt(0);
        //     }
        //
        //     // empty all elements
        //     Elements = new ElementDictionary<string, Element>();
        //     Buttons = new Dictionary<string, Button>();
        //     Describables = new Dictionary<string, Element>();
        //     Draggables = new Dictionary<string, Element>();
        //     Animations = new Dictionary<string, Animation>();
        //     MouseOverElements = [];
        //     LastMouseOverElements = [];
        // }

        // public static void Remove(Element element)
        // {
        //     if (element == null)
        //         return;
        //
        //     if (element is CompoundElement compound)
        //     {
        //         foreach (Element child in compound.GetElements())
        //             Remove(child);
        //     }
        //
        //     element.Unload();
        //
        //     if (Elements.ContainsValue(element))
        //         Elements.Remove(element.Key);
        //     if (Elements.ContainsValue(element))
        //         Elements.Remove(element.Key);
        //     if (Elements3.ContainsValue(element))
        //         Elements3.Remove(element.Key);
        //     if (Elements4.ContainsValue(element))
        //         Elements4.Remove(element.Key);
        //     if (element is Button button && Buttons.ContainsValue(button))
        //         Elements.Remove(button.Key);
        //     if (Describables.ContainsValue(element))
        //         Describables.Remove(element.Key);
        //     if (Draggables.ContainsValue(element))
        //         Draggables.Remove(element.Key);
        //
        //     element = null;
        // }

        // public static void Remove(String key)
        // {
        //     if (key == null)
        //         return;
        //
        //     Element element = null;
        //
        //     if (Elements.ContainsKey(key))
        //         element = Elements[key];
        //     if (Elements.ContainsKey(key))
        //         element = Elements[key];
        //     if (Elements3.ContainsKey(key))
        //         element = Elements3[key];
        //     if (element == null && Buttons.ContainsKey(key))
        //         element = Elements[key];
        //     if (element == null && Describables.ContainsKey(key))
        //         element = Describables[key];
        //     if (element == null && Draggables.ContainsKey(key))
        //         element = Draggables[key];
        //
        //     if (element == null)
        //         return;
        //
        //     element.Unload();
        //
        //     if (Elements.ContainsKey(key))
        //         Elements.Remove(key);
        //     if (Elements.ContainsKey(key))
        //         Elements.Remove(key);
        //     if (Elements3.ContainsKey(key))
        //         Elements3.Remove(key);
        //     if (Buttons.ContainsKey(key))
        //         Elements.Remove(key);
        //     if (Describables.ContainsKey(key))
        //         Describables.Remove(key);
        //     if (Draggables.ContainsKey(key))
        //         Draggables.Remove(key);
        //     if (Animations.ContainsKey(key))
        //         Animations.Remove(key);
        //
        //     element = null;
        // }
    }
}
