using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>S19 localization (Master design §13): TR / EN. New UI text goes through T(en, tr) so both languages stay in the
 /// code side by side (no missing keys). The choice is kept in PlayerPrefs; English until the player picks Türkçe in Settings.</summary>
 public static class Loc {
  const string KLang = "IF3D.lang";
  public static bool TR {
   get => PlayerPrefs.GetInt(KLang, 0) == 1; // English until the player picks Türkçe (the older screens are English-only)
   set { PlayerPrefs.SetInt(KLang, value ? 1 : 0); PlayerPrefs.Save(); Changed?.Invoke(); }
  }
  public static event System.Action Changed;
  public static string T(string en, string tr) => TR ? tr : en;
  static readonly string[] CatTR = { "Bilgisayarlar", "Masalar", "Sandalyeler", "Mobilya", "Dekor", "Aydınlatma", "Teknoloji", "Duvar Eşyaları", "Premium" };
  static readonly string[] TierTR = { "Sıradan", "Nadir", "Epik", "Efsanevi" };
  public static string Cat(int i) => TR ? CatTR[i] : ShopCat.Names[i];
  public static string Tier(int i) => TR ? TierTR[i] : ShopCat.Tiers[i];
  public static string Layer(FLayer l) => l switch {
   FLayer.Rug => T("Rug", "Halı"), FLayer.Wall => T("Wall", "Duvar"), FLayer.Ceiling => T("Ceiling", "Tavan"), FLayer.Surface => T("Desk top", "Masa üstü"), _ => T("Floor", "Zemin") };
  /// <summary>Rule messages from RoomRules are English; this gives the Turkish line for the common ones.</summary>
  public static string Why(string en) {
   if (en == null || !TR) return en;
   if (en.Contains("reach") || en.Contains("block") || en.Contains("path")) return "Bir sandalyeye ya da kapıya giden yolu kapatıyor.";
   if (en.StartsWith("Overlaps")) return "Başka bir eşyayla çakışıyor.";
   if (en.Contains("Outside")) return "Oda sınırlarının dışında.";
   if (en.Contains("rotation")) return "Bu yön desteklenmiyor.";
   if (en.Contains("on itself")) return "Eşya kendi üstüne konamaz.";
   if (en.Contains("door")) return "Kapının önü boş kalmalı.";
   if (en.Contains("founder")) return "Kurucu masasının alanı boş kalmalı.";
   if (en.Contains("wall") || en.Contains("Wall")) return "Bu eşya bir duvara asılmalı.";
   if (en.Contains("desk") || en.Contains("Desk") || en.Contains("slot")) return "Boş bir masa yuvası gerekiyor.";
   if (en.Contains("cash") || en.Contains("money") || en.Contains("afford")) return "Yeterli paran yok.";
   if (en.Contains("Level")) return en.Replace("Requires Level", "Gereken seviye:");
   return en;
  }
 }
}
