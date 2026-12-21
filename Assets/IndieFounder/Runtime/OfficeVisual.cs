using UnityEngine;
using System.Collections.Generic;
namespace IndieFounder.ThreeD {
 public static class OfficeVisual {
  static readonly Dictionary<Color,Material> mats=new Dictionary<Color,Material>();
  public static Material Mat(Color c){if(mats.TryGetValue(c,out var m)&&m!=null)return m;var shader=Shader.Find(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline==null?"Standard":"Universal Render Pipeline/Lit");m=new Material(shader);m.color=c;mats[c]=m;return m;}
  public static Color C(float r,float g,float b)=>new Color(r,g,b);
  public static void Part(Transform root,string name,Vector3 pos,Vector3 size,Color c,PrimitiveType type=PrimitiveType.Cube){var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(root,false);o.transform.localPosition=pos;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=Mat(c);}
  public static void B(Transform r,string n,float x,float y,float z,float w,float h,float d,Color c)=>Part(r,n,new Vector3(x,y,z),new Vector3(w,h,d),c);
  public static void StaffDesk(Transform r,Vector3 seat){
   var oak=C(.54f,.36f,.22f);var dark=C(.12f,.16f,.19f);var teal=C(.16f,.34f,.35f);
   float x=seat.x,z=seat.z;
   B(r,"Staff desk",x,.76f,z+.8f,1.25f,.08f,.65f,oak);
   foreach(float dx in new[]{-.54f,.54f})foreach(float dz in new[]{.53f,1.07f})B(r,"Leg",x+dx,.36f,z+dz,.055f,.72f,.055f,dark);
   B(r,"Monitor",x,1.12f,z+1,.55f,.35f,.06f,dark);B(r,"Screen",x,1.12f,z+.96f,.50f,.30f,.015f,C(.22f,.45f,.52f));B(r,"Stand",x,.91f,z+1,.07f,.22f,.07f,dark);
   B(r,"Keyboard",x,.82f,z+.65f,.42f,.025f,.15f,dark);B(r,"Seat",x,.47f,z,.48f,.11f,.46f,teal);B(r,"Back",x,.78f,z-.21f,.48f,.54f,.09f,teal);B(r,"Stem",x,.23f,z,.12f,.44f,.12f,dark);
  }
  public static void Build(Transform r){
   var oak=C(.54f,.36f,.22f);var cream=C(.85f,.83f,.77f);var black=C(.10f,.13f,.15f);var metal=C(.28f,.32f,.35f);var teal=C(.16f,.34f,.35f);var white=C(.91f,.92f,.89f);
   B(r,"Foundation",0,-.15f,0,6,.28f,6,black);
   for(int i=0;i<12;i++)for(int j=0;j<6;j++)B(r,"Oak plank",-2.75f+i*.5f,-.015f,-2.5f+j, .495f,.03f,.995f,C(.48f+((i*7+j*3)%5)*.025f,.32f+((i+j)%3)*.018f,.20f));
   B(r,"West wall",-3,1.35f,0,.14f,2.7f,6,cream);
   B(r,"Window lower wall",0,.48f,3,6,.96f,.14f,cream);B(r,"Window header",0,2.5f,3,6,.4f,.14f,cream);
   B(r,"North left",-2.1f,1.63f,3,1.8f,1.34f,.14f,cream);B(r,"North right",2.1f,1.63f,3,1.8f,1.34f,.14f,cream);
   foreach(float x in new[]{-1.2f,0f,1.2f})B(r,"Window mullion",x,1.63f,3,.07f,1.34f,.18f,white);
   B(r,"Window sill",0,.98f,2.96f,2.5f,.09f,.28f,white);B(r,"Window top",0,2.28f,3,2.5f,.08f,.18f,white);
   B(r,"Baseboard west",-2.91f,.07f,0,.04f,.14f,6,white);B(r,"Baseboard north",0,.07f,2.91f,6,.14f,.04f,white);
   B(r,"Desk",-1,.76f,1.65f,1.65f,.08f,.8f,oak);foreach(float x in new[]{-1.72f,-.28f})foreach(float z in new[]{1.33f,1.97f})B(r,"Desk leg",x,.36f,z,.055f,.72f,.055f,metal);
   B(r,"Monitor",-1,1.12f,1.91f,.58f,.35f,.06f,black);B(r,"Display",-1,1.12f,1.875f,.53f,.30f,.012f,C(.22f,.45f,.52f));B(r,"Stand",-1,.91f,1.94f,.06f,.22f,.06f,metal);B(r,"Stand foot",-1,.82f,1.91f,.25f,.03f,.17f,black);
   B(r,"Keyboard",-1,.82f,1.48f,.43f,.025f,.15f,black);B(r,"Mouse",-.68f,.83f,1.48f,.075f,.035f,.11f,black);B(r,"PC tower",-.42f,.29f,1.8f,.22f,.55f,.45f,black);
   B(r,"Chair seat",-1,.47f,.85f,.48f,.11f,.46f,teal);B(r,"Chair back",-1,.78f,.64f,.48f,.54f,.09f,teal);Part(r,"Chair stem",new Vector3(-1,.23f,.85f),new Vector3(.09f,.22f,.09f),metal,PrimitiveType.Cylinder);B(r,"Chair base",-1,.09f,.85f,.55f,.05f,.08f,black);B(r,"Chair base",-1,.09f,.85f,.08f,.05f,.55f,black);
   B(r,"Rug",.95f,.015f,-.85f,2.35f,.03f,2.0f,teal);
   // S06: sofa, coffee table, bookshelf and plant are now movable starter furniture (FurnitureVisual).
  }
 }
}
