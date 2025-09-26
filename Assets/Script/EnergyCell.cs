using Godot;

namespace NewProject.Assets.Script
{
    public partial class EnergyCell : Area2D
    {
        private void _on_body_entered(Node2D body)
        {
            // Nếu đối tượng đi vào là người chơi.
            if (body is not PlayerController) return;
            
            // Tìm nút GameManager.
            var gameManager = GetTree().Root.GetNode<GameManager>("GameManager");
                
            // Kiểm tra sự tồn tại của GameManager trước khi gọi hàm.
            gameManager?.AddEnergyCell();
                
            // Xóa ô năng lượng khỏi scene.
            QueueFree();
        }
    }
}