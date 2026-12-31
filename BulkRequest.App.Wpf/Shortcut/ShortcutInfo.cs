using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;

namespace BulkRequest.App.Wpf.KeyboardShortcut
{
    [Obsolete("Use Defement.Shortcuts.ShortcutInfo instead.")]
    public class ShortcutInfo : IEquatable<KeyGesture>, IComparable<KeyGesture>
    {
        public static bool IsHotkeyValid(Key key, ModifierKeys modifiers)
        {
            if (key < Key.None
                || key > Key.OemClear)
                return false;

            if (!ModifierKeysConverter.IsDefinedModifierKeys(modifiers))
                return false;

            if (key >= Key.F1 && key <= Key.F24 // F* keys
                || key >= Key.NumPad0 && key <= Key.Divide) // NumPad keys (except NumLock and NumEnter)
                return true;

            // Is modifier key activated
            if ((modifiers & (ModifierKeys.Alt | ModifierKeys.Control | ModifierKeys.Windows)) != ModifierKeys.None)
            {
                if ((uint)(key - 70) <= 1u // LeftWin or RightWin
                    || (uint)(key - 118) <= 3u) // LeftCtrl, RightCtrl, LeftAlt or RightAlt
                    return false;
            }
            else
            {
                if ((key >= Key.D0 && key <= Key.D9) // Digit keys
                    || (key >= Key.A && key <= Key.Z)) // Letter keys
                    return false;
            }

            return true;
        }

        public static bool TryCreateHotkey(
            Key key,
            ModifierKeys modifiers,
            out KeyGesture? hotkey)
        {
            if (!IsHotkeyValid(key, modifiers))
            {
                hotkey = null;
                return false;
            }

            try
            {
                hotkey = new(key, modifiers);
                return true;
            }
            catch (Exception)
            {
                hotkey = null;
                return false;
            }
        }

        public static bool CanCreateHotKey(Key key, ModifierKeys modifiers) =>
            TryCreateHotkey(key, modifiers, out _);

        public required string Name { get; init; }
        public required string Description { get; init; }
        public required KeyGesture Hotkey { get; init; }
        public string HotkeyString => Hotkey.ToDisplayString();

        public override string ToString() => HotkeyString;

        public bool Equals(KeyGesture? otherKey) =>
            CompareTo(otherKey) == 0;

        public int CompareTo(KeyGesture? otherKey) =>
            Hotkey.CompareWith(otherKey);

        public void Invoke() => OnInvoked(this, new());

        public event EventHandler? Invoked;

        private void OnInvoked(object sender, EventArgs e) =>
            Invoked?.Invoke(sender, e);

        public class ShortcutInfoComparer : IEqualityComparer<KeyGesture>, IComparer<KeyGesture>
        {
            public bool Equals(KeyGesture? x, KeyGesture? y) =>
                Compare(x, y) == 0;

            public int GetHashCode([DisallowNull] KeyGesture obj) =>
                obj.ToDisplayString().GetHashCode();

            public int Compare(KeyGesture? x, KeyGesture? y)
            {
                if (x is null)
                    return y is null ? 0 : -1;

                return x.CompareWith(y);
            }
        }
    }

    [Obsolete]
    public static class ShortcutKeyExtension
    {
        extension(KeyGesture key)
        {
            public string ToDisplayString()
            {
                string keyName = key.Key.ToString();
                string modifiersString = key.Modifiers.ToDisplayString();
                string shortcutString = string.IsNullOrWhiteSpace(modifiersString)
                    ? keyName
                    : $"{modifiersString}+{keyName}";
                return shortcutString;
            }

            public int CompareWith(KeyGesture? other) =>
                key.ToDisplayString().Equals(other?.ToDisplayString()) ? 0 : -1;
        }

        extension(ModifierKeys modifier)
        {
            public string ToDisplayString()
            {
                string displayString = CheckModifier(modifier, ModifierKeys.Control);
                displayString = CheckModifier(modifier, ModifierKeys.Windows, displayString);
                displayString = CheckModifier(modifier, ModifierKeys.Alt, displayString);
                displayString = CheckModifier(modifier, ModifierKeys.Shift, displayString);
                return displayString;
            }

            public string GetDisplayName() =>
                modifier switch
                {
                    ModifierKeys.Control => "Ctrl",
                    ModifierKeys.Windows => "Win",
                    ModifierKeys.Alt => "Alt",
                    ModifierKeys.Shift => "Shift",
                    _ => ""
                };
        }

        private static string CheckModifier(
            ModifierKeys modifiers,
            ModifierKeys checkingModifier,
            string originalModifiersString = "")
        {
            if (modifiers.HasFlag(checkingModifier))
            {
                if (!string.IsNullOrWhiteSpace(originalModifiersString))
                    originalModifiersString = originalModifiersString.Trim() + "+";
                else
                    originalModifiersString = "";

                originalModifiersString += checkingModifier.GetDisplayName();
            }

            return originalModifiersString;
        }
    }
}