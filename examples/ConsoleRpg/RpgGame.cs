namespace ConsoleRpg;

public sealed class RpgGame
{
    private readonly List<Enemy> _waves = WaveFactory.Create(3);
    private readonly GameEvents _events = new();
    private int _waveIndex;
    private bool _finished;

    public RpgGame()
    {
        Hero = new Player("Kaşif", new(30, 5, 2, 8));
        Hero.Inventory.Add(new Item("İksir", ItemKind.Potion, 8));
        _events.EnemyDefeated += enemy =>
        {
            Score += enemy.Reward;
            var reward = new Item("Altın", ItemKind.Coin, enemy.Reward);
            Hero.Inventory.QueueLoot(reward);
            _events.PublishLoot(reward);
        };
        _events.LootFound += item => _events.PublishMessage($"Ganimet hazır: {item.Name}");
    }

    public Player Hero { get; }
    public int Score { get; private set; }
    public bool Finished => _finished;
    public bool Won => _finished && Hero.IsAlive && _waveIndex >= _waves.Count;
    public Enemy? CurrentEnemy => _waveIndex < _waves.Count && _waves[_waveIndex].IsAlive ? _waves[_waveIndex] : null;

    public void RunInteractive()
    {
        _events.Message += Console.WriteLine;
        Console.WriteLine("YILDIZ TOPLAYICI — KONSOL RPG EĞİTİMİ");
        Console.WriteLine("Komutlar: yardım, durum, saldır, yay, büyü, iyileş, al, geri, envanter, sonraki, çık");
        Console.WriteLine(Status());
        do
        {
            Console.Write("> ");
            string? command = Console.ReadLine();
            if (command is null) break;
            Execute(command);
        } while (!_finished);
        Console.WriteLine(Won ? $"Zafer! Skor: {Score}" : "Oyun bitti.");
    }

    public void RunDemo(Action<string> write)
    {
        _events.Message += write.Invoke;
        write("YILDIZ TOPLAYICI — OTOMATİK DEMO");
        for (int wave = 0; wave < _waves.Count; wave++)
        {
            if (wave > 0) Execute("sonraki");
            if (wave == 1) Execute("yay");
            if (wave == 2) Execute("büyü");
            while (CurrentEnemy is not null && Hero.IsAlive)
            {
                if (Hero.EquippedWeapon is Staff && Hero.Mana < 3)
                {
                    Hero.EquippedWeapon = new Sword();
                    write("Mana bitti; kılıca geçildi.");
                }
                if (Hero.Health <= 20 && Hero.Inventory.Count("İksir") > 0)
                {
                    Execute("iyileş");
                    continue;
                }
                Execute("saldır");
                if (_finished) break;
            }
            Execute("al");
        }
        Execute("sonraki");
        write(Status());
        write(Won ? "DEMO BAŞARILI" : "DEMO BAŞARISIZ");
    }

    public void Execute(string raw)
    {
        string command = raw.Trim().ToLowerInvariant();
        if (_finished && command != "durum") return;
        switch (command)
        {
            case "yardım":
            case "yardim":
            case "help":
                _events.PublishMessage("saldır | yay | büyü | iyileş | al | geri | envanter | durum | sonraki | çık");
                break;
            case "durum":
                _events.PublishMessage(Status());
                break;
            case "envanter":
                List<string> itemNames = [];
                foreach (Item item in Hero.Inventory.Items)
                    itemNames.Add(item.Name);
                _events.PublishMessage(itemNames.Count == 0 ? "Çanta boş." : string.Join(", ", itemNames));
                break;
            case "yay":
                Hero.EquippedWeapon = new Bow();
                _events.PublishMessage("Yay kuşanıldı.");
                break;
            case "büyü":
            case "buyu":
                Hero.EquippedWeapon = new Staff();
                _events.PublishMessage("Asa kuşanıldı.");
                break;
            case "saldır":
            case "saldir":
                Attack();
                break;
            case "iyileş":
            case "iyiles":
                if (Hero.Inventory.UsePotion(Hero))
                {
                    _events.PublishMessage($"İksir kullanıldı. HP: {Hero.Health}");
                    EnemyTurn();
                }
                else _events.PublishMessage("Kullanılabilir iksir yok veya sağlık tam.");
                break;
            case "al":
                Item? loot = Hero.Inventory.TakeLoot();
                if (loot is not null) _events.PublishMessage($"Alındı: {loot.Value.Name} ({loot.Value.Value})");
                else _events.PublishMessage("Bekleyen ganimet yok.");
                break;
            case "geri":
                Item? undone = Hero.Inventory.UndoLastAdd();
                _events.PublishMessage(undone is null ? "Geri alınacak ekleme yok." : $"Çantadan çıkarıldı: {undone.Value.Name}");
                break;
            case "sonraki":
                NextWave();
                break;
            case "çık":
            case "cik":
                _finished = true;
                break;
            default:
                _events.PublishMessage("Bilinmeyen komut. 'yardım' yazın.");
                break;
        }
    }

    public string Status()
    {
        string enemy = CurrentEnemy?.Describe() ?? "Dalga temizlendi";
        return $"Dalga {Math.Min(_waveIndex + 1, _waves.Count)}/{_waves.Count} | {Hero.Describe()} | {enemy} | Skor: {Score}";
    }

    private void Attack()
    {
        Enemy? enemy = CurrentEnemy;
        if (enemy is null)
        {
            _events.PublishMessage("Önce sonraki dalgaya geçin.");
            return;
        }
        AttackResult result = Hero.Attack(enemy);
        _events.PublishMessage(result.Message);
        if (result.Damage == 0) return;
        if (!enemy.IsAlive)
        {
            _events.PublishDefeat(enemy);
            _events.PublishMessage($"{enemy.Name} yenildi! Skor: {Score}");
            return;
        }
        EnemyTurn();
    }

    private void EnemyTurn()
    {
        Enemy? enemy = CurrentEnemy;
        if (enemy is null) return;
        int damage = Hero.ReceiveAttack(enemy.Stats.Attack, DamageType.Physical);
        _events.PublishMessage($"{enemy.Name} {damage} hasar verdi.");
        if (!Hero.IsAlive)
        {
            _finished = true;
            _events.PublishMessage("Kaşif yenildi.");
        }
    }

    private void NextWave()
    {
        if (CurrentEnemy is not null)
        {
            _events.PublishMessage("Önce mevcut düşmanı yenin.");
            return;
        }
        _waveIndex++;
        if (_waveIndex >= _waves.Count)
        {
            _finished = true;
            _events.PublishMessage($"Bütün dalgalar bitti. Skor: {Score}");
            return;
        }
        _events.PublishMessage($"Yeni dalga: {CurrentEnemy!.Name}");
    }
}
