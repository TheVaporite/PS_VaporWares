using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace VaporWares
{
    /// <summary>
    /// Entry point of the mod. The loader finds the one class implementing IMod, creates it,
    /// applies the [HarmonyPatch] classes of this assembly, then calls Init and OnEnable.
    /// All of that happens in the main menu: no save is loaded yet, so do not touch game
    /// state here. Subscribe to ModHook events instead (see ModdingGuide.md, "Hook Points").
    /// </summary>
    public class ModEntry : IMod
    {
        public static ModEntry Instance { get; private set; }
        public ModManifest Manifest { get; private set; }
        public ModLog Log { get; private set; }
        ConfigEntry<bool> config_allow_undergarments;
        public bool isYarnUnlocked = false;

        public void Init(ModManifest manifest)
        {
            Instance = this;
            Manifest = manifest;
            Log = new ModLog(manifest);
            Log.Log($"{manifest.Name} v{manifest.ModVersion} loaded.");

            ModConfig config = ModHelper.GetConfig(manifest.ID);

            // Init Items into the modded item directory
            ModHook.OnModItemDirectoryInit += (ModItemDirectory modItemDirectory) =>
            {
                modItemDirectory.Add("vaporwares_kotton_bolt", Items.CreateKottonBolt);
                modItemDirectory.Add("vaporwares_zilk_fiber", Items.CreateZilkFiber);
                modItemDirectory.Add("vaporwares_zilk_fabric", Items.CreateZilkFabric);
                modItemDirectory.Add("vaporwares_zilk_bolt", Items.CreateZilkBolt);
                modItemDirectory.Add("vaporwares_clothing_tshirt", Items.CreateTShirt);
                modItemDirectory.Add("vaporwares_clothing_tshirt_dyed", Items.CreateTShirtDyed);
                modItemDirectory.Add("vaporwares_clothing_tshirt_design_skull", Items.CreateTShirtDesignSkull);
                modItemDirectory.Add("vaporwares_clothing_pants", Items.CreatePants);
                modItemDirectory.Add("vaporwares_clothing_sleeveless_shirt", Items.CreateSleevelessShirt);
                modItemDirectory.Add("vaporwares_clothing_sleeveless_shirt_dyed", Items.CreateSleevelessShirtDyed);
                modItemDirectory.Add("vaporwares_clothing_sleeveless_shirt_design_skull", Items.CreateSleevelessShirtDesignSkull);
                modItemDirectory.Add("vaporwares_clothing_beanie", Items.CreateBeanie);
                modItemDirectory.Add("vaporwares_clothing_zilk_scarf", Items.CreateZilkScarf);
                modItemDirectory.Add("vaporwares_clothing_zilk_tshirt", Items.CreateZilkTShirt);
                modItemDirectory.Add("vaporwares_autoloom", AutoLoom.CreateAutoLoom);
                modItemDirectory.Add("vaporwares_autotailor", AutoTailor.CreateAutoTailor);
                modItemDirectory.Add("vaporwares_designprinter", DesignPrinter.CreateDesignPrinter);
                modItemDirectory.Add("vaporwares_chip_tshirt", Items.CreateTailorChipTShirt);
                modItemDirectory.Add("vaporwares_chip_mass_tshirt", Items.CreateTailorChipMassTShirt);
                modItemDirectory.Add("vaporwares_chip_pants", Items.CreateTailorChipPants);
                modItemDirectory.Add("vaporwares_chip_sleeveless", Items.CreateTailorChipSleevelessShirt);
                modItemDirectory.Add("vaporwares_chip_beanie", Items.CreateTailorChipBeanie);
                modItemDirectory.Add("vaporwares_chip_zilk_tshirt", Items.CreateTailorChipZilkTShirt);
                modItemDirectory.Add("vaporwares_chip_zilk_scarf", Items.CreateTailorChipZilkScarf);
                modItemDirectory.Add("vaporwares_design_skull", Items.CreateDesignChipSkull);
                modItemDirectory.Add("vaporwares_dye_black", Items.CreateDyeBlack);
                modItemDirectory.Add("vaporwares_dye_cyan", Items.CreateDyeCyan);
                modItemDirectory.Add("vaporwares_dye_yellow", Items.CreateDyeYellow);
                modItemDirectory.Add("vaporwares_dye_magenta", Items.CreateDyeMagenta);
                modItemDirectory.Add("vaporwares_dye_cartridge", Items.CreateDyeCartridge);
                modItemDirectory.Add("vaporwares_book_tailor", Items.CreateTailorBook);
            };

            //Debugging hook
            //ModHook.OnWakingUpLate += ()
            //{
            //    PlayerStore.Instance.AddedItemToMainInvArea(DirectoryMaster.Item("purple_blood_synthesizer"));
            //};

            // Add what dr. jackson might have in stock
            ModHook.OnPlaceInventorInventoryItemLate += (List<GameItem> items) =>
            {
                // 50% chance dr. jackson will have the purple blood synthesizer in stock
                if (RNG.Roll(75)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_dye_cyan"));
                if (RNG.Roll(75)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_dye_yellow"));
                if (RNG.Roll(75)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_dye_magenta"));
                if (RNG.Roll(75)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_dye_black"));
                if (RNG.Roll(25)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_dye_cartridge"));
                if (RNG.Roll(50)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_chip_tshirt"));
                if (RNG.Roll(50)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_chip_sleeveless"));
                if (RNG.Roll(50)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_chip_beanie"));
                if (RNG.Roll(40)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_design_skull"));
                if (RNG.Roll(25)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_chip_zilk_tshirt"));
                if (RNG.Roll(25)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_chip_zilk_scarf"));
                if (RNG.Roll(35)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_autoloom"));
                if (RNG.Roll(35)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_autotailor"));
                if (RNG.Roll(35)) PlayerStore.Instance.AddDirectSellingItemToTable(DirectoryMaster.Item("vaporwares_designprinter"));
            };
        }

        public void OnEnable()
        {
            // Runs right after Init, still in the main menu. Register hooks, items, loot edits,
            // options and configuration here. Examples:
            //   ModHook.OnGameLoadedInit += OnGameLoaded;
            //   ModHelper.AddLootEntry(Manifest.ID, "junkTable", "my_item", 10);
            Log.Log("VaporeWares: Enabled.");

            //Modify Household Goods Table
            ModHelper.AddLootEntry("vapor_wares", "householdTable", "vaporware_clothing_tshirt", 10);
            ModHelper.AddLootEntry("vapor_wares", "householdTable", "vaporware_clothing_pants", 10);
            ModHelper.AddLootEntry("vapor_wares", "householdTable", "vaporware_clothing_beanie", 10);

            //Modify Dumping Grounds
            ModHelper.RegisterLootTable("vapor_wares", "vaporwares_dg_table", ("vaporeware_clothing_tshirt", 700), ("vaporeware_clothing_pants", 700), ("vaporeware_clothing_beanie", 700), ("vaporware_clothing_zilk_scarf", 5));
            ModHelper.AddLootGroupEntry("vapor_wares", "dumpingGroundTG", "vaporwares_dg_table", 250);

            Log.Log("VaporeWares: Loot Tables Modified.");

            //// Upgrades on your own tab.
            //ModHelper.AddNetworkUpgrade("vapor_wares", "vaporwares.SHOP",
            //    cost: 400,
            //    subtitle: "Supplier",                          // the card it sits in
            //    title: () => ModHelper.GetLocalized("vapor_wares", "network_shop_title"),
            //    description: () => ModHelper.GetLocalized("vapor_wares", "network_shop_desc"),
            //    onUnlock: () => ModHelper.SetModDataBool("vapor_wares","textile_shop",true),
            //    iconKey: "vapor_wares:shop_icon");              // a sprite from your Textures/Items
                

            // A repeatable upgrade: usable again after the cooldown, like Evidence Removal.
            //ModHelper.AddNetworkUpgrade("my_mod_id", "my_mod_id.BRIBE",
            //    cost: 250, subtitle: "Favor",
            //    title: () => "Bribe the inspector",
            //    description: () => "Skips the next inspection.",
            //    onUnlock: () => skipNextInspection = true,
            //    cooldownDays: 7,
            //    alreadyBought: () => "The inspector is already paid off.");

            // Upgrades on your own tab.
            //ModHelper.SetNetworkTabLabel("vapor_wares", () => "Vapor Wares");
            //ModHelper.AddNetworkUpgrade("vapor_wares", "my_mod_id.DRONE", 800, "Logistics",
            //    () => "Delivery drone", () => "Deliveries arrive a day earlier.", () => droneUnlocked = true,
            //    tab: "vaporwares");

            Log.Log("VaporeWares: Networking Created.");


            ModHelper.AddStartingScenario("vapor_wares", "vaporwares.tailor",
            title: () => ModHelper.GetLocalized("vapor_wares", "scenario_tailor_title"),
            description: () => ModHelper.GetLocalized("vapor_wares", "scenario_tailor_body"),
            startWith: new System.Func<string>[]
            {
                () => ModHelper.GetLocalized("vapor_wares", "scenario_tailor_gear1"),
                //() => "Autotailor and four Fabric.",
            },
            onStart: () =>
            {
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("energy_credit"));
                //ModHelper.MoveItemToInventory(ModHelper.SpawnItem("energy_credit"));
                //ModHelper.MoveItemToInventory(ModHelper.SpawnItem("energy_credit"));
                //ModHelper.MoveItemToInventory(ModHelper.SpawnItem("kotton_fiber"));
                //ModHelper.MoveItemToInventory(ModHelper.SpawnItem("kotton_fiber"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("kotton_fabric"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("kotton_fabric"));
                ModHelper.MoveItemToInventory(ItemFeatureHelper.SetShabby(ModHelper.SpawnItem("vaporwares_autotailor")));
                //ModHelper.MoveItemToInventory(ItemFeatureHelper.SetShabby(ModHelper.SpawnItem("vaporwares_autoloom")));
                //ModHelper.MoveItemToInventory(ItemFeatureHelper.SetShabby(ModHelper.SpawnItem("vaporwares_designprinter")));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_chip_tshirt"));
                //ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_chip_sleeveless"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_book_tailor"));
                ModHelper.AddCredit(-150, false);
            },
            iconKey: "vapor_wares:scenario_tailor",          // a sprite from your Textures/Items
            tag: () => "Advanced start",                // optional short line next to the name
            skipIntro: true,
            tagTone: StartingScenario.TagTone.Warning); // Positive (green), Warning (orange), Danger (red)

            Log.Log("VaporeWares: Scenario created.");

            #region Debug Functionality
            ModHelper.AddDebugFunction("vapor_wares", ModHelper.DEBUG_CATEGORY_SPAWN, "Spawn My Items", () =>
            {
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("kotton_fabric"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_kotton_bolt"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_zilk_fiber"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_zilk_fabric"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_zilk_bolt"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_clothing_tshirt"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_clothing_sleeveless_shirt"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_autoloom"));
                ModHelper.MoveItemToInventory(ModHelper.SpawnItem("vaporwares_autotailor"));
            });

            Log.Log("VaporeWares: Debug functionality added.");
            // tall: true gives the button twice the normal height, for the one you press most.
            //ModHelper.AddDebugFunction("my_mod_id", ModHelper.DEBUG_CATEGORY_COMMAND, "Reset My Mod State", ResetState, tall: true);
            #endregion


            var mine = ModHelper.AddAfterhourLocation("vapor_wares", "vapor_wares.textileshop",
            title: () => ModHelper.GetLocalized("vapor_wares", "textileshop"),
            imageKey: "vapor_wares:black_dock_card",        // a sprite from your Textures, shown on the card (296x168)
            backgroundKey: "vapor_wares:black_dock_scene",  // the scene behind the panel (960x540 like the vanilla ones)
            ambienceId: "vapor_wares.dock",                 // registered below once your sounds are loaded
            isDiscovered: () => ModHelper.GetModDataBool("vapor_wares", "dock_found"),
            buildPanel: builder =>
            {
                builder.AddLabel("What do you need dearie?");
                builder.AddButton("Buy Kotton Fiber (50)", () =>
                {
                    if (true)
                    {
                        ModHelper.AddCredit(-70);
                        ModHelper.MoveItemToAfterhours(ModHelper.SpawnItem("kotton_fiber"));
                    }
                });
                builder.AddButton("Buy Kotton Fabric (70)", () =>
                {
                    //ModHelper.MoveItemToAfterhours();
                    if (true)
                    {
                        ModHelper.AddCredit(-70);
                        ModHelper.MoveItemToAfterhours(ModHelper.SpawnItem("kotton_fabric"));
                    }
                });
                builder.AddButton("Buy Zilk Fiber (90)", () =>
                {
                    if (true)
                    {
                        ModHelper.AddCredit(-70);
                        ModHelper.MoveItemToAfterhours(ModHelper.SpawnItem("vaporware_zilk_fiber"));
                    }
                });
            });
            //mine.showsStoreCounters = true;
            mine.allowsHazardousWaste = false; //No nuclear waste dumping!
            mine.leaveWarning = () => "The shop will keep what you leave behind.";

            //ModHook.OnModAssetsLoaded += mod =>
            //{
            //    if (mod.Manifest.ID != "vapor_wares") return;
            //    ModHelper.RegisterAfterhourAmbience("vapor_wares", "vapor_wares.textileshop", "textile_shop");  // Sounds/dock_loop.ogg
            //};

            // A temporary event on your location (or a vanilla one). The card lists every running
            // event of a location: its title, its optional description and its effects as bullets;
            // an effect's modifier is read by the mechanics (the values of all running events add up).
            ModHelper.AddAfterhourEvent("my_mod_id", "my_mod_id.fresh_dump", AfterhourLocation.DUMPING_GROUND,
                title: () => "Fresh Dump", durationDays: 2,
                description: () => "A hauler just tipped a fresh load.",
                effects: new[]
                {
            ModHelper.AfterhourEffect(() => "Junk 50% less likely", "junk_chance", -50f, AfterhourEffectPolarity.Good),
            ModHelper.AfterhourEffect(() => "Injuries 25% more likely", "injury_chance", 25f, AfterhourEffectPolarity.Bad),
            ModHelper.AfterhourEffect(() => "Dock workers are watching"),   // text only, neutral
                },
                dailyChancePercent: 10f);
            Log.Log("VaporeWares: Afterhours location loaded.");

        }

        public void OnDisable()
        {
            // Runs when the game shuts down. Unsubscribe what you subscribed in OnEnable.
            //   ModHook.OnGameLoadedInit -= OnGameLoaded;
            Log.Log("Disabled.");

            ModHelper.RemoveNetworkUpgrades("vapor_wares");
            ModHelper.RemoveStartingScenarios("vapor_wares");
            ModHelper.RemoveDebugFunctions("vapor_wares");
            ModHelper.RemoveGameOptions("vapor_wares");
        }

        // private void OnGameLoaded()
        // {
        //     // A save is loaded: game systems exist from here on.
        // }
    }
}
