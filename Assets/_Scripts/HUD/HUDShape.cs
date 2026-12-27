using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One HUD symbol made of lines and arcs instead of a texture. Shown by HUDGraphic.
/// Coordinates: 0,0 is the middle and 100 the edge of the RectTransform. X goes right, Y goes up.
/// </summary>
[CreateAssetMenu(menuName = "Santa/HUD Shape")]
public class HUDShape : ScriptableObject
{
    public enum PartType { Line, Arc }
    public enum MirrorMode { None, LeftRight, UpDown, Both }

    [Serializable]
    public class Part
    {
        public PartType type;
        public float thickness = 3;
        [Tooltip("Also draws the part on the other side of the middle.")]
        public MirrorMode mirror;
        [Tooltip("Fills the inside instead of drawing the line. Every corner has to be visible from the middle of the part.")]
        public bool filled;

        [Header("Line")]
        public Vector2[] points = Array.Empty<Vector2>();
        [Tooltip("Connects the last point to the first.")]
        public bool closed;
        public float cornerRadius;

        [Header("Arc")]
        public Vector2 center;
        public float radius = 50;
        [Tooltip("Degrees. 0 is up, clockwise.")]
        public float startAngle;
        [Tooltip("Degrees. 360 is a full circle.")]
        public float sweep = 360;
    }

    const float DegreesPerSegment = 6;
    const int CornerSegments = 6;
    const float DegreesPerGlowStep = 20;
    /// <summary>Share of the line thickness that fades at the edge, so that lines look smooth.</summary>
    const float Softness = 0.1f;
    /// <summary>Glow brightness at some distances. Both are shares of the maximum.</summary>
    static readonly Vector2[] GlowFalloff = { new(0, 1), new(0.33f, 0.5f), new(0.66f, 0.15f), new(1, 0) };

    public HUDStyle style;
    [Tooltip("How far the glow reaches. 100 is the edge of the RectTransform.")]
    public float glowWidth = 13;
    [Range(0, 1)] public float glowStrength = 0.25f;
    public Part[] parts = Array.Empty<Part>();

    // Drawing happens on the main thread only, one shape after another
    static readonly List<Vector2> path = new(), mirrored = new(), corners = new();
    static readonly List<Vector2> profile = new();

    void OnValidate() => HUDStyle.NotifyChanged();

    public void Draw(VertexHelper mesh, Rect rect, Color tint, HUDStyle styleOverride = null)
    {
        var style = styleOverride != null ? styleOverride : this.style;
        Vector2 scale = rect.size / 200f;
        float unit = Mathf.Min(scale.x, scale.y);
        float lineScale = unit, glow = glowWidth * unit, strength = glowStrength;
        if (style != null)
        {
            tint *= style.color;
            lineScale *= style.LineWidth;
            glow *= style.GlowWidth;
            strength = Mathf.Clamp01(strength * style.GlowStrength);
        }
        if (glow <= 0) strength = 0;

        foreach (var part in parts)
        {
            bool closed = BuildPath(part);
            if (path.Count < 2) continue;
            for (int i = 0; i < path.Count; i++) path[i] = Vector2.Scale(path[i], scale);

            bool x = part.mirror is MirrorMode.LeftRight or MirrorMode.Both;
            bool y = part.mirror is MirrorMode.UpDown or MirrorMode.Both;
            for (int copy = 0; copy < 4; copy++)
            {
                bool flipX = (copy & 1) != 0, flipY = (copy & 2) != 0;
                if ((flipX && !x) || (flipY && !y)) continue;
                mirrored.Clear();
                foreach (var p in path) mirrored.Add(rect.center + new Vector2(flipX ? -p.x : p.x, flipY ? -p.y : p.y));

                float half = part.thickness * lineScale / 2;
                if (part.filled) DrawFill(mesh, mirrored, unit, glow, strength, tint);
                else DrawLine(mesh, mirrored, closed, half, glow, strength, tint);
            }
        }
    }

    /// <summary>Fills the path list in shape coordinates.</summary>
    /// <returns>Whether the end connects to the start.</returns>
    static bool BuildPath(Part part)
    {
        path.Clear();
        if (part.type == PartType.Line)
        {
            bool closed = part.closed || part.filled;
            path.AddRange(part.points);
            if (part.cornerRadius > 0) RoundCorners(part.cornerRadius, closed);
            return closed;
        }

        bool circle = Mathf.Abs(part.sweep) >= 360;
        float sweep = circle ? 360 : part.sweep;
        int segments = Mathf.Max(2, Mathf.CeilToInt(Mathf.Abs(sweep) / DegreesPerSegment));
        for (int i = 0; i < (circle ? segments : segments + 1); i++)
        {
            float angle = (part.startAngle + sweep * i / segments) * Mathf.Deg2Rad;
            path.Add(part.center + new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * part.radius);
        }
        return circle || part.filled;
    }

    static void RoundCorners(float radius, bool closed)
    {
        corners.Clear();
        corners.AddRange(path);
        path.Clear();
        int count = corners.Count;
        for (int i = 0; i < count; i++)
        {
            Vector2 corner = corners[i];
            if (!closed && (i == 0 || i == count - 1))
            {
                path.Add(corner);
                continue;
            }
            Vector2 before = corners[(i + count - 1) % count] - corner, after = corners[(i + 1) % count] - corner;
            Vector2 start = corner + Vector2.ClampMagnitude(before / 2, radius);
            Vector2 end = corner + Vector2.ClampMagnitude(after / 2, radius);
            for (int s = 0; s <= CornerSegments; s++)
            {
                float t = (float)s / CornerSegments;
                path.Add(Vector2.Lerp(Vector2.Lerp(start, corner, t), Vector2.Lerp(corner, end, t), t));
            }
        }
    }

    static void DrawLine(VertexHelper mesh, List<Vector2> points, bool closed, float half, float glow, float strength, Color color)
    {
        // Cross section of the line: distance from its middle, and alpha
        float soft = half * 2 * Softness;
        profile.Clear();
        for (int i = GlowFalloff.Length - 1; i >= 0; i--)
            profile.Add(new Vector2(-half - soft / 2 - GlowFalloff[i].x * glow, GlowFalloff[i].y * strength));
        profile.Add(new Vector2(-half + soft / 2, 1));
        profile.Add(new Vector2(half - soft / 2, 1));
        foreach (var step in GlowFalloff)
            profile.Add(new Vector2(half + soft / 2 + step.x * glow, step.y * strength));

        DrawRibbon(mesh, points, closed, half + soft / 2, color);
        if (closed) return;
        DrawCap(mesh, points[0], (points[0] - points[1]).normalized, soft, glow, strength, color);
        DrawCap(mesh, points[^1], (points[^1] - points[^2]).normalized, soft, glow, strength, color);
    }

    static void DrawFill(VertexHelper mesh, List<Vector2> points, float unit, float glow, float strength, Color color)
    {
        Vector2 middle = Vector2.zero;
        float area = 0;
        for (int i = 0; i < points.Count; i++)
        {
            Vector2 a = points[i], b = points[(i + 1) % points.Count];
            middle += a / points.Count;
            area += a.x * b.y - b.x * a.y;
        }
        // Ribbons go outwards on the left of their direction
        if (area > 0) points.Reverse();

        int first = mesh.currentVertCount;
        AddVertex(mesh, middle, color, 1);
        foreach (var p in points) AddVertex(mesh, p, color, 1);
        for (int i = 0; i < points.Count; i++)
            mesh.AddTriangle(first, first + 1 + i, first + 1 + (i + 1) % points.Count);

        profile.Clear();
        profile.Add(new Vector2(0, 1));
        foreach (var step in GlowFalloff)
            profile.Add(new Vector2(unit * 0.5f + step.x * glow, step.y * strength));
        DrawRibbon(mesh, points, true, unit * 0.5f, color);
    }

    /// <summary>Sweeps the profile along the points. Positive distances are on the left.</summary>
    static void DrawRibbon(VertexHelper mesh, List<Vector2> points, bool closed, float core, Color color)
    {
        int first = mesh.currentVertCount, columns = profile.Count, sections = 0;
        for (int i = 0; i < points.Count; i++)
        {
            Vector2 before = Direction(points, i - 1, closed), after = Direction(points, i, closed);
            if (before == Vector2.zero) before = after;
            if (after == Vector2.zero) after = before;

            // The line itself gets a sharp corner. Very sharp ones are cut off instead of growing a spike
            Vector2 miter = (Left(before) + Left(after)) / Mathf.Max(1 + Vector2.Dot(before, after), 0.3f);
            float turn = Vector2.SignedAngle(before, after);
            // On the inside of a corner the glow must not reach past the neighbouring points
            float room = Mathf.Min(Length(points, i - 1, closed), Length(points, i, closed)) / 2;
            float innerGlow = Mathf.Max(0, room / Mathf.Max(Mathf.Tan(Mathf.Abs(turn) / 2 * Mathf.Deg2Rad), 0.001f) - core);

            // On the outside the glow goes round the corner in a few steps
            int steps = Mathf.CeilToInt(Mathf.Abs(turn) / DegreesPerGlowStep);
            for (int s = 0; s <= steps; s++, sections++)
            {
                Vector2 round = Left(Rotate(before, steps == 0 ? 0 : turn * s / steps));
                foreach (var p in profile)
                {
                    float inCore = Mathf.Clamp(p.x, -core, core), inGlow = p.x - inCore;
                    bool inside = inGlow * turn > 0;
                    Vector2 glow = inside ? miter * Mathf.Clamp(inGlow, -innerGlow, innerGlow) : round * inGlow;
                    AddVertex(mesh, points[i] + miter * inCore + glow, color, p.y);
                }
            }
        }
        for (int i = 0; i < (closed ? sections : sections - 1); i++)
        for (int c = 0; c < columns - 1; c++)
            AddQuad(mesh, first + i * columns + c, first + (i + 1) % sections * columns + c);
    }

    /// <summary>The glow past the end of an open line. Uses the profile of the line.</summary>
    static void DrawCap(VertexHelper mesh, Vector2 end, Vector2 direction, float soft, float glow, float strength, Color color)
    {
        int first = mesh.currentVertCount, columns = profile.Count;
        Vector2 side = Left(direction);
        foreach (var p in profile) AddVertex(mesh, end + side * p.x, color, p.y);
        foreach (var step in GlowFalloff)
        foreach (var p in profile)
            AddVertex(mesh, end + side * p.x + direction * (soft / 2 + step.x * glow), color, Mathf.Min(p.y, strength) * step.y);
        for (int i = 0; i < GlowFalloff.Length; i++)
        for (int c = 0; c < columns - 1; c++)
            AddQuad(mesh, first + i * columns + c, first + (i + 1) * columns + c);
    }

    /// <summary>Of the segment that starts at a point, or zero if there is none.</summary>
    static Vector2 Direction(List<Vector2> points, int segment, bool closed)
    {
        int count = points.Count;
        if (!closed && (segment < 0 || segment >= count - 1)) return Vector2.zero;
        return (points[(segment + 1) % count] - points[(segment + count) % count]).normalized;
    }

    static float Length(List<Vector2> points, int segment, bool closed)
    {
        int count = points.Count;
        if (!closed && (segment < 0 || segment >= count - 1)) return float.MaxValue;
        return Vector2.Distance(points[(segment + 1) % count], points[(segment + count) % count]);
    }

    static Vector2 Rotate(Vector2 v, float degrees) => Quaternion.Euler(0, 0, degrees) * v;

    static Vector2 Left(Vector2 direction) => new(-direction.y, direction.x);

    static void AddQuad(VertexHelper mesh, int a, int b)
    {
        mesh.AddTriangle(a, a + 1, b + 1);
        mesh.AddTriangle(a, b + 1, b);
    }

    static void AddVertex(VertexHelper mesh, Vector2 position, Color color, float alpha)
    {
        color.a *= alpha;
        mesh.AddVert(position, color, Vector4.zero);
    }
}
