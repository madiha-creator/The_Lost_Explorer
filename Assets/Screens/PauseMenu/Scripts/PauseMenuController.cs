using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>
    /// The pause menu. Put one in the game scene. Esc opens and closes it, but not while another screen is open.
    /// Time stops while it is open.
    /// </summary>
    public sealed class PauseMenuController : MonoBehaviour
    {
        private readonly PauseLogic logic = new PauseLogic();

        private ScreenCanvas canvas;
        private GameObject menuPage;
        private GameObject settingsPage;

        public bool IsOpen => logic.IsOpen;

        private void OnEnable()
        {
            logic.Changed += Refresh;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            // Also runs when the scene closes. Before the listener is removed, so time starts again.
            logic.Close();
            logic.Changed -= Refresh;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            logic.Close();
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (canvas != null) canvas.Fade();
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                logic.EscPressed(logic.IsOpen ? !UiLock.IsTop(this) : UiLock.IsBusy);
        }

        private void Refresh()
        {
            Time.timeScale = logic.TimeScale;
            if (!logic.IsOpen)
            {
                PlayerPrefs.Save();
                if (canvas != null) canvas.Close();
                canvas = null;
                return;
            }

            if (canvas == null) BuildUI();
            menuPage.SetActive(logic.Current == PauseLogic.Page.Menu);
            settingsPage.SetActive(logic.Current == PauseLogic.Page.Settings);
        }

        private void LoadScene(string sceneName)
        {
            logic.Close();
            SceneManager.LoadScene(sceneName);
        }

        private void BuildUI()
        {
            canvas = new ScreenCanvas("PauseCanvas", ScreenCanvas.PauseOrder, this, new Color(0.02f, 0.03f, 0.10f, 0.78f));

            Transform menu = MakePage("Menu", "Paused");
            menuPage = menu.gameObject;
            MakeButton(menu, "Resume", 0.70f, logic.Close);
            MakeButton(menu, "Settings", 0.53f, logic.OpenSettings);
            MakeButton(menu, "Restart", 0.36f, () => LoadScene(SceneNames.Island));
            MakeButton(menu, "Main Menu", 0.19f, () => LoadScene(SceneNames.MainMenu));

            Transform settings = MakePage("Settings", "Settings");
            settingsPage = settings.gameObject;
            MakeLabel(settings, "Music Volume", 0.69f);
            MakeSlider(settings, 0.60f, VolumeKeys.Music, VolumeKeys.MusicDefault);
            MakeLabel(settings, "Sound Effects Volume", 0.46f);
            MakeSlider(settings, 0.37f, VolumeKeys.Sfx, VolumeKeys.SfxDefault);
            MakeButton(settings, "Back", 0.19f, logic.CloseSettings);
        }

        private Transform MakePage(string objectName, string title)
        {
            Image page = WoodStyle.MakeWoodPanel(canvas.Root, objectName, new Vector2(0.34f, 0.18f), new Vector2(0.66f, 0.84f));
            WoodStyle.MakeText(page.transform, title, 60, new Vector2(0.05f, 0.80f), new Vector2(0.95f, 0.97f),
                WoodStyle.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            return page.transform;
        }

        private static void MakeButton(Transform page, string label, float centreY, UnityEngine.Events.UnityAction onClick)
        {
            WoodStyle.MakeWoodButton(page, label, new Vector2(0.14f, centreY - 0.065f), new Vector2(0.86f, centreY + 0.065f),
                onClick, 40);
        }

        private static void MakeLabel(Transform page, string text, float centreY)
        {
            WoodStyle.MakeText(page, text, 34, new Vector2(0.10f, centreY - 0.05f), new Vector2(0.90f, centreY + 0.05f),
                WoodStyle.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
        }

        private static void MakeSlider(Transform page, float centreY, string key, float startValue)
        {
            Slider slider = WoodStyle.MakeSlider(page, new Vector2(0.10f, centreY - 0.035f), new Vector2(0.90f, centreY + 0.035f),
                value => PlayerPrefs.SetFloat(key, value));
            slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(key, startValue));
        }
    }
}
