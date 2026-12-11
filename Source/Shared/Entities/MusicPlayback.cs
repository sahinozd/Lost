using System;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace Lost.Shared.Entities;

internal sealed class MusicPlayback : IDisposable
{
    private readonly ContentManager _content;
    public string Theme { get; }
    public bool IsLevel { get; }
    public SoundEffectInstance Score { get; }
    public SoundEffectInstance Danger { get; }

    /// <summary>
    /// Loads a looping soundtrack and its matching pursuit layer.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="theme">The soundtrack asset name, without the music folder prefix.</param>
    /// <param name="isLevel">Whether the theme is a level score with its own pursuit layer.</param>
    public MusicPlayback(GamePropertyBag bag, string theme, bool isLevel)
    {
        Theme = theme;
        IsLevel = isLevel;
        // A private cache lets a transition release the previous pair instead of retaining the entire soundtrack.
        _content = new ContentManager(bag.Game.Services, bag.ContentManager.RootDirectory);
        Score = _content.Load<SoundEffect>("Music\\" + theme).CreateInstance();
        Danger = _content.Load<SoundEffect>("Music\\" + (isLevel ? theme + "Danger" : "GhostPursuit")).CreateInstance();
        Score.IsLooped = Danger.IsLooped = true;
        Score.Volume = Danger.Volume = 0;
    }

    /// <summary>
    /// Starts or resumes the soundtrack and pursuit layer together.
    /// </summary>
    public void Play()
    {
        if (Score.State == SoundState.Paused)
        {
            Score.Resume();
        }
        else if (Score.State == SoundState.Stopped)
        {
            Score.Play();
        }

        if (Danger.State == SoundState.Paused)
        {
            Danger.Resume();
        }
        else if (Danger.State == SoundState.Stopped)
        {
            Danger.Play();
        }
    }

    /// <summary>
    /// Pauses the soundtrack and pursuit layer.
    /// </summary>
    public void Pause()
    {
        Score.Pause();
        Danger.Pause();
    }

    /// <summary>
    /// Stops playback and releases both music instances and their content manager.
    /// </summary>
    public void Dispose()
    {
        Score.Stop();
        Danger.Stop();
        Score.Dispose();
        Danger.Dispose();
        _content.Dispose();
    }
}
