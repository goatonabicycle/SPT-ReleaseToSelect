using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using EFT.UI;
using HarmonyLib;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ReleaseToSelect;

[BepInPlugin("goatonabicycle.ReleaseToSelect", "goatonabicycle-ReleaseToSelect", "1.1.1")]
public class Plugin : BasePlugin
{
    internal static ConfigEntry<bool> Enabled = null!;
    internal static ConfigEntry<bool> KeepOpen = null!;

    public override void Load()
    {
        Enabled = Config.Bind("General", "Enabled", true, "Turns the mod on or off.");
        KeepOpen = Config.Bind("General", "Keep menu open if you miss", true,
            "If you drag off the menu and let go, it stays open so you can try again.");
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
    private static bool BeforeMenuUpdate()
    {
        if (!Plugin.Enabled.Value) return true;
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) _pressed = Highlighted();
        if (!Input.GetMouseButtonUp(0) && !Input.GetMouseButtonUp(1)) return true;

        var target = Highlighted();
        // Pressed on an entry, let go on nothing. Returning false skips the game's close.
        // An entry that was already clicked is no longer shown, and then the menu must close.
        if (target == null) return !(Plugin.KeepOpen.Value && _pressed != null && _pressed._shown);

        var pressed = _pressed;
        // An open submenu has its own Update, so this runs twice. Only the first one may click.
        _hovered = null;
        _pressed = null;
        // The game already handled a press and release on the same entry.
        if (target == pressed) return true;

        // The button checks for itself whether it is greyed out.
        target._button.OnPointerClick(new PointerEventData(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left
        });
        return true;
    }

    // All items share one menu. If it is still open, it sees this same release and closes the new item's menu.
    // Other mods open the new menu in their own patch here. This has to run first, or it closes their menu.
    [HarmonyPatch(typeof(ItemUiContext), nameof(ItemUiContext.ShowContextMenu))]
    [HarmonyPrefix]
    [HarmonyPriority(Priority.First)]
    private static void BeforeShowMenu(ItemUiContext __instance)
    {
        var menu = __instance.ContextMenu;
        if (Plugin.Enabled.Value && menu.gameObject.activeSelf) menu.Close();
    }

    private static SimpleContextMenuButton? Highlighted()
    {
        if (_hovered == null || !_hovered._shown || !_hovered._underCursor) return null;
        // Inspect windows use the same buttons, but they are not a menu.
        return _hovered.GetComponentInParent<SimpleContextMenu>() == null ? null : _hovered;
    }
}
