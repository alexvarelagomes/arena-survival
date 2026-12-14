using Godot;

namespace ArenaSurvival.World;

public partial class Arena : Node2D
{
        [Export]
    public Vector2 ArenaSize { get; set; } = new(1600, 1200);

    [Export]
    public float GridStep { get; set; } = 64.0f;

    public override void _Ready()
    {
        CreateBoundaries();
    }

    public override void _Draw()
    {
        // Piso escuro da arena
        DrawRect(new Rect2(Vector2.Zero, ArenaSize), new Color("#1e1e24"));

        // Grade visual para dar percepção de movimento
        Color gridColor = new("#2a2a33");

        for (float x = GridStep; x < ArenaSize.X; x += GridStep)
        {
            DrawLine(new Vector2(x, 0), new Vector2(x, ArenaSize.Y), gridColor, 1.0f);
        }

        for (float y = GridStep; y < ArenaSize.Y; y += GridStep)
        {
            DrawLine(new Vector2(0, y), new Vector2(ArenaSize.X, y), gridColor, 1.0f);
        }

        // Borda vermelha marcando o limite físico
        DrawRect(new Rect2(Vector2.Zero, ArenaSize), new Color("#ff5555"), filled: false, width: 4.0f);
    }

    private void CreateBoundaries()
    {
        float thickness = 64.0f;
        float half = thickness / 2.0f;

        CreateWall("WallTop",    new Vector2(ArenaSize.X / 2.0f, -half),               new Vector2(ArenaSize.X + thickness * 2, thickness));
        CreateWall("WallBottom", new Vector2(ArenaSize.X / 2.0f, ArenaSize.Y + half),  new Vector2(ArenaSize.X + thickness * 2, thickness));
        CreateWall("WallLeft",   new Vector2(-half, ArenaSize.Y / 2.0f),               new Vector2(thickness, ArenaSize.Y));
        CreateWall("WallRight",  new Vector2(ArenaSize.X + half, ArenaSize.Y / 2.0f),  new Vector2(thickness, ArenaSize.Y));
    }

    private void CreateWall(string wallName, Vector2 position, Vector2 size)
    {
        var wall = new StaticBody2D
        {
            Name = wallName,
            Position = position
        };

        var collision = new CollisionShape2D
        {
            Shape = new RectangleShape2D { Size = size }
        };

        wall.AddChild(collision);
        AddChild(wall);
    }
}
