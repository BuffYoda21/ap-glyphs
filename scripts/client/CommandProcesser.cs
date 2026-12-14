using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace ApGlyphs {
    public static class CommandProcesser {
        public static string ParseMessage(string msg) {
            if (string.IsNullOrWhiteSpace(msg) || msg[0] != '!') return msg;
            string[] parts = msg.ToLower().Split(' ');
            switch (parts[0]) {
                case "!help_client":
                    Console.Log("!help_client");
                    Console.Log("    displays helpful commands specific to this client");
                    Console.Log("!clear");
                    Console.Log("    clears this window");
                    Console.Log("!info <option_name>");
                    Console.Log("    displays what a given generation option is set to");
                    Console.Log("!bundle <id>");
                    Console.Log("    displays the id of all the button shards contained in a bundle");


                    return null;
                case "!hint":
                    // if the player is hinting for a button shard, check if it is in a bundle and if so, hint for the bundle instead
                    if (parts.Length < 2 || !msg[6..].Trim().StartsWith("Button Shard".ToLower()) ||
                        NetworkClient.session.RoomState.HintPoints < NetworkClient.session.RoomState.HintCost)
                        return msg;

                    int id;
                    try {
                        id = int.Parse(parts[^1]);
                    } catch {
                        return msg;
                    }

                    foreach (KeyValuePair<string, List<int>> kv in ButtonManager.bundleContents) {
                        if (kv.Value.Contains(id)) {
                            Console.Log($"Button Shard {id} can be found in {kv.Key}. Hinting for {kv.Key}.");
                            return $"!hint {kv.Key}";
                        }
                    }
                    return msg;

                case "!clear":
                    Console.Clear();
                    return null;

                case "!info":
                    if (parts.Length < 2) {
                        Console.Log($"{NetworkClient.ConnectionInfo.SlotName}: {msg}");
                        Console.Log("Usage: !info <option name>");
                        return null;
                    }
                    string option = string.Join("_", parts[1..]);
                    string selection;
                    if (CHOICE_OPTIONS.Contains(option)) {
                        if (NetworkClient.slotData.TryGetValue("option_names", out object rawNames) && NetworkClient.options.TryGetValue(option, out object rawSelection)) {
                            JToken namesToken = rawNames is JToken token ? token : JToken.FromObject(rawNames);

                            int selectedIndex = Convert.ToInt32(rawSelection);
                            JToken optionNames = namesToken[option];

                            if (optionNames is JArray namesArray && selectedIndex >= 0 && selectedIndex < namesArray.Count)
                                selection = namesArray[selectedIndex].Value<string>();
                            else
                                selection = "<invalid selection>";
                        } else {
                            selection = "<unknown>";
                        }
                    } else {
                        selection = NetworkClient.options.TryGetValue(option, out object value) ? value.ToString() : "Not Found";
                    }
                    Console.Log($"{option}: {selection}");
                    return null;

                case "!bundle":
                    try {
                        string bundleNumber = parts[1];
                        bool hinted = false;
                        NetworkClient.UpdateHints();
                        foreach (var hint in NetworkClient.hints) {
                            if (hint.ReceivingPlayer == NetworkClient.ConnectionInfo.SlotId &&
                                NetworkClient.session.Items.GetItemName(hint.ItemId, "GLYPHS") == "Shard Bundle " + bundleNumber) {
                                hinted = true;
                                break;
                            }
                        }
                        if (!hinted && (!InventoryManager.items.TryGetValue("Shard Bundle " + bundleNumber, out int count) || count < 1)) {
                            Console.Log("You have not found that bundle yet");
                            return null;
                        }
                        if (ButtonManager.bundleContents.TryGetValue("Shard Bundle " + bundleNumber, out List<int> contents)) {
                            contents.Sort();
                            Console.Log(string.Join(", ", contents));
                        } else {
                            Console.Log("Bundle " + bundleNumber + " does not exist");
                        }
                    } catch (Exception) {
                        Console.Log($"{NetworkClient.ConnectionInfo.SlotName}: {msg}");
                        Console.Log("Usage: !bundle <bundle#>");
                    }
                    return null;
            }

            return msg;
        }

        private static readonly string[] CHOICE_OPTIONS = { "goal", "wraith_requirements" };
    }
}