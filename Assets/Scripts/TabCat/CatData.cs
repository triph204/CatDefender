using UnityEngine;

[CreateAssetMenu(fileName = "CatData", menuName = "Game/Cat Data")]
public class CatData : ScriptableObject
{
    public string catId;           // ID duy nhất để lưu tiến trình, vd: "cat_orange"
    public string catName;         // Tên hiển thị
    public int maxLevel = 10;      // Giới hạn cấp
    public int segmentsPerLevel = 4; // Số ô cần điền để lên 1 cấp (có thể để cố định hoặc mảng riêng từng cấp)
}