using System.Collections.Generic;
using System.Xml.Serialization;

namespace Lost.Shared.Storage;

[Serializable]
[XmlRoot("LevelData")]
public class LevelData
{
    [XmlArray("LevelSettingsList"), XmlArrayItem(typeof(LevelSetting), ElementName = "LevelSetting")]
    public List<LevelSetting> LevelSettings { get; set; }
}
