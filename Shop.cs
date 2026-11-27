// Торговец: список товаров и покупка. Товары не заканчиваются.

public class Shop
{
    private readonly Item[] _goods;

    public Shop(Item[] goods)
    {
        _goods = goods;
    }

    public int Count => _goods.Length;

    // Товар по индексу (индексы с 0). Если такого товара нет — null.
    public Item Get(int index)
    {
        if (index < 0 || index >= _goods.Length)
            return null;
        return _goods[index];
    }

    // Игрок покупает товар с номером number (номера с 1, как в списке товаров).
    // Возвращает сообщение для игрока.
    // Покупка не удаётся, если такого товара нет, в сумке нет места или не хватает золота.
    // Если покупка не удалась, золото игрока не меняется.
    public string Buy(Player player, int number)
    {
        Item item = Get(number - 1);
        if (item == null)
            return "У торговца нет товара с номером " + number + ".";

        // Проверяем, хватает ли золота до добавления в сумку
        if (player.Gold < item.Price)
            return "Не хватает золота: нужно " + item.Price + ", у вас " + player.Gold + ".";

        // Пробуем добавить предмет в сумку (метод Add должен возвращать true, если предмет поместился)
        if (!player.Bag.Add(item))
            return "Сумка полна.";

        // Списываем золото только после успешного добавления в сумку
        player.SpendGold(item.Price);

        return "Вы купили: " + item.Name + " за " + item.Price + " зол.";
    }
}