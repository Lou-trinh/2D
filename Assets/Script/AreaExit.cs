using Godot;

namespace NewProject.Assets.Script
{
    public partial class AreaExit : Area2D
    {
        [Export]
        public Sprite2D Sprite;

        private bool _isOpen;

        public override void _Ready()
        {
            // Đảm bảo cổng luôn được đóng khi bắt đầu hoặc khi scene được tải lại.
            Close();
        }

        public void Open()
        {
            GD.Print("Open");
            _isOpen = true;
            if (Sprite == null)
                return;
            
            // Thay đổi vị trí của texture để thể hiện cổng đã mở.
            // Sửa đổi trực tiếp thuộc tính Position của RegionRect
            var newRegionRect = Sprite.RegionRect;
            newRegionRect.Position = new Vector2(22, newRegionRect.Position.Y);
            Sprite.RegionRect = newRegionRect;

            // Phóng to cổng để người chơi dễ nhận biết.
            Scale = Vector2.One * 2;
        }

        private void Close()
        {
            _isOpen = false;
            if (Sprite == null) return;
            
            // Đặt lại vị trí của texture để thể hiện cổng đã đóng.
            // Sửa đổi trực tiếp thuộc tính Position của RegionRect
            var newRegionRect = Sprite.RegionRect;
            newRegionRect.Position = new Vector2(0, newRegionRect.Position.Y);
            Sprite.RegionRect = newRegionRect;

            // Đặt lại kích thước cổng về ban đầu.
            Scale = Vector2.One;
        }

        private void _on_body_entered(Node2D body)
        {
            // Nếu cổng đã mở và đối tượng đi vào là người chơi.
            if (!_isOpen || body is not PlayerController)
                return;
            
            // Tìm nút GameManager.
            var gameManager = GetNode<GameManager>("/root/GameManager");

            // Sử dụng CallDeferred để hoãn việc chuyển màn hình, tránh lỗi.
            gameManager?.CallDeferred("NextArea");
        }
    }
}