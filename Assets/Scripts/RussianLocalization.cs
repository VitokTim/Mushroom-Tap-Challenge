using System.Collections.Generic;

public class RussianLocalization : ILocalizationService
{
    private Dictionary<string, string> data = new()
    {
        { "start", "Играть" },
        { "exit", "Выход" },
        {"Porcini mushroom", "Белый гриб" },
        {"Red fly agaric", "Красный мухомор" },
        {"Collect 50 good mushrooms", "Соберите 50 хороших грибов" },
        {"Collect", "Собрать" },
        {"back", "Назад" },
        {"language", "Язык" },
        {"Select a level", "Выберите уровень" },
        {"Birch boletus", "Подберезовик" },
        {"Panther fly agaric", "Пантерный мухомор" },
        {"Aspen mushroom", "Подосиновик"},
        {"Stinking fly agaric (white)", "Мухомор вонючий (белый)" },
        {"Slippery Jack", "Масленок" },
        {"Death cap (the most dangerous)", "Бледная поганка (самый опасный)" },
        {"Chanterelle", "Лисичка" },
        {"Brick Cap", "Ложный опёнок" },
        {"Honey Fungus", "Опёнок" },
        {"False Chanterelle", "Ложная лисичка" },
        {"Russula (yellow)", "Сыроежка (жёлтая)" },
        {"Orange Cortinaria", "Оранжевая паутинница" },
        {"Champignon (field, two-spore)", "Шампиньон (полевой, двуспоровый)" },
        {"Gall mushroom (bitterling)", "Желчный гриб (горчак)" },
        {"White milk mushroom", "Груздь (белый)" },
        {"Satanic mushroom", "Сатанинский гриб" },
        {"Saffron Milk Cap", "Рыжик" },
        {"Ivory Clitocybe", "Говорушка беловатая" },
        {"Morel", "Сморчок" },
        {"Deadly Fibrecap", "Волоконница Патуйяра" },
        {"Edible False Morel", "Строчок съедобный" },
        {"Brown-red Dapperling", "Лепиота коричнево-красная" },
        {"Yellow Hedgehog Mushroom", "Ежовик жёлтый" },
        {"Deadly Galerina", "Галерина окаймлённая" },
        {"Oyster Mushroom", "Вёшенка обыкновенная" },
        {"Poisonous Entoloma", "Энтолома ядовитая" },
        {"Black Truffle", "Чёрный трюфель" },
        {"Mycena pura", "Мицена чистая" }
    };

    public string Get(string key)
    {
        return data[key];
    }
}
