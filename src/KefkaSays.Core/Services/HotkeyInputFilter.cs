using KefkaSays.Core.Models;

namespace KefkaSays.Core.Services;

public sealed class HotkeyInputFilter
{
    private readonly string _leftKey;
    private readonly string _rightKey;

    public HotkeyInputFilter(string leftKey = "PageUp", string rightKey = "PageDown")
    {
        _leftKey = leftKey;
        _rightKey = rightKey;
    }

    public bool TryTranslate(string keyName, bool isKeyDown, bool isRepeat, out InputSide side)
    {
        side = default;
        if (!isKeyDown || isRepeat)
        {
            return false;
        }

        if (string.Equals(keyName, _leftKey, StringComparison.OrdinalIgnoreCase))
        {
            side = InputSide.Left;
            return true;
        }

        if (string.Equals(keyName, _rightKey, StringComparison.OrdinalIgnoreCase))
        {
            side = InputSide.Right;
            return true;
        }

        return false;
    }
}
