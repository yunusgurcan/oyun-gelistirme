using ConsoleRpg;

try
{
    if (args.Contains("--self-test", StringComparer.OrdinalIgnoreCase))
    {
        SelfTest.Run();
        return;
    }
    var game = new RpgGame();
    if (args.Contains("--demo", StringComparer.OrdinalIgnoreCase))
    {
        game.RunDemo(Console.WriteLine);
        if (!game.Won) throw new InvalidOperationException("Otomatik demo tamamlanamadı.");
    }
    else game.RunInteractive();
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Hata: {ex.Message}");
    Environment.ExitCode = 1;
}
