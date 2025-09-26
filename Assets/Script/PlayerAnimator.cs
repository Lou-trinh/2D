using Godot;

namespace NewProject.Assets.Script;

public partial class PlayerAnimator : Node2D
{
    [Export]
    public PlayerController PlayerController;

    [Export]
    public AnimationPlayer AnimationPlayer;
    
    [Export]
    public Sprite2D Sprite;

    public override void _Process(double delta)
    {
        if (PlayerController.Velocity.X > 0)
        {
            // The character is moving right, so ensure the sprite is not flipped horizontally.
            Sprite.FlipH = false;
        }
        else if (PlayerController.Velocity.X < 0)
        {
            // The character is moving left, so flip the sprite horizontally.
            Sprite.FlipH = true;
        }

        AnimationPlayer.Play(Mathf.Abs(PlayerController.Velocity.X) > 0.0 ? "move" : "idle");
        
        if (PlayerController.Velocity.Y < 0.0)
        {
            AnimationPlayer.Play("jump");
        }
        else if (PlayerController.Velocity.Y > 0.0)
        {
            AnimationPlayer.Play("fall");
        }
    }
}