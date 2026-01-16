using Godot;
using System;

public partial class Player : CharacterBody2D {

    [Export] public AnimatedSprite2D AnimatedSpritePlayer;
    [Export] public Camera2D Camera;

	public static Player Instance;

	public Player() {
		Instance = this;
	}

	public static bool IsZooming = false;
	/*
	public void ZoomCamera() {
		float currentZoom = Camera.Zoom.X;
		while (currentZoom > 1) {
			currentZoom = currentZoom - 0.001f;
            Camera.Zoom = new Vector2(currentZoom, currentZoom);
        }

		//Camera.Zoom = new Vector2(1, 1);
    }*/

    public const float Speed = 90.0f;
	public const float JumpVelocity = -250.0f;

	public override void _PhysicsProcess(double delta) {
		Vector2 velocity = Velocity;

		// if zooming
		if (IsZooming) {
            float currentZoom = Camera.Zoom.X;
            currentZoom = currentZoom - 0.005f;
            Camera.Zoom = new Vector2(currentZoom, currentZoom);
        }

		// on ground
		if (!IsOnFloor()) {
			velocity += GetGravity() * (float)delta;
        }

        // jump
        if (Input.IsActionJustPressed("Jump") && IsOnFloor()) {
			velocity.Y = JumpVelocity;
		}

		// get input direction
		float direction = Input.GetAxis("MoveLeft", "MoveRight");
		
		// flip player
		if (direction > 0) {
			AnimatedSpritePlayer.FlipH = false;
		} else if (direction < 0) {
            AnimatedSpritePlayer.FlipH = true;
        }

        // play animation
		if (IsOnFloor()) {
			if (Math.Abs(direction) < 0.0001) {
				// staying
				AnimatedSpritePlayer.Play("idle");
			} else {
				// running
				AnimatedSpritePlayer.Play("run");
			}
		} else {
			// jumping
            AnimatedSpritePlayer.Play("jump");
        }

        // move player when running
        if (Math.Abs(direction) > 0.0001) {
            velocity.X = direction * Speed;
        } else {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
        }

        Velocity = velocity;
		MoveAndSlide();
	}
}
