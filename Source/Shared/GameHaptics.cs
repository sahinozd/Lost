namespace Lost.Shared;

public enum HapticEvent
{
    Control,
    Fire,
    GhostContact
}

public sealed class GameHaptics
{
#if ANDROID || IOS
    private readonly GamePropertyBag _bag;

    /// <summary>
    /// Connects mobile haptic feedback to the game's services and saved setting.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    public GameHaptics(GamePropertyBag bag)
    {
        _bag = bag;
    }
#endif

    /// <summary>
    /// Plays the requested mobile feedback when enabled, doing nothing on desktop.
    /// </summary>
    /// <param name="feedback">The control, firing or creature contact feedback to play.</param>
    public void Play(HapticEvent feedback)
    {
#if ANDROID || IOS
        if (!_bag.UserData.HapticsEnabled)
        {
            return;
        }
#endif

#if ANDROID
        var view = _bag.Game.Services.GetService(typeof(Android.Views.View)) as Android.Views.View;
        if (view == null)
        {
            System.Diagnostics.Debug.WriteLine("Haptic feedback unavailable: Android game view not found.");
            return;
        }
        var effect = feedback == HapticEvent.Control
            ? Android.Views.FeedbackConstants.KeyboardTap
            : feedback == HapticEvent.Fire
                ? Android.Views.FeedbackConstants.VirtualKey
                : Android.Views.FeedbackConstants.LongPress;
        view.Post(() => view.PerformHapticFeedback(effect));
#elif IOS
        var style = feedback == HapticEvent.Control
            ? UIKit.UIImpactFeedbackStyle.Light
            : feedback == HapticEvent.Fire
                ? UIKit.UIImpactFeedbackStyle.Medium
                : UIKit.UIImpactFeedbackStyle.Heavy;
        CoreFoundation.DispatchQueue.MainQueue.DispatchAsync(() =>
        {
            using var generator = new UIKit.UIImpactFeedbackGenerator(style);
            generator.ImpactOccurred();
        });
#endif
    }
}
