using System.Collections.ObjectModel;
using System.Windows.Input;

namespace BulkRequest.App.Wpf.KeyboardShortcut
{
    [Obsolete("Use Defement.Shortcuts.ShortcutDictionary instead.")]
    public class ShortcutDictionary : KeyedCollection<KeyGesture, ShortcutInfo>, IReadOnlyDictionary<KeyGesture, ShortcutInfo>
    {
        public ShortcutDictionary()
            : base(
                  new ShortcutInfo.ShortcutInfoComparer(),
                  dictionaryCreationThreshold: 0)
        { }

        public IEnumerable<KeyGesture> Keys =>
            ((Collection<ShortcutInfo>)this).Select(s => s.Hotkey);

        public IEnumerable<ShortcutInfo> Values => this;

        public bool ContainsKey(KeyGesture key) =>
            ((Collection<ShortcutInfo>)this).Any(s => s.Equals(key));

        protected override KeyGesture GetKeyForItem(ShortcutInfo item) =>
            item.Hotkey;

        IEnumerator<KeyValuePair<KeyGesture, ShortcutInfo>> IEnumerable<KeyValuePair<KeyGesture, ShortcutInfo>>.GetEnumerator()
        {
            foreach (ShortcutInfo shortcut in this)
                yield return new(shortcut.Hotkey, shortcut);
        }
    }

    [Obsolete("Use Defement.Shortcuts.IShortcutsOwner instead.")]
    public interface IShortcutsOwner
    {
        ShortcutDictionary GetShortcuts();
    }
}