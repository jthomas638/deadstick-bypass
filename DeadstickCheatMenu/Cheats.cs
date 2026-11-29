using System.Collections.Generic;
using HarmonyLib;
using MelonLoader;
using TMPro;
using UnityEngine;

[assembly: MelonInfo(typeof(DeadstickCheats.CheatsMod), "Deadstick Cheats", "1.0.0", "Jon")]
[assembly: MelonGame(null, null)]

namespace DeadstickCheats
{
    // ------------------------------------------------------------------------------------
    // Settings (MelonLoader/UserData/MelonPreferences.cfg, section [DeadstickCheats])
    // ------------------------------------------------------------------------------------
    static class C
    {
        static MelonPreferences_Category cat;
        public static MelonPreferences_Entry<KeyCode> MenuKey;
        public static MelonPreferences_Entry<bool> CheatFuel, CheatJet, CheatNoDamage, CheatNoWear,
            CheatFreeBuy, CheatFreezeClock, CheatNoBlackout, CheatGPS;
        public static MelonPreferences_Entry<float> JetStrength;

        public static void Init()
        {
            cat = MelonPreferences.CreateCategory("DeadstickCheats", "Deadstick Cheats");
            MenuKey          = cat.CreateEntry("MenuKey", KeyCode.F6, "Menu key");
            CheatFuel        = cat.CreateEntry("CheatFuel", false, "Unlimited fuel");
            CheatJet         = cat.CreateEntry("CheatJet", false, "Jet power");
            JetStrength      = cat.CreateEntry("JetStrength", 8f, "Jet power strength (m/s^2 at full throttle)");
            CheatNoDamage    = cat.CreateEntry("CheatNoDamage", false, "No damage");
            CheatNoWear      = cat.CreateEntry("CheatNoWear", false, "No wear, inspections never due");
            CheatFreeBuy     = cat.CreateEntry("CheatFreeBuy", false, "Free upgrades, paints, repairs, fuel");
            CheatFreezeClock = cat.CreateEntry("CheatFreezeClock", false, "Freeze the clock");
            CheatNoBlackout  = cat.CreateEntry("CheatNoBlackout", false, "No G-force or altitude blackout");
            CheatGPS         = cat.CreateEntry("CheatGPS", false, "GPS: show your plane on the map");
        }

        public static void Save() => MelonPreferences.Save();

        public static bool IntroActive
        {
            get { var gc = GameController.Get(); return gc != null && gc.IsIntroActive(); }
        }
    }

    public class CheatsMod : MelonMod
    {
        bool open;
        Rect win = new Rect(520, 60, 470, 0);
        CursorLockMode prevLock;
        bool prevVisible;

        public override void OnInitializeMelon()
        {
            C.Init();
            LoggerInstance.Msg($"Loaded. Press {C.MenuKey.Value} for the cheat menu.");
        }

        public override void OnUpdate()
        {
            if (Input.GetKeyDown(C.MenuKey.Value))
            {
                open = !open;
                if (open) { prevLock = Cursor.lockState; prevVisible = Cursor.visible; }
                else { Cursor.lockState = prevLock; Cursor.visible = prevVisible; }
            }
            if (open) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            Cheats.Update();
        }

        public override void OnFixedUpdate() => Cheats.FixedUpdate();

        public override void OnGUI()
        {
            if (!open) return;
            win = GUILayout.Window(0x5DEAE, win, DrawWindow, $"Deadstick Cheats ({C.MenuKey.Value})");
        }

        void DrawWindow(int id)
        {
            GUI.skin.label.richText = true;
            Cheats.Draw();
            GUILayout.Space(4);
            if (GUILayout.Button("Close")) { open = false; Cursor.lockState = prevLock; Cursor.visible = prevVisible; }
            GUI.DragWindow();
        }

        internal static void Toggle(MelonPreferences_Entry<bool> e, string label)
        {
            bool v = GUILayout.Toggle(e.Value, " " + label);
            if (v != e.Value) { e.Value = v; C.Save(); }
        }
    }

    // ------------------------------------------------------------------------------------
    // Cheats tab
    // ------------------------------------------------------------------------------------
    static class Cheats
    {
        static bool damageWasForcedOff;

        static Aircraft Plane =>
            Player.LocalPlayer != null ? Player.LocalPlayer.GetPlayerAircraft() : null;

        static Vector2 scroll, tpScroll;
        static float hourSlider = 12f, windSpeed = 5f, windDir = 0f;
        static List<Airport> tpList;

        public static void Draw()
        {
            bool inGame = Plane != null;
            if (!inGame) GUILayout.Label("Load into the game to use cheats.");
            GUI.enabled = inGame;
            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(520));

            GUILayout.Label("<b>Money</b>");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("+ $10,000")) AddMoney(10000);
            if (GUILayout.Button("+ $100,000")) AddMoney(100000);
            GUILayout.EndHorizontal();
            if (inGame) GUILayout.Label($"Balance: ${Player.LocalPlayer.GetBankAccount().GetBalance():N0}");
            CheatsMod.Toggle(C.CheatFreeBuy, "Free upgrades, paints, repairs & fuel");

            GUILayout.Space(6);
            GUILayout.Label("<b>Aircraft</b>");
            CheatsMod.Toggle(C.CheatFuel, "Unlimited fuel (tanks stay full)");
            CheatsMod.Toggle(C.CheatNoDamage, "No damage (incl. flap overspeed and cargo)");
            CheatsMod.Toggle(C.CheatNoBlackout, "No blackout (G-force and high altitude)");
            CheatsMod.Toggle(C.CheatGPS, "GPS (show your plane on the map at all times)");
            CheatsMod.Toggle(C.CheatNoWear, "No wear (parts never age, inspections never due)");
            CheatsMod.Toggle(C.CheatJet, "Jet power (extra thrust with throttle)");
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Jet strength: {C.JetStrength.Value:F0}", GUILayout.Width(110));
            float js = GUILayout.HorizontalSlider(C.JetStrength.Value, 1f, 40f);
            if (Mathf.Abs(js - C.JetStrength.Value) > 0.01f) { C.JetStrength.Value = Mathf.Round(js); C.Save(); }
            GUILayout.EndHorizontal();
            GUILayout.Label("1 = gentle push, 10 = very fast, 40 = rocket. Engine must be running.");
            if (GUILayout.Button("Repair & clean plane")) RepairPlane();

            GUILayout.Space(6);
            GUILayout.Label("<b>Reputation</b>");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Max pilot level")) MaxPilotLevel();
            if (GUILayout.Button("Max all regions")) MaxRegions();
            GUILayout.EndHorizontal();
            GUILayout.Label("Max all regions also unlocks every region's bobbleheads.");

            GUILayout.Space(6);
            GUILayout.Label("<b>Time</b>");
            if (inGame) GUILayout.Label($"Now: day {GameTime.Day}, {GameTime.Hour:00}:{GameTime.Minute:00}   speed x{Time.timeScale:0.#}");
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Set hour: {hourSlider:00}:00", GUILayout.Width(110));
            hourSlider = Mathf.Round(GUILayout.HorizontalSlider(hourSlider, 0f, 23f));
            if (GUILayout.Button("Set", GUILayout.Width(50))) SetHour(hourSlider);
            GUILayout.EndHorizontal();
            CheatsMod.Toggle(C.CheatFreezeClock, "Freeze the clock");
            GUILayout.BeginHorizontal();
            GUILayout.Label("Game speed:", GUILayout.Width(110));
            foreach (float m in new[] { 1f, 2f, 4f, 8f })
                if (GUILayout.Button($"x{m:0}")) SetSpeed(m);
            GUILayout.EndHorizontal();
            GUILayout.Label("Higher speeds make the flight physics less stable - use for cruising.");

            GUILayout.Space(6);
            GUILayout.Label("<b>Weather</b>");
            bool tutorial = C.IntroActive;
            if (tutorial) GUILayout.Label("Weather controls are disabled during the tutorial (it scripts its own).");
            GUI.enabled = inGame && !tutorial;
            GUILayout.BeginHorizontal();
            foreach (var w in new[] { "Clear", "Cloudy", "Overcast" }) if (GUILayout.Button(w)) Weather.Apply(w, windSpeed, windDir);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            foreach (var w in new[] { "Rain", "Storm", "Fog" }) if (GUILayout.Button(w)) Weather.Apply(w, windSpeed, windDir);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Wind: {windSpeed:F0} kt", GUILayout.Width(110));
            windSpeed = Mathf.Round(GUILayout.HorizontalSlider(windSpeed, 0f, 40f));
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Direction: {windDir:000}", GUILayout.Width(110));
            windDir = Mathf.Round(GUILayout.HorizontalSlider(windDir, 0f, 359f) / 10f) * 10f;
            if (GUILayout.Button("Set wind", GUILayout.Width(80))) Weather.SetWind(windSpeed, windDir);
            GUILayout.EndHorizontal();
            if (GUILayout.Button("Normal weather (back to the game's own)")) Weather.Normal();
            GUI.enabled = inGame;

            GUILayout.Space(6);
            GUILayout.Label("<b>Teleport</b> (airfields with ground in the demo)");
            if (tpList == null || GUILayout.Button("Refresh list")) tpList = inGame ? Teleport.Airfields() : null;
            if (tpList != null)
            {
                tpScroll = GUILayout.BeginScrollView(tpScroll, GUILayout.Height(170));
                foreach (var a in tpList)
                {
                    if (a == null) continue;
                    GUILayout.BeginHorizontal();
                    GUILayout.Label($"{a.AirportNameLocalized} ({RegionNo(a.AirportRegion)})", GUILayout.Width(190));
                    if (GUILayout.Button("Runway")) Teleport.ToRunway(a);
                    if (GUILayout.Button("Approach")) Teleport.OnApproach(a);
                    GUILayout.EndHorizontal();
                }
                GUILayout.EndScrollView();
            }

            GUILayout.EndScrollView();
            GUI.enabled = true;
        }

        static string RegionNo(RegionLocalityData.Region r) =>
            r == RegionLocalityData.Region.INVALID ? "?" : "R" + ((int)r + 1);

        static void MaxPilotLevel()
        {
            var rep = Player.LocalPlayer.GetComponent<PlayerReputation>();
            int top = rep.ReputationData.GetReputationLevels().Length - 1;
            rep.DEBUG_ForcePlayerLevel(top);
            MelonLogger.Msg($"[Cheat] Pilot level set to {top}");
        }

        static void MaxRegions()
        {
            var c = GlobalConstantsData.Instance.ReputationConstant;
            var max = new Reputation(c.SafetyReputationMax, c.ReliabilityReputationMax, c.CareReputationMax, c.SkillReputationMax);
            int n = 0;
            foreach (var a in World.GetWorld().GetAirportsInWorld())
            {
                if (a == null || a.RepSource == null || a.AirportType >= Airport.Type.Isolated) continue;
                a.RepSource.ForceReputation(max, a.AirportRegion); // also recalculates stars + bobbleheads
                n++;
            }
            MelonLogger.Msg($"[Cheat] Maxed reputation at {n} airfields");
        }

        static void SetHour(float hour)
        {
            GameTime.SetTime(hour);
            frozenAt = -1; // re-capture if the clock is frozen
            MelonLogger.Msg($"[Cheat] Time set to {hour:00}:00");
        }

        static void SetSpeed(float m)
        {
            GameTime.SetSimulationTimeScale(m);
            MelonLogger.Msg($"[Cheat] Game speed x{m:0}");
        }

        static double frozenAt = -1;
        static readonly Traverse GameTimeT = Traverse.Create(typeof(GameTime));

        static void FreezeClock()
        {
            var inst = GameTimeT.Field("instance").GetValue<GameTime>();
            if (inst == null) return;
            var t = Traverse.Create(inst).Field("ElapsedTimeInternal");
            if (!C.CheatFreezeClock.Value) { frozenAt = -1; return; }
            if (frozenAt < 0) frozenAt = t.GetValue<double>();
            t.SetValue(frozenAt);
        }

        static void AddMoney(double amount)
        {
            Player.LocalPlayer.GetBankAccount().Deposit(amount, BankAccount.Transaction.Category.Income, "");
            MelonLogger.Msg($"[Cheat] Added ${amount:N0}");
        }

        static void RepairPlane()
        {
            var a = Plane;
            if (a == null) return;
            a.Repair();
            a.CleanAircraft();
            MelonLogger.Msg("[Cheat] Plane repaired and cleaned");
        }

        public static void Update()
        {
            var p = Player.LocalPlayer;
            if (p == null) return;

            if (C.CheatNoDamage.Value)
            {
                p.AllowDamage = false;
                damageWasForcedOff = true;
            }
            else if (damageWasForcedOff)
            {
                p.AllowDamage = true; // hand control back to the game
                damageWasForcedOff = false;
            }

            FreezeClock();

            if (C.CheatFuel.Value)
            {
                var a = Plane;
                if (a != null && a.AircraftControllerScript != null) a.AircraftControllerScript.SetFuel(1f);
            }
        }

        public static void FixedUpdate()
        {
            if (!C.CheatJet.Value) return;
            var a = Plane;
            if (a == null || a.AircraftControllerScript == null || a.AircraftControllerScript.Engine == null) return;
            var ep = a.AircraftControllerScript.Engine.engineParameters;
            if (ep == null || ep.rpm < 300f || ep.throttle <= 0.01f) return; // engine off or idle-cut
            var rb = a.GetRigidbody();
            if (rb == null) return;
            rb.AddForce(a.transform.forward * (ep.throttle * C.JetStrength.Value), ForceMode.Acceleration);
        }
    }

    // Weather: drives the game's scripted ("railroad") weather, which the tutorial uses to force
    // clouds, rain and wind everywhere. Each preset starts from the current cloud definition and
    // changes coverage, density, rain, lightning and haze.
    static class Weather
    {
        static WeatherRailRoad RR => WeatherController.Get() != null ? WeatherController.Get().weatherRailRoad : null;

        public static void Apply(string preset, float windKts, float windFrom)
        {
            var rr = RR;
            if (rr == null) return;
            var data = Traverse.Create(rr).Field("currentWeatherData").GetValue<RailRoadRegionalData>();
            var c = data.cloudData != null ? data.cloudData.Clone() : new RegionalCloudData();

            c.PrecipitationEnabled = false; c.RainIntensity = 0f; c.LightningEnabled = false; c.AerosolDensity = 0.05f;
            switch (preset)
            {
                case "Clear":    c.CloudCoverage = 0f;   c.CloudDensity = 0.2f; break;
                case "Cloudy":   c.CloudCoverage = 0.5f; c.CloudDensity = 0.8f; break;
                case "Overcast": c.CloudCoverage = 1f;   c.CloudDensity = 1f; break;
                case "Rain":     c.CloudCoverage = 1f;   c.CloudDensity = 1f; c.PrecipitationEnabled = true; c.RainIntensity = 0.6f; c.RainThreshold = 0f; break;
                case "Storm":    c.CloudCoverage = 1f;   c.CloudDensity = 1f; c.PrecipitationEnabled = true; c.RainIntensity = 1f; c.RainThreshold = 0f;
                                 c.LightningEnabled = true; c.LightingFrequency = Mathf.Max(c.LightingFrequency, 0.5f); break;
                case "Fog":      c.CloudCoverage = 0.8f; c.CloudDensity = 0.8f; c.AerosolDensity = 1f; break;
            }
            data.cloudData = c;
            Traverse.Create(rr).Field("currentWeatherData").SetValue(data);
            if (!rr.WeatherRailRoadActive()) rr.SetWeatherRailRoadActive(true);
            SetWind(windKts, windFrom);
            MelonLogger.Msg($"[Weather] {preset}, wind {windKts:F0} kt, direction {windFrom:000}");
        }

        public static void SetWind(float kts, float from)
        {
            var wc = WeatherController.Get();
            if (wc == null || wc.windController == null) return;
            var rr = RR;
            if (rr != null && !rr.WeatherRailRoadActive()) rr.SetWeatherRailRoadActive(true);
            wc.windController.SetWindInput(WindInput.IntroRailRoad, 0f);
            wc.windController.SetWindSpeedAndDirection(kts, from, 3f);
        }

        public static void Normal()
        {
            var rr = RR;
            if (rr == null) return;
            rr.SetWeatherRailRoadActive(false);
            MelonLogger.Msg("[Weather] Back to the game's own weather");
        }
    }

    // Teleport to airfields that have a spawn point and sit on terrain that exists in this build.
    static class Teleport
    {
        public static List<Airport> Airfields()
        {
            var list = new List<Airport>();
            var world = World.GetWorld();
            var mover = World.GetTerrainMover();
            if (world == null) return list;

            var present = new HashSet<int>();
            double gx = 0, gz = 0, ts = 0;
            if (mover != null)
            {
                var tiles = Traverse.Create(mover).Field("terrainTiles").GetValue<System.Collections.IList>();
                if (tiles != null)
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
            }

            foreach (var a in world.GetAirportsInWorld())
            {
                var sp = a != null ? a.GetAircraftSpawnPoints() : null;
                if (sp == null || sp.Length == 0 || sp[0] == null) continue;
                if (mover != null && ts > 0)
                {
                    var abs = mover.LocalToAbsolute(a.transform.position);
                    int sx = (int)System.Math.Floor((abs.x - gx) / ts), sz = (int)System.Math.Floor((abs.z - gz) / ts);
                    if (sx < 0 || sx >= 8 || sz < 0 || sz >= 8 || !present.Contains(sx + sz * 8)) continue;
                }
                list.Add(a);
            }
            list.Sort((x, y) => ((int)x.AirportRegion).CompareTo((int)y.AirportRegion));
            return list;
        }

        static Aircraft Prep()
        {
            var p = Player.LocalPlayer;
            if (p == null) return null;
            var plane = p.GetPlayerAircraft();
            if (plane == null) return null;
            if (p.IsPlayerOnFoot()) p.EnterAircraft(plane);
            return plane;
        }

        public static void ToRunway(Airport a)
        {
            var plane = Prep();
            if (plane == null) return;
            var sp = a.GetAircraftSpawnPoints()[0];
            AircraftRespotter.Respot(plane, sp.transform.position, sp.transform.rotation);
            MelonLogger.Msg($"[Teleport] {a.AirportNameLocalized} (runway)");
        }

        public static void OnApproach(Airport a)
        {
            var plane = Prep();
            if (plane == null) return;
            Runway best = null;
            foreach (var r in a.GetComponentsInChildren<Runway>(true))
                if (r != null && (best == null || r.GetRunwayLength() > best.GetRunwayLength())) best = r;
            if (best == null) { ToRunway(a); return; }
            AircraftRespotter.RespotOnApproach(plane, best, false);
            MelonLogger.Msg($"[Teleport] {a.AirportNameLocalized} (on approach)");
        }
    }

    // Free purchases: every shop purchase goes through PurchaseUI.DoPurchaseInternal, and buttons
    // check BankAccount.CanPurchase first.
    static class FreeBuy
    {
        public static bool Covers(BankAccount.Transaction.Category c) =>
            C.CheatFreeBuy.Value && (c == BankAccount.Transaction.Category.Upgrade ||
                                     c == BankAccount.Transaction.Category.Maintenance ||
                                     c == BankAccount.Transaction.Category.Fuel);
    }

    [HarmonyPatch(typeof(BankAccount), nameof(BankAccount.CanPurchase))]
    static class Patch_FreeBuyAfford
    {
        static bool Prefix(BankAccount.Transaction.Category category, ref BankAccount.Purchasibility __result)
        {
            if (!FreeBuy.Covers(category)) return true;
            __result = BankAccount.Purchasibility.CanAfford;
            return false;
        }
    }

    [HarmonyPatch(typeof(PurchaseUI), "DoPurchaseInternal")]
    static class Patch_FreeBuyCharge
    {
        static readonly AccessTools.FieldRef<PurchaseUI, double> Amount =
            AccessTools.FieldRefAccess<PurchaseUI, double>("amount");
        static readonly AccessTools.FieldRef<PurchaseUI, BankAccount.Transaction.Category> Cat =
            AccessTools.FieldRefAccess<PurchaseUI, BankAccount.Transaction.Category>("category");

        static void Prefix(PurchaseUI __instance)
        {
            if (!FreeBuy.Covers(Cat(__instance))) return;
            MelonLogger.Msg($"[Cheat] Free purchase ({Cat(__instance)}, was ${Amount(__instance):N0})");
            Amount(__instance) = 0; // the item is still granted by the dialog's onBuy
        }
    }

    // No blackout. G-force: PlayerBlackOut builds blackOutValue from the plane's G-force each frame
    // (vignette + ringing). Altitude: PlayerHypoxia builds DiscoordinationValue with altitude
    // (colour drain, distortion, blur, sluggish controls, full blackout).
    [HarmonyPatch(typeof(PlayerBlackOut), "Update")]
    static class Patch_NoGBlackout
    {
        static readonly AccessTools.FieldRef<PlayerBlackOut, float> Value =
            AccessTools.FieldRefAccess<PlayerBlackOut, float>("blackOutValue");
        static void Postfix(PlayerBlackOut __instance) { if (C.CheatNoBlackout.Value) Value(__instance) = 0f; }
    }

    [HarmonyPatch(typeof(PlayerHypoxia), "Update")]
    static class Patch_NoHypoxia
    {
        static readonly AccessTools.FieldRef<PlayerHypoxia, float> Value =
            AccessTools.FieldRefAccess<PlayerHypoxia, float>("DiscoordinationValue");
        static void Prefix(PlayerHypoxia __instance) { if (C.CheatNoBlackout.Value) Value(__instance) = 0f; }
    }

    // "No damage" extras the game's own AllowDamage switch doesn't cover:
    // flaps tear off above 74 kt when extended (Flap.CalculateFlapStress calls Break directly),
    // and cargo is damaged by more than 3 G in flight (Cargo.AddDamage).
    [HarmonyPatch(typeof(Flap), "CalculateFlapStress")]
    static class Patch_NoFlapStress
    {
        static bool Prefix() => !C.CheatNoDamage.Value;
    }

    [HarmonyPatch(typeof(Cargo), nameof(Cargo.AddDamage))]
    static class Patch_NoCargoDamage
    {
        static bool Prefix(float damage) => !(C.CheatNoDamage.Value && damage > 0f);
    }

    // No wear: ItemCondition.UpdateWear is the one function every part (cylinders, plugs, oil
    // filter, battery, alternator, vacuum pump, tanks, wheels) uses to age.
    [HarmonyPatch(typeof(ItemCondition), nameof(ItemCondition.UpdateWear))]
    static class Patch_NoWear
    {
        static bool Prefix() => !C.CheatNoWear.Value;
    }

    // ...and inspections never come due: flight hours since the last service read as 0 and the
    // last annual is always "today".
    [HarmonyPatch(typeof(Logbook), nameof(Logbook.GetFlightHoursSinceRegularMaintenance))]
    static class Patch_NoWearHours
    {
        static void Postfix(ref float __result) { if (C.CheatNoWear.Value) __result = 0f; }
    }

    [HarmonyPatch(typeof(MaintenanceScheduler), "Update")]
    static class Patch_NoWearAnnual
    {
        static readonly AccessTools.FieldRef<MaintenanceScheduler, float> LastAnnual =
            AccessTools.FieldRefAccess<MaintenanceScheduler, float>("LastAnnualTime");
        static readonly AccessTools.FieldRef<MaintenanceScheduler, float> HoursSince =
            AccessTools.FieldRefAccess<MaintenanceScheduler, float>("FlightHoursSinceLastRegular");

        static void Prefix(MaintenanceScheduler __instance)
        {
            if (!C.CheatNoWear.Value) return;
            LastAnnual(__instance) = GameTime.ElapsedTime;
            HoursSince(__instance) = 0f;
        }
    }

    // GPS: the map has a developer switch (MissionPlanner.DEBUG_SHOW_AIRCRAFT) that shows the plane
    // icon and heading all the time. Normally it only shows when you're on foot on the ground.
    [HarmonyPatch(typeof(MissionPlanner), "UpdatePlayerIcons")]
    static class Patch_GPS
    {
        static void Prefix(MissionPlanner __instance) => __instance.DEBUG_SHOW_AIRCRAFT = C.CheatGPS.Value;
    }
}
