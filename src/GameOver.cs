using Godot;
using System;

public partial class GameOver : CanvasLayer
{
    private void OnRetryButtonPressed()
    {
        GetTree().Paused = false;
        GetTree().ReloadCurrentScene();
    }

    private void OnMain_menuButtonPressed()
    {
        GetTree().Paused = false;
        GetTree().ChangeSceneToFile("res://main_menu.tscn");
    }
}	// Called when the node enters the scene tree for the first time.public override void _Ready(){}
// Called every frame. 'delta' is the elapsed time since the previous frame.public override void _Process(double delta){}