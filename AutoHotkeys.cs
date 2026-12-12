using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using EFT;
using EFT.InventoryLogic;

[BepInPlugin("local.autohotkeys", "AutoHotkeys", "0.1.0")]
public sealed class AutoHotkeysPlugin : BaseUnityPlugin
{
    private static AutoHotkeysPlugin instance;
    private Harmony harmony;
    private ConfigEntry<bool> enabled;
    private readonly Dictionary<EBoundItem, ConfigEntry<string>> keys = new Dictionary<EBoundItem, ConfigEntry<string>>();
    private readonly ConditionalWeakTable<GameWorld, object> seen = new ConditionalWeakTable<GameWorld, object>();
    private void Awake()
    {
        instance = this;
        enabled = Config.Bind("General", "Enabled", true, "Bind once at raid start; no in-raid rebinding.");
        Add(EBoundItem.Item4, "4", "58d3db5386f77426186285a0", "M67");
        Add(EBoundItem.Item5, "5", "5a2a57cfc4a2826c6e06d44a", "RDG-2B");
        Add(EBoundItem.Item6, "6", "5755383e24597772cb798966", "Vaseline");
        Add(EBoundItem.Item7, "7", "60098ad7c2240c0fe85c570a", "AFAK");
        Add(EBoundItem.Item8, "8", "5e8488fa988a8701445df1e4", "CALOK-B");
        Add(EBoundItem.Item9, "9", "5af0454c86f7746bf20992e8", "Aluminum splint");
        Add(EBoundItem.Item10, "0", "5751a25924597722c463c472", "Army bandage");
        harmony = new Harmony("local.autohotkeys");
        try {
            var target = AccessTools.Method(typeof(GameWorld), "OnGameStarted", Type.EmptyTypes);
            if (target == null) throw new MissingMethodException("GameWorld.OnGameStarted");
            harmony.Patch(target, postfix: new HarmonyMethod(typeof(AutoHotkeysPlugin), nameof(Started)), ilmanipulator: null);
            Logger.LogInfo("AutoHotkeys loaded; raid start only.");
        } catch (Exception e) { harmony.UnpatchSelf(); Logger.LogError(e); }
    }
    private void Add(EBoundItem index, string number, string tpl, string label)
    {
        keys[index] = Config.Bind("Hotkeys", "Key " + number, tpl, label + ". Item template ID; blank or off disables this key. Changes apply next raid.");
    }
    private static void Started(GameWorld __instance)
    {
        var self = instance;
        if (self == null || !self.enabled.Value || __instance == null || !InGameStatus.InRaid) return;
        if (__instance.GetType().Name.Contains("Hideout") || __instance.GetType().Name.Contains("Narrate")) return;
        var player = __instance.MainPlayer;
        if (player == null || !player.IsYourPlayer || player.InventoryController == null) return;
        if (self.seen.TryGetValue(__instance, out _)) return;
        self.seen.Add(__instance, new object());
        self.BindOnce(__instance, player.InventoryController);
    }
    private static IEnumerable<Item> Candidates(InventoryController controller)
    {
        var equipment = controller.Inventory.Equipment;
        foreach (var slot in new[] { EquipmentSlot.TacticalVest, EquipmentSlot.Pockets })
        {
            var container = equipment.GetSlot(slot)?.ContainedItem as CompoundItem;
            if (container == null) continue;
            foreach (var item in container.GetAllItems())
                if (item != container && (item is Meds || item is FoodDrink || item is ThrowWeap) && controller.IsAtBindablePlace(item)) yield return item;
        }
    }
    private async void BindOnce(GameWorld world, InventoryController controller)
    {
        try {
            var used = new HashSet<Item>();
            int bound = 0;
            foreach (var pair in keys.OrderBy(k => (int)k.Key))
            {
                if (world == null || !InGameStatus.InRaid) break;
                string tpl = pair.Value.Value.Trim();
                if (tpl.Length == 0 || tpl.Equals("off", StringComparison.OrdinalIgnoreCase)) continue;
                var items = Candidates(controller).Where(i => i.StringTemplateId == tpl && !used.Contains(i)).ToList();
                var current = controller.FastAccess.GetBoundItem(pair.Key);
                if (current != null && items.Contains(current)) { used.Add(current); continue; }
                // Do not steal items assigned to unrelated/disabled keys.
                var item = items.FirstOrDefault(i => !controller.FastAccess.BoundItems.Any(b => b.Value == i && b.Key != pair.Key));
                if (item == null) continue;
                try {
                    var op = BindResult.Run(controller, item, pair.Key, simulate: true);
                    if (op.Failed) { Logger.LogWarning("Cannot bind " + pair.Key + ": " + op.Error); continue; }
                    var result = await controller.TryRunNetworkTransaction(op);
                    if (result.Succeed) { used.Add(item); bound++; }
                    else Logger.LogWarning("Binding rejected: " + pair.Key);
                } catch (Exception ex) { Logger.LogWarning("Binding failed: " + pair.Key + " " + ex); }
            }
            Logger.LogInfo("Raid start bindings completed: " + bound);
        } catch (Exception e) { Logger.LogError(e); }
    }
    private void OnDestroy() { if (harmony != null) harmony.UnpatchSelf(); if (instance == this) instance = null; }
}
