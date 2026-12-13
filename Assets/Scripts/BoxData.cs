using UnityEngine;

public enum BoxSize { Small, Medium, Large }
public enum BoxColor { Green, Blue }

public class BoxData : MonoBehaviour
{
    public BoxSize size;
    public BoxColor color;

    public int Weight => size switch
    {
        BoxSize.Small => 1,
        BoxSize.Medium => 2,
        BoxSize.Large => 3,
        _ => 1
    };

    public int RewardCoins => size switch
    {
        BoxSize.Small => 1,
        BoxSize.Medium => 3,
        BoxSize.Large => 5,
        _ => 1
    };

    public void ApplyVisuals(Material greenMat, Material blueMat)
    {
        float scale = size switch
        {
            BoxSize.Small => 0.5f,
            BoxSize.Medium => 0.8f,
            BoxSize.Large => 1.2f,
            _ => 0.8f
        };
        transform.localScale = Vector3.one * scale;

        var rend = GetComponent<MeshRenderer>();
        rend.material = (color == BoxColor.Green) ? greenMat : blueMat;
    }
}