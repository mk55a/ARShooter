using UnityEngine;
using UnityEngine.UIElements;

namespace ARShooter.UI
{
    /// <summary>Keeps a full-screen, absolutely placed element away from camera cut-outs and rounded corners.</summary>
    public static class SafeArea
    {
        public static void Apply(VisualElement element)
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;
            Rect safe = Screen.safeArea;
            element.style.left = Length.Percent(safe.xMin / Screen.width * 100f);
            element.style.right = Length.Percent((1f - safe.xMax / Screen.width) * 100f);
            element.style.top = Length.Percent((1f - safe.yMax / Screen.height) * 100f);
            element.style.bottom = Length.Percent(safe.yMin / Screen.height * 100f);
        }
    }
}
