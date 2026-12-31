using Godot;
using System;

public partial class CardDeck : Node2D
{
	// Called when the node enters the scene tree for the first time.
	[Export]AnimationPlayer anim;
	[Export]Label CardPowerLabel;
	[Export]Label CardTextLabel;
	[Export]Control Front;
	[Export]Control Back;
	[Export]Control SubInstance;

	int CardId = -1;

	public override void _Ready()
	{
		SubInstance.Hide();
		SubInstance.PivotOffset = SubInstance.Size/2; //Put it in the middle
		anim.AnimationFinished += OnAnimFinish;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnAnimFinish(StringName AnimName)
	{
		if (AnimName == "Enter")
		{
			anim.Play("Exit");
		}
	}

	public void StartAnim(int CardPower,int _CardId)
	{
		SetCardElement(_CardId,CardPower);
		anim.Play("Enter");
		// Tween tween = CreateTween();
		// tween.TweenProperty(SubInstance,"scale",new Vector2(0,1),0.5);
		// tween.TweenCallback(Callable.From(TurnCard));
		// tween.TweenProperty(SubInstance,"scale",new Vector2(1,1),0.5);
		// tween.TweenCallback(Callable.From(Hide));//Hide the card

	}

	// public void TurnCard()
	// {
	// 	Front.Show();
	// 	Back.Hide();
	// }

	public void SetCardElement(int _CardId,int CardPower)
	{
		CardId = _CardId;
		CardPowerLabel.Text = CardPower.ToString();
		GD.Print(_CardId);
		GD.Print(JsonCardInfo.Instance.DeckCards[_CardId].Title);
		CardTextLabel.Text = JsonCardInfo.Instance.DeckCards[_CardId].Title;


		//To update later
	}
}
