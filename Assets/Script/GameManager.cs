using Godot;

namespace NewProject.Assets.Script
{
    public partial class GameManager : Node
    {
        private int _startingArea = 1;
        private int _currentArea = 1;
        private string _areaPath = "res://Assets/Scenes/Areas/";
        
        private int _energyCells;
        private int _totalCellsInLevel;
        
        [Export]
        private Node2D _areaContainer;

        [Export]
        private PlayerController _player;

        public override void _Ready()
        {
            _areaContainer = GetTree().GetFirstNodeInGroup("area_container") as Node2D;
            _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
            
            // Thiết lập số ô năng lượng về 0 khi màn chơi mới được tải.
            ResetEnergyCells();
            
            // Thiết lập tổng số đá năng lượng cần thiết cho màn chơi hiện tại.
            SetTotalEnergyCells();
        }

        private void NextArea()
        {
            _energyCells = 0;
            _currentArea++;
            
            var fullPath = $"{_areaPath}area_{_currentArea}.tscn";

            if (FileAccess.FileExists(fullPath))
            {
                GetTree().ChangeSceneToFile(fullPath);
                GD.Print($"Người chơi đã di chuyển đến khu vực {_currentArea}");
            }
            else
            {
                GD.PrintErr("Lỗi: Màn chơi tiếp theo không tồn tại. Quay lại màn chơi đầu tiên.");
                _currentArea = 1;
                GetTree().ChangeSceneToFile($"{_areaPath}area_1.tscn");
            }
        }

        private void LoadArea(int areaNumber)
        {
            // Cập nhật biến _currentArea với giá trị mới từ tham số
            _currentArea = areaNumber; 
            _energyCells = 0; // Đặt lại số lượng tế bào năng lượng

            var fullPath = $"{_areaPath}area_{_currentArea}.tscn";

            if (FileAccess.FileExists(fullPath))
            {
                GetTree().ChangeSceneToFile(fullPath);
                GD.Print($"Người chơi đã di chuyển đến khu vực {_currentArea}");
            }
            else
            {
                GD.PrintErr($"Lỗi: Không tìm thấy màn chơi số {areaNumber}.");
                // Bạn có thể chọn quay lại màn chơi đầu tiên
                // GetTree().ChangeSceneToFile($"{_areaPath}area_1.tscn");
            }
        }

        public void AddEnergyCell()
        {
            _energyCells++;
            GD.Print(GetTree().GetFirstNodeInGroup("area_exits") is AreaExit);
            // Cổng chỉ mở khi người chơi đã thu thập đủ tất cả các viên đá.
            if (_energyCells < _totalCellsInLevel) return;
            
            if (GetTree().GetFirstNodeInGroup("area_exits") is AreaExit portal)
            {
                portal.Open();
            }
        }

        private void ResetEnergyCells()
        {
            _energyCells = 0;
        }
        
        private void SetTotalEnergyCells()
        {
            _totalCellsInLevel = _currentArea switch
            {
                1 => 3 // Ví dụ: màn 1 có 3 viên
                ,
                2 => 3 // Ví dụ: màn 2 có 3 viên
                ,
                3 => 3 // Ví dụ: màn 3 có 3 viên
                ,
                4 => 3 // Ví dụ: màn 4 có 3 viên
                ,
                _ => 3
            };
            GD.Print($"Tổng số năng lượng cần thu thập trong màn chơi này: {_totalCellsInLevel}");
        }
    }
}