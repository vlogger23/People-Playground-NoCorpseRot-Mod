// ============================================================================
//  No Corpse Rot (People Playground Mod) - v1.1
//  Author: Alt
//  Repository: https://github.com/vlogger23/People-Playground-NoCorpseRot-Mod
//  Copyright (c) 2026 Alt. All Rights Reserved.
//  Do NOT re-upload, redistribute, or claim as your own without permission.
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Mod
{
    public class Mod
    {
        private const string ToggleItemName = "Corpse Rot Toggle";

        private static bool hooksRegistered;
        private static bool rotEnabled = false; // Always OFF at game start

        private static Sprite spriteRotBlocked; // Green = corpses do NOT rot (default at start)
        private static Sprite spriteRotAllowed; // Red = corpses DO rot
        private static SpawnableAsset toggleAsset;

        private static readonly Dictionary<int, bool> originalShouldRot = new Dictionary<int, bool>();

        public static bool RotEnabled
        {
            get { return rotEnabled; }
        }

        public static void Main()
        {
            if (!hooksRegistered)
            {
                hooksRegistered = true;
                ModAPI.OnItemSpawned += OnItemSpawned;
                ModAPI.OnDeath += OnDeath;
                SceneManager.sceneLoaded += OnSceneLoaded;
            }

            RegisterToggleItem();
            ApplyRotStateToAllExisting();
        }

        public static void ToggleRot()
        {
            SetRotEnabled(!rotEnabled);
        }

        public static void SetRotEnabled(bool enabled)
        {
            rotEnabled = enabled;
            ApplyRotStateToAllExisting();
            UpdateToggleIcon();

            if (rotEnabled)
            {
                ModAPI.Notify("No Corpse Rot: OFF (corpses will decay)");
            }
            else
            {
                ModAPI.Notify("No Corpse Rot: ON (corpses preserved)");
            }
        }

        private static void RegisterToggleItem()
        {
            SpawnableAsset baseItem = ModAPI.FindSpawnable("Brick");
            if (baseItem == null)
            {
                baseItem = ModAPI.FindSpawnable("Steel Cube");
            }
            if (baseItem == null)
            {
                Debug.LogWarning("[No Corpse Rot] Could not find base item to register toggle.");
                return;
            }

            Category entitiesCategory = ModAPI.FindCategory("Entities");
            if (entitiesCategory == null) entitiesCategory = ModAPI.FindCategory("Living");
            if (entitiesCategory == null) entitiesCategory = baseItem.Category;

            spriteRotBlocked = ModAPI.LoadSprite("rot_toggle_on.png", 1f, true);
            spriteRotAllowed = ModAPI.LoadSprite("rot_toggle_off.png", 1f, true);

            ModAPI.Register(new SpawnableModification
            {
                OriginalItem = baseItem,
                NameOverride = ToggleItemName,
                DescriptionOverride = "Spawn to toggle corpse rotting (starts protected at launch). Green = no rot, Red = corpses rot.",
                NameToOrderByOverride = "!!!_000_Corpse_Rot_Toggle",
                CategoryOverride = entitiesCategory,
                ThumbnailOverride = spriteRotBlocked,
                AfterSpawn = instance =>
                {
                    if (instance != null)
                    {
                        instance.SetActive(false);
                        UnityEngine.Object.Destroy(instance);
                    }

                    ToggleRot();
                }
            });

            Debug.Log("[No Corpse Rot] Registered '" + ToggleItemName + "' in category: " + (entitiesCategory != null ? entitiesCategory.name : "null"));
        }

        private static void UpdateToggleIcon()
        {
            Sprite target = rotEnabled ? spriteRotAllowed : spriteRotBlocked;
            if (target == null)
            {
                return;
            }

            if (toggleAsset == null)
            {
                toggleAsset = ModAPI.FindSpawnable(ToggleItemName);
            }

            if (toggleAsset == null)
            {
                return;
            }

            toggleAsset.ViewSprite = target;

            CatalogBehaviour catalog = CatalogBehaviour.Main;
            if (catalog == null || catalog.ItemContainer == null)
            {
                return;
            }

            ItemButtonBehaviour[] buttons = catalog.ItemContainer.GetComponentsInChildren<ItemButtonBehaviour>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                ItemButtonBehaviour btn = buttons[i];
                if (btn == null || btn.Item != toggleAsset)
                {
                    continue;
                }

                Image[] images = btn.GetComponentsInChildren<Image>(true);
                for (int j = 0; j < images.Length; j++)
                {
                    Image img = images[j];
                    if (img != null && (img.sprite == spriteRotBlocked || img.sprite == spriteRotAllowed))
                    {
                        img.sprite = target;
                    }
                }
            }
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single)
            {
                originalShouldRot.Clear();
            }

            ApplyRotStateToAllExisting();
            UpdateToggleIcon();
        }

        private static void OnItemSpawned(object sender, UserSpawnEventArgs args)
        {
            if (args == null || args.Instance == null)
            {
                return;
            }

            ApplyRotStateToHierarchy(args.Instance);
        }

        private static void OnDeath(object sender, PersonBehaviour person)
        {
            if (person == null || person.Limbs == null)
            {
                return;
            }

            for (int i = 0; i < person.Limbs.Length; i++)
            {
                LimbBehaviour limb = person.Limbs[i];
                if (limb != null && limb.SkinMaterialHandler != null)
                {
                    ApplyRotStateToHandler(limb.SkinMaterialHandler);
                }
            }
        }

        private static void ApplyRotStateToAllExisting()
        {
            SkinMaterialHandler[] handlers = UnityEngine.Object.FindObjectsOfType<SkinMaterialHandler>();
            HashSet<int> aliveIds = new HashSet<int>();

            for (int i = 0; i < handlers.Length; i++)
            {
                SkinMaterialHandler handler = handlers[i];
                if (handler == null)
                {
                    continue;
                }

                aliveIds.Add(handler.GetInstanceID());
                ApplyRotStateToHandler(handler);
            }

            // Prune destroyed handler IDs to prevent dictionary growth in long sessions
            if (originalShouldRot.Count > aliveIds.Count)
            {
                List<int> staleIds = new List<int>();
                foreach (int id in originalShouldRot.Keys)
                {
                    if (!aliveIds.Contains(id))
                    {
                        staleIds.Add(id);
                    }
                }

                for (int i = 0; i < staleIds.Count; i++)
                {
                    originalShouldRot.Remove(staleIds[i]);
                }
            }
        }

        private static void ApplyRotStateToHierarchy(GameObject root)
        {
            SkinMaterialHandler[] handlers = root.GetComponentsInChildren<SkinMaterialHandler>(true);
            for (int i = 0; i < handlers.Length; i++)
            {
                ApplyRotStateToHandler(handlers[i]);
            }
        }

        private static void ApplyRotStateToHandler(SkinMaterialHandler handler)
        {
            if (handler == null)
            {
                return;
            }

            int id = handler.GetInstanceID();
            if (!originalShouldRot.ContainsKey(id))
            {
                originalShouldRot[id] = handler.ShouldRot;
            }

            if (rotEnabled)
            {
                handler.ShouldRot = originalShouldRot[id];
            }
            else
            {
                handler.ShouldRot = false;
            }
        }
    }
}
