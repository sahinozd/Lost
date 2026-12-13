using System;
using Lost.Shared.Level;

namespace Lost.Shared.Entities;

public enum EndgameStage { LastGuardian, Escape, Home }

/// <summary>Times the final guardian's defeat and the escape from the maze world.</summary>
public sealed class EndgameSequence
{
    public const float Duration = 30f;
    public float Age { get; private set; }
    public bool IsFinished => Age >= Duration;
    public EndgameStage Stage => Age < 10 ? EndgameStage.LastGuardian : Age < 23 ? EndgameStage.Escape : EndgameStage.Home;
    public float BossDefeat => Ease((Age - 5f) / 4f);
    public float Escape => Ease((Age - 13f) / 8f);
    public float Dawn => Ease((Age - 21f) / 5f);
    public float Opacity => Ease(Age / 1.2f) * Ease((Duration - Age) / 1.2f);

    /// <summary>Uses zero velocity and acceleration at both ends of a cinematic move.</summary>
    public static float Ease(float progress)
    {
        var t = Math.Clamp(progress, 0, 1);
        return t * t * t * (t * (t * 6 - 15) + 10);
    }

    /// <summary>Plays the ending only after a successful clear of the final numbered level.</summary>
    public static bool ShouldPlay(LevelType level, bool completed) => completed && level == LevelType.Level9;

    /// <summary>Advances the movie, clamping long frames to its final fade.</summary>
    public void Update(float elapsed)
    {
        if (!float.IsFinite(elapsed) || elapsed < 0)
            throw new ArgumentOutOfRangeException(nameof(elapsed));
        Age = Math.Min(Duration, Age + elapsed);
    }
}
