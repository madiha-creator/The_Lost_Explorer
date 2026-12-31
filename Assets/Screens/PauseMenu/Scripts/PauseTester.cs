using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>
    /// For testing only. Shows the game time, and opens two other screens to check that Esc does not open the pause
    /// menu over them. One of them closes with Esc.
    /// </summary>
    [RequireComponent(typeof(PauseMenuController), typeof(DialogueController))]
    public sealed class PauseTester : MonoBehaviour
    {
        private TestButtons buttons;
        private Text timeText;
        private GameObject escScreen;

        private void OnEnable()
        {
            buttons = new TestButtons();
            buttons.Add("Open a dialogue", () => GetComponent<DialogueController>().ShowById("game_over"));
            buttons.Add("Open an Esc screen", OpenEscScreen);
            timeText = WoodStyle.MakeText(buttons.Root, "", 40, new Vector2(0.04f, 0.88f), new Vector2(0.60f, 0.96f),
                WoodStyle.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
        }

        private void OnDisable()
        {
            CloseEscScreen();
            buttons.Remove();
        }

        private void Update()
        {
            timeText.text = "Game time: " + Time.timeSinceLevelLoad.ToString("0.0");
            if (escScreen != null && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseEscScreen();
        }

        private void OpenEscScreen()
        {
            if (escScreen != null) return;
            Image panel = WoodStyle.MakeWoodPanel(buttons.Root, "EscScreen", new Vector2(0.25f, 0.40f), new Vector2(0.65f, 0.60f));
            WoodStyle.MakeText(panel.transform, "Press Esc to close me", 40, Vector2.zero, Vector2.one,
                WoodStyle.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            escScreen = panel.gameObject;
            UiLock.Open(this);
        }

        private void CloseEscScreen()
        {
            if (escScreen != null) Destroy(escScreen);
            escScreen = null;
            UiLock.Close(this);
        }
    }
}
