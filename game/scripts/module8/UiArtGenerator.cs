using Godot;
using System.Text;

public partial class UiArtGenerator : Node
{
    private const string Root = "res://assets/module8/ui/";
    public override void _Ready()
    {
        Generate();
        GD.Print("MODUL8_UI_ART_OK");
        GetTree().Quit(0);
    }

    public static void Generate()
    {
        DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(Root));
        SaveFrame("panel", new Color("111827"), new Color("758a99"), new Color("e5d6ad"));
        SaveFrame("button", new Color("263e50"), new Color("71b7b5"), new Color("c6eee2"));
        SaveFrame("slot", new Color("182632"), new Color("526c80"), new Color("9dc8d2"));
        SaveIcon("heart", new[] { ".rr.rr..", "rrrrrrr.", "rrrrrrr.", ".rrrrr..", "..rrr...", "...r....", "........", "........" }, "d95b73");
        SaveIcon("mana", new[] { "...m....", "....m...", "...mm...", "..mmmm..", ".mmmmmm.", "..mmmm..", "...mm...", "........" }, "64c8d6");
        SaveIcon("coin", new[] { "..yyyy..", ".yyyyyy.", "yy....yy", "yy.y..yy", "yy....yy", ".yyyyyy.", "..yyyy..", "........" }, "efd079");
        SaveIcon("sword", new[] { "......ss", ".....ss.", "....ss..", "...ss...", "..ss....", ".gg.....", "gg......", "g......." }, "d8e4e0");
        SaveIcon("sound", new[] { "........", "...b....", "..bb..b.", "bbbb..bb", "bbbb..bb", "..bb..b.", "...b....", "........" }, "8ed5c9");
        SaveIcon("spark", new[] { "........", "........", "...s....", "..sss...", "...s....", "........", "........", "........" }, "ffffff");
        SaveFont();
    }

    private static void SaveFrame(string name, Color inside, Color border, Color shine)
    {
        var image = Image.CreateEmpty(16, 16, false, Image.Format.Rgba8);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                bool corner = (x < 2 || x > 13) && (y < 2 || y > 13);
                Color color = corner ? Colors.Transparent : x == 2 || y == 2 || x == 13 || y == 13 ? border : x == 3 || y == 3 ? shine : inside;
                image.SetPixel(x, y, color);
            }
        image.SavePng(Root + name + ".png");
    }

    private static void SaveIcon(string name, string[] rows, string hex)
    {
        var image = Image.CreateEmpty(8, 8, false, Image.Format.Rgba8);
        Color color = new(hex);
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                image.SetPixel(x, y, rows[y][x] == '.' ? Colors.Transparent : color);
        image.SavePng(Root + name + ".png");
    }

    private static void SaveFont()
    {
        // 5×7 bitmap alphabet. Lowercase and Turkish glyphs share the same pixel grid.
        var patterns = new Dictionary<char, string>
        {
            ['A']="0E 11 11 1F 11 11 11", ['B']="1E 11 11 1E 11 11 1E", ['C']="0F 10 10 10 10 10 0F",
            ['D']="1E 11 11 11 11 11 1E", ['E']="1F 10 10 1E 10 10 1F", ['F']="1F 10 10 1E 10 10 10",
            ['G']="0F 10 10 13 11 11 0F", ['H']="11 11 11 1F 11 11 11", ['I']="1F 04 04 04 04 04 1F",
            ['J']="01 01 01 01 11 11 0E", ['K']="11 12 14 18 14 12 11", ['L']="10 10 10 10 10 10 1F",
            ['M']="11 1B 15 15 11 11 11", ['N']="11 19 15 13 11 11 11", ['O']="0E 11 11 11 11 11 0E",
            ['P']="1E 11 11 1E 10 10 10", ['Q']="0E 11 11 11 15 12 0D", ['R']="1E 11 11 1E 14 12 11",
            ['S']="0F 10 10 0E 01 01 1E", ['T']="1F 04 04 04 04 04 04", ['U']="11 11 11 11 11 11 0E",
            ['V']="11 11 11 11 11 0A 04", ['W']="11 11 11 15 15 15 0A", ['X']="11 11 0A 04 0A 11 11",
            ['Y']="11 11 0A 04 04 04 04", ['Z']="1F 01 02 04 08 10 1F",
            ['0']="0E 11 13 15 19 11 0E", ['1']="04 0C 04 04 04 04 0E", ['2']="0E 11 01 02 04 08 1F",
            ['3']="1E 01 01 0E 01 01 1E", ['4']="02 06 0A 12 1F 02 02", ['5']="1F 10 10 1E 01 01 1E",
            ['6']="0E 10 10 1E 11 11 0E", ['7']="1F 01 02 04 08 08 08", ['8']="0E 11 11 0E 11 11 0E",
            ['9']="0E 11 11 0F 01 01 0E", ['.']="00 00 00 00 00 0C 0C", [',']="00 00 00 00 0C 0C 08",
            [':']="00 0C 0C 00 0C 0C 00", ['!']="04 04 04 04 04 00 04", ['?']="0E 11 01 02 04 00 04",
            ['-']="00 00 00 1F 00 00 00", ['+']="00 04 04 1F 04 04 00", ['/']="01 02 02 04 08 08 10",
            ['(']="02 04 08 08 08 04 02", [')']="08 04 02 02 02 04 08", ['[']="0E 08 08 08 08 08 0E",
            [']']="0E 02 02 02 02 02 0E", ['%']="11 12 02 04 08 09 11", ['×']="00 11 0A 04 0A 11 00",
            ['•']="00 00 00 0E 0E 00 00", ['=']="00 1F 00 1F 00 00 00", [' ']="00 00 00 00 00 00 00"
        };
        const string characters = " ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.,:!?-+/()[]%×•=ĞğÜüŞşİıÖöÇçÂâÊê";
        int rows = (characters.Length + 15) / 16;
        var image = Image.CreateEmpty(96, rows * 9, false, Image.Format.Rgba8);
        var fnt = new StringBuilder();
        fnt.AppendLine("info face=\"Zindan Pixel\" size=8 bold=0 italic=0 charset=\"\" unicode=1 stretchH=100 smooth=0 aa=0 padding=0,0,0,0 spacing=1,1");
        fnt.AppendLine($"common lineHeight=9 base=8 scaleW=96 scaleH={rows * 9} pages=1 packed=0");
        fnt.AppendLine("page id=0 file=\"pixel_font.png\"");
        fnt.AppendLine($"chars count={characters.Length}");
        for (int i = 0; i < characters.Length; i++)
        {
            char source = characters[i];
            char normalized = source switch
            {
                'Ğ' or 'ğ' => 'G', 'Ü' or 'ü' => 'U', 'Ş' or 'ş' => 'S', 'İ' or 'ı' => 'I',
                'Ö' or 'ö' => 'O', 'Ç' or 'ç' => 'C', 'Â' or 'â' => 'A', 'Ê' or 'ê' => 'E',
                _ => char.ToUpperInvariant(source)
            };
            string[] values = patterns.GetValueOrDefault(normalized, patterns['?']).Split(' ');
            int ox = (i % 16) * 6, oy = (i / 16) * 9;
            bool accentAbove = "ĞğÜüİÖöÂâÊê".Contains(source);
            for (int y = 0; y < 7; y++)
            {
                int bits = Convert.ToInt32(values[y], 16);
                for (int x = 0; x < 5; x++) if ((bits & (1 << (4 - x))) != 0) image.SetPixel(ox + x, oy + y + (accentAbove ? 1 : 0), Colors.White);
            }
            if ("ÜüÖö".Contains(source)) { image.SetPixel(ox + 1, oy, Colors.White); image.SetPixel(ox + 3, oy, Colors.White); }
            else if (source is 'Ğ' or 'ğ') { image.SetPixel(ox + 1, oy, Colors.White); image.SetPixel(ox + 2, oy, Colors.White); image.SetPixel(ox + 3, oy, Colors.White); }
            else if ("İÂâÊê".Contains(source)) image.SetPixel(ox + 2, oy, Colors.White);
            if ("ŞşÇç".Contains(source)) image.SetPixel(ox + 2, oy + 7, Colors.White);
            fnt.AppendLine($"char id={(int)source} x={ox} y={oy} width=5 height=8 xoffset=0 yoffset=0 xadvance=6 page=0 chnl=0");
        }
        image.SavePng(Root + "pixel_font.png");
        System.IO.File.WriteAllText(ProjectSettings.GlobalizePath(Root + "pixel_font.fnt"), fnt.ToString());
    }
}
