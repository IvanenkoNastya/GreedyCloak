using Godot;
using System;

public partial class FailedScene : Node {

    public static int NumberOfAttempts = 1;

    public FailedScene() {
        SoundManager.MuteBus(BusName.Music);
    }

    public void BtnToMenuPressed() {
        GD.Print("BtnToMenuPressed");
        SoundManager.SoundBus(BusName.Music);
        SceneManager.Instance.ChangeScene(SceneName.Menu);
    }

    public void BtnPlayPressed() {
        GD.Print("BtnPlayPressed");
        SoundManager.SoundBus(BusName.Music);
        SceneManager.Instance.ChangeScene(SceneName.Game);
    }


}
