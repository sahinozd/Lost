using Lost.Shared.Helper;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

namespace Lost.Shared.Screens;

public class HelpScreen : BaseScreen, IScreen
{
    private Rectangle _previous = new Rectangle(80, 698, 210, 56);
    private Rectangle _next = new Rectangle(990, 698, 210, 56);
    private Rectangle _back = new Rectangle(535, 698, 210, 56);
    private readonly Entry[][] _pages;
    private readonly string[] _titles = { "Survive the haunted paths", "Know your enemies",
        "Treasures and light", "Time and rewards", "Make it your own", "Tempting the darkness",
        "The guardian's arena", "Guardians of the early paths", "Guardians of the deep dark" };
    private int _page;
    public override Rectangle[] KeyboardTargets => new[] { _previous, _next, _back };

    private sealed class Entry
    {
        public readonly string Title, Text;
        public readonly Texture2D Icon;
        public readonly Rectangle? Source;
        public readonly Color Tint;
        /// <summary>
        /// Creates a field guide entry with its text, icon, optional sprite crop and tint.
        /// </summary>
        /// <param name="title">The field guide entry's heading.</param>
        /// <param name="text">The explanatory text below the field guide heading.</param>
        /// <param name="icon">The texture shown alongside the field guide entry.</param>
        /// <param name="sprite">Whether the icon should use the first frame of a sprite sheet.</param>
        /// <param name="tint">The icon tint, or null to use white.</param>
        public Entry(string title, string text, Texture2D icon, bool sprite = false, Color? tint = null)
        {
            Title = title; Text = text; Icon = icon;
            Source = sprite ? new Rectangle(0, 0, 256, 256) : null;
            Tint = tint ?? Color.White;
        }
    }

    /// <summary>
    /// Builds the field guide pages and prepares their navigation.
    /// </summary>
    /// <param name="bag">The shared game state, assets and services.</param>
    public HelpScreen(GamePropertyBag bag) : base(bag)
    {
        var c = bag.Content;
        _pages = new[]
        {
            new[] {
                new Entry("Find your way home", "Reach the glowing exit before time runs out,\nthen defeat its guardian to clear the level.\nSpirits and treasure are optional detours.", c.GroundFinish),
                new Entry("Move through the maze", "Phone: drag the joystick; release to stop.\nWindows: arrows / WASD. Face before firing.", c.Wizard, true),
                new Entry("Fight and make shortcuts", "Fire / Space / Ctrl: one fireball per shot.\nBanish any creature or break an ordinary wall.\nThe outer boundary cannot be broken.", c.FireControl),
                new Entry("Jump out of trouble", "Jump / J: dodge creature contact for 0.65s.\nA glow marks a close call over a creature.\nJumping cannot cross walls or undo a hit.", c.JumpControl),
                new Entry("Maze dangers", "Creatures cost time, coins, light or control.\nEach creature attacks once, then disappears.\nThe guardian fight has its own three hearts.", c.TimeLost),
                new Entry("Leaving a run", "Back / Escape ends the run and opens Main.\nTime up or leaving forfeits run coins.\nFireballs earned during the run stay.", c.BackButton)
            },
            new[] {
                new Entry("White ghost", "A wandering pickpocket: contact costs 25 coins.\nYour balance never falls below zero.", c.WhiteGhost, true),
                new Entry("Orange ghost", "A determined pursuer: contact costs 15s.\nKeep your distance or turn and fire.", c.OrangeGhost, true),
                new Entry("Purple ghost", "Plunges the maze into darkness for 10s.\nStay calm and follow the nearby paths.", c.PurpleGhost, true),
                new Entry("Mirror wraith", "Cyan ghost: reverses movement for 4s.\nThe curse cannot stack or refresh.\nRescue a friendly spirit to cleanse it.", c.WhiteGhost, true, Color.Aquamarine),
                new Entry("Zombie", "Twice as fast as a normal ghost. Costs 8s.\nOne in levels 1-2, two in later/random mazes.\nFollows paths: bait it, jump, then fire.", c.Zombie, true),
                new Entry("Cave bat", "Quick, erratic flier: contact costs 5s.\nAppears from level 3 and in random mazes.\nIt can turn away from a nearby fireball.", c.Bat, true)
            },
            new[] {
                new Entry("Coin", "Adds 5 coins to this run's treasure.\nClear the level to bank them for upgrades.", c.Coin),
                new Entry("Diamond", "Adds 15 coins. Grab one near a creature\nfor another 10 coins: a brave treasure bonus.", c.Diamond),
                new Entry("Fireball pickup", "Adds one stored fireball, with no capacity cap.\nFireballs carry over between runs.", c.Flame),
                new Entry("Unlimited fireballs", "Fire potion: 30s of FREE shots, even at zero.\nShots have a short interval, even when held.\nStored fireballs are not consumed.", c.UnlimitedFire),
                new Entry("Friendly spirit", "Rescue the little pale-teal spirit: +1 fireball,\n5s of revealed paths and a cleansed curse.\nFriendly spirits never hurt you.", c.RescueSpirit),
                new Entry("Daylight", "Reveals the maze paths for about 20s.\nUse the exit bearing to find your way home;\nit points toward the exit, not around walls.", c.Daylight)
            },
            new[] {
                new Entry("Ten-second clock", "Collect to add 10s to the remaining time.", c.ExtraTimeTen),
                new Entry("Fifteen-second clock", "Collect to add 15s to the remaining time.", c.ExtraTimeFifteen),
                new Entry("Twenty-second clock", "Collect to add 20s to the remaining time.", c.ExtraTimeTwenty),
                new Entry("Rescue all three", "All spirits rescued: +25 coins, an 18s reveal\nand an exit bearing. Still optional!\nEach spirit also gives its own fireball.", c.RescueSpirit),
                new Entry("Banishment chain", "Defeat creatures within 12s of each other:\n5 / 10 / 15 coins, then 15 per defeat.\nThe third banishment also gives 1 fireball.", c.FireControl),
                new Entry("Three stars and a clear bonus", "One star: escape. Second: use half the time.\nThird: leave no creatures remaining.\nEach successful escape also gives 15 coins.", c.Stars3)
            },
            new[] {
                new Entry("Trail upgrade", "Remember where you have walked.\nVisited paths stay marked in later runs.", c.GroundVisited),
                new Entry("Sight upgrade", "Extend the light around your wizard.\nSpot corners, treasure and creatures sooner.", c.Daylight),
                new Entry("Speed upgrade", "Move faster through the maze.\nUse the extra pace to escape pursuers.", c.Wizard, true),
                new Entry("Ambient-light upgrade", "Brighten the dark areas beyond your light.\nMore surroundings stay visible.", c.FireGlow, false, Color.Wheat),
                new Entry("Settings", "Adjust music, effects and haptic feedback.\nEach level has its own spooky soundtrack;\npursuit adds a matching danger layer.", c.SettingsButton),
                new Entry("Practice and replay", "Tutorial: practice movement, fire and escape.\nRandom Maze creates a fresh challenge.\nMenus: Up/Down selects; Enter activates.", c.TutorialButton)
            },
            new[] {
                new Entry("Cursed cache", "Optional golden chest from level 2.\nWalk onto it for +25 coins and +2 fireballs.\nIt also awakens an ashen revenant!", c.OrnatePanel, false, Color.Goldenrod),
                new Entry("Choose your risk", "A nearby warning explains the bargain.\nWalk around the chest, or jump over it,\nto leave both treasure and guardian asleep.", c.JumpControl),
                new Entry("The awakening rune", "Opening gives a two-second red rune warning.\nThe guardian waits if its rune is occupied.\nStay away from the rune, then turn and fire.", c.PickupSparkle, false, Color.Salmon),
                new Entry("Ashen revenant", "Ember-tinted guardian, faster than a zombie.\nContact costs 8s, once. One fireball banishes it.\nThe exit never requires opening its chest.", c.Zombie, true, Color.Salmon),
                new Entry("Listen to the maze", "Bells, creaks and growls warn of nearby danger.\nThey come from the creature's direction.\nA heartbeat rises near danger or low time.", c.SettingsButton),
                new Entry("Paths worth exploring", "Random mazes have a few looping corridors.\nUse alternate routes to outwit pursuers.\nNumbered mazes keep their original layout.", c.GroundVisited)
            },
            new[] {
                new Entry("Enter the arena", "The glowing exit leads to a square arena.\nEach guardian has THREE exclusive attacks.\nLearn its tells, then strike between attacks.", c.BossGuardian, true),
                new Entry("Earn your fire", "Collect embers for battle fireballs. Hits drop\nembers; if you run out, another appears.\nStored fireballs and potions do not apply.", c.Flame),
                new Entry("Aim and strike", "Move to face the guardian, then press Fire.\nEvery shot spends one battle fireball.\nThe guardian takes at least three hits.", c.FireControl),
                new Entry("Dodge the fire", "Trails and runes warn before damage starts.\nJump avoids ALL attacks while airborne.\nAt one heart, collect the dropped heart.", c.JumpControl),
                new Entry("Guard your hearts", "Three hits defeat you. After taking damage,\nyou briefly become invulnerable.\nLeaving or losing forfeits run coins.", c.TimeLost),
                new Entry("Victory", "Defeat the guardian to bank your run coins\nand earn the level-clear bonus.\nBattle fireballs do not carry over.", c.GroundFinish)
            },
            new[] {
                new Entry("1. The Gatekeeper", "Iron Key / Falling Gate / Chain Sweep\nDodge keys, find gaps in the falling gate,\nand stay clear of the orbiting chain head.", c.BossGuardians[0], true),
                new Entry("2. The Veil Warden", "Mirror Scythes / Mirror Ambush / Veil Lances\nWatch curving blades and side portals.\nTwin beams leave room to sidestep.", c.BossGuardians[1], true),
                new Entry("3. The Nightwing", "Feather Knives / Echo Rings / Hunting Bats\nRead the delayed feather fan; cross sonic\nwaves through their gap or with a jump.", c.BossGuardians[2], true),
                new Entry("4. The Grave Titan", "Grave Hammers / Tombfall / Fault Line\nHammers spin; gravestones target the floor.\nThe ground rupture advances in a line.", c.BossGuardians[3], true),
                new Entry("5. The Ember Revenant", "Cinder Spiral / Firebrand / Pyre Seeds\nIts axe returns! Leave marked impact sites\nbefore they become lingering flame pools.", c.BossGuardians[4], true)
            },
            new[] {
                new Entry("6. The Hollow King", "Bone Wheel / Royal Lances / Soul Cage\nBone wheels splinter; lances cross the room.\nEscape the skull cage through its opening.", c.BossGuardians[5], true),
                new Entry("7. The Bloodwing", "Blood Sickles / Crimson Rain / Vampiric Flock\nSickles return, blood falls from above,\nand weaving bats arrive from both flanks.", c.BossGuardians[6], true),
                new Entry("8. The Storm Harbinger", "Thunder Columns / Ball Lightning / Storm Cross\nLightning balls bounce off walls.\nThe four-beam cross rotates after firing.", c.BossGuardians[7], true),
                new Entry("9. The Dread Oracle", "Void Mines / Seeking Eye / Starfall\nMines warn again when approached. The eye\ntracks, then charges; falling stars split.", c.BossGuardians[8], true),
                new Entry("Random: The Ashen King", "Meteor Crown / Ashen Blades / Eclipse\nMeteors burst and swords spiral. The dark\nring closes with two rotating escape gaps.", c.BossGuardians[9], true)
            }
        };
        Initialize();
    }

    /// <summary>
    /// Enables tap gestures for field guide navigation.
    /// </summary>
    public void Initialize() => TouchPanel.EnabledGestures = GestureType.Tap;

    /// <summary>
    /// Handles field guide page changes and returning to the main menu.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Update(GameTime gameTime)
    {
        if (ShouldReturn())
        {
            return;
        }

        while (TouchPanel.IsGestureAvailable)
        {
            var sample = TouchPanel.ReadGesture();
            if (sample.GestureType == GestureType.Tap)
            {
                PropertyBag.Gesture = sample;
            }
        }
        if (PropertyBag.Gesture.GestureType == GestureType.Tap)
        {
            var point = PropertyBag.ResolutionIndependentRenderer
                .ScaleMouseToScreenCoordinates(PropertyBag.Gesture.Position);
            if (_previous.Contains(point))
            {
                _page = (_page + _pages.Length - 1) % _pages.Length;
            }
            else if (_next.Contains(point))
            {
                _page = (_page + 1) % _pages.Length;
            }
            else if (_back.Contains(point))
            {
                ReturnToMain(true);
            }
        }
        PropertyBag.Gesture = default(GestureSample);
    }

    /// <summary>
    /// Draws the current field guide page and its navigation buttons.
    /// </summary>
    /// <param name="gameTime">Timing information for the current frame.</param>
    public override void Draw(GameTime gameTime)
    {
        var b = PropertyBag;
        var batch = b.SpriteBatch;
        batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp,
            DepthStencilState.None, RasterizerState.CullNone, null, b.Camera2D.GetViewTransformationMatrix());
        batch.Draw(b.Content.HelpScreen, new Rectangle(0, 0, 1280, 768), Color.White);
        UiChrome.Panel(b, new Rectangle(65, 120, 1150, 570), Color.White);
        UiText.Draw(batch, b.Content.FontBig, _titles[_page],
            new Rectangle(100, 145, 1080, 55), Color.Wheat, .68f);
        for (var i = 0; i < _pages[_page].Length; i++)
        {
            var entry = _pages[_page][i];
            var box = new Rectangle(90 + i % 2 * 555, 215 + i / 2 * 148, 545, 138);
            UiChrome.Panel(b, box, Color.White * .9f);
            var source = entry.Source ?? entry.Icon.Bounds;
            var scale = System.Math.Min(82f / source.Width, 82f / source.Height);
            var width = (int)(source.Width * scale);
            var height = (int)(source.Height * scale);
            batch.Draw(entry.Icon, new Rectangle(box.X + 53 - width / 2, box.Y + 67 - height / 2, width, height),
                entry.Source, entry.Tint);
            UiText.Draw(batch, b.Content.FontBig, entry.Title,
                new Rectangle(box.X + 100, box.Y + 10, 428, 35), Color.Wheat, .48f, false, 2);
            UiText.Draw(batch, b.Content.Font, entry.Text,
                new Rectangle(box.X + 100, box.Y + 47, 428, 80), Color.AntiqueWhite, .8f, false, 2);
        }
        UiChrome.Label(b, _previous, "< Previous", Color.Wheat, .85f);
        UiChrome.Label(b, _next, "Next >", Color.Wheat, .85f);
        UiChrome.Label(b, _back, "Main menu", Color.Wheat, .85f);
        UiText.Draw(batch, b.Content.Font, $"{_page + 1} / {_pages.Length}",
            new Rectangle(310, 701, 200, 46), Color.Wheat, .85f);
        batch.End();
    }
}
