using System.Collections.Generic;
using HarmonyLib;
using MelonLoader;
using TMPro;
using UnityEngine;

[assembly: MelonInfo(typeof(DeadstickUpgradeUnlocker.Mod), "Deadstick Upgrade Unlocker", "2.2.0", "Jon")]
[assembly: MelonGame(null, null)]

namespace DeadstickUpgradeUnlocker
{
    // ------------------------------------------------------------------------------------
    // Settings: one saved on/off switch per unlock (MelonLoader/UserData/MelonPreferences.cfg)
    // ------------------------------------------------------------------------------------
    static class S
    {
        static MelonPreferences_Category cat;
        public static MelonPreferences_Entry<KeyCode> MenuKey;

        public static MelonPreferences_Entry<bool> UpgradeLevels, SwapParts, Paints, Masks,
            Inspections, DuringTutorial, NoDemoEnding, FixThankYouPage, FlightSchool,
            LicenceRatings, FreeFlight, Plushies, NoBoundary;
        public static MelonPreferences_Entry<string> NoGroundNames;

        public static void Init()
        {
            cat = MelonPreferences.CreateCategory("DeadstickUnlocks", "Deadstick Unlocks");
            MenuKey = cat.CreateEntry("MenuKey", KeyCode.F5, "Menu key");
            UpgradeLevels   = cat.CreateEntry("UpgradeLevels", true, "Ignore upgrade level requirements");
            SwapParts       = cat.CreateEntry("SwapParts", true, "Swap Parts (upgrade shop) button");
            Paints          = cat.CreateEntry("Paints", true, "Paid paints");
            Masks           = cat.CreateEntry("Masks", true, "Masks / liveries");
            Inspections     = cat.CreateEntry("Inspections", true, "Service & annual inspections");
            DuringTutorial  = cat.CreateEntry("DuringTutorial", false, "Allow maintenance/customise menus during the tutorial");
            NoDemoEnding    = cat.CreateEntry("NoDemoEnding", true, "No 7-mission demo ending");
            FixThankYouPage = cat.CreateEntry("FixThankYouPage", true, "Fix stuck 'thank you' page at tutorial end");
            FlightSchool    = cat.CreateEntry("FlightSchool", true, "All Flight School lessons, tabs and tests");
            LicenceRatings  = cat.CreateEntry("LicenceRatings", true, "Licence ratings");
            FreeFlight      = cat.CreateEntry("FreeFlight", true, "Free Flight on main menu");
            Plushies        = cat.CreateEntry("Plushies", true, "Plushie pickups");
            NoBoundary      = cat.CreateEntry("NoBoundary", true, "Remove demo world boundary");
            NoGroundNames   = cat.CreateEntry("NoGroundNames", "Sparks|Quick|Darnbrough|Scott|Patel|Yarwood|Meyer|Bennett|Edwin's Scramble|Backside Gully|Walton Slipway|Goodfish Head|Borealis Harbor|First Catch Fishery|Spindrift Salt Co.|Reeky Point|Landfall Docks|Pearl Crossing|Corkscrew Corral|Beaconridge Slough|Headland Grange|Fireweed Plains Farm|Canting Place|Paul's Croft|Moore's Rest|Frostmeadow|Riker's Shaft|Klaus Heavy Industry|Coldforge|Breakleg Mine|Lakeland Survey|Foolscap Ice Co.|Strayford|Pumpernickel Bay|East Omen|Herald Acres|Wetwoods|Open Skies Campground|Weary Pilgrim Resort|Bridgehead|Camp Crookback|Seafoam Hills|Eren Camp|Bourbon Ditch|Frostbite Cabin|Boyle's Den|Five Point Bunker|Gardner's Retreat|Highcliff Cabin|Coppen Field Station|Horizon Point|Foolscap Monitoring Station|Project Tempest|Drymouth Flats|Keystone Location 4|Monument",
                "Places with no terrain in the demo (updated automatically in game)");
        }

        public static void Save() => MelonPreferences.Save();

        public static bool IntroActive
        {
            get { var gc = GameController.Get(); return gc != null && gc.IsIntroActive(); }
        }
    }

    public class Mod : MelonMod
    {
        bool open;
        bool confirmEndTutorial;
        Rect win = new Rect(60, 60, 430, 0);
        CursorLockMode prevLock;
        bool prevVisible;

        public override void OnInitializeMelon()
        {
            S.Init();
            LoggerInstance.Msg($"Loaded. Press {S.MenuKey.Value} for the unlock menu.");
        }

        public override void OnUpdate()
        {
            if (Input.GetKeyDown(S.MenuKey.Value))
            {
                open = !open;
                confirmEndTutorial = false;
                if (open) { prevLock = Cursor.lockState; prevVisible = Cursor.visible; }
                else { Cursor.lockState = prevLock; Cursor.visible = prevVisible; }
            }
            if (open) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            Ground.RefreshSavedListOnce();
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName) => Ground.ResetForNewScene();


        public override void OnGUI()
        {
            if (!open) return;
            win = GUILayout.Window(0x5DEAD, win, DrawWindow, $"Deadstick Unlocks ({S.MenuKey.Value})");
        }

        void DrawWindow(int id)
        {
            GUI.skin.label.richText = true;
            GUILayout.Label("<b>Aircraft</b>");
            Toggle(S.UpgradeLevels, "Ignore upgrade level requirements");
            Toggle(S.SwapParts, "Swap Parts button (upgrade shop)");
            Toggle(S.Paints, "Paid paints");
            Toggle(S.Masks, "Masks / liveries");
            Toggle(S.Inspections, "Service & annual inspections");
            Toggle(S.DuringTutorial, "Allow these menus during the tutorial");

            GUILayout.Space(6);
            GUILayout.Label("<b>Progression</b>");
            Toggle(S.FlightSchool, "All Flight School lessons, tabs and tests");
            Toggle(S.LicenceRatings, "Licence ratings");
            Toggle(S.Plushies, "Plushie pickups");
            Toggle(S.FreeFlight, "Free Flight on main menu");

            GUILayout.Space(6);
            GUILayout.Label("<b>Demo limits</b>");
            Toggle(S.NoBoundary, "Remove demo world boundary");
            Toggle(S.NoDemoEnding, "No 7-mission demo ending");
            Toggle(S.FixThankYouPage, "Fix stuck 'thank you' page at tutorial end");

            GUILayout.Space(6);
            GUILayout.Label("Changes apply the next time a menu or screen opens.");

            GUILayout.Space(6);
            GUILayout.Label($"<b>Tutorial</b>: {(S.IntroActive ? "in progress" : "finished")}");
            GUI.enabled = S.IntroActive;
            if (!confirmEndTutorial)
            {
                if (GUILayout.Button("Finish tutorial now...")) confirmEndTutorial = true;
            }
            else
            {
                GUILayout.Label("Resets your plane's paint to default, puts you in the cockpit and\n" +
                                "moves the plane to the starting airfield. Save afterwards.");
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Yes, finish it"))
                {
                    GameController.Get().GetIntroController().DEBUG_END_INTRO();
                    MelonLogger.Msg("[Tutorial] Finished via menu");
                    confirmEndTutorial = false;
                }
                if (GUILayout.Button("Cancel")) confirmEndTutorial = false;
                GUILayout.EndHorizontal();
            }
            GUI.enabled = true;

            FooterAndDrag();
        }

        void FooterAndDrag()
        {
            GUILayout.Space(4);
            if (GUILayout.Button("Close")) { open = false; Cursor.lockState = prevLock; Cursor.visible = prevVisible; }
            GUI.DragWindow();
        }

        internal static void Toggle(MelonPreferences_Entry<bool> e, string label)
        {
            bool v = GUILayout.Toggle(e.Value, " " + label);
            if (v != e.Value) { e.Value = v; S.Save(); }
        }
    }

    // Which locations sit on terrain tiles that exist in this build (the demo ships 36 of the
    // 64-tile grid). The Free Flight screen runs before the world loads, so the result is saved
    // and refreshed each time the world is loaded.
    static class Ground
    {
        static bool done;
        static float waitUntil = -1f;

        public static void ResetForNewScene() { done = false; waitUntil = -1f; }

        public static HashSet<string> Saved()
        {
            var set = new HashSet<string>();
            foreach (var n in (S.NoGroundNames.Value ?? "").Split('|'))
                if (!string.IsNullOrEmpty(n)) set.Add(n);
            return set;
        }

        public static void RefreshSavedListOnce()
        {
            if (done || World.GetWorld() == null || World.GetTerrainMover() == null || Player.LocalPlayer == null) return;
            if (waitUntil < 0f) { waitUntil = Time.realtimeSinceStartup + 10f; return; } // let the world settle
            if (Time.realtimeSinceStartup < waitUntil) return;
            done = true;

            var off = OffGroundNames();
            if (off == null) return;
            string joined = string.Join("|", off);
            if (joined != S.NoGroundNames.Value)
            {
                S.NoGroundNames.Value = joined;
                S.Save();
                MelonLogger.Msg($"[Ground] Updated list: {off.Count} places have no terrain in this build.");
            }
        }

        // null if the terrain grid can't be read
        public static List<string> OffGroundNames()
        {
            var world = World.GetWorld();
            var mover = World.GetTerrainMover();
            if (world == null || mover == null) return null;
            var tiles = Traverse.Create(mover).Field("terrainTiles").GetValue<System.Collections.IList>();
            if (tiles == null || tiles.Count == 0) return null;

            var present = new HashSet<int>();
            double gx = 0, gz = 0, ts = 0;
            foreach (var tile in tiles)
            {
                var tt = Traverse.Create(tile);
                var terrain = tt.Field("terrain").GetValue<UnityEngine.Terrain>();
                var abs = tt.Field("absolutePosition").GetValue<Unity.Mathematics.double3>();
                var size = tt.Field("size").GetValue<Vector3>();
                int idx = ProcTerrainContainer.GetTerrainIndexFromName(terrain != null ? terrain.name : null);
                if (idx < 0) continue;
                present.Add(idx); ts = size.x;
                gx = abs.x - (idx % 8) * ts; gz = abs.z - (idx / 8) * ts;
            }
            if (ts <= 0) return null;

            var list = new List<string>();
            foreach (var a in world.GetAirportsInWorld())
            {
                if (a == null) continue;
                var abs = mover.LocalToAbsolute(a.transform.position);
                int sx = (int)System.Math.Floor((abs.x - gx) / ts), sz = (int)System.Math.Floor((abs.z - gz) / ts);
                bool on = sx >= 0 && sx < 8 && sz >= 0 && sz < 8 && present.Contains(sx + sz * 8);
                if (!on) list.Add(a.AirportNameLocalized);
            }
            return list;
        }
    }

    // Free Flight screen: label places that have no terrain in the demo.
    [HarmonyPatch(typeof(FreeFlightConfig), nameof(FreeFlightConfig.OnEnter))]
    static class Patch_FreeFlightNoGroundLabels
    {
        const string Tag = "  (no ground)";
        static readonly AccessTools.FieldRef<FreeFlightConfig, TMP_Dropdown> Dropdown =
            AccessTools.FieldRefAccess<FreeFlightConfig, TMP_Dropdown>("Airport");

        static void Postfix(FreeFlightConfig __instance)
        {
            if (!S.FreeFlight.Value) return;
            var dd = Dropdown(__instance);
            if (dd == null) return;
            var none = Ground.Saved();
            int marked = 0;
            foreach (var o in dd.options)
                if (o != null && none.Contains(o.text) && !o.text.EndsWith(Tag)) { o.text += Tag; marked++; }
            dd.RefreshShownValue();
            if (marked > 0) MelonLogger.Msg($"[FreeFlight] Marked {marked} places with no ground.");
        }
    }

    // ====================================================================================
    // Aircraft: upgrades, Swap Parts, paints, masks, inspections
    // ====================================================================================

    // Upgrades are gated only by reputation level: UpgradeItem.IsItemAvailable -> Unlockable.IsUnlocked
    [HarmonyPatch(typeof(Unlockable), nameof(Unlockable.IsUnlocked))]
    static class Patch_IsUnlocked
    {
        static bool Prefix(ref bool __result)
        {
            if (!S.UpgradeLevels.Value) return true;
            __result = true;
            return false;
        }
    }

    // MaintenanceUI.ShowSections ends by hard-disabling Swap Parts and both inspections with
    // "Unavailable in demo". Restore the full-game state for whichever are switched on.
    [HarmonyPatch(typeof(MaintenanceUI), nameof(MaintenanceUI.ShowSections))]
    static class Patch_ShowSections
    {
        static readonly AccessTools.FieldRef<MaintenanceUI, AircraftUIButtonSection> SwapPartsBtn =
            AccessTools.FieldRefAccess<MaintenanceUI, AircraftUIButtonSection>("swapPartsButton");
        static readonly AccessTools.FieldRef<MaintenanceUI, AircraftUIButtonSection> ServiceBtn =
            AccessTools.FieldRefAccess<MaintenanceUI, AircraftUIButtonSection>("inspectionServiceButton");
        static readonly AccessTools.FieldRef<MaintenanceUI, AircraftUIButtonSection> AnnualBtn =
            AccessTools.FieldRefAccess<MaintenanceUI, AircraftUIButtonSection>("inspectionAnnualButton");

        static void Postfix(MaintenanceUI __instance, bool Show)
        {
            if (!Show) return;
            bool allowed = !S.IntroActive || S.DuringTutorial.Value;

            if (S.SwapParts.Value)
            {
                var swap = SwapPartsBtn(__instance);
                if (swap != null)
                {
                    swap.SetAlt(string.Empty);
                    if (S.DuringTutorial.Value) swap.allowedInIntro = true;
                    swap.SetInteractable(allowed);
                }
            }

            if (S.Inspections.Value)
            {
                var sched = Player.LocalPlayer.GetMaintenanceScheduler();
                var due = sched.IsMaintenanceDue();
                var costs = GlobalConstantsData.Instance.Maintenance;
                RestoreInspection(ServiceBtn(__instance), allowed,
                    due == MaintenanceLog.MaintenanceType.Regular, costs.RegularCost);
                RestoreInspection(AnnualBtn(__instance), allowed,
                    due == MaintenanceLog.MaintenanceType.Annual, costs.AnnualCost);
            }
        }

        static void RestoreInspection(AircraftUIButtonSection b, bool allowed, bool isDue, float cost)
        {
            if (b == null) return;
            // The full game hides inspections during the tutorial.
            if (!allowed) { b.gameObject.SetActive(false); return; }
            if (S.DuringTutorial.Value) b.allowedInIntro = true;
            b.gameObject.SetActive(true);
            b.SetAlt(Localization.LocalizeCurrency((double)cost, false));
            b.SetInteractable(isDue); // full game: only clickable when that inspection is due
        }
    }

    // Optional: let every button in the maintenance/customisation menus work during the tutorial.
    [HarmonyPatch(typeof(AircraftUIButton), nameof(AircraftUIButton.SetInteractable))]
    static class Patch_AllowInIntro
    {
        static void Prefix(AircraftUIButton __instance)
        {
            if (!S.DuringTutorial.Value || __instance.allowedInIntro) return;
            if (__instance.GetComponentInParent<MaintenanceUI>(true) != null ||
                __instance.GetComponentInParent<CustomisationUI>(true) != null)
                __instance.allowedInIntro = true;
        }
    }

    // AircraftUIList.SetInteractable locks every paid paint ("Unavailable in demo") and every mask.
    [HarmonyPatch(typeof(AircraftUIList), nameof(AircraftUIList.SetInteractable))]
    static class Patch_ListSetInteractable
    {
        static readonly AccessTools.FieldRef<AircraftUIList, List<AircraftUIButtonPaint>> PaintBtns =
            AccessTools.FieldRefAccess<AircraftUIList, List<AircraftUIButtonPaint>>("paintButtons");
        static readonly AccessTools.FieldRef<AircraftUIList, List<AircraftUIButtonMask>> MaskBtns =
            AccessTools.FieldRefAccess<AircraftUIList, List<AircraftUIButtonMask>>("maskButtons");

        static void Postfix(AircraftUIList __instance, bool __0)
        {
            if (!__0) return; // menu is being disabled on purpose

            if (S.Paints.Value)
                foreach (var b in PaintBtns(__instance))
                {
                    if (b == null) continue;
                    b.SetInteractable(true);
                    b.SetLockedIcon(false);
                    b.UpdateItem(); // restores the normal price/installed text
                }

            if (S.Masks.Value)
                foreach (var b in MaskBtns(__instance))
                    if (b != null) b.UpdateItem(); // patched below
        }
    }

    // AircraftUIButtonMask.UpdateItem always ends by locking the button with "Unavailable in demo".
    [HarmonyPatch(typeof(AircraftUIButtonMask), nameof(AircraftUIButtonMask.UpdateItem))]
    static class Patch_MaskUpdateItem
    {
        static readonly AccessTools.FieldRef<AircraftUIButtonMask, UpgradeItemMask> Item =
            AccessTools.FieldRefAccess<AircraftUIButtonMask, UpgradeItemMask>("currentItem");
        static readonly AccessTools.FieldRef<AircraftUIButtonMask, GameObject> LockedIcon =
            AccessTools.FieldRefAccess<AircraftUIButtonMask, GameObject>("lockedIcon");
        static readonly AccessTools.FieldRef<AircraftUIButtonMask, TMP_Text> Alt =
            AccessTools.FieldRefAccess<AircraftUIButtonMask, TMP_Text>("alt");

        static void Postfix(AircraftUIButtonMask __instance)
        {
            if (!S.Masks.Value) return;
            var item = Item(__instance);
            if (item == null || !item.IsItemAvailable()) return;

            __instance.SetInteractable(true);
            LockedIcon(__instance)?.SetActive(false);

            var alt = Alt(__instance);
            if (alt == null) return;
            if (item.IsPurchased())
                alt.gameObject.SetActive(false);
            else
            {
                bool installed = Player.LocalPlayer.GetPlayerAircraft().GetCachedUpgradeItems().Contains(item);
                alt.gameObject.SetActive(!installed);
                alt.text = Localization.LocalizeCurrency(item.Cost, false);
            }
        }
    }

    // ====================================================================================
    // Demo endings
    // ====================================================================================

    // After 7 completed missions (checked on mission complete and on save load) the demo shows
    // its "Thank you for playing" page and only lets you quit to the menu.
    [HarmonyPatch(typeof(MissionController), nameof(MissionController.MissionCountCheck))]
    static class Patch_NoDemoEnd
    {
        static bool Prefix() => !S.NoDemoEnding.Value;
    }

    // MissionCountCheck is tiny and may be inlined by the JIT, so also block the page itself.
    [HarmonyPatch(typeof(DeadstickIntroMessage), nameof(DeadstickIntroMessage.SetEndMessage))]
    static class Patch_NoDemoEndPage
    {
        static bool Prefix(bool state)
        {
            if (!state || !S.NoDemoEnding.Value) return true;
            MelonLogger.Msg("[DemoEnd] Blocked the 7-mission 'thank you for playing' screen");
            return false;
        }
    }

    // The thank-you panel lives inside the page used for tutorial messages and is only ever hidden
    // by PlayTestUI.Start(). If that doesn't run, the end-of-tutorial message shows the thank-you
    // art with dead buttons. Force the normal message view whenever a message is shown.
    [HarmonyPatch(typeof(DeadstickIntroMessage), nameof(DeadstickIntroMessage.ShowUI))]
    static class Patch_HideDemoEndPanel
    {
        static readonly AccessTools.FieldRef<DeadstickIntroMessage, GameObject> EndMsg =
            AccessTools.FieldRefAccess<DeadstickIntroMessage, GameObject>("endMessage");
        static readonly AccessTools.FieldRef<DeadstickIntroMessage, GameObject> OtherMsg =
            AccessTools.FieldRefAccess<DeadstickIntroMessage, GameObject>("otherMessage");

        static void Prefix(DeadstickIntroMessage __instance)
        {
            if (!S.FixThankYouPage.Value) return;
            var end = EndMsg(__instance);
            if (end != null && end.activeSelf)
            {
                MelonLogger.Msg("[DemoEnd] Hid leftover 'thank you' panel before showing a message");
                end.SetActive(false);
            }
            OtherMsg(__instance)?.SetActive(true);
        }
    }

    // ====================================================================================
    // Flight School and licences
    // ====================================================================================

    // Lessons not flagged IsEnabledInPlayTest are left out of the lists (and the % complete).
    [HarmonyPatch(typeof(FlightSchoolUI), nameof(FlightSchoolUI.OnEnter))]
    static class Patch_FlightSchoolAllLessons
    {
        static readonly AccessTools.FieldRef<FlightSchool, FSLesson[]> Lessons =
            AccessTools.FieldRefAccess<FlightSchool, FSLesson[]>("lessons");

        static void Prefix()
        {
            if (!S.FlightSchool.Value) return;
            var fs = FlightSchool.GetFlightSchool();
            if (fs == null) return;
            foreach (var l in Lessons(fs))
                if (l != null) l.IsEnabledInPlayTest = true;
        }
    }

    // FlightSchoolUI.OnEnable disables the Advanced Lessons and Situational Practice tabs every
    // time the page opens.
    [HarmonyPatch(typeof(FlightSchoolUI), "OnEnable")]
    static class Patch_FlightSchoolTabs
    {
        static readonly AccessTools.FieldRef<FlightSchoolUI, UnityEngine.UI.Button> Advanced =
            AccessTools.FieldRefAccess<FlightSchoolUI, UnityEngine.UI.Button>("advancedLessons");
        static readonly AccessTools.FieldRef<FlightSchoolUI, UnityEngine.UI.Button> Situational =
            AccessTools.FieldRefAccess<FlightSchoolUI, UnityEngine.UI.Button>("situational");
        static readonly AccessTools.FieldRef<FlightSchoolUI, TMP_Text> AdvancedPct =
            AccessTools.FieldRefAccess<FlightSchoolUI, TMP_Text>("advancedLessonCompletePercent");
        static readonly AccessTools.FieldRef<FlightSchoolUI, TMP_Text> SituationalPct =
            AccessTools.FieldRefAccess<FlightSchoolUI, TMP_Text>("situationalCompletePercent");
        static readonly AccessTools.FieldRef<FlightSchoolUI, FlightSchoolButton> Prefab =
            AccessTools.FieldRefAccess<FlightSchoolUI, FlightSchoolButton>("lessonButtonPrefab");

        static void Postfix(FlightSchoolUI __instance)
        {
            if (!S.FlightSchool.Value) return;
            var nav = new UnityEngine.UI.Navigation { mode = UnityEngine.UI.Navigation.Mode.Automatic };
            Prefab(__instance).customNav = nav;

            var fs = FlightSchool.GetFlightSchool();
            Unlock(Advanced(__instance), AdvancedPct(__instance), fs, LessonType.AdvancedLesson, nav);
            Unlock(Situational(__instance), SituationalPct(__instance), fs, LessonType.SituationalFlying, nav);
        }

        static void Unlock(UnityEngine.UI.Button b, TMP_Text pct, FlightSchool fs, LessonType type,
                           UnityEngine.UI.Navigation nav)
        {
            if (b != null) { b.interactable = true; b.navigation = nav; }
            if (pct != null && fs != null)
            {
                float p = fs.GetCompletedPercentage(type);
                pct.text = (float.IsNaN(p) ? 0f : p).ToString("F0") + "%";
            }
        }
    }

    // Licence tests are stamped "Unavailable in demo" unless isPlaytest is set; with it set,
    // the normal requirements (previous test, all lessons, reputation level) apply.
    [HarmonyPatch(typeof(FlightSchoolButton), "OnEnable")]
    static class Patch_FlightSchoolTests
    {
        static readonly AccessTools.FieldRef<FlightSchoolButton, bool> IsPlaytest =
            AccessTools.FieldRefAccess<FlightSchoolButton, bool>("isPlaytest");

        static void Prefix(FlightSchoolButton __instance)
        {
            if (S.FlightSchool.Value) IsPlaytest(__instance) = true;
        }
    }

    // Licence ratings: UpdateState applies the normal rule, then padlocks every rating except
    // the first with "Unavailable in demo". Re-apply the normal rule afterwards.
    [HarmonyPatch(typeof(LicenceRatingButton), nameof(LicenceRatingButton.UpdateState))]
    static class Patch_LicenceRatings
    {
        static readonly AccessTools.FieldRef<LicenceRatingButton, LicenceRating> Rating =
            AccessTools.FieldRefAccess<LicenceRatingButton, LicenceRating>("rating");
        static readonly AccessTools.FieldRef<LicenceRatingButton, TMP_Text> Text =
            AccessTools.FieldRefAccess<LicenceRatingButton, TMP_Text>("ratingText");
        static readonly AccessTools.FieldRef<LicenceRatingButton, UnityEngine.UI.Image> Padlock =
            AccessTools.FieldRefAccess<LicenceRatingButton, UnityEngine.UI.Image>("padlock");

        static void Postfix(LicenceRatingButton __instance)
        {
            if (!S.LicenceRatings.Value) return;
            var rating = Rating(__instance);
            if (rating == null) return;
            var ratings = Player.LocalPlayer.GetLicence().Ratings;
            int prev = System.Array.IndexOf(ratings, rating) - 1;
            if (prev < 0) return; // first rating was never demo-locked

            bool locked = !FlightSchool.GetFlightSchool().GetIsTestCompleted(ratings[prev].TestIndex);
            Text(__instance).text = locked
                ? I2.Loc.ScriptLocalization.LICENCE_RATING.REQUIREMENTS_COMPLETE_PREV_TEST
                : rating.RatingName;
            Padlock(__instance).gameObject.SetActive(locked);
            __instance.attachedButton.interactable = !locked;
        }
    }

    // ====================================================================================
    // World boundary
    // ====================================================================================

    // The demo area is region zone 0. Player checks IsInZone() (only used for this) to black
    // out and teleport you back; report "inside" so that never happens.
    [HarmonyPatch(typeof(RegionZone), nameof(RegionZone.IsInZone))]
    static class Patch_NoBoundary
    {
        static bool Prefix(ref bool __result)
        {
            if (!S.NoBoundary.Value) return true;
            __result = true;
            return false;
        }
    }

    // IsInZone is a one-line getter that the JIT may inline, so also force the flag it returns
    // every time the zone recalculates it.
    [HarmonyPatch(typeof(RegionZone), "CheckIfInside")]
    static class Patch_NoBoundaryFlag
    {
        static readonly AccessTools.FieldRef<RegionZone, bool> Inside =
            AccessTools.FieldRefAccess<RegionZone, bool>("insideSpline");

        static void Postfix(RegionZone __instance)
        {
            if (S.NoBoundary.Value) Inside(__instance) = true;
        }
    }

    // Within 1 km of the edge the game shows "Leaving Boundaries of the Demo". Hide that message.
    [HarmonyPatch(typeof(PlayTestUI), nameof(PlayTestUI.SetWarningMessage))]
    static class Patch_NoBoundaryWarning
    {
        static void Prefix(ref bool state, ref string wording)
        {
            if (S.NoBoundary.Value && state &&
                wording == I2.Loc.ScriptLocalization.DEMO.LEAVING_BOUNDARIES_DEMO)
            {
                state = false;
                wording = "";
            }
        }
    }

    // ====================================================================================
    // Free Flight and plushies
    // ====================================================================================

    // MainMenu.Awake hides the Free Flight button. OnEnable runs every time the main menu is
    // shown, so set the button there (also makes the toggle take effect without a restart).
    [HarmonyPatch(typeof(MainMenu), "OnEnable")]
    static class Patch_FreeFlightButton
    {
        static readonly AccessTools.FieldRef<MainMenu, UnityEngine.UI.Button> Btn =
            AccessTools.FieldRefAccess<MainMenu, UnityEngine.UI.Button>("FreeFlightButton");

        static void Postfix(MainMenu __instance)
        {
            var b = Btn(__instance);
            if (b != null) b.gameObject.SetActive(S.FreeFlight.Value);
        }
    }

    // Free Flight needs a save profile (it spawns from one and saves to "<profile>_FreeFlight"),
    // but nothing selects one: SaveManager starts with none and only the career Load/New pages
    // set it. Without one the world loads with no player or plane -> black screen. Borrow the
    // most recent save's profile; Free Flight writes only to its own _FreeFlight file.
    [HarmonyPatch(typeof(FreeFlightConfig), nameof(FreeFlightConfig.OnContinuePressed))]
    static class Patch_FreeFlightProfile
    {
        static bool Prefix()
        {
            if (!S.FreeFlight.Value) return true;
            var sm = SaveManager.Instance;
            if (sm.GetCurrentSaveProfile() != null) return true;

            var profiles = sm.GetSaveProfiles();
            if (profiles == null || profiles.Count == 0)
            {
                MelonLogger.Warning("[FreeFlight] No save profiles yet - start a career once, then try Free Flight.");
                return false; // don't load into a black screen
            }
            sm.SelectSaveProfile(profiles[0]);
            MelonLogger.Msg($"[FreeFlight] Using save profile '{profiles[0].PlayerName}' (career save is not touched)");
            return true;
        }
    }

    // Some airports in the Free Flight list (farms, strips) have no aircraft spawn points.
    // Player.CreateVolatilePlayerObjects then crashes on GetAircraftSpawnPoints()[0], so no player
    // or plane is created (black screen). If the place has a runway, create a spawn point at the
    // start of its longest runway, facing down it (the respotter snaps the wheels to the ground).
    // Otherwise fall back to an airport that has spawn points.
    [HarmonyPatch(typeof(Player), "CreateVolatilePlayerObjects")]
    static class Patch_FreeFlightSpawnAirport
    {
        static readonly AccessTools.FieldRef<Airport, SpawnPoint[]> SpawnPoints =
            AccessTools.FieldRefAccess<Airport, SpawnPoint[]>("AircraftSpawnPoints");

        static bool CanSpawn(Airport a)
        {
            var sp = a != null ? a.GetAircraftSpawnPoints() : null;
            return sp != null && sp.Length > 0 && sp[0] != null;
        }

        static void Prefix()
        {
            if (!S.FreeFlight.Value) return;
            var cfg = GameConfig.Current;
            if (cfg == null || cfg.Mode != GameConfig.GameMode.FREE_FLIGHT) return;

            var world = World.GetWorld();
            var chosen = world.GetAirportByName(cfg.FreeFlight.Airport);
            if (chosen == null || CanSpawn(chosen)) return; // not found = game uses save position

            if (TryCreateRunwaySpawn(chosen))
            {
                MelonLogger.Msg($"[FreeFlight] Created a spawn point on the runway at '{cfg.FreeFlight.Airport}'.");
                return;
            }
            if (TryUseCargoSpawn(chosen))
            {
                MelonLogger.Msg($"[FreeFlight] No runway at '{cfg.FreeFlight.Airport}' - spawning at its cargo drop area.");
                return;
            }

            Airport fallback = world.TryGetStartingAirport();
            if (!CanSpawn(fallback))
            {
                fallback = null;
                foreach (var a in world.GetAirportsInWorld())
                    if (CanSpawn(a)) { fallback = a; break; }
            }
            if (fallback == null)
            {
                MelonLogger.Error("[FreeFlight] No airport with spawn points found - cannot spawn plane.");
                return;
            }
            MelonLogger.Warning($"[FreeFlight] '{cfg.FreeFlight.Airport}' has no runway, cargo area or spawn points - " +
                                $"starting at '{fallback.AirportNameLocalized}' instead.");
            cfg.FreeFlight.Airport = fallback.AirportNameLocalized;
        }

        // Cargo spawn points mark open, flat ground where delivery crates are placed.
        static bool TryUseCargoSpawn(Airport airport)
        {
            foreach (var c in airport.GetComponentsInChildren<SpawnPoint>(true))
            {
                if (c == null || c.Category != SpawnPoint.SpawnCategory.Cargo) continue;
                Vector3 pos = c.transform.position + Vector3.up * 2f;
                if (Physics.Raycast(pos + Vector3.up * 200f, Vector3.down, out var hit, 400f))
                    pos.y = hit.point.y + 1f;
                var go = new GameObject("ModFreeFlightCargoSpawn");
                go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, c.transform.eulerAngles.y, 0f));
                go.transform.SetParent(airport.transform, true);
                var sp = go.AddComponent<SpawnPoint>();
                sp.Category = SpawnPoint.SpawnCategory.Aircraft;
                SpawnPoints(airport) = new[] { sp };
                return true;
            }
            return false;
        }

        static bool TryCreateRunwaySpawn(Airport airport)
        {
            var runways = airport.GetRunways();
            if (runways == null || runways.Length == 0)
                runways = airport.GetComponentsInChildren<Runway>(true);

            Runway best = null;
            foreach (var r in runways)
                if (r != null && (best == null || r.GetRunwayLength() > best.GetRunwayLength())) best = r;
            if (best == null) return false;

            float heading = best.GetExactRunwayHeading();
            Vector3 dir = Quaternion.Euler(0f, heading, 0f) * Vector3.forward;
            float back = Mathf.Max(0f, best.GetRunwayLength() * 0.5f - 25f); // 25 m in from the end
            Vector3 pos = best.transform.position - dir * back + Vector3.up * 2f;

            // Use the real ground height if the ground is already loaded under that spot.
            if (Physics.Raycast(pos + Vector3.up * 200f, Vector3.down, out var hit, 400f))
                pos.y = hit.point.y + 1f;

            var go = new GameObject("ModFreeFlightSpawn");
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, heading, 0f));
            go.transform.SetParent(airport.transform, true); // follows the world if it's re-centred
            var sp = go.AddComponent<SpawnPoint>();
            sp.Category = SpawnPoint.SpawnCategory.Aircraft;
            SpawnPoints(airport) = new[] { sp };
            return true;
        }
    }

    // Plushies: the demo replaces the pickup prompt with "Unavailable in demo" and the pickup
    // handler is empty. Keep each plushie's own prompt, and pick it up with the game's own
    // unlock (adds it to the collection and shows "Plushies collected X / Y").
    [HarmonyPatch(typeof(AirportPlushie), "OnShow")]
    static class Patch_PlushiePrompt
    {
        const string DemoTerm = "DEMO/UNAVAILABLE_DEMO";
        static readonly Dictionary<AirportPlushie, I2.Loc.LocalizedString> original = new Dictionary<AirportPlushie, I2.Loc.LocalizedString>();

        static void Prefix(AirportPlushie __instance)
        {
            var cur = __instance.LocalizedInteractionAction;
            if (cur.mTerm != DemoTerm && !original.ContainsKey(__instance))
                original[__instance] = cur;
        }

        static void Postfix(AirportPlushie __instance)
        {
            if (S.Plushies.Value && original.TryGetValue(__instance, out var o))
                __instance.LocalizedInteractionAction = o;
        }
    }

    [HarmonyPatch(typeof(AirportPlushie), "OnInteractionTriggered")]
    static class Patch_PlushiePickup
    {
        static void Postfix(AirportPlushie __instance)
        {
            if (!S.Plushies.Value) return;
            MelonLogger.Msg($"[Plushie] Picked up plushie at {__instance.GetAirportName()}");
            __instance.DEBUG_Fake_Pickup(); // UnlockPlushie(airport) + remove it from the world
        }
    }
}
