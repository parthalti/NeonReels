using UnityEngine;
using UnityEngine.UI;

namespace NeonReels
{
    /// <summary>Keeps the whole reference box visible on any aspect ratio (landscape, ultrawide,
    /// portrait phone, resized WebGL canvas) by switching CanvasScaler.matchWidthOrHeight.</summary>
    [RequireComponent(typeof(CanvasScaler))]
    public sealed class ResponsiveCanvasScaler : MonoBehaviour
    {
        private CanvasScaler scaler;
        private int lastWidth = -1;
        private int lastHeight = -1;

        private void Awake()
        {
            scaler = GetComponent<CanvasScaler>();
            Apply();
        }

        private void Update()
        {
            if (Screen.width != lastWidth || Screen.height != lastHeight) Apply();
        }

        private void Apply()
        {
            if (scaler == null) scaler = GetComponent<CanvasScaler>();
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(NeonReelsLayout.ReferenceWidth, NeonReelsLayout.ReferenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = NeonReelsLayout.ComputeMatch(lastWidth, lastHeight);
        }
    }
}
