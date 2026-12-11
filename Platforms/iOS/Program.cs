using Foundation;
using Lost.Shared;
using UIKit;

namespace LostModern.iOS;

[Register("AppDelegate")]
internal class Program : UIApplicationDelegate
{
    private static Game1 _game;

    internal static void RunGame()
    {
        _game = new Game1();
        _game.Run();
    }

    /// <summary>
    /// Starts the game when the iOS app finishes launching.
    /// </summary>
    /// <param name="app">The iOS application instance supplied by the launch callback.</param>
    public override void FinishedLaunching(UIApplication app)
    {
        RunGame();
    }

    private static void Main(string[] args)
    {
        UIApplication.Main(args, null, typeof(Program));
    }
}
