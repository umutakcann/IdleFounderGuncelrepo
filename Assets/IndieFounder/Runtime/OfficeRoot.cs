using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>Marks the office room that lives in the scene (editable in the Scene view). Foundation uses it instead of building the room in code.
 /// The settings below let the hand-made scene be the boss: what you delete in the Scene does not come back in Play.</summary>
 public class OfficeRoot : MonoBehaviour {
  [Header("Sahne = oyun")]
  [Tooltip("ON: Play'e basinca sahneye kodla HICBIR esya, masa veya karakter eklenmez; oyun Scene'de ne goruyorsan onu gosterir.")]
  public bool sceneIsFinal = true;
  [Tooltip("Kamera acisi (derece). -45 = sag tarafa bakis, 45 = sol tarafa bakis.")]
  public float cameraYaw = -45f;
  [Tooltip("Oyuncunun ana karakteri (bos birakilirsa sahnedeki animasyonlu karakter otomatik bulunur).")]
  public Transform mainCharacter;
  [Header("Sahne tasarimi (Scene design)")]
  [Tooltip("ON: oyunun baslangic mobilyalari (kanepe, sehpa, kitaplik, bitki) kayittan silinir; senin sahnede koydugun esyalar kullanilir.")]
  public bool removeStarterFurniture = true;
  [Tooltip("ON: calisan masasi kodla olusturulur. OFF: sahnedeki kendi masani kullan (Staff Seat noktasini masanin sandalyesine koy).")]
  public bool buildStaffDesk = false;
  [Tooltip("Kurucunun oturdugu nokta (sandalyenin yeri). Bos birakilirsa varsayilan yer kullanilir.")]
  public Transform founderSeat;
  [Tooltip("Calisanin oturdugu nokta. Bos birakilirsa varsayilan yer kullanilir.")]
  public Transform staffSeat;

  public static readonly Vector3 DefaultStaffSeat = new Vector3(.65f, 0, -1.65f);
  public Quaternion StaffSeatRot => staffSeat != null ? staffSeat.rotation : Quaternion.identity;
  public Quaternion FounderSeatRot => founderSeat != null ? founderSeat.rotation : Quaternion.identity;
  public Vector3 StaffSeat => staffSeat != null ? Flat(staffSeat.position) : DefaultStaffSeat;
  static Vector3 Flat(Vector3 p) => new Vector3(p.x, 0, p.z);
  public bool HasFounderSeat => founderSeat != null;
  public Vector3 FounderSeat => founderSeat != null ? Flat(founderSeat.position) : Vector3.zero;
 }
}
