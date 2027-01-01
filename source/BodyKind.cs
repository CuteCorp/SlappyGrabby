using GameCharacter = FFXIVClientStructs.FFXIV.Client.Game.Character.Character;

namespace GrabbySlappy;

// What kind a body is, as it's drawn. Used by name alone (Globals.cs). Who's left alone because of it is still asked in Bodies.cs (LalaGuard).
internal static partial class BodyKind {
    /// <summary>Drawn as a Lalafell - or as a child, of any race: by the body it's drawn with (its skeleton's race - 1101 /
    /// 1201 / NPCs' 1104 / 1204, a child's ends in 04: 0104, 0804, 9104... - or the drawn body's own settings); not drawn
    /// yet: by the character's settings.</summary>
    internal static unsafe bool DrawnLalafell(nint actor) => false;
    internal const byte ChildBody = 4;   // (the settings' body type that's a child's)

    /// <summary>Whether someone's body is a woman's (as drawn).</summary>
    internal static unsafe bool DrawnFemale(nint actor) {
        if(actor == 0) return true;
        var character = (FFXIVClientStructs.FFXIV.Client.Game.Character.Character*)actor;
        var draw = character->GameObject.DrawObject;
        if(draw != null && draw->Object.GetObjectType() == FFXIVClientStructs.FFXIV.Client.Graphics.Scene.ObjectType.CharacterBase) {
            var characterBase = (FFXIVClientStructs.FFXIV.Client.Graphics.Scene.CharacterBase*)draw;
            if(characterBase->GetModelType() == FFXIVClientStructs.FFXIV.Client.Graphics.Scene.CharacterBase.ModelType.Human)
                return ((FFXIVClientStructs.FFXIV.Client.Graphics.Scene.Human*)characterBase)->Customize.Sex == 1;
        }
        return character->DrawData.CustomizeData.Sex == 1;
    }

    /// <summary>You're drawn as a Lalafell: grabbing, slapping and hand holding only as LalaGuard allows; no leashing anyone - the phone and a
    /// leash on a minion only.</summary>
    internal static bool SelfLalafell => false;
}
