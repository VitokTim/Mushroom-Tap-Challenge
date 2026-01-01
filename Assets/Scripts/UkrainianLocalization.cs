using System.Collections.Generic;

public class UkrainianLocalization : ILocalizationService
{
    private Dictionary<string, string> data = new()
    {
        { "start", "Грати" },
        { "exit", "Вихід" },
        { "Porcini mushroom", "Білий гриб" },
        { "Red fly agaric", "Червоний мухомор" },
        { "Collect 50 good mushrooms", "Зберіть 50 хороших грибів" },
        { "Collect", "Зібрати" },
        { "back", "Назад" },
        { "language", "Мова" },
        { "Select a level", "Виберіть рівень" },
        { "Birch boletus", "Підберезник" },
        { "Panther fly agaric", "Пантерний мухомор" },
        { "Aspen mushroom", "Підосиновик" },
        { "Stinking fly agaric (white)", "Мухомор смердючий (білий)" },
        { "Slippery Jack", "Маслюк" },
        { "Death cap (the most dangerous)", "Бліда поганка (найнебезпечніша)" },
        { "Chanterelle", "Лисичка" },
        { "Brick Cap", "Несправжній опеньок" },
        { "Honey Fungus", "Опеньок" },
        { "False Chanterelle", "Несправжня лисичка" },
        { "Russula (yellow)", "Сироїжка (жовта)" },
        { "Orange Cortinaria", "Павутинник оранжевий" },
        { "Champignon (field, two-spore)", "Печериця (польова, двоспорова)" },
        { "Gall mushroom (bitterling)", "Жовчний гриб (гірчак)" },
        { "White milk mushroom", "Груздь білий" },
        { "Satanic mushroom", "Сатанинський гриб" },
        { "Saffron Milk Cap", "Рижик" },
        { "Ivory Clitocybe", "Говорушка білувата" },
        { "Morel", "Сморчок" },
        { "Deadly Fibrecap", "Волоконниця Патуйяра" },
        { "Edible False Morel", "Строчок їстівний" },
        { "Brown-red Dapperling", "Лепіота коричнево-червона" },
        { "Yellow Hedgehog Mushroom", "Їжовик жовтий" },
        { "Deadly Galerina", "Галерина облямована" },
        { "Oyster Mushroom", "Глива звичайна" },
        { "Poisonous Entoloma", "Ентолома отруйна" },
        { "Black Truffle", "Чорний трюфель" },
        { "Mycena pura", "Міцена чиста" }
    };

    public string Get(string key)
    {
        return data[key];
    }
}
