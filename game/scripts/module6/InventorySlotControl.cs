#nullable enable
using Godot;

public partial class InventorySlotControl : PanelContainer
{
    public InventoryModel Model { get; set; } = null!;
    public int Index { get; set; }
    public event System.Action<int>? UseRequested;
    public event System.Action<int>? DropRequested;
    public event System.Action? Moved;
    private Label _label = null!;

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(70, 25);
        MouseFilter = MouseFilterEnum.Stop;
        _label = new Label();
        _label.MouseFilter = MouseFilterEnum.Ignore;
        _label.AddThemeFontSizeOverride("font_size", 8);
        AddChild(_label);
        Refresh();
    }

    public void Refresh()
    {
        if (_label is null) return;
        ItemStack? stack = Model.Get(Index);
        _label.Text = stack is null ? $"{Index + 1}: boş" : $"{Index + 1}: {ItemCatalog.TryGet(stack.ItemId, out var item) switch { true => item.Name, _ => stack.ItemId }} x{stack.Count}";
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is not InputEventMouseButton button || !button.Pressed) return;
        if (button.ButtonIndex == MouseButton.Right) DropRequested?.Invoke(Index);
        if (button.ButtonIndex == MouseButton.Left && button.DoubleClick) UseRequested?.Invoke(Index);
    }

    public override Variant _GetDragData(Vector2 atPosition)
    {
        if (Model.Get(Index) is null) return default;
        SetDragPreview(new Label { Text = Model.Get(Index)!.ItemId });
        return Index;
    }

    public override bool _CanDropData(Vector2 atPosition, Variant data)
        => data.VariantType == Variant.Type.Int && data.AsInt32() is >= 0 and < InventoryModel.Capacity;

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        if (Model.MoveOrMerge(data.AsInt32(), Index)) Moved?.Invoke();
    }
}
