using System;
using System.Collections.Generic;
using System.IO;
using System.IO.IsolatedStorage;
using System.Reflection;
using System.Xml.Serialization;
using Lost.Shared.Entities;
using Lost.Shared.Level;
using Lost.Shared.Storage;

namespace Lost.Specific;

public class Storage
{
    private const string Filename = "Lost.dat";
    private const string FilenameLevel = "Levels.dat";

    /// <summary>
    /// Loads the player's saved settings, or uses the defaults if no save exists.
    /// </summary>
    /// <returns>The saved player settings, or newly created defaults when no save file exists.</returns>
    public UserData LoadUserData()
    {
        var data = LoadUserSettings() ?? LoadDefaultUserData();
        return data;
    }
    /// <summary>
    /// Saves the player's settings to isolated storage.
    /// </summary>
    /// <param name="data">
    /// The player settings and ammunition to write to isolated storage, replacing the previous save.
    /// </param>
    public void SaveUserData(UserData data)
    {
        SaveUserSettings(data);
    }

    /// <summary>
    /// Loads saved level progress, or starts with level one unlocked if no save exists.
    /// </summary>
    /// <returns>
    /// The saved level progress, or default progress with level one unlocked when no save exists.
    /// </returns>
    public LevelData LoadLevelData()
    {
        var data = LoadLevelSettings() ?? LoadDefaultLevelData();
        return data;
    }
    /// <summary>
    /// Saves level progress to isolated storage.
    /// </summary>
    /// <param name="data">The level progress to write to the current application's isolated storage.</param>
    public void SaveLevelData(LevelData data)
    {
        SaveLevelSettings(data);
    }

    /// <summary>
    /// Creates the starting player settings, with no coins or stored fireballs.
    /// </summary>
    /// <returns>New player settings with the starting upgrades, no coins and no stored fireballs.</returns>
    public UserData LoadDefaultUserData()
    {
        var data = new UserData
        {
            Name = "Name",
            Coins = 0,
            VisibilityRadius = 300, // 300 - 400 - 500 - 600 - 700
            Speed = 4, // 4 - 8 - 12 - 16 - 20
            Ambient = 0.2f, // 0.2 - 0.4 - 0.6 - 0.8
            OwnedFlames = 0,
            MaxFlames = 0, // 0 - 1 - 2
            Health = 2,
            HasTrace = false, // false - true
            SoundEffectsVolume = 1,
            SoundVolume = 1,
            SoundOn = true,
        };

        return data;
    }

    /// <summary>
    /// Creates starting level progress with only level one unlocked.
    /// </summary>
    /// <returns>New progress records for levels one through nine, with only level one available.</returns>
    public LevelData LoadDefaultLevelData()
    {
        var data = new LevelData()
        {
            LevelSettings = new List<LevelSetting>()
            {
                new LevelSetting(LevelType.Level1){ IsAvailable = true},
                new LevelSetting(LevelType.Level2),
                new LevelSetting(LevelType.Level3),
                new LevelSetting(LevelType.Level4),
                new LevelSetting(LevelType.Level5),
                new LevelSetting(LevelType.Level6),
                new LevelSetting(LevelType.Level7),
                new LevelSetting(LevelType.Level8),
                new LevelSetting(LevelType.Level9),
            }
        };

        return data;
    }


    private void SaveUserSettings(UserData data)
    {
        var serializer = new XmlSerializer(typeof(UserData));

        // Get Isolated Storage for current application
        using (var isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication())
        {
            // Create/overwrite file and save provided value
            using (var fileStream = isolatedStorageFile.CreateFile(Filename))
            {
                using (var streamWriter = new StreamWriter(fileStream))
                {
                    serializer.Serialize(streamWriter, data);
                }
            }
        }
    }

    private UserData LoadUserSettings()
    {
        UserData data;
        // Get the isolated storage for the current application
        using (var isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication())
        {
            // Check whether or not the data file exists
            if (isolatedStorageFile.FileExists(Filename))
            {
                var serializer = new XmlSerializer(typeof(UserData));
                // If the file exits, open it and read its information
                using (var fileStream = isolatedStorageFile.OpenFile(Filename, FileMode.Open))
                {
                    data = (UserData)serializer.Deserialize(fileStream);
                }
            }
            else
            {
                data = null;
            }
        }

        return data;
    }

    private void SaveLevelSettings(LevelData data)
    {
        var serializer = new XmlSerializer(typeof(LevelData));

        // Get Isolated Storage for current application
        using (var isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication())
        {
            // Create/overwrite file and save provided value
            using (var fileStream = isolatedStorageFile.CreateFile(FilenameLevel))
            {
                using (var streamWriter = new StreamWriter(fileStream))
                {
                    serializer.Serialize(streamWriter, data);
                }
            }
        }
    }

    private LevelData LoadLevelSettings()
    {
        LevelData data;
        // Get the isolated storage for the current application
        using (var isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication())
        {
            // Check whether or not the data file exists
            if (isolatedStorageFile.FileExists(FilenameLevel))
            {
                var serializer = new XmlSerializer(typeof(LevelData));
                // If the file exits, open it and read its information
                using (var fileStream = isolatedStorageFile.OpenFile(FilenameLevel, FileMode.Open))
                {
                    data = (LevelData)serializer.Deserialize(fileStream);
                }
            }
            else
            {
                data = null;
            }
        }

        return data;
    }

    /// <summary>
    /// Loads the selected level's maze from its embedded XML resource.
    /// </summary>
    /// <param name="levelType">The level whose numbered embedded XML maze resource is loaded.</param>
    /// <returns>The maze cells deserialized from the selected level's embedded XML resource.</returns>
    public MazeCell[][] Deserialize(LevelType levelType)
    {
        return DeserializeLevel(levelType);
    }

    private MazeCell[][] DeserializeLevel(LevelType levelType)
    {
        var name = $"Lost.Content.Mazes.Level{(int)levelType}.xml";
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Embedded maze not found: {name}");
        using var reader = new StreamReader(stream);
        var serializer = new XmlSerializer(typeof(MazeCell[][]));
        return serializer.Deserialize(reader) as MazeCell[][]
            ?? throw new InvalidOperationException($"Embedded maze is invalid: {name}");
    }

}
