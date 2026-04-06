
using lab7;
using lab7.Exceptions;
using lab7.Interfaces;
using lab7.Service;
using System.Reflection;

if (DateTime.Now.DayOfWeek == DayOfWeek.Sunday)
{
    Console.WriteLine("Сьогодні неділя. Знайомства не проводяться.");
    return;
}

Random rnd = new Random();

Human[] people =
            {
                new Student("Кирил"),
                new Botan("Ігор"),
                new Girl("Олена"),
                new PrettyGirl("Катерина"),
                new SmartGirl("Марія")
            };

for (int i = 0; i < people.Length; i++)
{
    for (int j = 0; j < people.Length; j++)
    {
        if (i == j) continue;

        Human first = people[i], second = people[j];
        Console.WriteLine($"\nТест: {first} + {second}");

        try
        {
            bool firstLikes, secondLikes;
            var child = CoupleService.Couple(first, second, out firstLikes, out secondLikes);
            Console.WriteLine($"Результат: {child?.ToString() ?? "немає пари"}");
        }
        catch (SameGenderException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}

ConsoleKeyInfo key;

do
{
    Human first = people[rnd.Next(people.Length)];
    Human second = people[rnd.Next(people.Length)];
    PropertyInfo? LastNameProperty;

    Console.WriteLine();
    Console.WriteLine($"Зустрічаються: {first} та {second}");

    try
    {
        bool firstLikes, secondLikes;

        IHasName child = CoupleService.Couple(first, second,
                                           out firstLikes, out secondLikes);

        Console.WriteLine(
            $"Опитування: {first.GetType().Name} -> " +
            $"{(firstLikes ? "подобається" : "не подобається")}; " +
            $"{second.GetType().Name} -> " +
            $"{(secondLikes ? "подобається" : "не подобається")}");

        if (child != null)
        {
            Console.WriteLine(
                $"дочірній об'єкт {child.GetType().Name} з ім'ям {child.Name}");

            LastNameProperty = child.GetType().GetProperty("LastName",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (LastNameProperty != null)
            {
                Console.WriteLine($"прізвище: {LastNameProperty.GetValue(child)}");
            }
        }
        else
        {
            Console.WriteLine("Пари не вийшло.");
        }
    }
    catch (SameGenderException ex)
    {
        Console.WriteLine("Помилка: " + ex.Message);
    }

    Console.WriteLine("Enter – наступна пара, Q або F10 – вихід.");
    key = Console.ReadKey(true);
}
while (key.Key != ConsoleKey.Q && key.Key != ConsoleKey.F10);