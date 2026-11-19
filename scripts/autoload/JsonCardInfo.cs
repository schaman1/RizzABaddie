using Godot;
using System;
using System.Collections.Generic;

public partial class JsonCardInfo : Node
{

    String FilePathHand = "data/data_card_hand.json";
    String FilePathDeck = "data/data_card_deck.json";
	static public JsonCardInfo Instance;

	public List<int> InitIdCardDeck = [0,1,2,3,4];

	public Dictionary<long,DeckCardInfo> DeckCards = new Dictionary<long, DeckCardInfo>();
	public Dictionary<long,HandCardInfo> HandCards = new Dictionary<long, HandCardInfo>();
	public override void _Ready()
	{
		Instance = this;
		GetInfoFromJsonDeck();
		GetInfoFromJsonHand();
    }

	public void GetInfoFromJsonDeck() //Not beautifull but i did it myself suuh !!!
	{	
		var dataFile = FileAccess.Open(FilePathDeck, FileAccess.ModeFlags.Read);
		Json json = new Json();
		var parse_res = json.Parse(dataFile.GetAsText());
		if(parse_res != Error.Ok)
		{
			GD.PushError("Can't parse data file");
		}
		else
		{
			Godot.Collections.Array json_data = (Godot.Collections.Array)json.Data;
			foreach(Godot.Collections.Dictionary TextCard in json_data){
				DeckCardInfo NewCard = new DeckCardInfo((int)TextCard["Id"],(int)TextCard["Power"],(String)TextCard["Title"],(bool)TextCard["Target"]);
				DeckCards[(int)TextCard["Id"]] = NewCard;
			}
		}
	}

	public void GetInfoFromJsonHand() //Not beautifull but i did it myself suuh !!!
	{	
		var dataFile = FileAccess.Open(FilePathHand, FileAccess.ModeFlags.Read);
		Json json = new Json();
		var parse_res = json.Parse(dataFile.GetAsText());
		if(parse_res != Error.Ok)
		{
			GD.PushError("Can't parse data file");
		}
		else
		{
			Godot.Collections.Array json_data = (Godot.Collections.Array)json.Data;
			foreach(Godot.Collections.Dictionary TextCard in json_data){
				HandCardInfo NewCard = new HandCardInfo((int)TextCard["Id"],(String)TextCard["Title"],(int)TextCard["NbrOfTarget"],(bool)TextCard["RevealBomb"]);
				HandCards[(int)TextCard["Id"]] = NewCard;
			}
		}
	}

}