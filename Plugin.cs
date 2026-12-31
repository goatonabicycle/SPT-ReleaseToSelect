using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using EFT.UI;
using HarmonyLib;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ReleaseToSelect;

[BepInPlugin("goatonabicycle.ReleaseToSelect", "goatonabicycle-ReleaseToSelect", "1.0.0")]
public class Plugin : BasePlugin
{
    internal static ConfigEntry<bool> Enabled = null!;

    public override void Load()
    {
        Enabled = Config.Bind("General", "Enabled", true, "Turns the mod on or off.");
        Harmony.CreateAndPatchAll(typeof(ReleasePatches));
    }
}

/// <summary>
/// The game only clicks an entry when the press and the release are on the same one.
/// This clicks the highlighted entry when the press was somewhere else.
/// </summary>
internal static class ReleasePatches
{
    private static SimpleContextMenuButton? _hovered;
    private static SimpleContextMenuButton? _pressed;

    [HarmonyPatch(typeof(SimpleContextMenuButton), nameof(SimpleContextMenuButton.OnPointerEnter))]
    [HarmonyPostfix]
    private static void AfterEnter(SimpleContextMenuButton __instance)
    {
        // Pin and Lock each hold two entries in one object, and only one of them is shown.
        if (__instance._shown) _hovered = __instance;
    }

    // The menu closes itself in this Update when a mouse button is released, so this has to run before it.
    [HarmonyPatch(typeof(SimpleContextMenu), nameof(SimpleContextMenu.Update))]
    [HarmonyPrefix]
    private static void BeforeMenuUpdate()
    {
        if (!Plugin.Enabled.Value) return;
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) _pressed = Highlighted();
        if (!Input.GetMouseButtonUp(0) && !Input.GetMouseButtonUp(1)) return;

        var target = Highlighted();
        // An open submenu has its own Update, so this runs twice. Only the first one may click.
        _hovered = null;
        // The game already handled a press and release on the same entry.
        if (target == null || target == _pressed) return;

        // The button checks for itself whether it is greyed out.
        target._button.OnPointerClick(new PointerEventData(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left
        });
    }

    private static SimpleContextMenuButton? Highlighted()
    {
        if (_hovered == null || !_hovered._shown || !_hovered._underCursor) return null;
        // Inspect windows use the same buttons, but they are not a menu.
        return _hovered.GetComponentInParent<SimpleContextMenu>() == null ? null : _hovered;
    }
}
