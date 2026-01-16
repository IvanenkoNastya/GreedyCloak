using Godot;
using System;

public partial class GameManager : Node {

    [Export] public Label Label;
    [Export] public Camera2D Camera;

    public static GameManager Instance;

    public int Score;

	public override void _Ready() {
        GD.Print("GM Ready");
        Instance = this;
        Instance.Label.Text = "When I'll collect all coins, I'll tell";
        Score = 0;
        Coin.NumberOfCoins = 0;
        GD.Print("GM Ready 2");
    }

    public void IncreaseScore(int score) {
        Score += score;
        Instance.Label.Text = Score + " coins";
        if (Score > 3) {
            Instance.Label.Text += "!";
        }
        if (Score == 1) {
            Instance.Label.Text = "Wow! 1 coin!";
        } else if (Score == 5) {
            Instance.Label.Text = "Wow! I am rich!";
        } else if (Score == 10) {
            Instance.Label.Text = "Will few more coins fit in my pockets?";
        }
        if (Coin.NumberOfCoins == 0) {
            Instance.Label.Text = "Here are ALL coins in this world! I can die without remorse now!";
        }
    }

    public static void PlayerDied() {
        Instance.Label.Text = "Oh.. I died..";
        Player.IsZooming = true;
    }




}
