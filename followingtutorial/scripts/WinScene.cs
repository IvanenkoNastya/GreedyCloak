using Godot;
using System;

public partial class WinScene : Node {

    [Export] public Label LabelAttempts;
    [Export] public Panel Hero;

    public override void _Ready() {
        SoundManager.MuteBus(BusName.Music);
        int attempts = Killzone.NumberOfAttempts;
        int score = GameManager.Instance.Score;
        if (attempts == 1) {
            LabelAttempts.Text = "The Cloak collected" + System.Environment.NewLine + "all (" + score + ") coins in 1 attempt.";
            Hero.Visible = true;
        } else {
            LabelAttempts.Text = "The Cloak collected" + System.Environment.NewLine + "all (" + score + ") coins in " + attempts + " attempts";
        }
    }

    public void QuitTheGame() {
        GetTree().Quit();
    }

}
