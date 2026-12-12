using Godot;

public partial class AnimationGallery : Node2D
{
    private SpriteFrames _characters = null!;
    private SpriteFrames _effects = null!;
    private int _page;

    public override void _Ready()
    {
        _characters = AnimationLibrary.Load(
            "res://assets/module3/character/explorer_sheet.png",
            "res://assets/module3/character/animations.json");
        _effects = AnimationLibrary.Load(
            "res://assets/module3/effects/effects_sheet.png",
            "res://assets/module3/effects/animations.json");
        ShowPage();
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.Tab)
        {
            _page = (_page + 1) % 3;
            ShowPage();
            GetViewport().SetInputAsHandled();
        }
    }

    private void ShowPage()
    {
        foreach (Node child in GetChildren())
            child.QueueFree();

        AddLabel(_page switch { 0 => "KARAKTER ANIMASYONLARI", 1 => "EFEKTLER VE ZIPLAYAN TOP", _ => "16x16 DUNYA KAROLARI" }, 6, 3, 11);
        AddLabel("TAB: SONRAKI SAYFA", 198, 5, 8);

        if (_page < 2)
        {
            var library = _page == 0 ? _characters : _effects;
            var names = library.GetAnimationNames();
            for (int i = 0; i < names.Length; i++)
            {
                int col = i % 4;
                int row = i / 4;
                var sprite = new AnimatedSprite2D { SpriteFrames = library, Position = new Vector2(15 + col * 79, 31 + row * 29) };
                AddChild(sprite);
                sprite.Play(names[i]);
                AddLabel(names[i], 28 + col * 79, 24 + row * 29, 7);
            }
        }
        else
        {
            var atlas = GD.Load<Texture2D>("res://assets/module3/tiles/world_tileset.png");
            string[] names = { "grass", "dirt", "stone", "wall", "water", "path", "tree", "plant", "top", "bottom", "left", "right", "floor", "wall", "corner", "door" };
            for (int i = 0; i < 16; i++)
            {
                int col = i % 4;
                int row = i / 4;
                var tile = new Sprite2D
                {
                    Texture = new AtlasTexture { Atlas = atlas, Region = new Rect2((i % 4) * 16, (i / 4) * 16, 16, 16) },
                    Position = new Vector2(17 + col * 79, 34 + row * 34),
                    Scale = new Vector2(1.5f, 1.5f)
                };
                AddChild(tile);
                AddLabel(names[i], 34 + col * 79, 29 + row * 34, 8);
            }
        }
    }

    private void AddLabel(string value, float x, float y, int size)
    {
        var label = new Label { Text = value, Position = new Vector2(x, y) };
        label.AddThemeFontSizeOverride("font_size", size);
        AddChild(label);
    }
}
