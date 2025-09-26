using Godot;

namespace NewProject.Assets.Script
{
    public partial class MovingPlatformLarge : Path2D
    {
        [Export]
        public PathFollow2D PathFollow2DNode { get; set; }

        [Export]
        public float Duration { get; set; } = 2f;

        private Tween _moveTween; // Thêm một biến để lưu trữ Tween.

        public override void _Ready()
        {
            MoveTween();
        }

        private void MoveTween()
        {
            _moveTween = GetTree().CreateTween()
                .SetLoops()
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.InOut);

            // Tween đi từ 0 → 1
            _moveTween.TweenProperty(PathFollow2DNode, "progress_ratio", 1.0, Duration);
            // Rồi tween ngược từ 1 → 0 (tạo hiệu ứng qua lại)
            _moveTween.TweenProperty(PathFollow2DNode, "progress_ratio", 0.0, Duration);
        }
        
        // Hàm này sẽ được gọi khi nút bị xóa khỏi cây cảnh.
        public override void _ExitTree()
        {
            // Kiểm tra xem Tween có tồn tại và hợp lệ không trước khi hủy nó.
            if (_moveTween != null && _moveTween.IsValid())
            {
                _moveTween.Kill();
            }
        }
    }
}