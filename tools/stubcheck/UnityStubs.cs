// Hand-written MINIMAL stand-ins for the Unity APIs used by NeonReels. They exist only so Mono's
// compiler can type-check our scripts. They are NOT Unity, do not behave like Unity, and a pass
// here is NOT evidence that the project compiles in the Unity Editor.
#pragma warning disable 0067, 0169, 0649, 0414
using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine
{
    public class SerializeField : Attribute { }
    public class HeaderAttribute : Attribute { public HeaderAttribute(string s) { } }
    public class RangeAttribute : Attribute { public RangeAttribute(float a, float b) { } }
    public class RequireComponent : Attribute { public RequireComponent(Type t) { } }
    public struct Vector2 { public float x, y; public Vector2(float x, float y) { this.x = x; this.y = y; }
        public static Vector2 zero { get { return new Vector2(0, 0); } } public static Vector2 one { get { return new Vector2(1, 1); } }
        public static bool operator ==(Vector2 a, Vector2 b) { return a.x == b.x && a.y == b.y; } public static bool operator !=(Vector2 a, Vector2 b) { return !(a == b); }
        public override bool Equals(object o) { return false; } public override int GetHashCode() { return 0; } }
    public struct Vector3 { public float x, y, z; public static Vector3 one { get { return new Vector3(); } }
        public static Vector3 operator *(Vector3 a, float f) { return a; }
        public static bool operator ==(Vector3 a, Vector3 b) { return true; } public static bool operator !=(Vector3 a, Vector3 b) { return false; }
        public override bool Equals(object o) { return false; } public override int GetHashCode() { return 0; } }
    public struct Color { public float r, g, b, a; public Color(float r, float g, float b, float a) { this.r = r; this.g = g; this.b = b; this.a = a; } public Color(float r, float g, float b) { this.r = r; this.g = g; this.b = b; a = 1; }
        public static Color white { get { return new Color(1, 1, 1, 1); } } public static Color Lerp(Color a, Color b, float t) { return a; } }
    public struct Rect { public float width, height; }
    public static class Mathf { public const float PI = 3.14159274f;
        public static float Round(float f) { return f; } public static float Lerp(float a, float b, float t) { return a; }
        public static float Clamp01(float f) { return f; } public static float Abs(float f) { return f; } public static float Sin(float f) { return f; }
        public static int RoundToInt(float f) { return 0; } }
    public static class Time { public static float deltaTime, unscaledDeltaTime; }
    public static class Screen { public static int width, height; }
    public static class Random { public static int Range(int a, int b) { return a; } }
    public static class Debug { public static void Log(object o) { } public static void LogError(object o) { } }
    public static class Application { public static bool isBatchMode; }
    public static class Resources { public static T GetBuiltinResource<T>(string p) where T : Object { return null; }
        public static T[] FindObjectsOfTypeAll<T>() where T : Object { return null; } }
    public class Object { public string name; public int GetInstanceID() { return 0; }
        public static T FindObjectOfType<T>() where T : Object { return null; } public static T[] FindObjectsOfType<T>() where T : Object { return null; }
        public static implicit operator bool(Object o) { return o != null; } }
    public class Coroutine { }
    public class YieldInstruction { }
    public class WaitForSeconds : YieldInstruction { public WaitForSeconds(float s) { } }
    public class Component : Object { public Transform transform; public GameObject gameObject; public T GetComponent<T>() { return default(T); }
        public T GetComponentInChildren<T>() { return default(T); } }
    public class Behaviour : Component { }
    public class MonoBehaviour : Behaviour {
        public Coroutine StartCoroutine(IEnumerator r) { return null; } public void StopCoroutine(Coroutine c) { } public void StopAllCoroutines() { } }
    public class Transform : Component { public Vector3 localScale; public int childCount; public void SetParent(Transform p, bool worldPositionStays) { } public int GetSiblingIndex() { return 0; } }
    public class RectTransform : Transform { public Vector2 anchoredPosition, sizeDelta, anchorMin, anchorMax, offsetMin, offsetMax, pivot; }
    public class GameObject : Object { public Transform transform; public string tag; public Scene2 scene;
        public GameObject() { } public GameObject(string n, params Type[] t) { }
        public void SetActive(bool b) { } public T AddComponent<T>() where T : Component { return null; }
        public T GetComponent<T>() { return default(T); } public static GameObject Find(string n) { return null; } }
    public class Scene2 { public bool IsValid() { return true; } }
    public class Sprite : Object { public Rect rect; }
    public class Font : Object { public static Font CreateDynamicFontFromOSFont(string n, int s) { return null; } }
    public enum FontStyle { Normal, Bold }
    public enum TextAnchor { MiddleCenter }
    public enum HorizontalWrapMode { Overflow } public enum VerticalWrapMode { Overflow }
    public enum RenderMode { ScreenSpaceOverlay } public enum CameraClearFlags { SolidColor }
    public enum FilterMode { Bilinear } public enum TextureWrapMode { Clamp }
    public enum ColorSpace { Gamma }
    public class Canvas : Behaviour { public RenderMode renderMode; }
    public class Camera : Behaviour { public CameraClearFlags clearFlags; public Color backgroundColor; public bool orthographic; public float depth; public static Camera main; }
}
namespace UnityEngine.SceneManagement { public struct Scene { } public enum LoadSceneMode { Single } public struct LoadSceneParameters { public LoadSceneParameters(LoadSceneMode m) { } } }
namespace UnityEngine.TestTools {
    public class UnityTestAttribute : Attribute { } public class UnitySetUpAttribute : Attribute { }
    public interface IPrebuildSetup { void Setup(); } public class PrebuildSetupAttribute : Attribute { public PrebuildSetupAttribute(Type t) { } }
    public static class LogAssert { public static void NoUnexpectedReceived() { } }
}
namespace UnityEngine.Events { public class UnityEvent { public void AddListener(Action a) { } public void RemoveListener(Action a) { } public void Invoke() { } } }
namespace UnityEngine.EventSystems { public class EventSystem : MonoBehaviour { } public class StandaloneInputModule : MonoBehaviour { } }
namespace UnityEngine.UI {
    public class Graphic : MonoBehaviour { public Color color; public bool raycastTarget; public RectTransform rectTransform; }
    public class Image : Graphic { public Sprite sprite; public bool preserveAspect; }
    public class Text : Graphic { public string text; public Font font; public int fontSize; public FontStyle fontStyle; public TextAnchor alignment;
        public HorizontalWrapMode horizontalOverflow; public VerticalWrapMode verticalOverflow; }
    public class Shadow : MonoBehaviour { public Color effectColor; public Vector2 effectDistance; } public class Outline : Shadow { }
    public class RectMask2D : MonoBehaviour { } public class GraphicRaycaster : MonoBehaviour { }
    public struct ColorBlock { public Color disabledColor; }
    public struct Navigation { public enum Mode { None } public Mode mode; }
    public class Selectable : MonoBehaviour { public enum Transition { None, ColorTint } public bool interactable; public Graphic targetGraphic; public Transition transition; public ColorBlock colors; public Navigation navigation; }
    public class Button : Selectable { public UnityEngine.Events.UnityEvent onClick; }
    public class CanvasScaler : MonoBehaviour { public enum ScaleMode { ScaleWithScreenSize } public enum ScreenMatchMode { MatchWidthOrHeight }
        public ScaleMode uiScaleMode; public Vector2 referenceResolution; public ScreenMatchMode screenMatchMode; public float matchWidthOrHeight; }
}
namespace UnityEditor {
    public class MenuItem : Attribute { public MenuItem(string s) { } }
    public class SerializedProperty { public int arraySize; public int enumValueIndex; public UnityEngine.Object objectReferenceValue; public SerializedProperty GetArrayElementAtIndex(int i) { return null; } }
    public class SerializedObject { public SerializedObject(UnityEngine.Object o) { } public SerializedProperty FindProperty(string n) { return null; } public void ApplyModifiedPropertiesWithoutUndo() { } }
    public class AssetImporter : UnityEngine.Object { public static AssetImporter GetAtPath(string p) { return null; } }
    public enum TextureImporterType { Sprite } public enum SpriteImportMode { Single } public enum TextureImporterCompression { Uncompressed } public enum SpriteMeshType { FullRect } public enum SpriteAlignment { Center }
    public class TextureImporterSettings { public SpriteMeshType spriteMeshType; public int spriteAlignment; }
    public class TextureImporter : AssetImporter { public TextureImporterType textureType; public SpriteImportMode spriteImportMode; public float spritePixelsPerUnit; public bool mipmapEnabled, alphaIsTransparency, sRGBTexture, isReadable;
        public UnityEngine.FilterMode filterMode; public UnityEngine.TextureWrapMode wrapMode; public int maxTextureSize; public TextureImporterCompression textureCompression;
        public void ReadTextureSettings(TextureImporterSettings s) { } public void SetTextureSettings(TextureImporterSettings s) { } public void SaveAndReimport() { } }
    public static class AssetDatabase { public static void Refresh() { } public static string[] FindAssets(string f, string[] folders) { return null; } public static string GUIDToAssetPath(string g) { return null; }
        public static T LoadAssetAtPath<T>(string p) where T : UnityEngine.Object { return null; } public static void SaveAssets() { } }
    public class SceneAsset : UnityEngine.Object { }
    public class EditorBuildSettingsScene { public string path; public bool enabled; public EditorBuildSettingsScene(string p, bool e) { } }
    public static class EditorBuildSettings { public static EditorBuildSettingsScene[] scenes; }
    public static class EditorUtility { public static bool DisplayDialog(string a, string b, string c) { return true; } }
    public enum BuildTarget { WebGL, StandaloneWindows64, StandaloneLinux64, StandaloneOSX } public enum BuildTargetGroup { Standalone } public enum BuildOptions { None }
    public enum WebGLCompressionFormat { Disabled }
    public static class PlayerSettings { public static UnityEngine.ColorSpace colorSpace; public static string companyName, productName; public static bool runInBackground; public static int defaultScreenWidth, defaultScreenHeight;
        public static class WebGL { public static WebGLCompressionFormat compressionFormat; } }
    public struct BuildPlayerOptions { public string[] scenes; public string locationPathName; public BuildTarget target; public BuildTargetGroup targetGroup; public BuildOptions options; }
    public static class BuildPipeline { public static UnityEditor.Build.Reporting.BuildReport BuildPlayer(BuildPlayerOptions o) { return null; } public static BuildTargetGroup GetBuildTargetGroup(BuildTarget t) { return BuildTargetGroup.Standalone; } }
}
namespace UnityEditor.Build.Reporting {
    public enum BuildResult { Succeeded, Failed }
    public class BuildSummary { public BuildResult result; public string outputPath; public ulong totalSize; public int totalErrors; }
    public class BuildReport { public BuildSummary summary; }
}
namespace UnityEditor.SceneManagement {
    public enum NewSceneSetup { EmptyScene } public enum NewSceneMode { Single } public enum OpenSceneMode { Single }
    public static class EditorSceneManager {
        public static UnityEngine.SceneManagement.Scene NewScene(NewSceneSetup s, NewSceneMode m) { return default(UnityEngine.SceneManagement.Scene); }
        public static bool SaveScene(UnityEngine.SceneManagement.Scene s, string p) { return true; }
        public static UnityEngine.SceneManagement.Scene OpenScene(string p, OpenSceneMode m) { return default(UnityEngine.SceneManagement.Scene); }
        public static IEnumerator LoadSceneAsyncInPlayMode(string p, UnityEngine.SceneManagement.LoadSceneParameters l) { yield break; } }
}
// NUnit 3 attribute that the locally installed NUnit 2.6 lacks (Unity's Test Framework ships NUnit 3.5).
namespace NUnit.Framework { public class OneTimeSetUpAttribute : System.Attribute { } }
