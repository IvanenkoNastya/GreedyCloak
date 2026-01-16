using Godot;
using System;

public partial class Menu : Node {

	[Export] public Button BtnStart;
	[Export] public AnimatedSprite2D AnimatedCloak;
	[Export] public AnimatedSprite2D AnimatedMole;
	[Export] public AnimatedSprite2D AnimatedCoin;


    public void BtnToGamePressed() {
        SceneManager.Instance.ChangeScene(SceneName.Game);
    }

    public void QuitTheGame() {
        GetTree().Quit();
    }

    public void AnimatedCloakMouseEntered() {
		AnimatedCloak.Play("moving");
    }
    public void AnimatedCloakMouseExited() {
        AnimatedCloak.Play("default");
    }


    public void AnimatedMoleMouseEntered() {
        AnimatedMole.Play("moving");
    }
    public void AnimatedMoleMouseExited() {
        AnimatedMole.Play("default");
    }


    public void AnimatedCoinMouseEntered() {
        AnimatedCoin.Play("moving");
    }
    public void AnimatedCoinMouseExited() {
        AnimatedCoin.Play("default");
    }


}
