using System;
using Godot;
using static System.Formats.Asn1.AsnWriter;

public partial class Coin : Area2D {

    [Export] public AnimationPlayer AnimationPlayer;

    public static int NumberOfCoins;

    public override void _Ready() {
        base._Ready();
        NumberOfCoins++;
        GD.Print("NumberOfCoins " + NumberOfCoins);
    }

    public void CoinEntered(Node2D body) {
        NumberOfCoins--;
        GD.Print("NumberOfCoins " + NumberOfCoins);
        GameManager.Instance.IncreaseScore(1);
        AnimationPlayer.Play("pickup_animation");
    }

}