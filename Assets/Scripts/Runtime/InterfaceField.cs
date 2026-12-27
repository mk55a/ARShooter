using UnityEngine;

namespace ARShooter
{
    /// <summary>
    /// Helper for Inspector fields that hold an interface. Dragging a GameObject into a MonoBehaviour field picks
    /// its first script, which may be the wrong one; called from OnValidate this swaps in the component on the
    /// same GameObject that implements the interface.
    /// </summary>
    public static class InterfaceField
    {
        public static MonoBehaviour Resolve<T>(MonoBehaviour current) where T : class
        {
            if (current == null || current is T)
            {
                return current;
            }

            return current.GetComponent<T>() as MonoBehaviour ?? current;
        }
    }
}
