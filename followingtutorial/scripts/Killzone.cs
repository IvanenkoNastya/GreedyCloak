using Godot;
using System;

public partial class Killzone : Area2D {
    [Export] public Timer Timer;
    [Export] public AudioStreamPlayer2D Sound;

    public static int NumberOfAttempts = 0;

    public void KillzoneEntered(Node2D body) {
        NumberOfAttempts++;
        Sound.Playing = true;
        GameManager.PlayerDied();
        GD.Print("You died");

        Engine.TimeScale = 0.4;
        body.GetNode("CollisionShape2D").QueueFree();
        Timer.Start();
    }

    public void OnTimerTimeout() {
        Engine.TimeScale = 1.0;
        Sound.Playing = false;
        Player.IsZooming = false;
        if (Coin.NumberOfCoins == 0) {
            SceneManager.Instance.ChangeScene(SceneName.Win);
        } else {
            SceneManager.Instance.ChangeScene(SceneName.Failed);
        }
    }

}
