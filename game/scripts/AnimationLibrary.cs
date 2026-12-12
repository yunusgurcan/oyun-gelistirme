using System.Text.Json;
using Godot;

public static class AnimationLibrary
{
    public static SpriteFrames Load(string imagePath, string dataPath)
    {
        var texture = GD.Load<Texture2D>(imagePath);
        using var document = JsonDocument.Parse(FileAccess.GetFileAsString(dataPath));
        var root = document.RootElement;
        int width = root.GetProperty("frame_width").GetInt32();
        int height = root.GetProperty("frame_height").GetInt32();
        var frames = new SpriteFrames();
        frames.RemoveAnimation("default");

        foreach (var animation in root.GetProperty("animations").EnumerateObject())
        {
            var data = animation.Value;
            int row = data.GetProperty("row").GetInt32();
            int count = data.GetProperty("frames").GetInt32();
            frames.AddAnimation(animation.Name);
            frames.SetAnimationSpeed(animation.Name, 10.0f);
            frames.SetAnimationLoopMode(animation.Name,
                data.GetProperty("loop").GetBoolean() ? SpriteFrames.LoopMode.Linear : SpriteFrames.LoopMode.None);
            for (int i = 0; i < count; i++)
            {
                var tile = new AtlasTexture
                {
                    Atlas = texture,
                    Region = new Rect2(i * width, row * height, width, height)
                };
                float duration = data.GetProperty("durations_ms")[i].GetSingle() / 100.0f;
                frames.AddFrame(animation.Name, tile, duration);
            }
        }
        return frames;
    }
}
