using System;

namespace RogueQuest.App;

internal class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        using FNAGame game = new();
        game.Run();
    }
}
