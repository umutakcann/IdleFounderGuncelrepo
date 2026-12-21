// S11 — Economy v2. Every tuning number lives in Resources/IF3D/balance.json, so the economy can be changed without touching code.
// On PC a copy at Application.persistentDataPath/balance.json wins over the built-in one (handy for playtests).
using System;
using System.IO;
using UnityEngine;

namespace IndieFounder {
 [Serializable] public class BalanceStage { public int minLevel, moveCost, rent, minExpansions; public float payout; }

 /// <summary>Field names match balance.json. Defaults here are the S11 values, used if the file is missing or a field is left out.</summary>
 [Serializable] public class BalanceData {
  public float basePeakSales = 3f, platformCut = .30f;
  public int daySeconds = 60;
  public float decorPriceMult = 3f, itemPriceMult = 3f;
  public BalanceStage[] stages = {
   new BalanceStage { minLevel = 1 },
   new BalanceStage { minLevel = 3, moveCost = 4500, rent = 60, payout = .15f },
   new BalanceStage { minLevel = 10, moveCost = 400000, rent = 200, payout = .35f, minExpansions = 4 },
  };
  public int[] expandPrices = { 3000, 6000, 12000, 20000, 30000, 45000 }, expandLevels = { 2, 3, 5, 6, 8, 10 }, expandTimes = { 20, 45, 90, 180, 300, 480 };
  public float xpBase = 240, xpGrowth = 1.55f, xpPerWork = .6f;
  public int fatigueWindow = 5; public float fatiguePerRepeat = .2f, fatigueFloor = .2f;
  public float fansPerCopy = 1f, fansPerCopyGreat = 1.5f, greatReview = 70;
  public int[] fansForLevel = { 0, 0, 250, 700, 1500, 2500, 5000, 9000, 15000, 25000, 50000 };
  public int[] salaryBySkill = { 0, 15, 35, 70 };
  public int hireLevel = 2, updateCostPerSize = 80;
 }

 public static class Balance {
  public static BalanceData B = new BalanceData();
  public static string Source = "defaults";
  static bool applied;

  /// <summary>Loads balance.json once and copies the numbers into D. Safe to call many times.</summary>
  public static void Apply() {
   if (applied) return; applied = true;
   string json = null;
   try { var over = Path.Combine(Application.persistentDataPath, "balance.json"); if (File.Exists(over)) { json = File.ReadAllText(over); Source = over; } } catch { }
   if (json == null) { var ta = Resources.Load<TextAsset>("IF3D/balance"); if (ta != null) { json = ta.text; Source = "Resources/IF3D/balance.json"; } }
   if (json != null) { try { var b = new BalanceData(); JsonUtility.FromJsonOverwrite(json, b); B = b; } catch (Exception e) { Debug.LogWarning("balance.json could not be read, using defaults: " + e.Message); Source = "defaults"; } }
   Push(B);
  }

  static void Push(BalanceData b) {
   D.BasePeakSales = b.basePeakSales; D.PlatformCut = b.platformCut; D.DaySeconds = Mathf.Max(5, b.daySeconds);
   foreach (var d in D.Decor) d.price = Mathf.RoundToInt(d.price * b.decorPriceMult / 10f) * 10;
   foreach (var i in D.Items) i.price = Mathf.RoundToInt(i.price * b.itemPriceMult / 10f) * 10;
   for (int i = 0; i < D.Stages.Length && b.stages != null && i < b.stages.Length; i++) {
    var s = b.stages[i]; D.Stages[i].minLevel = s.minLevel; D.Stages[i].moveCost = s.moveCost; D.Stages[i].rent = s.rent; D.Stages[i].payout = s.payout; D.Stages[i].minExpansions = s.minExpansions;
   }
   if (b.expandPrices != null && b.expandPrices.Length > 0) D.ExpandPrices = b.expandPrices;
   if (b.expandLevels != null && b.expandLevels.Length > 0) D.ExpandLevels = b.expandLevels;
   if (b.expandTimes != null && b.expandTimes.Length > 0) D.ExpandTimes = b.expandTimes;
   if (b.salaryBySkill != null && b.salaryBySkill.Length >= 4) D.SalaryBy = b.salaryBySkill;
   D.HireLevel = b.hireLevel;
   // keep the stage blurbs honest when the payout changes
   for (int i = 1; i < D.Stages.Length; i++) D.Stages[i].desc = D.Stages[i].desc.Split(':')[0] + ": +" + Mathf.RoundToInt(D.Stages[i].payout * 100) + "% earnings.";
  }

  public static int XpToNext(int level) => Mathf.Max(10, Mathf.RoundToInt(B.xpBase * Mathf.Pow(B.xpGrowth, Mathf.Max(0, level - 1)) / 5f) * 5);
  public static int FansFor(int level) { var t = B.fansForLevel; if (t == null || t.Length == 0) return 0; return t[Mathf.Clamp(level, 0, t.Length - 1)]; }

  /// <summary>How many of the last N releases share this game's genre, plus how many share its topic. Each one costs sales.</summary>
  public static int Repeats(SaveData s, int genre, int topic, Project skip = null) {
   int n = 0, seen = 0;
   for (int i = s.projects.Count - 1; i >= 0 && seen < B.fatigueWindow; i--) {
    var p = s.projects[i]; if (!p.isPublished || p == skip) continue; seen++;
    if (p.genreId == genre) n++; if (p.topicId == topic) n++;
   }
   return n;
  }
  public static float FatigueMul(int repeats) => Mathf.Max(B.fatigueFloor, 1 - B.fatiguePerRepeat * repeats);
 }
}
