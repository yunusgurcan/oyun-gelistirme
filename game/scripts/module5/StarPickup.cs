#nullable enable
using Godot;

public partial class StarPickup : Area2D
{
    public event System.Action<StarPickup>? Collected;
    public bool IsCollected { get; private set; }

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public void Collect()
    {
        if (IsCollected) return;
        IsCollected = true;
        Collected?.Invoke(this);
        QueueFree();
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is PlatformPlayer) Collect();
    }
}
