namespace ConsoleRpg;

public static class WaveFactory
{
    public static List<Enemy> Create(int count)
    {
        if (count < 1) throw new ArgumentOutOfRangeException(nameof(count));
        List<Enemy> enemies = [];
        for (int wave = 1; wave <= count; wave++)
        {
            if (wave == 2)
            {
                enemies.Add(new Enemy("Zırhlı Drone", new(15, 4, 4, 0), 5));
                continue; // Özel dalga üretildi; standart düşman eklenmez.
            }
            enemies.Add(new Enemy($"Drone {wave}", new(7 + wave * 4, 2 + wave, wave, 0), wave * 2));
        }
        return enemies;
    }
}
