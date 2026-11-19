using Godot;
using System;

public partial class CardDeck : Control
{
	// Called when the node enters the scene tree for the first time.
	[Export]AnimationPlayer anim;
	[Export]ColorRect color;
	[Export]Label CardPowerLabel;

	int CardId = -1;

	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void AnimationFinished(StringName AnimationName)
	{
		if(AnimationName == "Enter")
		{
			anim.Play("Exit");
		}
		else
		{
			Hide();
		}
	}
	public void StartAnim(int CardPower,int _CardId)
	{
		SetBg(CardId);
		CardPowerLabel.Text = CardPower.ToString();
		anim.Play("Enter"); //When finish launch exit
	}

	public void SetBg(int _CardId)
	{
		CardId = _CardId;
		//To update later
	}
}
