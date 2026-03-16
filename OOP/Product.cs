Console.Write("Введите название: ");
var name = Console.ReadLine();

Console.Write("Введите производителя: ");
var manufacturer = Console.ReadLine();

Console.Write("Введите цену: ");
var price = decimal.Parse(Console.ReadLine());

Console.Write("Дата производства (гггг-мм-дд): ");
var created = DateOnly.Parse(Console.ReadLine());

Console.Write("Срок годности (гггг-мм-дд): ");
var expired = DateOnly.Parse(Console.ReadLine());

var product = new Product(name, manufacturer, price, created, expired);

Console.WriteLine(product.ToString());
product.UpdatePrice(price * 10);
Console.WriteLine("Новая цена: " + product.Price);

public class Product
{
    public string Name { get; init; }
    public string Manufacturer { get; init; }
    public DateOnly CreationDate { get; init; }
    public DateOnly ExpirationDate { get; init; }
    public decimal Price { get; private set; }

    public Product(
        string name,
        string manufacturer,
        decimal price,
        DateOnly creationDate,
        DateOnly expirationDate
    )
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название пустое");

        if (string.IsNullOrWhiteSpace(manufacturer))
            throw new ArgumentException("Производитель не указан");

        if (price < 0)
            throw new ArgumentException("Цена отрицательная");

        if (expirationDate < creationDate)
            throw new ArgumentException("Срок годности не может быть раньше даты производства");

        Name = name;
        Manufacturer = manufacturer;
        Price = price;
        CreationDate = creationDate;
        ExpirationDate = expirationDate;
    }

    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < 0)
            throw new ArgumentException("Цена ниже нуля");
        Price = newPrice;
    }

    public override string ToString()
    {
        return $"Наименование: {Name}\n"
            + $"Производитель: {Manufacturer}\n"
            + $"Цена: {Price}\n"
            + $"Дата производства: {CreationDate:dd.MM.yyyy}\n"
            + $"Срок годности: {ExpirationDate:dd.MM.yyyy}";
    }
}
