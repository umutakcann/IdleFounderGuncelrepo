using System;
using System.Globalization;
using System.IO;
using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>S10 on-device event log for the tutorial funnel and pacing (plan: "Ölçüm ve doğrulama").
 /// One JSON line per event in persistentDataPath/events.jsonl: event name, play time, level. No personal data.
 /// Later this feeds Unity Analytics or GameAnalytics.</summary>
 public static class EventLog {
  public static string FilePath => Path.Combine(Application.persistentDataPath, "events.jsonl");
  public static void Log(string evt, SaveData s, string detail = null) {
   if (Game.DryRun || s == null) { Debug.Log("[EventLog] " + evt + (detail != null ? " " + detail : "")); return; }
   try {
    var line = "{\"e\":\"" + evt + "\",\"t\":" + s.playSeconds.ToString("0", CultureInfo.InvariantCulture) + ",\"lvl\":" + s.level
     + (detail != null ? ",\"d\":\"" + detail.Replace("\"", "'") + "\"" : "") + ",\"at\":\"" + DateTime.UtcNow.ToString("s", CultureInfo.InvariantCulture) + "\"}";
    File.AppendAllText(FilePath, line + "\n");
   } catch (Exception e) { Debug.LogWarning("[EventLog] " + e.Message); }
  }
 }
}
