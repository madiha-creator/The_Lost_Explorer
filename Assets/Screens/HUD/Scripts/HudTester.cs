using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>
    /// For testing only. A button for each flag, and buttons for the health, a reset and a late start.
    /// Esc opens the pause menu, to check that H does nothing then.
    /// </summary>
    [RequireComponent(typeof(HudController), typeof(PauseMenuController))]
    public sealed class HudTester : MonoBehaviour
    {
        private const int MaxHealth = 5;
        private const int Rows = 7;

        private readonly List<Button> buttons = new List<Button>();
        private HudController hud;
        private ProgressManager progress;
        private GameObject canvas;
        private int health = MaxHealth;

        private void OnEnable()
        {
            hud = GetComponent<HudController>();
            progress = FindAnyObjectByType<ProgressManager>();
            hud.SetHealth(health, MaxHealth);

            WoodStyle.MakeEventSystemIfMissing();
            canvas = WoodStyle.MakeCanvas("HudTestCanvas", 50);
            foreach (GameFlag value in Enum.GetValues(typeof(GameFlag)))
            {
                GameFlag flag = value;
                AddButton(flag.ToString(), () => SetFlag(flag));
            }
            AddButton("Reset the game", ResetGame);
            AddButton("Health -1", () => ChangeHealth(-1));
            AddButton("Health +1", () => ChangeHealth(1));
            AddButton("HUD off / on", () => hud.enabled = !hud.enabled);
        }

        private void OnDisable()
        {
            foreach (Button button in buttons)
                if (button != null) button.onClick.RemoveAllListeners();
            buttons.Clear();
            if (canvas != null) Destroy(canvas);
        }

        // Two columns on the left. The HUD is on the right.
        private void AddButton(string label, UnityAction onClick)
        {
            float left = 0.02f + buttons.Count / Rows * 0.22f;
            float top = 0.96f - buttons.Count % Rows * 0.08f;
            buttons.Add(WoodStyle.MakeWoodButton(canvas.transform, label,
                new Vector2(left, top - 0.065f), new Vector2(left + 0.20f, top), onClick));
        }

        private void SetFlag(GameFlag flag)
        {
            if (progress != null) progress.State.Set(flag);
            else Debug.LogWarning("[HudTest] There is no ProgressManager in this scene.", this);
        }

        private void ResetGame()
        {
            if (progress != null) progress.ResetProgress();
        }

        private void ChangeHealth(int change)
        {
            health = Mathf.Clamp(health + change, 0, MaxHealth);
            hud.SetHealth(health, MaxHealth);
        }
    }
}
