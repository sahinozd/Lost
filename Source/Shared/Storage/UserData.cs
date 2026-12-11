//using System;
//using System.IO.IsolatedStorage;

using System.Xml.Serialization;

namespace Lost.Shared.Storage;

[Serializable]
[XmlRoot("UserData")]
public class UserData
{
    [XmlAttribute]
    public string Name { get; set; }

    [XmlAttribute]
    public int Coins { get; set; }

    [XmlAttribute]
    public float Ambient { get; set; }

    [XmlAttribute]
    public int Speed { get; set; }

    [XmlAttribute]
    public int VisibilityRadius { get; set; }

    [XmlAttribute]
    public int Health { get; set; }

    [XmlAttribute]
    public int OwnedFlames { get; set; }

    [XmlAttribute]
    public int MaxFlames { get; set; }

    [XmlAttribute]
    public bool StarterMagicClaimed { get; set; }

    [XmlAttribute]
    public bool HasTrace { get; set; }

    [XmlAttribute]
    public bool SoundOn { get; set; }

    [XmlAttribute]
    public bool HapticsEnabled { get; set; } = true;

    [XmlAttribute]
    public int SoundEffectsVolume { get; set; }

    [XmlAttribute]
    public int SoundVolume { get; set; }
}
