using UnityEngine;
using System.Collections.Generic;
namespace IndieFounder.ThreeD {
 /// <summary>An office character (founder or employee). S07.2: uses a Kenney Mini Character prefab (Resources/IF3D/Characters) with Animator
 /// (idle / walk / sit + typing arms) and walks along the office NavMesh around furniture. Falls back to the procedural stand-in if no prefab exists.</summary>
 public class FounderVisual : MonoBehaviour {
  Transform hips, torso, head, leftArm,rightArm,leftLeg,rightLeg,leftShin,rightShin; float phase; bool seated; public string Status {get;private set;}="Idle";
  Vector3 DeskApproach=new Vector3(-1,0,.18f), Seat=new Vector3(-1,0,.85f); Quaternion SeatRot=Quaternion.identity;
  readonly List<Vector3> path=new List<Vector3>(); Vector3 goal; bool hasGoal;
  Transform model; Animator anim; string modelId;
  public static float SeatLift=.28f; public bool CanSit=true; public const float Speed=1.15f;
  public static readonly string[] OfficeModels={"character-female-a","character-female-b","character-female-c","character-female-d","character-female-e","character-female-f","character-male-a","character-male-b","character-male-c","character-male-d","character-male-e","character-male-f","character-male-g","character-worker"};
  public string ModelId=>modelId;
  public void ConfigureDesk(Vector3 seat){ConfigureDesk(seat,Quaternion.identity);}
  public void ConfigureDesk(Vector3 seat,Quaternion rot){Seat=new Vector3(seat.x,0,seat.z);SeatRot=Quaternion.Euler(0,rot.eulerAngles.y,0);DeskApproach=Seat-SeatRot*Vector3.forward*.67f;seated=false;transform.position=DeskApproach;transform.rotation=SeatRot;path.Clear();hasGoal=false;}
  /// <summary>S19: new seat without teleporting: the character stands up and walks there (path around furniture).</summary>
  public void Retarget(Vector3 seat,Quaternion rot){if(seated)transform.position=DeskApproach;Seat=new Vector3(seat.x,0,seat.z);SeatRot=Quaternion.Euler(0,rot.eulerAngles.y,0);DeskApproach=Seat-SeatRot*Vector3.forward*.67f;seated=false;path.Clear();hasGoal=false;}
  /// <summary>S19: short hop for celebrations (Celebrate animation stand-in).</summary>
  public void Hop(){hopT=.5f;}
  float hopT;
  Transform Joint(Transform parent,string n,Vector3 p){var t=new GameObject(n).transform;t.SetParent(parent,false);t.localPosition=p;return t;}
  void Shape(Transform p,string n,Vector3 pos,Vector3 size,Color color,PrimitiveType type=PrimitiveType.Cube){var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=size;Destroy(o.GetComponent<Collider>());var m=new Material(Shader.Find(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline==null?"Standard":"Universal Render Pipeline/Lit"));m.color=color;o.GetComponent<Renderer>().material=m;}
  public void Init(){transform.position=DeskApproach;var skin=new Color(.72f,.48f,.34f);var shirt=new Color(.22f,.36f,.46f);var pants=new Color(.15f,.18f,.23f);hips=Joint(transform,"Hips",new Vector3(0,.92f,0));torso=Joint(hips,"Torso",Vector3.zero);Shape(torso,"Shirt",new Vector3(0,.23f,0),new Vector3(.38f,.48f,.22f),shirt);head=Joint(torso,"Head",new Vector3(0,.56f,0));Shape(head,"Face",new Vector3(0,.09f,0),new Vector3(.22f,.28f,.22f),skin,PrimitiveType.Sphere);Shape(head,"Hair",new Vector3(0,.19f,-.025f),new Vector3(.23f,.13f,.23f),pants,PrimitiveType.Sphere);
   leftArm=Arm(-1,shirt,skin);rightArm=Arm(1,shirt,skin);leftLeg=Leg(-1,pants,out leftShin);rightLeg=Leg(1,pants,out rightShin);}
  Transform Arm(int side,Color shirt,Color skin){var a=Joint(torso,"Arm",new Vector3(side*.235f,.39f,0));Shape(a,"Sleeve",new Vector3(0,-.14f,0),new Vector3(.12f,.28f,.13f),shirt);Shape(a,"Forearm",new Vector3(0,-.36f,0),new Vector3(.10f,.23f,.10f),skin);return a;}
  Transform Leg(int side,Color pants,out Transform shin){var l=Joint(hips,"Thigh",new Vector3(side*.105f,0,0));Shape(l,"Upper leg",new Vector3(0,-.22f,0),new Vector3(.16f,.44f,.17f),pants);shin=Joint(l,"Knee",new Vector3(0,-.44f,0));Shape(shin,"Lower leg",new Vector3(0,-.20f,0),new Vector3(.13f,.40f,.14f),pants);Shape(shin,"Shoe",new Vector3(0,-.43f,.055f),new Vector3(.15f,.10f,.25f),Color.black);return l;}
  public bool UseModel(string id){if(id==modelId&&model!=null)return true;var p=Resources.Load<GameObject>("IF3D/Characters/"+id);if(p==null)return false;if(model!=null)Destroy(model.gameObject);model=Instantiate(p,transform,false).transform;model.localPosition=Vector3.zero;model.localRotation=Quaternion.identity;anim=model.GetComponentInChildren<Animator>();modelId=id;if(hips!=null)hips.gameObject.SetActive(false);return true;}
  void Animate(int state,bool typing){if(anim==null)return;anim.SetInteger("State",state);if(anim.layerCount>1)anim.SetLayerWeight(1,typing?1:0);}
  public void Step(bool working,bool paused,float dt){
   if(hopT>0){hopT=Mathf.Max(0,hopT-dt);if(model!=null)model.localPosition=new Vector3(0,Mathf.Sin((.5f-hopT)/.5f*Mathf.PI)*.22f,0);}
   if(paused){Animate(seated?2:0,false);return;} phase+=dt;
   if(!working&&seated){seated=false;transform.position=DeskApproach;}
   if(working&&!seated&&(!hasGoal||(goal-DeskApproach).sqrMagnitude>.0001f))GoTo(DeskApproach);
   if(!seated){
    if(path.Count>0){var next=path[0];var d=next-transform.position;d.y=0;
     if(d.magnitude<=.03f){transform.position=new Vector3(next.x,0,next.z);path.RemoveAt(0);}
     else{transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),Mathf.Min(1,dt*12));transform.position=Vector3.MoveTowards(transform.position,new Vector3(next.x,0,next.z),Speed*dt);}
     Status="Walking";Animate(1,false);if(anim==null)Pose(.92f,Mathf.Sin(phase*9)*28,0,false);return;}
    hasGoal=false;
    if(working){seated=true;transform.position=CanSit?Seat+Vector3.up*(anim!=null?SeatLift:0):DeskApproach;transform.rotation=SeatRot;}
    else{Status="Idle";Animate(0,false);if(anim==null)Pose(.92f,0,0,false);return;}
   }
   Status="Working";Animate(CanSit?2:0,true);if(anim==null)Pose(.57f,0,Mathf.Sin(phase*15)*5,true);
  }
  void GoTo(Vector3 p){goal=p;hasGoal=true;path.Clear();var pts=OfficeNav.Path(transform.position,p);if(pts==null)path.Add(p);else path.AddRange(pts);}
  void Pose(float height,float swing,float typing,bool sit){hips.localPosition=new Vector3(0,height,0);leftLeg.localRotation=Quaternion.Euler(sit?-90:swing,0,0);rightLeg.localRotation=Quaternion.Euler(sit?-90:-swing,0,0);leftShin.localRotation=rightShin.localRotation=Quaternion.Euler(sit?90:0,0,0);leftArm.localRotation=Quaternion.Euler(sit?-65+typing:-swing,0,0);rightArm.localRotation=Quaternion.Euler(sit?-65-typing:swing,0,0);}
  public void ApplyLook(Look look){if(look==null)return;UseModel(OfficeModels[Mathf.Abs(look.hair*7+look.face*3+look.outfit*5+look.skin*11+(look.name??"").Length)%OfficeModels.Length]);var skin=new[]{new Color(.91f,.72f,.58f),new Color(.72f,.48f,.34f),new Color(.38f,.23f,.15f)}[Mathf.Clamp(look.skin,0,2)];var shirt=new[]{new Color(.22f,.36f,.46f),new Color(.22f,.42f,.30f),new Color(.38f,.39f,.42f)}[Mathf.Clamp(look.outfit,0,2)];foreach(var r in GetComponentsInChildren<Renderer>()){if(r.name=="Face"||r.name=="Forearm")r.material.color=skin;else if(r.name=="Shirt"||r.name=="Sleeve")r.material.color=shirt;}}
  public void WalkTo(Vector3 point){if(seated)return;GoTo(new Vector3(point.x,0,point.z));}
 }
}
