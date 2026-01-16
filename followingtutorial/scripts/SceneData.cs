using Godot;
using System;

public partial class SceneData : Node {
    public string Path;
    public string Name;

    public SceneData(string path, string name) {
        Path = path;
        Name = name;
    }

}
