using Godot;
using System;

public partial class Moth : Node2D {

    [Export] public RayCast2D RayCastRight;
    [Export] public RayCast2D RayCastLeft;
    [Export] public AnimatedSprite2D MothBody;
    

	private float _speed = 60;
    private float _direction = -1;

	private Vector2 _position;


    public override void _Ready() {
        base._Ready();
        _position = new Vector2(Position.X, Position.Y);

    }

	public override void _Process(double delta) {
        if(RayCastRight.IsColliding()) {
            _direction = -1;
            MothBody.FlipH = false;
        }
        if (RayCastLeft.IsColliding()) {
            _direction = 1;
            MothBody.FlipH = true;
        }
        _position.X = Position.X + (_direction * _speed * (float)delta);
        Position = _position;


    }
}
