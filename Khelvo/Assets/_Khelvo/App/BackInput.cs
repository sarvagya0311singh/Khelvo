using UnityEngine.InputSystem;

namespace Khelvo.App
{
    /// <summary>Android's back button and back gesture arrive as the Escape key.</summary>
    public static class BackInput
    {
        public static bool WasPressed => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    }
}
