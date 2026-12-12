using Godot;

public partial class PlatformResult : Control
{
    public override void _Ready()
    {
        GetNode<Label>("Message").Text = PlatformRunState.Won
            ? $"KAZANDIN!\n{PlatformRunState.Score} yıldız topladın."
            : $"KAYBETTİN\n{PlatformRunState.Message}";
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode is Key.R or Key.Enter)
            GetTree().ChangeSceneToFile("res://scenes/platform_level.tscn");
    }
}
