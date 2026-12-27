using Defement.Shortcuts;
using System.Windows.Input;

namespace BulkRequest.App.Wpf
{
    public static class WinKeyToInputKeyConverter
    {
        public static InputKey ToInputKey(this Key windowsKey) =>
            (InputKey)(int)windowsKey;

        public static InputModifierKey ToInputModifierKey(this ModifierKeys windowsModifierKeys)
        {
            InputModifierKey modifierKeys = InputModifierKey.None;

            if (windowsModifierKeys.HasFlag(ModifierKeys.Control))
            {
                modifierKeys |= InputModifierKey.Control;
            }

            if (windowsModifierKeys.HasFlag(ModifierKeys.Shift))
            {
                modifierKeys |= InputModifierKey.Shift;
            }

            if (windowsModifierKeys.HasFlag(ModifierKeys.Alt))
            {
                modifierKeys |= InputModifierKey.Alt;
            }

            if (windowsModifierKeys.HasFlag(ModifierKeys.Windows))
            {
                modifierKeys |= InputModifierKey.OsKey;
            }

            return modifierKeys;
        }
    }
}