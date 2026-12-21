// Minimal API-shaped stubs of UnityEngine / UIElements / UnityEditor used ONLY to type-check UI01 code outside Unity.
using System; using System.Collections.Generic;
namespace UnityEngine {
  public struct Color { public float r,g,b,a; public Color(float r,float g,float b,float a=1){this.r=r;this.g=g;this.b=b;this.a=a;} }
  public struct Vector2 { public float x,y; public Vector2(float x,float y){this.x=x;this.y=y;}
    public static Vector2 operator +(Vector2 a, Vector2 b)=>new Vector2(a.x+b.x,a.y+b.y); public static Vector2 operator *(Vector2 a,float d)=>new Vector2(a.x*d,a.y*d);
    public static implicit operator Vector2(Vector3 v)=>new Vector2(v.x,v.y); }
  public struct Vector3 { public float x,y,z; public Vector3(float x,float y,float z=0){this.x=x;this.y=y;this.z=z;} public static Vector3 operator +(Vector3 a, Vector3 b)=>new Vector3(a.x+b.x,a.y+b.y,a.z+b.z); }
  public struct Vector2Int { public int x,y; public Vector2Int(int x,int y){this.x=x;this.y=y;} public static bool operator ==(Vector2Int a,Vector2Int b)=>a.x==b.x&&a.y==b.y; public static bool operator !=(Vector2Int a,Vector2Int b)=>!(a==b); public override bool Equals(object o)=>o is Vector2Int v&&v==this; public override int GetHashCode()=>x^y; }
  public struct Rect { public float x,y,width,height; public Vector2 center=>new Vector2(x+width/2,y+height/2); public static bool operator ==(Rect a,Rect b)=>a.x==b.x&&a.y==b.y&&a.width==b.width&&a.height==b.height; public static bool operator !=(Rect a,Rect b)=>!(a==b); public override bool Equals(object o)=>o is Rect r&&r==this; public override int GetHashCode()=>0; }
  public class Object { public string name; } public class ScriptableObject : Object { public static T CreateInstance<T>() where T: ScriptableObject, new() => new T(); }
  public class Texture2D : Object {} public class Component : Object { public GameObject gameObject; public T GetComponent<T>() => default; }
  public class Behaviour : Component { public bool enabled; public bool isActiveAndEnabled { get; } } public class MonoBehaviour : Behaviour {}
  public static class Application { public static bool isBatchMode; }
  public class Camera : Behaviour {} public class Light : Behaviour {}
  public class GameObject : Object {
    public T GetComponent<T>() => default;
    public GameObject(string n=null){} public T AddComponent<T>() where T: Component, new() => new T();
    public bool activeInHierarchy { get; }
    public T[] GetComponentsInChildren<T>() => Array.Empty<T>();
  }
  public static class Mathf { public const float PI=3.14159265f; public static float Min(float a,float b)=>Math.Min(a,b); public static float Clamp01(float v)=>v<0?0:v>1?1:v; public static float Cos(float f)=>(float)Math.Cos(f); public static float Sin(float f)=>(float)Math.Sin(f); }
  public static class Screen { public static Rect safeArea; public static int width, height; }
  public static class Time { public static double unscaledTimeAsDouble; public static float unscaledTime; }
  public static class Debug { public static void Log(object o){} public static void LogError(object o){} }
  public static class Resources { public static T Load<T>(string p) where T: Object => default; }
  public static class PlayerPrefs { public static bool HasKey(string k) => false;
    public static string GetString(string k) => ""; public static void SetString(string k, string v) {}
    public static void Save() {} public static int GetInt(string k,int d)=>d; public static void SetInt(string k,int v){} }
  public static class QualitySettings { public static int GetQualityLevel()=>0; }
  public class TooltipAttribute : Attribute { public TooltipAttribute(string s){} }
  public class RequireComponent : Attribute { public RequireComponent(Type t){} }
}
namespace UnityEngine.UIElements {
  using UnityEngine;
  public class UxmlElementAttribute : Attribute {} public class UxmlAttributeAttribute : Attribute {}
  public enum PickingMode { Position, Ignore } public enum DisplayStyle { Flex, None } public enum WhiteSpace { Normal, NoWrap }
  public enum FlexDirection { Column, Row } public enum Justify { FlexStart, FlexEnd, Center, SpaceBetween } public enum Align { Auto, FlexStart, Center, FlexEnd, Stretch }
  public enum Wrap { NoWrap, Wrap } public enum Position { Relative, Absolute } public enum StyleKeyword { Undefined, Null, Auto, None, Initial }
  public enum ScrollViewMode { Vertical, Horizontal } public enum LineCap { Butt, Round } public enum LineJoin { Miter, Round }
  public enum PanelScaleMode { ConstantPixelSize, ScaleWithScreenSize } public enum PanelScreenMatchMode { MatchWidthOrHeight }
  public struct Length { public static Length Percent(float v)=>default; public static implicit operator Length(float v)=>default; }
  public struct StyleLength { public static implicit operator StyleLength(float v)=>default; public static implicit operator StyleLength(Length v)=>default; public static implicit operator StyleLength(StyleKeyword k)=>default; }
  public struct StyleFloat { public static implicit operator StyleFloat(float v)=>default; }
  public struct StyleColor { public StyleColor(Color c){} public static implicit operator StyleColor(Color c)=>default; public static implicit operator StyleColor(StyleKeyword k)=>default; }
  public struct StyleBackground { public StyleBackground(Texture2D t){} }
  public struct StyleEnum<T> where T: struct { public T value; public static implicit operator StyleEnum<T>(T v)=>default; }
  public interface IStyle { StyleLength width{get;set;} StyleLength height{get;set;} StyleLength left{get;set;} StyleLength top{get;set;}
    StyleLength marginTop{get;set;} StyleLength marginBottom{get;set;} StyleLength paddingLeft{get;set;} StyleLength paddingRight{get;set;} StyleLength paddingTop{get;set;} StyleLength paddingBottom{get;set;}
    StyleFloat flexGrow{get;set;} StyleLength fontSize{get;set;} StyleEnum<DisplayStyle> display{get;set;} StyleEnum<WhiteSpace> whiteSpace{get;set;}
    StyleEnum<FlexDirection> flexDirection{get;set;} StyleEnum<Justify> justifyContent{get;set;} StyleEnum<Align> alignItems{get;set;} StyleEnum<Wrap> flexWrap{get;set;}
    StyleEnum<Position> position{get;set;} StyleColor backgroundColor{get;set;} StyleBackground backgroundImage{get;set;} }
  public interface IResolvedStyle { DisplayStyle display{get;} Color color{get;} }
  public interface IVisualElementScheduledItem { IVisualElementScheduledItem Every(long ms); void Pause(); IVisualElementScheduledItem StartingIn(long ms); }
  public interface IVisualElementScheduler { IVisualElementScheduledItem Execute(Action a); }
  public class EventBase { public void StopPropagation(){} } public class EventBase<T> : EventBase where T: EventBase<T>, new() {}
  public class ClickEvent : EventBase<ClickEvent> {} public class NavigationSubmitEvent : EventBase<NavigationSubmitEvent> {}
  public class PointerEnterEvent : EventBase<PointerEnterEvent> { public Vector3 position; } public class PointerLeaveEvent : EventBase<PointerLeaveEvent> {}
  public class AttachToPanelEvent : EventBase<AttachToPanelEvent> {} public class DetachFromPanelEvent : EventBase<DetachFromPanelEvent> {}
  public class ChangeEvent<T> : EventBase<ChangeEvent<T>> { public T newValue, previousValue; }
  public delegate void EventCallback<T>(T evt);
  public class StyleSheet : Object {} public class VisualElementStyleSheetSet { public bool Contains(StyleSheet s)=>false; public void Add(StyleSheet s){} }
  public class Painter2D { public Color strokeColor, fillColor; public float lineWidth; public LineCap lineCap; public LineJoin lineJoin;
    public void BeginPath(){} public void MoveTo(Vector2 p){} public void LineTo(Vector2 p){} public void Arc(Vector2 c,float r,Angle a,Angle b){} public void ClosePath(){} public void Stroke(){} public void Fill(){} }
  public struct Angle { public static Angle Degrees(float d)=>default; }
  public class MeshGenerationContext { public Painter2D painter2D; }
  public interface IPanel { VisualElement visualTree{get;} }
  public class UQueryBuilder<T> where T: VisualElement { public List<T> ToList()=>new List<T>(); }
  public class VisualElement {
    public string name; public string tooltip; public bool focusable; public PickingMode pickingMode;
    public IStyle style; public IResolvedStyle resolvedStyle; public IVisualElementScheduler schedule; public IPanel panel; public Rect layout; public Rect contentRect;
    public VisualElement parent; public int childCount; public VisualElement this[int i]=>null; public VisualElement contentContainer; public bool enabledSelf;
    public VisualElementStyleSheetSet styleSheets; public Action<MeshGenerationContext> generateVisualContent;
    public void Add(VisualElement c){} public void Clear(){} public void AddToClassList(string c){} public void RemoveFromClassList(string c){}
    public void EnableInClassList(string c,bool e){} public bool ClassListContains(string c)=>false; public void BringToFront(){} public void RemoveFromHierarchy(){}
    public void SetEnabled(bool v){} public void MarkDirtyRepaint(){}
    public void RegisterCallback<T>(EventCallback<T> cb) where T: EventBase<T>, new() {}
  }
  public static class UQueryExtensions {
    public static UQueryBuilder<T> Query<T>(this VisualElement e, string name=null, string className=null) where T: VisualElement => new UQueryBuilder<T>();
    public static T Q<T>(this VisualElement e, string name=null, string className=null) where T: VisualElement => null;
    public static VisualElement Q(this VisualElement e, string name=null, string className=null) => null;
  }
  public class TextElement : VisualElement { public string text; }
  public class Label : TextElement { public Label(){} public Label(string t){} }
  public class Button : TextElement { public event Action clicked; }
  public interface INotifyValueChanged<T> { T value{get;set;} void SetValueWithoutNotify(T v); }
  public class BaseField<T> : VisualElement, INotifyValueChanged<T> { public T value{get;set;} public void SetValueWithoutNotify(T v){} }
  public static class NotifyValueChangedExtensions { public static bool RegisterValueChangedCallback<T>(this INotifyValueChanged<T> c, EventCallback<ChangeEvent<T>> cb)=>true; }
  public class TextField : BaseField<string> { public TextField(string label){} public int maxLength; }
  public class DropdownField : BaseField<string> { public DropdownField(string label, List<string> choices, int defaultIndex){} public List<string> choices; public int index; }
  public class Slider : BaseField<float> { public Slider(string label, float lo, float hi){} }
  public class Toggle : BaseField<bool> { public Toggle(string label){} }
  public class ScrollView : VisualElement { public ScrollView(){} public ScrollView(ScrollViewMode m){} }
  public class UIDocument : MonoBehaviour { public VisualElement rootVisualElement; public PanelSettings panelSettings; }
  public class PanelSettings : ScriptableObject { public PanelScaleMode scaleMode; public Vector2Int referenceResolution; public PanelScreenMatchMode screenMatchMode; public float match; }
}
namespace UnityEditor {
  public class MenuItem : Attribute { public MenuItem(string p){} }
  public class SceneAsset : UnityEngine.Object {}
  public class InitializeOnLoadMethodAttribute : Attribute {}
  public class EditorBuildSettingsScene { public EditorBuildSettingsScene(string path, bool enabled){} }
  public static class EditorBuildSettings { public static EditorBuildSettingsScene[] scenes = Array.Empty<EditorBuildSettingsScene>(); }
  public static class EditorApplication {
    public static bool isPlaying, isPlayingOrWillChangePlaymode, isCompiling, isUpdating;
    public static Action delayCall;
  }
  public static class AssetDatabase {
    public static T LoadAssetAtPath<T>(string p) where T: UnityEngine.Object => default;
    public static string GetAssetPath(UnityEngine.Object o) => "";
    public static void CreateAsset(UnityEngine.Object o,string p){} public static void SaveAssets(){}
  }
}
namespace UnityEngine.SceneManagement {
  public struct Scene { public bool IsValid() => true; public bool isDirty, isLoaded; public string path; public GameObject[] GetRootGameObjects() => Array.Empty<GameObject>(); }
  public static class SceneManager { public static int sceneCount; public static Scene GetActiveScene() => default; }
}
namespace UnityEditor.SceneManagement {
  using UnityEngine.SceneManagement;
  public enum NewSceneSetup { EmptyScene, DefaultGameObjects } public enum NewSceneMode { Single, Additive }
  public static class EditorSceneManager {
    public static SceneAsset playModeStartScene;
    public static bool SaveCurrentModifiedScenesIfUserWantsTo()=>true;
    public static Scene OpenScene(string path)=>default;
    public static Scene NewScene(NewSceneSetup s, NewSceneMode m)=>default;
    public static bool SaveScene(Scene s,string p)=>true;
  }
}

// The camera and procedural scene are verified separately from this interface check.
namespace IndieFounder.UI01.Demo {
  public sealed class IFOfficeView {
    public static IFOfficeView Mount(UnityEngine.GameObject host) => null;
    public void SetMenuPreview(bool preview) {}
    public void Refresh(int expansion, int style, int team, int[] slots) {}
  }
}
