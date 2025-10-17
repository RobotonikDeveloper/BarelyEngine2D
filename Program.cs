using System;
using Gtk;

var app = Application.New("com.robodev.engine", Gio.ApplicationFlags.FlagsNone);
Game game = new Game();

app.OnActivate += (sender, args) =>
{
    Window window = new Window();
    window.Title = "BarelyEngine2D";

    window.DefaultHeight = 200;
    window.DefaultWidth = 250;

    window.Application = (Application)sender;

    window.Show();
    game.ShowObjectsList();
};

return app.RunWithSynchronizationContext(null);
public class Game
{
    DebugSystem debug = new DebugSystem();
    GameObject workspace = new GameObject();
    List<GameObject> gameObjects = new List<GameObject>();
    //internal void CreateNewPart()
    //{
    //    PhysicalGameObject part = new PhysicalGameObject();
    //    part.name = "Part";
    //    gameObjects.Add(part);
    //    if (part.GetParent() == null)
    //    Console.WriteLine("object " + part.name + " is created");
    //}
    internal void ShowObjectsList()
    {
        foreach (GameObject obj in gameObjects)
        {
            Console.WriteLine(obj.name);
        }
    }
}
class Vector
{
    int x, y;
}
class Transform
{
    Vector position;
    int rotation;
}
class GameObject
{
    internal string name;
    GameObject parent;
    internal GameObject GetParent()
    {
        return parent;
    }
    internal void SetParent(GameObject obj)
    {
        if (obj == null)
        {
            return;
        }
        parent = obj;
    }
}
class PhysicalGameObject : GameObject
{
    Transform transform;
}
class Sound : GameObject
{
    bool isPlaying = false;

    void Play()
    {
        Console.WriteLine("Sound is playing");
        isPlaying = true;
    }
    void Stop()
    {
        Console.WriteLine("Sound is stopped");
        isPlaying = false;
    }
}
class Script : GameObject
{
    string code;
}
class Decal : GameObject
{
    Texture texture;
}
class Texture
{
    string path;
}
class DebugSystem
{
    internal void ShowErrorMessage(string text)
    {
        Console.WriteLine("Error: " + text);
    }
}