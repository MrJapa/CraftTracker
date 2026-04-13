using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace CraftTracker
{
    [BepInPlugin(ModGuid, ModName, ModVersion)]
    public class CraftTrackerPlugin : BaseUnityPlugin
    {
        public const string ModGuid = "com.yourname.graveyardkeeper.crafttracker";
        public const string ModName = "Craft Tracker";
        public const string ModVersion = "0.1.0";

        internal static CraftTrackerPlugin Instance = null!;
        internal static ManualLogSource Log = null!;

        private Harmony? _harmony;
        private Rect _windowRect = new Rect(20, 20, 340, 220);
        private bool _showWindow = true;

        private readonly List<TrackedRecipe> _trackedRecipes = new();
        private string SaveFilePath => Path.Combine(Paths.ConfigPath, "CraftTracker.tracked.json");

        private Vector2 _scrollPos;

        private void Awake()
        {
            Instance = this;
            Log = Logger;

            try
            {
                _harmony = new Harmony(ModGuid);
                _harmony.PatchAll();

                LoadTrackedRecipes();

                Log.LogInfo($"{ModName} {ModVersion} loaded.");
            }
            catch (Exception ex)
            {
                Log.LogError($"Failed to load {ModName}: {ex}");
            }
        }

        private void OnDestroy()
        {
            try
            {
                SaveTrackedRecipes();
                _harmony?.UnpatchSelf();
            }
            catch (Exception ex)
            {
                Log.LogError($"Error during unload: {ex}");
            }
        }

        private void Update()
        {
            // F8 toggles the window
            if (Input.GetKeyDown(KeyCode.F8))
            {
                _showWindow = !_showWindow;
            }

            // F9 adds a fake test recipe so we can confirm the UI works
            if (Input.GetKeyDown(KeyCode.F9))
            {
                AddTestRecipe();
            }
        }

        private void OnGUI()
        {
            if (!_showWindow)
                return;

            _windowRect = GUI.Window(
                24681357,
                _windowRect,
                DrawWindowContents,
                "Craft Tracker"
            );
        }

        private void DrawWindowContents(int windowId)
        {
            GUILayout.BeginVertical();

            GUILayout.Label("F8 = Show/Hide");
            GUILayout.Label("F9 = Add test recipe");

            GUILayout.Space(6);

            if (_trackedRecipes.Count == 0)
            {
                GUILayout.Label("No tracked recipes yet.");
                GUILayout.Label("Press F9 to add a test entry.");
            }
            else
            {
                _scrollPos = GUILayout.BeginScrollView(_scrollPos, GUILayout.Height(150));

                for (int i = 0; i < _trackedRecipes.Count; i++)
                {
                    var recipe = _trackedRecipes[i];

                    GUILayout.BeginVertical("box");
                    GUILayout.BeginHorizontal();

                    GUILayout.Label($"{recipe.ContextName} - {recipe.RecipeName}", GUILayout.ExpandWidth(true));

                    if (GUILayout.Button("X", GUILayout.Width(28)))
                    {
                        _trackedRecipes.RemoveAt(i);
                        SaveTrackedRecipes();
                        GUILayout.EndHorizontal();
                        GUILayout.EndVertical();
                        break;
                    }

                    GUILayout.EndHorizontal();

                    foreach (var ingredient in recipe.Ingredients)
                    {
                        GUILayout.Label($"• {ingredient.ItemName}: {ingredient.Owned}/{ingredient.Required}");
                    }

                    GUILayout.EndVertical();
                }

                GUILayout.EndScrollView();
            }

            if (GUILayout.Button("Clear All"))
            {
                _trackedRecipes.Clear();
                SaveTrackedRecipes();
            }

            GUILayout.EndVertical();

            GUI.DragWindow(new Rect(0, 0, 10000, 20));
        }

        private void AddTestRecipe()
        {
            var recipe = new TrackedRecipe
            {
                ContextName = "Old Graveyard",
                RecipeName = "Flowerbed",
                Ingredients = new List<TrackedIngredient>
                {
                    new TrackedIngredient { ItemName = "Flitch", Required = 4, Owned = 1 },
                    new TrackedIngredient { ItemName = "Nails", Required = 4, Owned = 12 },
                    new TrackedIngredient { ItemName = "Simple Iron Parts", Required = 2, Owned = 0 }
                }
            };

            _trackedRecipes.Add(recipe);
            SaveTrackedRecipes();

            Log.LogInfo("Added test recipe.");
        }

        internal void AddTrackedRecipe(TrackedRecipe recipe)
        {
            _trackedRecipes.Add(recipe);
            SaveTrackedRecipes();
            Log.LogInfo($"Tracked recipe added: {recipe.RecipeName}");
        }

        private void SaveTrackedRecipes()
        {
            try
            {
                var wrapper = new TrackedRecipeList { Recipes = _trackedRecipes };
                var json = JsonUtility.ToJson(wrapper, true);
                File.WriteAllText(SaveFilePath, json);
            }
            catch (Exception ex)
            {
                Log.LogError($"Failed to save tracked recipes: {ex}");
            }
        }

        private void LoadTrackedRecipes()
        {
            try
            {
                if (!File.Exists(SaveFilePath))
                    return;

                var json = File.ReadAllText(SaveFilePath);
                var wrapper = JsonUtility.FromJson<TrackedRecipeList>(json);

                _trackedRecipes.Clear();
                if (wrapper?.Recipes != null)
                    _trackedRecipes.AddRange(wrapper.Recipes);

                Log.LogInfo($"Loaded {_trackedRecipes.Count} tracked recipes.");
            }
            catch (Exception ex)
            {
                Log.LogError($"Failed to load tracked recipes: {ex}");
            }
        }
    }

    [Serializable]
    public class TrackedRecipeList
    {
        public List<TrackedRecipe> Recipes = new();
    }

    [Serializable]
    public class TrackedRecipe
    {
        public string ContextName = "";
        public string RecipeName = "";
        public List<TrackedIngredient> Ingredients = new();
    }

    [Serializable]
    public class TrackedIngredient
    {
        public string ItemName = "";
        public int Required;
        public int Owned;
    }

    // Placeholder Harmony patch class.
    // We will add real Graveyard Keeper hook points in the next step.
    [HarmonyPatch]
    public static class PlaceholderPatches
    {
    }
}