using Godot;
using System;
using System.Collections.Generic;

public enum SceneName {
	Menu,
	Game,
	Failed,
	Win,
}

public partial class SceneManager : Node {

	public static SceneManager Instance;

	public SceneManager() {
        Instance = this;
    }

	private Dictionary<SceneName, SceneData> ScenesDictionary = new Dictionary<SceneName, SceneData> {
		{ SceneName.Game, new SceneData("res://scenes/game.tscn", "Game") },
		{ SceneName.Menu, new SceneData("res://scenes/Menu.tscn", "Menu") },
		{ SceneName.Failed, new SceneData("res://scenes/FailedScene.tscn", "Failed") },
		{ SceneName.Win, new SceneData("res://scenes/WinScene.tscn", "Win") },

	};

	public void ChangeScene(SceneName sceneName) {
		if (Instance.ScenesDictionary.TryGetValue(sceneName, out SceneData sceneData)) {
            GetTree().ChangeSceneToFile(sceneData.Path);
		} else {
			throw new Exception("Souldn't find " + sceneName.ToString() + " scene in dictionary");
		}
	}

}
