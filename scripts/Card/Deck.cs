using Godot;
using System;
using System.Text.Json;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Linq;


public partial class Deck : Node
{
	// Called when the node enters the scene tree for the first time.
	public List<DeckCardInfo> RemainingCards =  new List<DeckCardInfo>();
	public List<DeckCardInfo> DeckCards =  new List<DeckCardInfo>();

	private RandomNumberGenerator Rdm = new RandomNumberGenerator();

	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void InitDeck()
	{
		DeckCards.Clear();
		foreach(int Id in JsonCardInfo.Instance.InitIdCardDeck)
		{
			DeckCards.Add(JsonCardInfo.Instance.DeckCards[Id].Copy());
		}
	}

	public float GetProbaBomb()
	{
		//GD.Print("Probqa : ",(RemainingCards.Count-1)*100/Cards.Count);
		return 100 - (RemainingCards.Count-1)*100/GetNbrOfCardsTot();//% out of 100
	}

	public int GetNbrOfCardsTot()
	{
		return DeckCards.Count;
	}

	public void StartManche(int idxBomb)
	{
		RemainingCards = new List<DeckCardInfo>(DeckCards.Count);//Copy the list
		foreach(DeckCardInfo card in DeckCards)
		{
			DeckCardInfo newCard = card.Copy(); //To Change
			RemainingCards.Add(newCard);
		}
		RandomizeDeck();
		SetBombPosition(idxBomb);
	}

	private void SetBombPosition(int idxBomb)
	{
		for(int i = 0; i < RemainingCards.Count; i++)
		{
			if (RemainingCards[i].IsBomb())
			{
				DeckCardInfo Tmp = RemainingCards[i];
				RemainingCards[i] = RemainingCards[idxBomb];
				RemainingCards[idxBomb] = Tmp;
			}
		}	
	}

	public void RandomizeDeck()
	{
		for(int i = 0;i<RemainingCards.Count;i++)
		{
			int newPos = Rdm.RandiRange(0,RemainingCards.Count-1);
			DeckCardInfo TmpCard = RemainingCards[i];
			RemainingCards[i] = RemainingCards[newPos];
			RemainingCards[newPos] = TmpCard;
		}
	}

	public DeckCardInfo DrawCard()
	{
		int pos = 0; //0 as not random as we already randomize the deck
		DeckCardInfo card = RemainingCards[pos];
		RemainingCards.RemoveAt(pos);

		return card;
	}

	public void Restart()
	{
		InitDeck();
	}

	public bool IsBombIn(int CheckNCards)
	{
		if(RemainingCards.Count< CheckNCards)
		{
			CheckNCards = RemainingCards.Count;
		}
		for(int i = 0; i < CheckNCards; i++)
		{
			if (RemainingCards[i].IsBomb())
			{
				return true;
			}
		}
		return false;
	}

}
