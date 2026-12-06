using System.Collections.Generic;
using System.Text;
using Archipelago.MultiClient.Net.Enums;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace ApGlyphs {
    public class ApShopItem : ArchipelagoItem {
        public new void Start() {
            Destroy(GetComponent<SpriteRenderer>()); // for base Ap Item class to handle sprites properly
            base.Start();
            vanillaItem = GetComponent<ShopItem>();
            displayObj = transform.Find("nametext")?.gameObject;
            BuildText oldBt;
            if (displayObj) {
                displayText = displayObj.AddComponent<BuildTextPlus>();
                oldBt = displayObj.GetComponent<BuildText>();
                displayText.CopyFrom(oldBt);
                // Destroy(oldBt); // Can't destroy the old BuildText since ShopItem started referencing it sometime post 1.7.0 and this game has absolutely no error handling
                oldBt.text = ""; // We can however keep the old BuiltText alive and set it to an empty string so that it doesn't mess with anything
                displayText.SetText("");
            }
            reactParent = SceneSearcher.Find("World/Smile Shop/reacttext")?.gameObject;
            if (!reactParent) return;
            for (int i = 0; i < reactParent.transform.childCount; i++) {
                Transform child = reactParent.transform.GetChild(i);
                otherReactions.Add(child.gameObject);
            }
            oldBt = Instantiate(reactParent.transform.Find("reaction (9)")?.gameObject, reactParent.transform)?.GetComponent<BuildText>();
            apItemReaction = oldBt.gameObject.AddComponent<BuildTextPlus>();
            apItemReaction.CopyFrom(oldBt);
            Destroy(oldBt);
            for (int i = apItemReaction.transform.childCount - 1; i >= 0; i--)
                Destroy(apItemReaction.transform.GetChild(i).gameObject);
            if (apItemReaction) {
                apItemReaction.SetText("");
                apItemReaction.alignment = BuildTextPlus.Alignment.Right;
                apItemReaction.x = 0f;
                apItemReaction.y = 0f;
            }
        }

        public new void Update() {
            base.Update();
            if (!vanillaItem) return;
            if (vanillaItem.startpos != transform.position) {
                if (!apItemReaction.gameObject.activeSelf) apItemReaction.gameObject.SetActive(true);
                foreach (GameObject otherReaction in otherReactions) {
                    if (otherReaction.activeSelf) otherReaction.SetActive(false);
                }
                if (displayObj) displayObj.SetActive(true);
                itemHeld = true;
            } else {
                if (apItemReaction.gameObject.activeSelf) apItemReaction.gameObject.SetActive(false);
                if (displayObj) displayObj.SetActive(false);
                itemHeld = false;
            }
            if (itemInfo == null) return;
            if (string.IsNullOrEmpty(displayText.GetFullText())) {
                if (itemInfo.Player.Slot == NetworkClient.ConnectionInfo.SlotId)
                    displayText.SetText((itemInfo.ItemName, NetworkClient.GetItemColor(this)));
                else
                    displayText.SetText((itemInfo.Player.Name + "'s ", Color.white), (itemInfo.ItemName, NetworkClient.GetItemColor(this)));
            }
            if (!string.IsNullOrEmpty(apItemReaction.GetFullText())) return;
            List<string> possibleReactions = new List<string>();
            if (itemInfo.Player.Slot == NetworkClient.ConnectionInfo.SlotId) {
                //reactions for vanilla items
                if (itemInfo.ItemName.StartsWith("Button Shard") || itemInfo.ItemName.StartsWith("Shard Bundle")) {
                    possibleReactions.Add("i love cut content!");
                } else {
                    switch (itemInfo.ItemName) {
                        case "Progressive Sword":
                            possibleReactions.Add("it's dangerous to go alone take this");
                            break;
                        case "Progressive Dash Orb":
                            possibleReactions.Add("ok so now we are playing celeste huh");
                            break;
                        case "Map":
                            possibleReactions.Add("if you are seeing this something has gone horribly wrong");
                            break;
                        case "Grapple":
                            possibleReactions.Add("i promise i didn't kidnap him!");
                            break;
                        case "Progressive Parry":
                            possibleReactions.Add("every good game has a parry mechanic right?");
                            break;
                        case "Shroud":
                            possibleReactions.Add("sourced from your local illager raid farm");
                            break;
                        case "Progressive Essence of George":
                            possibleReactions.Add("how did i get this? idk");
                            possibleReactions.Add("no chickens were harmed in the making of this");
                            break;
                        case "Silver Shard":
                            possibleReactions.Add("knowledge is power");
                            break;
                        case "Gold Shard":
                            possibleReactions.Add("knowledge but yellow");
                            break;
                        case "Smile Token":
                            possibleReactions.Add("it's not a scam i swear!");
                            break;
                        case "Rune Cube":
                            possibleReactions.Add("you spin me right round baby");
                            break;
                        case "Void Gate Shard":
                            possibleReactions.Add("john sent this");
                            possibleReactions.Add("so what is the lore significance of this anyway?");
                            break;
                        case "Glyphstone":
                            possibleReactions.Add("use its power wisely");
                            break;
                        case "Seeds":
                            possibleReactions.Add("# george certified");
                            break;
                        case "Pink Bow":
                            possibleReactions.Add("pretty pink");
                            break;
                        case "Propeller Hat":
                            possibleReactions.Add("that will not let you fly");
                            break;
                        case "Traffic Cone":
                            possibleReactions.Add("why do you want that?");
                            break;
                        case "John Hat":
                            possibleReactions.Add("mini john mini john");
                            break;
                        case "Top Hat":
                            possibleReactions.Add("it will look great on you");
                            break;
                        case "Fez":
                            possibleReactions.Add("i like fez");
                            break;
                        case "Party Hat":
                            possibleReactions.Add("just make sure to clean up after yourself");
                            break;
                        case "Crown":
                            possibleReactions.Add("oooh fancy");
                            break;
                        case "Bomb Hat":
                            possibleReactions.Add("just don't wear it in here");
                            break;
                        case "Progressive Chicken Hat":
                            possibleReactions.Add("hi george");
                            break;
                        case "HP Refill":
                            possibleReactions.Add("worth it");
                            break;
                    }
                }
            } else {
                if (itemInfo.ItemGame == "GLYPHS") {
                    // special reactions if ap item is from another glyphs world
                    possibleReactions.Add("an item from another timeline?");
                    possibleReactions.Add("seems oddly familiar");
                    possibleReactions.Add("i think i recognize that one!");
                    if (itemInfo.ItemName == "Smile Token") possibleReactions.Add("pay it forward");
                } else {
                    // feztale knighteste dread reference
                    if (new List<string> { "fez", "undertale", "hollow knight", "celeste", "metroid dread" }.Contains(itemInfo.ItemGame.ToLower())) {
                        possibleReactions.Add("i love feztale knighteste dread");
                    }
                    // special reactions if ap item is not from another glyphs world
                    possibleReactions.Add($"what's a {itemInfo.ItemName}?");
                    possibleReactions.Add($"never heard of {itemInfo.ItemGame}");
                    possibleReactions.Add($"how did that get here?");
                }
                // reactions for ap items
                possibleReactions.Add($"who's {itemInfo.Player.Name}?");
                possibleReactions.Add("what is that?");
                possibleReactions.Add("an item from another world? strange...");
                possibleReactions.Add("how do you even plan on getting it to them?");
                possibleReactions.Add("i love archipelago");
                if (itemInfo.Flags.HasFlag(ItemFlags.Advancement)) {
                    // special reactions for advancement ap items
                    possibleReactions.Add("that seems important");
                    possibleReactions.Add($"{itemInfo.Player.Name} will surely want that");
                }
                if (itemInfo.Flags.HasFlag(ItemFlags.Trap)) {
                    // special reactions for trap ap items
                    possibleReactions.Add("trolling again?");
                }
            }
            if (itemInfo.Flags.HasFlag(ItemFlags.Trap)) {
                possibleReactions.Add("i wouldn't do that if i were you");
            }
            apItemReaction.SetText((possibleReactions[Random.Range(0, possibleReactions.Count)], Color.black));
            //apItemReaction.text = NormalizeText(apItemReaction.text);
            MelonLogger.Msg($"[{itemInfo.ItemName}] Reaction: {apItemReaction.GetFullText()}");
            apItemReaction.transform.localPosition = new Vector3(10f, apItemReaction.transform.localPosition.y, apItemReaction.transform.localPosition.z);
            apItemReaction.placed = false;
        }

        public new void OnTriggerEnter2D(Collider2D other) { }
        public new void OnDestroy() => apItemReaction.gameObject.SetActive(false);

        public void Purchase() {
            if (!vanillaItem) return;
            //MelonLogger.Msg($"Attempting to purchase {shopId} for {price} tokens. Have {inventory.items["Smile Token"] - gamestate.spentTokens} tokens.");
            if (InventoryManager.items.ContainsKey("Smile Token") && InventoryManager.items["Smile Token"] - GamestateManager.spentTokens >= price) {
                GamestateManager.SaveFlag($"purchased item {shopId}");
                GamestateManager.spentTokens += price;
                GamestateManager.UpdateTokens();
                ShopCounter.UpdateCounters();
                base.Collect();
                Destroy(gameObject);
            }
        }

        // normalizes text to prevent errors with vanilla BuildText
        // shouldn't be needed with the new BuildTextPlus
        private string NormalizeText(string origText) {
            if (origText == null) return null;
            StringBuilder sb = new StringBuilder(origText.Length);
            foreach (char c in origText.ToLowerInvariant()) {
                if (c == '_') sb.Append(' ');
                else if (c == '?') sb.Append(')'); // for whatever reason, BuildText recognizes ) as a question mark and doesn't like ?s
                else if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)) sb.Append(c);
            }
            return sb.ToString();
        }

        public bool itemHeld = false;
        public int price = 2;
        public int shopId = -1;
        private ShopItem vanillaItem;
        private GameObject displayObj;
        private BuildTextPlus displayText;
        private GameObject reactParent;
        private BuildTextPlus apItemReaction;
        private List<GameObject> otherReactions = new List<GameObject>();
    }
}