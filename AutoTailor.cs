using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace VaporWares
{
    public class AutoTailor
    {
        public const string AUTO_TAILOR_TAG = "AUTO_TAILOR_TAG";
        public const int BASE_POWER_USAGE = 10;
        public const int BASE_PROCESSING_SPEED = 20;
        public const int TARGET_PROGRESS = 50; // 2 cycles (days) at base speed of 100

        public static GameItem CreateAutoTailor()
        {
            (PixelWindow itemWindow, GameSlotInventory batterySlot, GameGridInventory moduleGrid, GameGridInventory inputGrid, GameSlotInventory chipSlot, GameGridInventory outputGrid) = CreateMachineInventoryWindow();

            inputGrid.mayInventoryAddItemFunc = (item, _) =>
            {
                if (GeneralHelper.IsItemOwned(item) == false) return false;
                return item.IsGameItemType("FABRIC") || item.IsGameItemType(TypeHelper.MATERIAL);
            };
            outputGrid.mayInventoryAddItemFunc = (item, _) => item.identifier.Contains("vaporwares_clothing_");

            chipSlot.mayInventoryAddItemFunc = (GameItem item, GameInventory _) => GeneralHelper.IsItemOwned(item) && item.identifier.Contains("vaporwares_chip_");
            //chipSlot.SetBackgroundFadeSprite("Items/", "tailor_chip_basic");

            GameItem machine = ItemDirectory.CreateEmptyItem()
                .SetContentWindow(itemWindow)
                .SetSpriteAndShape("Items/items_tool2", "printer_off");


            machine.name = "Auto Tailor";
            machine.shortDescription = "A machine that turns fabric into clothing.";
            machine.flavorText = "";

            machine.unitValue = 400;

            machine.SetGameItemType(TypeHelper.MACHINE);
            machine.EnableTag(ContainerHelper.CONTAINER_TAG);
            machine.EnableTag("manufacture");
            machine.EnableTag(MachineHelper.STANDARD_MACHINE_TAG);
            machine.EnableTag(AUTO_TAILOR_TAG);

            MachineHelper.SetupBatterySlot(batterySlot, machine);

            MachineryHelper.InitMachinery(machine, BASE_POWER_USAGE);
            MachineProgressHelper.InitProgressTypeMachine(machine, BASE_PROCESSING_SPEED, useDefaultTooltip: false);

            // Production speed bonus from modules is applied at ratio 1 (full effect).
            machine.ModifyTag(MachineHelper.MACHINE_PERFORMANCE_RATIO_INT, state => state.Enable().SetInt(1));

            string[] possibleModule = { ModuleHelper.MODULE_TYPE_UNIVERSAL };
            ContainerHelper.AllowOnlyTaggedItemsOr(moduleGrid, possibleModule, true);

            moduleGrid.onSlotAddItemEndFunc = (addedItem, parentInventory, slot) =>
            {
                ModuleEffectHelper.OnAddedModuleToGrid(addedItem, machine, moduleGrid.childItems);
                if (addedItem.IsTag(ModuleHelper.MODULE_TAG))
                {
                    ModuleHelper.ComputeModuleEffect(moduleGrid, addedItem, machine);
                    ModuleHelper.ApplyBasicModuleEffect(moduleGrid, addedItem, machine);
                }
                MachineryHelper.UpdatePowerUsageProcessTypeMachine(machine);
            };
            moduleGrid.onSlotRemoveItemEndFunc = (removedItem, parentInventory, slot) =>
            {
                ModuleEffectHelper.OnRemovedModuleFromGrid(removedItem, machine, moduleGrid.childItems);
                if (removedItem.IsTag(ModuleHelper.MODULE_TAG))
                {
                    ModuleHelper.ComputeModuleEffect(moduleGrid, removedItem, machine);
                    ModuleHelper.ApplyBasicModuleEffect(moduleGrid, removedItem, machine);
                }
                MachineryHelper.UpdatePowerUsageProcessTypeMachine(machine);
            };

            machine.onCycleEndSlotItemFunc = (item, parentInventory, slot) =>
            {
                int energyUsage = MachineryHelper.GetMachinePowerUsage(item);
                if (MachineHelper.CanPower(item, batterySlot) == false) return;

                var Slotted = chipSlot.childItem.identifier;
                if (Slotted == null) return;
                string ResourceConsumed;
                int ResourceCount;
                string ProductionItem;
                int ProductionCount;
                int TargetProgress = 0;
                int ProductionDurability = 0;
                switch(Slotted)
                {
                    //If this can be moved to the chips, that'd be prefered.
                    case "vaporwares_chip_tshirt":
                        {
                            ResourceConsumed = "kotton";
                            ResourceCount = 200;
                            ProductionItem = "vaporwares_clothing_tshirt";
                            ProductionCount = 1;
                            TargetProgress = 20;
                            ProductionDurability = 100;
                            break;
                        }
                    //If this can be moved to the chips, that'd be prefered.
                    case "vaporwares_chip_mass_tshirt":
                        {
                            ResourceConsumed = "kotton";
                            ResourceCount = 175;
                            ProductionItem = "vaporwares_clothing_tshirt";
                            ProductionCount = 5;
                            TargetProgress = 65;
                            ProductionDurability = 50;
                            break;
                        }
                    case "vaporwares_chip_sleeveless":
                        {
                            ResourceConsumed = "kotton";
                            ResourceCount = 180;
                            ProductionItem = "vaporwares_clothing_sleeveless_shirt";
                            ProductionCount = 1;
                            TargetProgress = 16;
                            break;
                        }
                    case "vaporwares_chip_beanie":
                        {
                            ResourceConsumed = "kotton";
                            ResourceCount = 120;
                            ProductionItem = "vaporwares_clothing_beanie";
                            ProductionCount = 2;
                            TargetProgress = 18;
                            break;
                        }
                    case "vaporwares_chip_zilk_tshirt":
                        {
                            ResourceConsumed = "zilk";
                            ResourceCount = 1;
                            ProductionItem = "vaporwares_clothing_zilk_tshirt";
                            ProductionCount = 1;
                            TargetProgress = 40;
                            break;
                        }
                    case "vaporwares_chip_zilk_scarf":
                        {
                            ResourceConsumed = "zilk";
                            ResourceCount = 1;
                            ProductionItem = "vaporwares_clothing_zilk_scarf";
                            ProductionCount = 1;
                            TargetProgress = 24;
                            break;
                        }
                    default:
                        {
                            //No chip, no production.
                            return;
                        }
                }

                int QualityBonus = MachineryHelper.GetCurrentQualityBonus(item);
                ProductionDurability += QualityBonus;

                GameItem outputTester = DirectoryMaster.Item(ProductionItem);
                bool outputHasRoom = GraphUtils.CanAccept(outputGrid, outputTester);
                outputTester.Destroy();
                if (outputHasRoom == false) return;

                //GameItem fabric = GraphUtils.FindChildType<GameItem>(inputGrid, c => c.identifier.Equals(ResourceConsumed));
                List<GameItem> Materials = new List<GameItem>();
                int currentMatValue = 0;
                foreach(var child in inputGrid.childItems)
                {
                    if(ResourceConsumed.Contains("kotton"))
                    {
                        if(child.identifier.Equals("kotton_fabric") ||
                            child.identifier.Equals("vaporwares_kotton_bolt"))
                        {
                            Materials.Add(child);
                            currentMatValue += DurabilityHelper.GetRealDurability(child);
                            if (currentMatValue >= ResourceCount)
                            {
                                //We have enough, stop counting.
                                break;
                            }
                        }
                    }
                    else if(ResourceConsumed.Contains("zilk"))
                    {
                        if (child.identifier.Equals("vaporwares_zilk_fabric") ||
                            child.identifier.Equals("vaporwares_zilk_bolt"))
                        {
                            Materials.Add(child);
                            currentMatValue += DurabilityHelper.GetRealDurability(child);
                            if (currentMatValue >= ResourceCount)
                            {
                                //We have enough, stop counting.
                                break;
                            }
                        }
                    }
                    if(child.identifier.Equals(ResourceConsumed))
                    {
                        Materials.Add(child);
                        currentMatValue += DurabilityHelper.GetRealDurability(child);
                        if (currentMatValue >= ResourceCount)
                        {
                            //We have enough, stop counting.
                            break;
                        }
                    }
                }


                string state = MachineProgressHelper.GetMachineState(item);

                if (state.Equals(MachineProgressHelper.STATE_READY))
                {
                    if (Materials == null || currentMatValue < ResourceCount) return;

                    PowerHelper.DrawPowerSource(batterySlot.childItem, energyUsage);

                    item.ModifyTag(MachineProgressHelper.MACHINE_STATE_TAG, s => s.Enable().SetString(MachineProgressHelper.STATE_WORKING));
                    item.ModifyTag(MachineProgressHelper.MACHINE_PROGRESS_CURRENT_TAG, s => s.Enable().SetInt(0));
                    item.ModifyTag(MachineProgressHelper.MACHINE_PROGRESS_TARGET_TAG, s => s.Enable().SetInt(TargetProgress));
                    item.SetSpriteAndShape("Items/items_tool2", "printer_on");

                    MachineProgressHelper.ContinueProgressTypeMachine(item);
                    MachineHelper.OnMachineActioned(machine, moduleGrid);
                    moduleGrid.LockInv();
                    inputGrid.LockInv();
                    chipSlot.LockInv();

                    //Consume Material now at start!
                    foreach(var mat in Materials)
                    {
                        if(DurabilityHelper.GetRealDurability(mat) <= ResourceCount)
                        {
                            ResourceCount -= DurabilityHelper.GetRealDurability(mat);
                            mat.Destroy();
                            if (ResourceCount == 0) break;
                        }
                        else
                        {
                            DurabilityHelper.ChangeDurability(mat, -ResourceCount);
                            break;
                        }
                    }

                    if (MachineProgressHelper.IsProgressTypeMachineFinished(item))
                    {
                        FinishSynthesis(item, outputGrid, ProductionItem, ProductionCount, ProductionDurability);
                        moduleGrid.UnlockInv();
                        inputGrid.UnlockInv();
                        chipSlot.UnlockInv();
                        item.SetSpriteAndShape("Items/items_tool2", "printer_off");
                    }
                }
                else if (state.Equals(MachineProgressHelper.STATE_WORKING))
                {
                    PowerHelper.DrawPowerSource(batterySlot.childItem, energyUsage);

                    MachineProgressHelper.ContinueProgressTypeMachine(item);
                    MachineHelper.OnMachineActioned(machine, moduleGrid);

                    if (MachineProgressHelper.IsProgressTypeMachineFinished(item))
                    {
                        item.SetSpriteAndShape("Items/items_tool2", "printer_off");
                        moduleGrid.UnlockInv();
                        inputGrid.UnlockInv();
                        chipSlot.UnlockInv();
                        //if (Materials == null)
                        //{
                        //    //If we somehow lose the materials, stop!
                        //    MachineProgressHelper.FinishProgressTypeMachine(item);
                        //    return;
                        //}
                        FinishSynthesis(item, outputGrid, ProductionItem, ProductionCount, ProductionDurability);
                    }
                }
            };

            return machine;
        }

        public static void FinishSynthesis(GameItem machine, GameGridInventory outputGrid, string ProductionItem, int ProductionCount, int ProductionDurability)
        {
            MachineProgressHelper.FinishProgressTypeMachine(machine);
            for (int i = 0; i < ProductionCount; i++)
            {
                var itm = DirectoryMaster.Item(ProductionItem);
                DurabilityHelper.SetCurrentDurability(itm, ProductionDurability);
                GraphUtils.TryAcceptAll(outputGrid, itm);
            }
        }

        public static (PixelWindow, GameSlotInventory, GameGridInventory, GameGridInventory, GameSlotInventory, GameGridInventory) CreateMachineInventoryWindow(bool isDraggable = true, bool isCentered = true, int minWidth = 5)
        {
            PixelWindow window = new PixelWindow(isDraggable, "Auto Tailor", WindowStyle.Machinery);
            GridPixelElement mainGrid = new GridPixelElement(5, 2, isCentered);

            GameSlotInventory batterySlot = new GameSlotInventory();
            GameGridInventory moduleGrid = new GameGridInventory(MachineHelper.DEFAULT_MODULE_BAY_CONFIG, MachineHelper.DEFAULT_MODULE_BAY_WIDTH);
            GameGridInventory inputGrid = new GameGridInventory(3, 4);
            GameSlotInventory chipSlot = new GameSlotInventory();
            GameGridInventory outputGrid = new GameGridInventory(4, 5);

            TagElement batteryLabel = new TagElement().SetText("Battery");
            TagElement moduleLabel = new TagElement().SetText("Modules");
            TagElement inputLabel = new TagElement().SetText("Fabric");
            TagElement chipLabel = new TagElement().SetText("Chip");
            TagElement outputLabel = new TagElement().SetText("Output");

            mainGrid.Attach(batteryLabel, 0, 0, minimumHeight: 20, minimumWidth: 20);
            mainGrid.Attach(moduleLabel, 1, 0, minimumHeight: 20, minimumWidth: 20);
            mainGrid.Attach(inputLabel, 2, 0, minimumHeight: 20, minimumWidth: minWidth);
            mainGrid.Attach(chipLabel, 3, 0, minimumHeight: 20, minimumWidth: minWidth);
            mainGrid.Attach(outputLabel, 4, 0, minimumHeight: 20, minimumWidth: 5);

            mainGrid.Attach(batterySlot, 0, 1, minimumHeight: 50, minimumWidth: 20);
            mainGrid.Attach(moduleGrid, 1, 1, minimumHeight: 50, minimumWidth: 116);
            mainGrid.Attach(inputGrid, 2, 1, minimumHeight: 50, minimumWidth: 50);
            mainGrid.Attach(chipSlot, 3, 1, minimumHeight: 50, minimumWidth: 20);
            mainGrid.Attach(outputGrid, 4, 1, minimumHeight: 100, minimumWidth: 100);

            window.Attach(mainGrid);

            return (window, batterySlot, moduleGrid, inputGrid, chipSlot, outputGrid);
        }
    }
}
