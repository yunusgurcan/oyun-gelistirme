using Godot;

namespace Module9;

[GlobalClass]
public partial class AbilityData : Resource
{
    [Export] public string Id { get; set; } = "pulse";
    [Export] public int ManaCost { get; set; } = 25;
    [Export] public float Cooldown { get; set; } = 3;
    [Export] public float Radius { get; set; } = 48;
    public bool Valid => !string.IsNullOrWhiteSpace(Id) && ManaCost is >= 0 and <= 100 && Cooldown is >= 0 and <= 60 && Radius is > 0 and <= 400;
}
