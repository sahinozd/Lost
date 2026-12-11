using System.Xml.Serialization;
using Lost.Shared;
using Lost.Shared.Entities;
using Lost.Shared.Storage;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Tests;

public class VirtualJoystickTests
{
    [Fact]
    public void DraggingTracksOneFingerOutsideBoundsAndStopsOnRelease()
    {
        var joystick = new VirtualJoystick();
        var bounds = new Rectangle(0, 0, 300, 300);
        joystick.Update(Touches(new TouchLocation(1, TouchLocationState.Pressed, new Vector2(200, 150))), bounds, p => p);
        Assert.Equal(Direction.Right, joystick.Direction);
        Assert.True(joystick.IsActive);

        joystick.Update(Touches(
            new TouchLocation(1, TouchLocationState.Moved, new Vector2(150, -100)),
            new TouchLocation(2, TouchLocationState.Pressed, new Vector2(250, 150))), bounds, p => p);
        Assert.Equal(Direction.Up, joystick.Direction);
        Assert.True(joystick.IsTouch(1));

        joystick.Update(Touches(new TouchLocation(1, TouchLocationState.Released, new Vector2(150, -100)),
            new TouchLocation(2, TouchLocationState.Moved, new Vector2(250, 150))), bounds, p => p);
        Assert.Equal(Direction.None, joystick.Direction);
        Assert.False(joystick.IsActive);
        Assert.Equal(Vector2.Zero, joystick.KnobOffset);
    }

    [Fact]
    public void CenterDeadZoneAndDiagonalHysteresisAvoidUnwantedMovementAndJitter()
    {
        Assert.Equal(Direction.None, VirtualJoystick.GetDirection(new Vector2(3, 4), 10, Direction.Right));
        Assert.Equal(Direction.Right, VirtualJoystick.GetDirection(new Vector2(100, 105), 10, Direction.Right));
        Assert.Equal(Direction.Down, VirtualJoystick.GetDirection(new Vector2(100, 120), 10, Direction.Right));
        Assert.Equal(Direction.Left, VirtualJoystick.GetDirection(new Vector2(-100, 0), 10, Direction.Right));
    }

    [Fact]
    public void OldSavesEnableHapticsAndDisabledSettingRoundTrips()
    {
        var serializer = new XmlSerializer(typeof(UserData));
        using var oldSave = new StringReader("<UserData Coins=\"42\" />");
        var data = Assert.IsType<UserData>(serializer.Deserialize(oldSave));
        Assert.True(data.HapticsEnabled);
        Assert.Equal(42, data.Coins);
        data.HapticsEnabled = false;
        using var writer = new StringWriter();
        serializer.Serialize(writer, data);
        using var reader = new StringReader(writer.ToString());
        Assert.False(Assert.IsType<UserData>(serializer.Deserialize(reader)).HapticsEnabled);
    }

    private static TouchCollection Touches(params TouchLocation[] touches) => new(touches);
}
