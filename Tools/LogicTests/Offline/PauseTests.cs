namespace LostExplorer.Tests;

public class PauseTests
{
    private readonly PauseLogic pause = new();

    [Fact]
    public void Esc_opens_and_closes_and_time_stops_only_while_open()
    {
        Assert.Equal((false, 1f), (pause.IsOpen, pause.TimeScale));
        pause.EscPressed(false);
        Assert.Equal((true, 0f), (pause.IsOpen, pause.TimeScale));
        pause.EscPressed(false);
        Assert.Equal((false, 1f), (pause.IsOpen, pause.TimeScale));
    }

    [Fact]
    public void Esc_does_nothing_when_another_screen_is_in_front()
    {
        pause.EscPressed(true);
        Assert.False(pause.IsOpen);
        pause.EscPressed(false);
        pause.EscPressed(true);
        Assert.True(pause.IsOpen);
    }

    [Fact]
    public void Esc_goes_back_from_settings_to_the_menu_and_time_stays_stopped()
    {
        pause.EscPressed(false);
        pause.OpenSettings();
        Assert.Equal((PauseLogic.Page.Settings, 0f), (pause.Current, pause.TimeScale));
        pause.EscPressed(false);
        Assert.Equal((PauseLogic.Page.Menu, 0f), (pause.Current, pause.TimeScale));
        pause.OpenSettings();
        pause.CloseSettings();
        Assert.Equal(PauseLogic.Page.Menu, pause.Current);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Close_starts_time_again_from_every_page(bool inSettings)
    {
        pause.EscPressed(false);
        if (inSettings) pause.OpenSettings();
        pause.Close();
        Assert.Equal((false, 1f), (pause.IsOpen, pause.TimeScale));
    }

    [Fact]
    public void Settings_do_not_open_when_the_menu_is_closed()
    {
        pause.OpenSettings();
        pause.CloseSettings();
        Assert.False(pause.IsOpen);
    }

    [Fact]
    public void Changed_is_sent_once_for_each_real_change()
    {
        var pages = new List<PauseLogic.Page>();
        pause.Changed += () => pages.Add(pause.Current);
        pause.Close();
        pause.EscPressed(false);
        pause.OpenSettings();
        pause.OpenSettings();
        pause.Close();
        pause.Close();
        Assert.Equal([PauseLogic.Page.Menu, PauseLogic.Page.Settings, PauseLogic.Page.Closed], pages);
    }

    // The order of the scripts in a frame is not known, so both orders must work.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_Esc_that_closes_a_screen_does_not_open_pause(bool screenRunsFirst)
    {
        var uiLock = new UiLockLogic<object>(() => [], _ => true, (_, _) => { });
        var screen = new object();
        uiLock.Open(screen);
        uiLock.Apply();

        if (screenRunsFirst) uiLock.Close(screen);
        pause.EscPressed(uiLock.IsBusy);
        if (!screenRunsFirst) uiLock.Close(screen);
        uiLock.Apply();
        Assert.False(pause.IsOpen);

        pause.EscPressed(uiLock.IsBusy);
        Assert.True(pause.IsOpen);
    }

    [Fact]
    public void Volume_uses_the_same_keys_and_start_values_as_the_main_menu()
    {
        string menu = ProjectFiles.Read("Assets/Screens/MainMenu/Scripts/MainMenuController.cs");
        Assert.Equal(("LE_MusicVolume", "LE_SfxVolume"), (VolumeKeys.Music, VolumeKeys.Sfx));
        Assert.Contains(FormattableString.Invariant($"GetFloat(\"{VolumeKeys.Music}\", {VolumeKeys.MusicDefault}f)"), menu);
        Assert.Contains(FormattableString.Invariant($"GetFloat(\"{VolumeKeys.Sfx}\", {VolumeKeys.SfxDefault}f)"), menu);
    }

    [Theory]
    [InlineData(SceneNames.Island)]
    [InlineData(SceneNames.MainMenu)]
    public void Scenes_that_buttons_load_are_switched_on_in_the_build_settings(string scene)
    {
        string settings = ProjectFiles.Read("ProjectSettings/EditorBuildSettings.asset").Replace("\r", "");
        Assert.Matches("enabled: 1\n +path: \\S+/" + scene + "\\.unity\n", settings);
    }
}
