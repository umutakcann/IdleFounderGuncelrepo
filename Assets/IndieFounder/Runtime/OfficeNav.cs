using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
namespace IndieFounder.ThreeD {
 /// <summary>Runtime walkable area for the office: the floor minus every piece of furniture, wall or prop that stands in the way.
 /// Built from renderer bounds (works for any imported pack, no Read/Write meshes needed) and rebuilt when furniture changes.</summary>
 public static class OfficeNav {
  static NavMeshData data; static NavMeshDataInstance inst;
  public static bool Ready { get; private set; }
  public static Vector3 FloorCenter = Vector3.zero; public static Vector2 FloorSize = new Vector2(6, 6);

  public static void Rebuild() {
   var sources = new List<NavMeshBuildSource> {
    new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(FloorSize.x, .1f, FloorSize.y), transform = Matrix4x4.Translate(FloorCenter + new Vector3(0, -.05f, 0)), area = 0 }
   };
   foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) {
    if (!r.enabled || !r.gameObject.activeInHierarchy || r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
    if (r.GetComponentInParent<FounderVisual>() != null || r.GetComponentInParent<FurniturePreview>() != null) continue;
    var b = r.bounds;
    if (b.max.y < .08f || b.min.y > 1.1f) continue;          // rugs, floor boards, plates / ceiling lamps, wall frames
    if (b.size.x > 10.5f || b.size.z > 10.5f) continue;              // wallpaper, huge backdrops
    sources.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = b.size, transform = Matrix4x4.Translate(b.center), area = 1 });
   }
   var s = NavMesh.GetSettingsByID(0);
   s.agentRadius = .17f; s.agentHeight = 1.2f; s.agentClimb = .04f; s.agentSlope = 30; s.minRegionArea = .05f; s.overrideVoxelSize = true; s.voxelSize = .04f;
   var bounds = new Bounds(FloorCenter + new Vector3(0, .6f, 0), new Vector3(FloorSize.x + 1, 2, FloorSize.y + 1));
   if (data == null) { data = NavMeshBuilder.BuildNavMeshData(s, sources, bounds, Vector3.zero, Quaternion.identity); inst = NavMesh.AddNavMeshData(data); }
   else NavMeshBuilder.UpdateNavMeshData(data, s, sources, bounds);
   Ready = true;
  }

  /// <summary>Corners to walk through (excluding the start). null = no navmesh yet; empty = unreachable.</summary>
  public static List<Vector3> Path(Vector3 from, Vector3 to) {
   if (!Ready) return null;
   var pts = new List<Vector3>();
   if (!NavMesh.SamplePosition(to, out var ht, .8f, NavMesh.AllAreas)) return pts;
   var start = NavMesh.SamplePosition(from, out var hf, .8f, NavMesh.AllAreas) ? hf.position : from;
   var p = new NavMeshPath();
   if (NavMesh.CalculatePath(start, ht.position, NavMesh.AllAreas, p) && p.status != NavMeshPathStatus.PathInvalid)
    for (int i = 1; i < p.corners.Length; i++) pts.Add(new Vector3(p.corners[i].x, 0, p.corners[i].z));
   if (pts.Count == 0 && (start - ht.position).sqrMagnitude < .01f) pts.Add(ht.position);
   return pts;
  }

  public static void Clear() { if (inst.valid) inst.Remove(); data = null; Ready = false; }
 }
}
