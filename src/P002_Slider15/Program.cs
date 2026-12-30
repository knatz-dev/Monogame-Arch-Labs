using P002_Slider15;

internal static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        using var game = new GameEntry();
        game.Run();
    }
}