using TMPro;
using UnityEngine;

public class NodeText : MonoBehaviour
{
    public Renderer cube;
    public TextMeshPro text;

    public void Draw(Color color, string label)
    {
        cube.material.color = color;
        text.text = label;
    }
}
