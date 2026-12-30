using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Markup;

public partial class HandDisplay : HBoxContainer
{
	// Called when the node enters the scene tree for the first time.
	[Export] PackedScene CardScene;

	Dictionary<int,String> TextCards = new Dictionary<int, String>();

	List<CardHand> CardsInHand = new List<CardHand>();

	enum State {Normal,Block};
	State CurrentState = State.Normal;

	int IdxCardHover = -1;
	int UniqueIdCard = 0;
	Vector2 InitPosition;

	public override void _Ready()
	{
		InitPosition = Position;
	}
	public void Init(){
		int i = Multiplayer.GetUniqueId();
		Player play = Networking.Instance.PlayersInfo.PlayerDic[i];

		play.MyHand.Connect(nameof(play.MyHand.CardAdded),Callable.From<int>(AddCard));
		play.MyHand.Connect(nameof(play.MyHand.CardRemoved),Callable.From<int>(RemoveCard));
		play.MyHand.Connect(nameof(play.MyHand.RemoveAllCardsSignal),Callable.From(RemoveAllCards));
	}

	// public void DisposeEvent()
	// {
	// 	Networking.Instance.PlayersInfo.PlayerDic[Multiplayer.GetUniqueId()].MyHand.CardAdded-= AddCard;
	// 	Networking.Instance.PlayersInfo.PlayerDic[Multiplayer.GetUniqueId()].MyHand.CardRemoved-= RemoveCard;
	// }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void StartManche()
	{
		int i = 0;
		while (i < CardsInHand.Count)
		{
			CardHand card = CardsInHand[i];
			CardsInHand.RemoveAt(i);
			//RemoveChild(card);
			card.Destroy();
			i++;
		}
	}

	public void AddCard(int id)
	{
		CardHand NewCard = (CardHand)CardScene.Instantiate();
		AddChild(NewCard);
		NewCard.Init(id,JsonCardInfo.Instance.HandCards[id].Title,CardsInHand.Count);
		NewCard.OnHover += CardHover;
		NewCard.OnStopHover += CardStopHover;
		NewCard.OnClick += PlayCard;
		NewCard.UniqueId = UniqueIdCard;
		UniqueIdCard ++;
		if (UniqueIdCard >= 1024)
		{
			UniqueIdCard = 0;
		}
		CardsInHand.Add(NewCard);
	}

	public void RemoveCard(int UniqueId)
	{
		int i = 0;
		while(i<CardsInHand.Count && CardsInHand[i].UniqueId!=UniqueId)
		{
			i++;
		}
		if (i < CardsInHand.Count)
		{
			CardHand card = CardsInHand[i];
			CardsInHand.RemoveAt(i);
			//RemoveChild(card);
			card.Destroy();
		}
		for(int j = i; j < CardsInHand.Count; j++)
		{
			CardsInHand[j].IdxList -= 1;
		}
		if (IdxCardHover == i)
		{
			IdxCardHover = -1; //Remove holding card if it is the one we are destroying
		}
	}

	private void RemoveAllCards()
	{
		foreach(CardHand card in CardsInHand)
		{
			card.Destroy();
		}
		CardsInHand.Clear();
	}

	private void InitCardsFromNetwork()
	{
		foreach(int id in Networking.Instance.PlayersInfo.PlayerDic[1].MyHand.IdCardsRemaining)
		{
			AddCard(id);
		}
	}

	private void CardHover(int Idx)
	{
		if (!IsOneCardHover() && CurrentState==State.Normal)
		{
			//Then hover this card
			IdxCardHover = Idx;
			CardsInHand[Idx].SetHover();
			for(int i = 0; i < CardsInHand.Count; i++)
			{
				if (i < Idx)
				{
					CardsInHand[i].SetPosition(GetPositionWhenNotHover(-1,CardsInHand[i]));
				}
				else if (i == Idx)
				{
					CardsInHand[i].SetPosition(GetPositionWhenHover(-1,CardsInHand[i]));
					CardsInHand[i].Scale = new Vector2(1.2f,1.2f);
				}
				else if (i > Idx)
				{
					CardsInHand[i].SetPosition(GetPositionWhenNotHover(1,CardsInHand[i]));
				}
			}
		}
	}
	private void CardStopHover(int Idx)
	{
		if (IdxCardHover != -1)
		{
			CardsInHand[Idx].SetNormal();
			for(int i = 0; i < CardsInHand.Count; i++)
			{
				if (i < Idx)
				{
					CardsInHand[i].SetPosition(GetPositionWhenNotHover(1,CardsInHand[i]));
				}
				else if (i == Idx)
				{
					CardsInHand[i].SetPosition(GetPositionWhenHover(1,CardsInHand[i]));
					CardsInHand[i].Scale = new Vector2(1.0f,1.0f);
				}
				else if (i > Idx)
				{
					CardsInHand[i].SetPosition(GetPositionWhenNotHover(-1,CardsInHand[i]));
				}
			}
			IdxCardHover = -1;
		}
		
	}

	private Vector2 GetPositionWhenNotHover(int Direction,CardHand card){

		Vector2 NewPosition = card.Position;
		NewPosition.X += 50*Direction;

		return NewPosition;
	}
	private Vector2 GetPositionWhenHover(int Direction,CardHand card){

		Vector2 NewPosition = card.Position;
		NewPosition.Y += 50*Direction;

		return NewPosition;
	}

	private bool IsOneCardHover()
	{
		for(int i = 0; i < CardsInHand.Count; i++)
		{
			if (CardsInHand[i].IsHover())
			{
				return true;
			}
		}
		return false;
	}

	private void PlayCard(int Idx)
	{
		Networking.Instance.RpcId(1,nameof(Networking.Instance.PlayCard),CardsInHand[Idx].Id,CardsInHand[Idx].UniqueId,Multiplayer.GetUniqueId());
	}

	public void HideHand()
	{

		Vector2 NewPosition = Position;
		NewPosition.Y+=100+10; //+10 to make it less visible (at the end where it is slow)
		Tween tweenShowHide = CreateTween();
		tweenShowHide.SetTrans(Tween.TransitionType.Expo);
		tweenShowHide.SetEase(Tween.EaseType.Out);
		tweenShowHide.TweenProperty(this,"position",NewPosition,1.0f);
		//tweenShowHide.TweenCallback(Callable.From(Hide));
		CurrentState = State.Block;
	}
	public void ShowHand()
	{
		Show();
		Tween tweenShowHide = CreateTween();
		tweenShowHide.SetTrans(Tween.TransitionType.Expo);
		tweenShowHide.SetEase(Tween.EaseType.Out);
		tweenShowHide.TweenProperty(this,"position",InitPosition,1.0f);
		CurrentState = State.Normal;
	}
}
