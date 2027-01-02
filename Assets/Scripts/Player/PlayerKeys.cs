using UnityEngine.InputSystem;

namespace LostExplorer
{
    /// <summary>The kick keys, in one place. The movement, the animation and the guardian fight all read them here.</summary>
    public static class PlayerKeys
    {
        /// <summary>
        /// True in the frame in which K or the left mouse button goes down. Both together are one kick.
        /// Never while a screen is open, or in the frame in which it closes. J only opens the journal.
        /// </summary>
        public static bool KickPressed
        {
            get
            {
                if (UiLock.IsBusy) return false;
                return (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
                    || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
            }
        }
    }
}
