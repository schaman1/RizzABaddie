using Godot;
using System;
using System.Collections.Generic;

public partial class Week : Control
{
	// Called when the node enters the scene tree for the first time.
	[Export] Color ColorHidden;
	[Export] Color ColorVisible;
	[Export] VBoxContainer Container;
	[Export] NinePatchRect HighlightDayTexture;
	List<Label> DaysOfWeek = new List<Label>();
	int IdxDay = 0;
	public override void _Ready()
	{
		//Add all days to the list
		foreach(Node child in Container.GetChildren())
		{
			if(child is Label Day)
			{
				DaysOfWeek.Add(Day);
			}
		}
	}

    public override void _EnterTree()
    {
		//NewManche(0);
    }


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void NewManche(int NewIdxDay)
	{
		IdxDay = NewIdxDay;
		for(int i = 0; i < DaysOfWeek.Count; i++)
		{
			if (i == IdxDay)
			{
				Tween tween = CreateTween();
				Vector2 NewPosition = DaysOfWeek[i].GlobalPosition;
				Label C = DaysOfWeek[i];
				NewPosition.X -= HighlightDayTexture.Size.X/2*HighlightDayTexture.Scale.X;
				tween.TweenProperty(HighlightDayTexture,"global_position",NewPosition,1);
				tween.TweenCallback(Callable.From(() => SetNewColorDay(C,ColorVisible)));
			}
			else
			{
				DaysOfWeek[i].Set("theme_override_colors/font_color",ColorHidden);
			}
		}
	}
	public void SetNewColorDay(Label Day,Color NewColor)
	{
		Day.Set("theme_override_colors/font_color",NewColor);
	}
}
