using Godot;

namespace Module9;

[GlobalClass]
public partial class WeaponData : Resource
{
    [Export] public string Id { get; set; } = "sword";
    [Export] public int Damage { get; set; } = 8;
    [Export] public float Cooldown { get; set; } = 0.4f;
    [Export] public float Range { get; set; } = 24;
    [Export] public bool Projectile { get; set; }
    public bool Valid => !string.IsNullOrWhiteSpace(Id) && Damage is >= 1 and <= 1000 && Cooldown is > 0 and <= 10 && Range is >= 5 and <= 400;
}
