using System.Reflection;
using GameData;

namespace MindAttic.GTFO.Shared;

// Building new items and weapons out of cloned vanilla datablocks (GES-T41).
internal static class DataBlockCopy
{
    // A new block with every writable instance property copied from `source`, so fields the mod doesn't set
    // explicitly (stamina costs, hit timing, etc.) start from the vanilla item's values.
    internal static T Clone<T>(T source) where T : GameDataBlockBase<T>, new() => CopyObject(source);

    // The same copy for a plain data object inside a datablock (shared with vanilla, so never edited in place).
    internal static T CopyObject<T>(T source) where T : new()
    {
        var copy = new T();
        foreach (var property in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!property.CanRead || !property.CanWrite || property.GetIndexParameters().Length > 0) continue;
            property.SetValue(copy, property.GetValue(source));
        }
        return copy;
    }
}
