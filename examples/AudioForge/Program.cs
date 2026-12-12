using System.Text;

// Original, deterministic PCM and MIDI source for Module 8. Run from the repo root:
// dotnet run --project examples/AudioForge/AudioForge.csproj -- game/assets/module8/audio
string output = args.Length > 0 ? args[0] : "game/assets/module8/audio";
Directory.CreateDirectory(output);
const int rate = 22050;

static double Note(int midi) => 440.0 * Math.Pow(2, (midi - 69) / 12.0);
static int StableHash(string value)
{
    unchecked { int hash = 17; foreach (char letter in value) hash = hash * 31 + letter; return hash; }
}
static double Square(double phase) => Math.Sin(phase * Math.PI * 2) >= 0 ? 1 : -1;
static double Triangle(double phase) => 2 * Math.Abs(2 * (phase - Math.Floor(phase + 0.5))) - 1;
static double Envelope(double t, double duration) => Math.Min(1, t / 0.008) * Math.Min(1, (duration - t) / 0.08);

static void WriteWav(string path, double[] samples)
{
    double peak = Math.Max(0.001, samples.Max(x => Math.Abs(x)));
    double gain = 0.86 / peak;
    using var stream = File.Create(path);
    using var writer = new BinaryWriter(stream);
    writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + samples.Length * 2);
    writer.Write(Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16); writer.Write((short)1);
    writer.Write((short)1); writer.Write(rate); writer.Write(rate * 2); writer.Write((short)2); writer.Write((short)16);
    writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(samples.Length * 2);
    foreach (double sample in samples) writer.Write((short)Math.Clamp(Math.Round(sample * gain * 32767), -32767, 32767));
}

static double[] Music(int bpm, int[] melody, int[] bass)
{
    double beat = 60.0 / bpm, length = melody.Length * beat / 2;
    var output = new double[(int)(length * rate)];
    var random = new Random(bpm);
    for (int i = 0; i < output.Length; i++)
    {
        double time = (double)i / rate;
        int step = Math.Min(melody.Length - 1, (int)(time / (beat / 2)));
        double local = time % (beat / 2);
        int bassStep = Math.Min(bass.Length - 1, (int)(time / (beat * 2)));
        double lead = melody[step] < 0 ? 0 : Square(time * Note(melody[step])) * Math.Exp(-local * 3) * 0.19;
        double low = Triangle(time * Note(bass[bassStep])) * 0.14;
        double pulse = time % beat;
        double kick = pulse < 0.09 ? Math.Sin(time * (84 - pulse * 440) * Math.PI * 2) * Math.Exp(-pulse * 34) * 0.19 : 0;
        double hat = time % (beat / 2) < 0.028 ? (random.NextDouble() * 2 - 1) * 0.035 : 0;
        output[i] = lead + low + kick + hat;
    }
    // Endpoints are blended to silence over 20 ms for a click-free loop boundary.
    int fade = rate / 50;
    for (int i = 0; i < fade; i++)
    {
        output[i] *= (double)i / fade;
        output[^(i + 1)] *= (double)i / fade;
    }
    return output;
}

static double[] Effect(string kind, double duration)
{
    var output = new double[(int)(duration * rate)];
    var random = new Random(StableHash(kind));
    for (int i = 0; i < output.Length; i++)
    {
        double t = (double)i / rate, p = t / duration, tone = 0;
        switch (kind)
        {
            case "hit": tone = (random.NextDouble() * 2 - 1) * Math.Exp(-t * 28) + Square(t * (180 - 90 * p)) * 0.35; break;
            case "collect": tone = Square(t * (659 + 520 * p)) * Math.Exp(-t * 8) + Triangle(t * 1318) * 0.2; break;
            case "quest": tone = Square(t * Note(p < .33 ? 64 : p < .66 ? 67 : 72)) * 0.7 + Triangle(t * Note(52)) * 0.3; break;
            case "death": tone = Triangle(t * (360 - 280 * p)) + (random.NextDouble() * 2 - 1) * p * 0.18; break;
            case "ui": tone = Square(t * 880) * 0.55 + Triangle(t * 1320) * 0.25; break;
            case "boss": tone = Square(t * (165 - 55 * p)) * 0.55 + (random.NextDouble() * 2 - 1) * 0.27; break;
        }
        output[i] = tone * Envelope(t, duration) * 0.5;
    }
    return output;
}

static void WriteMidi(string path, int bpm, int[] melody)
{
    var events = new List<(int Tick, byte[] Bytes)> { (0, new byte[] { 0xFF, 0x51, 0x03, (byte)(60000000 / bpm >> 16), (byte)(60000000 / bpm >> 8), (byte)(60000000 / bpm) }) };
    for (int i = 0; i < melody.Length; i++)
    {
        if (melody[i] < 0) continue;
        events.Add((i * 240, new byte[] { 0x90, (byte)melody[i], 80 }));
        events.Add(((i + 1) * 240 - 12, new byte[] { 0x80, (byte)melody[i], 0 }));
    }
    events.Sort((a, b) => a.Tick.CompareTo(b.Tick));
    using var track = new MemoryStream();
    int previous = 0;
    foreach (var e in events) { Variable(track, e.Tick - previous); track.Write(e.Bytes); previous = e.Tick; }
    Variable(track, 0); track.Write(new byte[] { 0xFF, 0x2F, 0x00 });
    using var stream = File.Create(path);
    using var writer = new BinaryWriter(stream);
    writer.Write(Encoding.ASCII.GetBytes("MThd")); Big(writer, 6); writer.Write(new byte[] { 0, 0, 0, 1, 1, 0xE0 });
    writer.Write(Encoding.ASCII.GetBytes("MTrk")); Big(writer, (int)track.Length); writer.Write(track.ToArray());
}
static void Big(BinaryWriter writer, int value) { writer.Write((byte)(value >> 24)); writer.Write((byte)(value >> 16)); writer.Write((byte)(value >> 8)); writer.Write((byte)value); }
static void Variable(Stream stream, int value)
{
    var bytes = new List<byte> { (byte)(value & 0x7F) };
    value >>= 7;
    while (value > 0) { bytes.Insert(0, (byte)((value & 0x7F) | 0x80)); value >>= 7; }
    foreach (byte b in bytes) stream.WriteByte(b);
}

int[] menu = { 64, 67, 71, 72, 71, 67, 64, -1, 62, 64, 67, 69, 67, 64, 62, -1, 64, 67, 71, 76, 74, 71, 67, -1, 62, 64, 67, 71, 69, 67, 64, -1 };
int[] battle = { 52, 55, 59, 64, 52, 55, 59, 67, 50, 54, 57, 62, 50, 54, 57, 66, 52, 55, 59, 64, 67, 64, 59, 55, 50, 54, 57, 62, 66, 62, 57, 54 };
WriteWav(Path.Combine(output, "menu_loop.wav"), Music(120, menu, new[] { 40, 43, 45, 43, 40, 43, 45, 47 }));
WriteWav(Path.Combine(output, "battle_loop.wav"), Music(150, battle, new[] { 40, 38, 36, 38, 40, 43, 38, 36 }));
WriteMidi(Path.Combine(output, "menu_source.mid"), 120, menu);
WriteMidi(Path.Combine(output, "battle_source.mid"), 150, battle);
foreach (var (name, duration) in new[] { ("hit", .16), ("collect", .25), ("quest", .55), ("death", .55), ("ui", .10), ("boss", .70) })
    WriteWav(Path.Combine(output, $"{name}.wav"), Effect(name, duration));
Console.WriteLine($"AudioForge: 8 WAV + 2 MIDI in {output}");
