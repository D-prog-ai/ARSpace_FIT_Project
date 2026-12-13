
using UnityEngine;

public class FurnitureItem : MonoBehaviour
{
    public bool IsSelected { get; private set; }

    private Renderer[] furnitureRenderers;
    private Color[] originalColors;

    [Header("Selection Highlight")]
    public Color highlightColor = Color.yellow;

    void Awake()
    {
        furnitureRenderers =
            GetComponentsInChildren<Renderer>();

        originalColors = new Color[furnitureRenderers.Length];

        for (int i = 0; i < furnitureRenderers.Length; i++)
        {
            originalColors[i] =
                furnitureRenderers[i].material.color;
        }
    }

    public void Select()
    {
        IsSelected = true;

        for (int i = 0; i < furnitureRenderers.Length; i++)
        {
            furnitureRenderers[i].material.color = highlightColor;
        }

        Debug.Log("Furniture Selected: " + gameObject.name);
    }

    public void Deselect()
    {
        IsSelected = false;

        for (int i = 0; i < furnitureRenderers.Length; i++)
        {
            furnitureRenderers[i].material.color = originalColors[i];
        }
    }
}
