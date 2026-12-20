namespace Wpr.Lab10.Bestiary;
using Spectre.Console;
public class Game
{
    private List<Monster> monsters;
    private MapRenderer renderer;
    private Player player;
    private bool playing;

    public Game()
    {
        monsters = new MonsterLoader().Load();
        renderer = new MapRenderer();
        player = new Player(1, 1);
        playing = true;
    }

    public void Run()
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    while (playing)
    {
        AnsiConsole.Clear();
        renderer.Draw(player, monsters);
        Console.WriteLine("Strzałki/WASD — ruch | Q — koniec");
        ConsoleKey key = Console.ReadKey(true).Key;

        if (key == ConsoleKey.Q) playing = false;
        else
        {
            player.Move(key);
            ShowEncounter();
        }
    }
}

private void ShowEncounter()
{
    Monster? monster = FindMonster(player.X, player.Y);
    if (monster != null)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "Assets", "Monsters", monster.ImageFile);

        AnsiConsole.MarkupLine(
            "\n[bold yellow]Spotkanie: " +
            Markup.Escape(monster.Name) + "[/]");
        AnsiConsole.MarkupLine("HP: [bold red]" + monster.Health + "[/]");
        AnsiConsole.MarkupLine(
            "Zagrożenie: " + Markup.Escape(monster.Threat));

        if (File.Exists(path))
        {
            CanvasImage image = new CanvasImage(path).MaxWidth(16);
            AnsiConsole.Write(image);
        }
        else
        {
            AnsiConsole.MarkupLine("[grey]Brak obrazka: " +
                Markup.Escape(monster.ImageFile) + "[/]");
        }

        // Czekaj na klawisz dopiero po wyświetleniu spotkania z potworem
        Console.ReadKey(true);
    }
}

    private Monster? FindMonster(int x, int y)
    {
        foreach (Monster monster in monsters)
        {
            if (monster.X == x && monster.Y == y) return monster;
        }

        return null;
    }
}
