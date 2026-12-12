#nullable enable
using Godot;

public partial class InventoryPanel : PanelContainer
{
    public InventoryModel Model { get; set; } = null!;
    public event System.Action<int>? UseRequested;
    public event System.Action<int>? DropRequested;
    private readonly List<InventorySlotControl> _slots = new();

    public override void _Ready()
    {
        var layout = new VBoxContainer();
        AddChild(layout);
        layout.AddChild(new Label { Text = "ENVANTER | çift tık: kullan | sağ tık: bırak" });
        var grid = new GridContainer { Columns = 4 };
        layout.AddChild(grid);
        for (int i = 0; i < InventoryModel.Capacity; i++)
        {
            var slot = new InventorySlotControl { Model = Model, Index = i };
            slot.UseRequested += index => UseRequested?.Invoke(index);
            slot.DropRequested += index => DropRequested?.Invoke(index);
            slot.Moved += Refresh;
            grid.AddChild(slot);
            _slots.Add(slot);
        }
    }

    public void Refresh()
    {
        foreach (InventorySlotControl slot in _slots) slot.Refresh();
    }
}
