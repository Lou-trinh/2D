using Godot;

namespace NewProject.Assets.Script
{
    public partial class PlayerController : CharacterBody2D
    {
        [Export]
        public float Speed = 5f;
        [Export]
        public float JumpPower = 8f;

        private int _speedMultiplier = 15;
        private int _jumpMultiplier = -23;
        private float _gravity;

        private const int OneWayPlatformLayerId = 10;
        
        private double _keyHeldDur;
        private bool _isJumping;


        public override void _Ready()
        {
            _gravity = (float) ProjectSettings.GetSetting("physics/2d/default_gravity");
        }
        
        private void HandleJump(double delta)
        {
            // Bắt đầu tính giờ khi vừa ấn và đang ở trên sàn
            if (Input.IsActionJustPressed("jump") && IsOnFloor())
            {
                _isJumping = true;
                _keyHeldDur = 0;
            }

            // Nếu đang giữ phím nhảy
            if (_isJumping && Input.IsActionPressed("jump"))
            {
                _keyHeldDur += delta;

                // Nếu giữ >= 0.13s thì nhảy cao (1.5x)
                if (_keyHeldDur >= 0.2)
                {
                    Velocity = new Vector2(Velocity.X, JumpPower * 1.5f * _jumpMultiplier);
                    _isJumping = false; // ngắt để không lặp lại nhiều lần
                    _keyHeldDur = 0;
                }
            }

            // Nếu thả ra trước khi đạt 0.13s thì nhảy thường
            if (_isJumping && Input.IsActionJustReleased("jump"))
            {
                Velocity = new Vector2(Velocity.X, JumpPower * _jumpMultiplier);
                _isJumping = false;
                _keyHeldDur = 0;
            }
        }

        public override void _PhysicsProcess(double delta)
        {
            // Áp dụng trọng lực khi không ở trên sàn
            if (!IsOnFloor())
            {
                Velocity = new Vector2(Velocity.X, Velocity.Y + _gravity * (float)delta);
            }

            HandleJump(delta);

            // Xử lý rơi xuyên qua các nền tảng một chiều
            if (Input.IsActionJustPressed("move_down") && IsOnFloor())
            {
                SetCollisionMaskValue(OneWayPlatformLayerId, false);
                Position += Vector2.Down * 2;
            }
            else
            {
                SetCollisionMaskValue(OneWayPlatformLayerId, true);
            }
    
            float direction = Input.GetAxis("move_left", "move_right");
    
            if (direction != 0)
            {
                Velocity = new Vector2(direction * Speed * _speedMultiplier, Velocity.Y);
            }
            else
            {
                Velocity = new Vector2(0, Velocity.Y);
            }
    
            MoveAndSlide();
        }
    }
}
