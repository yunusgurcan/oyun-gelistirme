using Godot;

namespace Module9;

[GlobalClass]
public partial class ActorDefinition : Resource
{
    [Export] public string Id { get; set; } = "actor";
    [Export] public string DisplayName { get; set; } = "Actor";
    [Export] public int MaxHealth { get; set; } = 30;
    [Export] public float Speed { get; set; } = 40;
    [Export] public int Damage { get; set; } = 5;
    [Export] public float AttackCooldown { get; set; } = 0.5f;
    [Export] public float Range { get; set; } = 20;
    [Export] public Color Color { get; set; } = Colors.White;
    [Export] public bool Ranged { get; set; }
    public bool Valid => !string.IsNullOrWhiteSpace(Id) && MaxHealth is >= 1 and <= 10000 && Speed is > 0 and <= 1000 && Damage is >= 1 and <= 1000 && AttackCooldown is > 0 and <= 10 && Range is >= 5 and <= 400;
}
