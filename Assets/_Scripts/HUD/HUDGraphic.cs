using UnityEngine;
using UnityEngine.UI;

/// <summary>Draws a HUDShape. Used like an Image, but without a texture.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class HUDGraphic : MaskableGraphic
{
    [SerializeField] HUDShape shape;
    [Tooltip("Optional. Used instead of the style of the shape.")]
    [SerializeField] HUDStyle style;

    public HUDShape Shape
    {
        get => shape;
        set
        {
            if (shape == value) return;
            shape = value;
            SetVerticesDirty();
        }
    }

    /// <summary>Used instead of the style of the shape. Null = the one of the shape.</summary>
    public HUDStyle Style
    {
        get => style;
        set
        {
            if (style == value) return;
            style = value;
            SetVerticesDirty();
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        HUDStyle.Changed += SetVerticesDirty;
    }

    protected override void OnDisable()
    {
        HUDStyle.Changed -= SetVerticesDirty;
        base.OnDisable();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (shape != null) shape.Draw(mesh, GetPixelAdjustedRect(), color, style);
    }
}
