using System.Collections.Generic;

public class EnglishLocalization : ILocalizationService
{
    private Dictionary<string, string> data = new()
{
    { "start", "Play" },
    { "exit", "Exit" },
    { "Porcini mushroom", "Porcini mushroom" },
    { "Red fly agaric", "Red fly agaric" },
    { "Collect 50 good mushrooms", "Collect 50 good mushrooms" },
    { "Collect", "Collect" },
    { "back", "Back" },
    { "language", "Language" },
    { "Select a level", "Select a level" },
    { "Birch boletus", "Birch boletus" },
    { "Panther fly agaric", "Panther fly agaric" },
    { "Aspen mushroom", "Aspen mushroom" },
    { "Stinking fly agaric (white)", "Stinking fly agaric (white)" },
    { "Slippery Jack", "Slippery Jack" },
    { "Death cap (the most dangerous)", "Death cap (the most dangerous)" },
    { "Chanterelle", "Chanterelle" },
    { "Brick Cap", "Brick cap" },
    { "Honey Fungus", "Honey fungus" },
    { "False Chanterelle", "False chanterelle" },
    { "Russula (yellow)", "Russula (yellow)" },
    { "Orange Cortinaria", "Orange cortinarius" },
    { "Champignon (field, two-spore)", "Champignon (field, two-spore)" },
    { "Gall mushroom (bitterling)", "Gall mushroom (bitter)" },
    { "White milk mushroom", "White milk mushroom" },
    { "Satanic mushroom", "Satanic mushroom" },
    { "Saffron Milk Cap", "Saffron milk cap" },
    { "Ivory Clitocybe", "Ivory clitocybe" },
    { "Morel", "Morel" },
    { "Deadly Fibrecap", "Deadly fibrecap" },
    { "Edible False Morel", "Edible false morel" },
    { "Brown-red Dapperling", "Brown-red dapperling" },
    { "Yellow Hedgehog Mushroom", "Yellow hedgehog mushroom" },
    { "Deadly Galerina", "Deadly galerina" },
    { "Oyster Mushroom", "Oyster mushroom" },
    { "Poisonous Entoloma", "Poisonous entoloma" },
    { "Black Truffle", "Black truffle" },
    { "Mycena pura", "Mycena pura" }
};

    public string Get(string key)
    {
        return data[key];
    }
}
