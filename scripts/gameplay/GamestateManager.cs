using System;
using System.Collections.Generic;
using System.IO;
using MelonLoader;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ApGlyphs {
    public static class GamestateManager {
        static GamestateManager() {
            itemCache = NetworkClient.itemCache;
            LoadGamestateFromFile();
            if (!stateLoaded || itemCache == null) return;
            foreach (string flag in flags) {
                if (flag.StartsWith("purchased item ")) {
                    string[] split = flag.Split(' ');
                    purchasedItemIds.Add(int.Parse(split[2]));
                }
            }
        }

        public static bool BuyItem(ApShopItem item) {
            if (!InventoryManager.items.ContainsKey("Smile Token") || InventoryManager.items["Smile Token"] - spentTokens < item.price)
                return false;
            SaveFlag($"purchased item {item.shopId}");
            spentTokens += item.price;
            purchasedItemIds.Add(item.shopId);
            ShopCounter.UpdateCounters();
            return true;
        }

        public static void InitTokens() {
            if (itemCache == null || !itemCache.itemsReady) return;
            spentTokens = 0;
            foreach (int itemId in purchasedItemIds) {
                if (itemCache.checkedLocations.Contains(itemId + 59)) {
                    switch (itemId) {
                        case 1:
                            spentTokens += Convert.ToInt32((NetworkClient.slotData["shop_prices"] as JArray)[itemId - 1]);
                            break;
                        case 2:
                            spentTokens += Convert.ToInt32((NetworkClient.slotData["shop_prices"] as JArray)[itemId - 1]);
                            break;
                        case 3:
                            spentTokens += Convert.ToInt32((NetworkClient.slotData["shop_prices"] as JArray)[itemId - 1]);
                            break;
                        case 4:
                            spentTokens += Convert.ToInt32((NetworkClient.slotData["shop_prices"] as JArray)[itemId - 1]);
                            break;
                    }
                }
            }
        }

        private static void FetchGoal() {
            try {
                switch ((int)NetworkClient.options["goal"]) {
                    case (int)Goal.FalseEnding: goal = Goal.FalseEnding; break;
                    case (int)Goal.GoodEnding: goal = Goal.GoodEnding; break;
                    case (int)Goal.TrueEnding: goal = Goal.TrueEnding; break;
                    case (int)Goal.AllStarEndings: goal = Goal.AllStarEndings; break;
                    case (int)Goal.Epilogue: goal = Goal.Epilogue; break;
                    case (int)Goal.AllEndings: goal = Goal.AllEndings; break;
                    default:
                        MelonLogger.Error("Failed to parse " + NetworkClient.options["goal"]);
                        break;
                }
            } catch (Exception ex) {
                MelonLogger.Error("Failed to get Goal: " + ex.Message);
            }
        }

        public static bool LoadGamestateFromFile() {
            string statePath = GetStatePath();

            try {
                if (!File.Exists(statePath)) {
                    MelonLogger.Warning("Found no Gamestate.json. Creating new.");
                    SaveStateToFile();
                }

                string json = File.Exists(statePath) ? File.ReadAllText(statePath) : "[]";
                List<string> loadedFlags = JsonConvert.DeserializeObject<List<string>>(json) ?? new List<string>();
                flags = loadedFlags;
                MelonLogger.Msg($"Loaded {flags.Count} flags from Gamestate.json");
                stateLoaded = true;
                return true;
            } catch (Exception e) {
                MelonLogger.Error($"Failed to load flags from Gamestate.json: {e}");
                stateLoaded = true;
                return false;
            }
        }

        public static bool SaveStateToFile() {
            string statePath = GetStatePath();
            try {
                string json = JsonConvert.SerializeObject(
                    flags,
                    Formatting.Indented
                );
                File.WriteAllText(statePath, json);
                MelonLogger.Msg("Saved flags to Gamestate.json");
                return true;
            } catch (Exception e) {
                MelonLogger.Error($"Failed to save gamestate: {e}");
                return false;
            }
        }

        public static void SaveFlag(string flag) {
            if (flags.Contains(flag)) return;
            flags.Add(flag);
            CheckForGameCompletion();
            SaveStateToFile();
        }

        public static void CheckForGameCompletion() {
            if (goal == Goal.None) FetchGoal();
            if (goal == Goal.None) return;
            switch (goal) {
                case Goal.FalseEnding:
                    if (flags.Contains("FalseEnding"))
                        NetworkClient.ClearGoal();
                    break;
                case Goal.GoodEnding:
                    if (flags.Contains("GoodEnding"))
                        NetworkClient.ClearGoal();
                    break;
                case Goal.TrueEnding:
                    if (flags.Contains("TrueEnding"))
                        NetworkClient.ClearGoal();
                    break;
                case Goal.AllStarEndings:
                    if (flags.Contains("SmilemaskEnding") && flags.Contains("PerfectClarity") && flags.Contains("OmnipotenceEnding"))
                        NetworkClient.ClearGoal();
                    break;
                case Goal.Epilogue:
                    if (flags.Contains("EpilogueEnding"))
                        NetworkClient.ClearGoal();
                    break;
                case Goal.AllEndings:
                    if (flags.Contains("FalseEnding") && flags.Contains("GoodEnding") && flags.Contains("TrueEnding") && flags.Contains("SmilemaskEnding") && flags.Contains("PerfectClarity") && flags.Contains("OmnipotenceEnding") && flags.Contains("EpilogueEnding"))
                        NetworkClient.ClearGoal();
                    break;
            }
        }

        private static string GetStatePath() {
            string userDataDir = Path.Combine(Environment.CurrentDirectory, "UserData");
            if (!Directory.Exists(userDataDir))
                Directory.CreateDirectory(userDataDir);
            string statePath = Path.Combine(userDataDir, "Gamestate.json");
            return statePath;
        }

        private static List<string> flags = new List<string>();
        public static bool stateLoaded = false;
        private static Goal goal = Goal.None;
        private static List<int> purchasedItemIds = new List<int>();
        public static int spentTokens = -1;
        private static ItemCache itemCache;
        private enum Goal : int {
            None = -1,
            FalseEnding = 0,
            GoodEnding = 1,
            TrueEnding = 2,
            AllStarEndings = 3,
            Epilogue = 4,
            AllEndings = 5,
        }
    }
}