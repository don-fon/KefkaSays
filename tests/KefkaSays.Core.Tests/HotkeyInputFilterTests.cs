using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class HotkeyInputFilterTests
{
    [Fact]
    public void PageUpMapsToLeft()
    {
        var filter = new HotkeyInputFilter();

        var accepted = filter.TryTranslate("PageUp", isKeyDown: true, isRepeat: false, out var side);

        Assert.True(accepted);
        Assert.Equal(InputSide.Left, side);
    }

    [Fact]
    public void PageDownMapsToRight()
    {
        var filter = new HotkeyInputFilter();

        var accepted = filter.TryTranslate("PageDown", isKeyDown: true, isRepeat: false, out var side);

        Assert.True(accepted);
        Assert.Equal(InputSide.Right, side);
    }

    [Theory]
    [InlineData("A", true, false)]
    [InlineData("PageUp", false, false)]
    [InlineData("PageUp", true, true)]
    public void NonHandledOrRepeatedKeysAreIgnored(string keyName, bool isKeyDown, bool isRepeat)
    {
        var filter = new HotkeyInputFilter();

        var accepted = filter.TryTranslate(keyName, isKeyDown, isRepeat, out _);

        Assert.False(accepted);
    }
}
