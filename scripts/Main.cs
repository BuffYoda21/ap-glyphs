using MelonLoader;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using HarmonyLib;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[assembly: MelonInfo(typeof(ApGlyphs.Main), "ApGlyphs", "2.0.0", "BuffYoda21")]
[assembly: MelonGame("Vortex Bros.", "GLYPHS")]
[assembly: MelonOptionalDependencies("Archipelago.MultiClient.Net", "StbImageSharp")]

namespace ApGlyphs {
    [HarmonyPatch]
    public class Main : MelonMod {
        public override void OnInitializeMelon() {
            if (isInitialized) return;

            EmbeddedAssemblyLoader.Initialize();

            // class injection here
            ClassInjector.RegisterTypeInIl2Cpp<ApButton>();
            ClassInjector.RegisterTypeInIl2Cpp<ApMapPin>();
            ClassInjector.RegisterTypeInIl2Cpp<ApShopItem>();
            ClassInjector.RegisterTypeInIl2Cpp<ApSmileMask>();
            ClassInjector.RegisterTypeInIl2Cpp<ArchipelagoItem>();
            ClassInjector.RegisterTypeInIl2Cpp<BetweenListener>();
            ClassInjector.RegisterTypeInIl2Cpp<BombHatPickupReplacer>();
            ClassInjector.RegisterTypeInIl2Cpp<BuildTextPlus>();
            ClassInjector.RegisterTypeInIl2Cpp<GlyphCharacterPlus>();
            ClassInjector.RegisterTypeInIl2Cpp<HatRoomManager>();
            ClassInjector.RegisterTypeInIl2Cpp<MainThreadDispatcher>();
            ClassInjector.RegisterTypeInIl2Cpp<NetworkClient.ConnectionIndicator>();
            ClassInjector.RegisterTypeInIl2Cpp<NotificationManager.Notification>();
            ClassInjector.RegisterTypeInIl2Cpp<ReplaceOnEnable>();
            ClassInjector.RegisterTypeInIl2Cpp<ReplaceOnDestroy>();
            ClassInjector.RegisterTypeInIl2Cpp<SeedCounter>();
            ClassInjector.RegisterTypeInIl2Cpp<ShopPurchaseTrigger>();

            NotificationManager.Init();

            isInitialized = true;
        }

        public override void OnUpdate() {
            NetworkClient.Update();
            Console.Update();
        }

        [HarmonyPatch(typeof(SceneManager), "Internal_SceneLoaded")]
        [HarmonyPostfix]
        public static void OnSceneLoaded() {
            if (!isFirstLoad) return;
            isFirstLoad = false;

            // create required class instances
            GameObject manager = SceneSearcher.Find("Manager intro")?.gameObject;
            betweenListener = manager?.AddComponent<BetweenListener>();
            NetworkClient.itemCache.dispatcher = manager?.AddComponent<MainThreadDispatcher>();

            GameObject canvasObj = new GameObject("AP Canvas");
            Object.DontDestroyOnLoad(canvasObj);
            APCanvas = canvasObj.AddComponent<Canvas>();
            APCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            APCanvas.sortingOrder = 9999;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            Console.Init();
        }

        public static BetweenListener betweenListener;
        private bool isInitialized = false;
        private static bool isFirstLoad = true;
        public static Canvas APCanvas;
    }
}