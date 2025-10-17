using System;
using Gtk;

var app = Application.New("com.robodev.engine", Gio.ApplicationFlags.FlagsNone);
Game game = new Game();

app.OnActivate += (sender, args) =>
{
    Window window = new Window();
    window.Title = "BarelyEngine2D";

    var drawingArea = new DrawingArea();
    window.SetChild(drawingArea);

    window.DefaultHeight = 200;
    window.DefaultWidth = 250;

    window.Application = (Application)sender;

    window.Show();
    game.SpawnSquare(0,0,1,1);
};

return app.RunWithSynchronizationContext(null);
public class Game
{
    DebugSystem debug = new DebugSystem();
    GameObject workspace = new GameObject();
    List<GameObject> gameObjects = new List<GameObject>();
    internal void ShowObjectsList()
    {
        foreach (GameObject obj in gameObjects)
        {
            Console.WriteLine(obj.name);
        }
    }
    public void SpawnSquare(double x, double y, double width, double height)
    {
        var square = new Square
        {
            name = "FunnySquare",
            transform = new Transform { position = new Vector { x = x, y = y } },
            width = width,
            height = height
        };
        gameObjects.Add(square);
        ShowObjectsList();
    }
    public void Render()
    {
        foreach (var obj in gameObjects)
        {
            obj.Render();
        }
    }
}
class Vector
{
    public double x, y;
}
class Transform
{
    public Vector position = new Vector();
    public int rotation;
}
class GameObject
{
    public string name = "GameObject";
    public GameObject parent;

    public GameObject GetParent() => parent;
    public void SetParent(GameObject obj)
    {
        parent = obj;
    }
    public virtual void Render() { }
}
class PhysicalGameObject : GameObject
{
    public Transform transform = new Transform();
}
class Square : PhysicalGameObject
{
    public double width;
    public double height;
}
class Sound : GameObject
{
    bool isPlaying = false;

    public void Play()
    {
        Console.WriteLine("Sound is playing");
        isPlaying = true;
    }
    public void Stop()
    {
        Console.WriteLine("Sound is stopped");
        isPlaying = false;
    }
}
class Script : GameObject
{
    public string code = "print('Hello World!')";
}
class Decal : GameObject
{
    public Texture texture;
}
class Texture
{
    public string path = "";
}
class DebugSystem
{
    internal void ShowErrorMessage(string text)
    {
        Console.WriteLine("Error: " + text);
    }
}
