using Lost.Shared.Entities.Characters;
using Lost.Shared.Level;
using Lost.Shared.Storage;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace Lost.Shared.Entities;


public class GameSound : System.IDisposable
{
    private readonly GamePropertyBag _bag;
    private SoundEffect _coin;
    private SoundEffect _diamond;
    private SoundEffectInstance _fireItem;
    private SoundEffectInstance _ghostDie;
    private SoundEffectInstance _levelCompleted;
    private SoundEffectInstance _levelFailed;
    private SoundEffect _stars;
    private SoundEffect _newRecord;

    private SoundEffect _item1;
    private SoundEffect _item2;
    private float _sfxVolume;
    private SoundEffect _test;
    private SoundEffect _treeDisappear;
    private UserData _userData;
    private SoundEffectInstance _walk;
    private SoundEffectInstance _forestAmbient;
    private SoundEffectInstance _heartbeat;
    private SoundEffectInstance _hauntedRoom;
    private MusicPlayback _currentMusic;
    private MusicPlayback _fadingMusic;
    private readonly System.Random _musicRandom = new System.Random();
    private string _lastLevelTheme;
    private float _crossfade = 1f;
    private float _fadingGain;
    private float _fadingTension;
    private float _tension;
    private float _musicVolume;
    private bool _musicRequested;
    private bool _inLevel;

    /// <summary>
    /// Prepares music and sound effects using the player's saved audio settings.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    /// <param name="userData">The saved sound toggle, music volume and effects volume to apply.</param>
    public GameSound(GamePropertyBag bag, UserData userData)
    {
        _bag = bag;
        UpdateSoundVolume(userData);
        UpdateSoundEffectsVolume(userData);
        PrepareSoundEffects();
        ResetSoundOnOff(userData);
    }

    #region sound/music

    /// <summary>
    /// Applies the saved music volume to the current and fading soundtracks.
    /// </summary>
    /// <param name="userData">The saved music volume to apply to active soundtracks.</param>
    public void UpdateSoundVolume(UserData userData)
    {
        _userData = userData;

        _musicVolume = System.Math.Clamp(_userData.SoundVolume, 0, 4) * 0.25f;
        ApplyMusicVolume();
    }

    /// <summary>
    /// Applies the sound toggle, pausing music and stopping loops when muted, or resuming requested audio.
    /// </summary>
    /// <param name="userData">The saved sound toggle that controls muting or resuming audio.</param>
    public void ResetSoundOnOff(UserData userData)
    {
        _userData = userData;
        if (!_userData.SoundOn)
        {
            _walk.Stop();
            _fireItem.Stop();
            _ghostDie.Stop();
            _levelCompleted.Stop();
            _levelFailed.Stop();
            _forestAmbient.Stop();
            _heartbeat.Stop();
            _hauntedRoom.Stop();
            _currentMusic?.Pause();
            _fadingMusic?.Pause();
        }
        else
        {
            if (_inLevel)
            {
                PlayAmbience();
            }

            if (_musicRequested)
            {
                PlayMusic();
            }
        }
    }

    /// <summary>
    /// Switches to the menu soundtrack and stops the forest ambience.
    /// </summary>
    public void PlayMainScreen()
    {
        _inLevel = false;
        _musicRequested = true;
        _forestAmbient.Stop();
        _heartbeat.Stop();
        _hauntedRoom.Stop();
        SelectMusic(MusicThemes.Menu, false);
        PlayMusic();
    }

    /// <summary>
    /// Selects the level soundtrack and starts its music and forest ambience when sound is enabled.
    /// </summary>
    /// <param name="levelType">The level whose assets or state are requested.</param>
    public void Play(LevelType levelType)
    {
        _inLevel = true;
        _musicRequested = true;
        var theme = levelType == LevelType.LevelRandom
            ? MusicThemes.ForRandomMaze(_lastLevelTheme, _musicRandom)
            : MusicThemes.ForLevel(levelType);
        _lastLevelTheme = theme;
        SelectMusic(theme, true);
        if (_userData.SoundOn)
        {
            PlayAmbience();
        }

        PlayMusic();
    }

    private void PlayAmbience()
    {
        if (_forestAmbient.State != SoundState.Playing)
        {
            _forestAmbient.Play();
        }
        if (_heartbeat.State != SoundState.Playing)
        {
            _heartbeat.Play();
        }
        if (_hauntedRoom.State != SoundState.Playing)
        {
            _hauntedRoom.Play();
        }
    }

    private void PlayMusic()
    {
        if (!_userData.SoundOn)
        {
            return;
        }

        _currentMusic?.Play();
        _fadingMusic?.Play();
    }

    private void SelectMusic(string theme, bool isLevel)
    {
        if (_currentMusic != null && _currentMusic.Theme == theme)
        {
            return;
        }

        var next = new MusicPlayback(_bag, theme, isLevel);
        _fadingMusic?.Dispose();
        _fadingMusic = _currentMusic;
        _fadingGain = _crossfade;
        _fadingTension = _tension;
        _currentMusic = next;
        _crossfade = !_userData.SoundOn ? 1f : 0f;
        _tension = 0;
        if (_crossfade >= 1)
        {
            _fadingMusic?.Dispose();
            _fadingMusic = null;
        }
        ApplyMusicVolume();
    }

    /// <summary>
    /// Advances the music crossfade and releases the outgoing soundtrack when it finishes.
    /// </summary>
    /// <param name="time">Timing information for the current frame.</param>
    public void UpdateMusic(GameTime time)
    {
        if (!_userData.SoundOn || !_musicRequested)
        {
            return;
        }

        _crossfade = System.Math.Min(1f, _crossfade + (float)time.ElapsedGameTime.TotalSeconds / 1.5f);
        if (_crossfade >= 1 && _fadingMusic != null)
        {
            _fadingMusic.Dispose();
            _fadingMusic = null;
        }
        ApplyMusicVolume();
    }

    /// <summary>
    /// Gradually raises or lowers the pursuit music layer as creatures approach or move away.
    /// </summary>
    /// <param name="time">Timing information for the current frame.</param>
    /// <param name="nearbyGhost">Whether a nearby creature should increase the pursuit music.</param>
    public void UpdateMood(GameTime time, bool nearbyGhost)
    {
        UpdateMood(time, nearbyGhost ? 1f : 0f);
    }

    /// <summary>
    /// Smoothly mixes pursuit music and a heartbeat using creature distance and the remaining time.
    /// </summary>
    /// <param name="time">Timing information for the current frame.</param>
    /// <param name="danger">The danger intensity, clamped between zero and one.</param>
    public void UpdateMood(GameTime time, float danger)
    {
        var target = MathHelper.Clamp(danger, 0f, 1f);
        var step = (float)time.ElapsedGameTime.TotalSeconds * (_tension < target ? 0.7f : 0.25f);
        _tension = _tension < target ? System.Math.Min(target, _tension + step)
            : System.Math.Max(target, _tension - step);
        ApplyMusicVolume();
        ApplyAmbienceVolume();
    }

    private void ApplyAmbienceVolume()
    {
        if (_heartbeat != null)
        {
            _heartbeat.Volume = _sfxVolume * _tension * .18f;
            _hauntedRoom.Volume = _sfxVolume * (.05f + .04f * (1f - _tension));
        }
    }

    private void ApplyMusicVolume()
    {
        Apply(_currentMusic, _crossfade, _tension);
        Apply(_fadingMusic, (1f - _crossfade) * _fadingGain, _fadingTension);

        void Apply(MusicPlayback music, float gain, float tension)
        {
            if (music == null)
            {
                return;
            }

            music.Score.Volume = _musicVolume * gain * (music.IsLevel ? 0.8f : 0.55f);
            music.Danger.Volume = _musicVolume * gain * (music.IsLevel ? .22f + tension * .5f : 0);
        }
    }

    /// <summary>
    /// Stops the music and forest ambience and releases the active soundtracks.
    /// </summary>
    public void Stop()
    {
        _inLevel = false;
        _musicRequested = false;
        _forestAmbient.Stop();
        _heartbeat.Stop();
        _hauntedRoom.Stop();
        _currentMusic?.Dispose();
        _fadingMusic?.Dispose();
        _currentMusic = null;
        _fadingMusic = null;
        _crossfade = 1;
        _tension = 0;
    }

    #endregion

    #region soundeffects

    private void PrepareSoundEffects()
    {
        _coin = _bag.Content.CoinSound;
        _diamond = _bag.Content.DiamondSound;
        _item1 = _bag.Content.Item1Sound;
        _item2 = _bag.Content.Item2Sound;
        _treeDisappear = _bag.Content.TreeDisappearSound;
        _test = _bag.Content.TestSound;
        _stars = _bag.Content.StarsSound;
        _newRecord = _bag.Content.NewRecordSound;

        _levelCompleted = _bag.Content.LevelCompletedSound.CreateInstance();
        _levelCompleted.IsLooped = false;
        _levelCompleted.Volume = _sfxVolume;

        _levelFailed = _bag.Content.LevelFailedSound.CreateInstance();
        _levelFailed.IsLooped = false;
        _levelFailed.Volume = _sfxVolume;

        _walk = _bag.Content.WizardWalkSound.CreateInstance();
        _walk.IsLooped = true;
        _walk.Volume = _sfxVolume * 0.6f;

        _fireItem = _bag.Content.FireItemSound.CreateInstance();
        _fireItem.IsLooped = false;
        _fireItem.Volume = _sfxVolume * 0.8f;

        _ghostDie = _bag.Content.GhostDieSound.CreateInstance();
        _ghostDie.IsLooped = false;
        _ghostDie.Volume = _sfxVolume * 0.8f;

        _forestAmbient = _bag.Content.ForestAmbientSound.CreateInstance();
        _forestAmbient.IsLooped = true;
        _forestAmbient.Volume = _sfxVolume * 0.18f;

        _heartbeat = _bag.Content.HeartbeatSound.CreateInstance();
        _heartbeat.IsLooped = true;
        _hauntedRoom = _bag.Content.HauntedRoomSound.CreateInstance();
        _hauntedRoom.IsLooped = true;
        ApplyAmbienceVolume();
    }

    /// <summary>
    /// Releases the owned looping sound instances and music resources.
    /// </summary>
    public void Dispose()
    {
        _walk.Dispose();
        _fireItem.Dispose();
        _ghostDie.Dispose();
        _levelCompleted.Dispose();
        _levelFailed.Dispose();
        _forestAmbient.Dispose();
        _heartbeat.Dispose();
        _hauntedRoom.Dispose();
        _currentMusic?.Dispose();
        _fadingMusic?.Dispose();
    }

    /// <summary>
    /// Applies the saved effects volume to the sound effects and forest ambience.
    /// </summary>
    /// <param name="userData">The saved effects volume to apply to effects and forest ambience.</param>
    public void UpdateSoundEffectsVolume(UserData userData)
    {
        _userData = userData;

        if (_userData.SoundEffectsVolume == 0)
        {
            _sfxVolume = 0;
        }
        else if (_userData.SoundEffectsVolume == 1)
        {
            _sfxVolume = 0.25f;
        }
        else if (_userData.SoundEffectsVolume == 2)
        {
            _sfxVolume = 0.5f;
        }
        else if (_userData.SoundEffectsVolume == 3)
        {
            _sfxVolume = 0.75f;
        }
        else if (_userData.SoundEffectsVolume == 4)
        {
            _sfxVolume = 1.0f;
        }

        if (_walk != null)
        {
            _walk.Volume = _sfxVolume * 0.6f;
        }

        if (_fireItem != null)
        {
            _fireItem.Volume = _sfxVolume * 0.8f;
        }

        if (_ghostDie != null)
        {
            _ghostDie.Volume = _sfxVolume * 0.8f;
        }

        if (_levelCompleted != null)
        {
            _levelCompleted.Volume = _sfxVolume;
        }

        if (_levelFailed != null)
        {
            _levelFailed.Volume = _sfxVolume;
        }

        if (_forestAmbient != null)
        {
            _forestAmbient.Volume = _sfxVolume * 0.18f;
        }
        ApplyAmbienceVolume();
    }

    /// <summary>
    /// Plays the coin pickup sound when sound is enabled.
    /// </summary>
    public void PlayCoin()
    {
        if (_userData.SoundOn)
        {
            _coin.Play(_sfxVolume, 0.0f, 0.0f);
        }
    }

    /// <summary>
    /// Plays a creature warning with the supplied stereo pan when sound is enabled.
    /// </summary>
    /// <param name="pan">The stereo pan, from left at minus one to right at one.</param>
    public void PlayGhostWarning(float pan)
    {
        if (_userData.SoundOn)
        {
            _bag.Content.GhostWarningSound.Play(_sfxVolume * 0.6f, 0f, pan);
        }
    }

    /// <summary>
    /// Plays a quiet, directional warning for an approaching creature.
    /// </summary>
    /// <param name="ghost">The nearby creature that triggers the warning.</param>
    /// <param name="pan">The stereo direction, clamped from minus one to one.</param>
    public void PlayCreatureWarning(BaseGhost ghost, float pan)
    {
        System.ArgumentNullException.ThrowIfNull(ghost);
        if (!_userData.SoundOn)
        {
            return;
        }

        var voice = ghost is MazeCreature creature
            ? creature.Kind == CreatureKind.Bat ? _bag.Content.RecordedDoorSound : _bag.Content.BeastGrowlSound
            : _bag.Content.RecordedBellSound;
        var pitch = (float)_musicRandom.NextDouble() * .16f - .08f;
        voice.Play(_sfxVolume * .2f, pitch, MathHelper.Clamp(pan, -1f, 1f));
    }

    /// <summary>
    /// Plays the cache's awakening warning when sound is enabled.
    /// </summary>
    public void PlayRelicAwakening()
    {
        if (_userData.SoundOn)
        {
            _bag.Content.RecordedBellSound.Play(_sfxVolume * .35f, 0, 0);
        }
    }

    /// <summary>
    /// Plays the guardian's roar when the battle begins or the wizard is struck.
    /// </summary>
    public void PlayBossRoar()
    {
        if (_userData.SoundOn)
        {
            _bag.Content.BeastGrowlSound.Play(_sfxVolume * .5f, -.1f, 0);
        }
    }

    /// <summary>
    /// Plays the diamond pickup sound when sound is enabled.
    /// </summary>
    public void PlayDiamond()
    {
        if (_userData.SoundOn)
        {
            _diamond.Play(_sfxVolume, 0.0f, 0.0f);
        }
    }

    /// <summary>
    /// Plays the first pickup sound when sound is enabled.
    /// </summary>
    public void PlayItem1()
    {
        if (_userData.SoundOn)
        {
            _item1.Play(_sfxVolume, 0.0f, 0.0f);
        }
    }

    /// <summary>
    /// Plays the second pickup sound when sound is enabled.
    /// </summary>
    public void PlayItem2()
    {
        if (_userData.SoundOn)
        {
            _item2.Play(_sfxVolume, 0.0f, 0.0f);
        }
    }

    /// <summary>
    /// Plays the star reveal sound when sound is enabled.
    /// </summary>
    public void PlayStars()
    {
        if (_userData.SoundOn)
        {
            _stars.Play(_sfxVolume, 0f, 0f);
        }
    }

    /// <summary>
    /// Plays the new record sound when sound is enabled.
    /// </summary>
    public void PlayNewRecord()
    {
        if (_userData.SoundOn)
        {
            _newRecord.Play(_sfxVolume, 0f, 0f);
        }
    }

    /// <summary>
    /// Starts the walking sound when sound is enabled.
    /// </summary>
    public void PlayWalk()
    {
        if (_userData.SoundOn)
        {
            _walk.Play();
        }
    }

    /// <summary>
    /// Stops the walking sound.
    /// </summary>
    public void StopWalk()
    {
        _walk.Stop();
    }

    /// <summary>
    /// Plays the wall disappearance sound when sound is enabled.
    /// </summary>
    public void PlayTreeDisappear()
    {
        if (_userData.SoundOn)
        {
            _treeDisappear.Play(_sfxVolume, 0.0f, 0.0f);
        }
    }

    /// <summary>
    /// Plays the creature disappearance sound when sound is enabled.
    /// </summary>
    public void PlayGhostDisappear()
    {
        if (_userData.SoundOn)
        {
            _ghostDie.Play();
        }
    }

    /// <summary>
    /// Starts the fireball sound when sound is enabled.
    /// </summary>
    public void PlayFireItem()
    {
        if (_userData.SoundOn)
        {
            _fireItem.Play();
        }
    }

    /// <summary>
    /// Stops the fireball sound.
    /// </summary>
    public void StopFireItem()
    {
        _fireItem.Stop();
    }
    /// <summary>
    /// Plays the level completion sound when sound is enabled.
    /// </summary>
    public void PlayLevelCompleted()
    {
        _levelCompleted.Volume = _userData.SoundOn ? _sfxVolume : 0f;
        _levelCompleted.Play();
    }

    /// <summary>
    /// Plays the level failure sound when sound is enabled.
    /// </summary>
    public void PlayLevelFailed()
    {
        _levelFailed.Volume = _userData.SoundOn ? _sfxVolume : 0f;
        _levelFailed.Play();
    }

    /// <summary>
    /// Plays the sample sound used to preview the effects setting.
    /// </summary>
    public void PlayTestSound()
    {
        if (_userData.SoundOn)
        {
            _test.Play(_sfxVolume, 0.0f, 0.0f);
        }
    }


    public SoundState WalkSoundState
    {
        get { return _walk.State; }
    }

    public SoundState FireItemSoundState
    {
        get { return _fireItem.State; }
    }

    public SoundState GhostDissapearingSoundState
    {
        get { return _ghostDie.State; }
    }

    public SoundState LevelCompletedSoundState
    {
        get { return _levelCompleted.State; }
    }

    public SoundState LevelFailedSoundState
    {
        get { return _levelFailed.State; }
    }

    #endregion
}
