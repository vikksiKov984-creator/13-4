using _13_4;
using System;
using System.Diagnostics;

public string Title { get; set; }
public string Description { get; set; }
public string Author { get; set; }
public decimal Price { get; set; }

protected Course(string title, string description, string author, decimal price)
{
    Title = title;
    Description = description;
    Author = author;
    Price = price;
}

public virtual void DisplayInfo()
{
    Console.WriteLine($"Название: {Title}");
    Console.WriteLine($"Описание: {Description}");
    Console.WriteLine($"Автор: {Author}");
    Console.WriteLine($"Цена: {Price:C}");
}

public abstract decimal GetDiscountedPrice(decimal discountPercent);
}