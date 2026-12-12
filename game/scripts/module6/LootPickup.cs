#nullable enable
using Godot;

public partial class LootPickup : Area2D
{
    [Export] public string ItemId { get; set; } = "iron";
    [Export] public int Count { get; set; } = 1;
    public event System.Action<LootPickup>? PickedUp;

    public override void _Ready()
    {
        BodyEntered += body =>
        {
            if (body is PlatformPlayer) PickedUp?.Invoke(this);
        };
    }
}
