// int age = 15;
// if (age >= 18)
// {
//     Console.WriteLine("Доступ разрешён");
// }
// else
// {
//     Console.WriteLine("Доступ запрещен");
//     Console.WriteLine($"Осталось до совершеннолетия: {18 - age}");
// }

// int age = 16;
// if(age < 13)
// {
//     Console.WriteLine("Ребёнок");
// }else if(age < 18){
//     Console.WriteLine("Подросток");
// }else if(age <= 59)
// {
//     Console.WriteLine("Взрослый");
// }
// else
// {
//     Console.WriteLine("Пенсионер");
// }


// int age = 16;
// double height = 1.4;
// bool flag = false;
// if (age >= 14 && height >= 1.5)
// {
//     Console.WriteLine("Можно кататься");
// }
// else if (height <= 1.5 && flag == true)
// {
//     Console.WriteLine("Можно кататься");
// }
// else
// {
//     Console.WriteLine("Пока нельзя");
// }




// //Задача Г
// Console.Write("Введите год: ");
// int year = int.Parse(Console.ReadLine());

// if ((year % 4 == 0 && year % 100 != 0) || year % 400 == 0)
// {
//     Console.WriteLine("Високосный год");
// }
// else
// {
//     Console.WriteLine("Не високосный год");
// }

// //Задача А
// Console.Write("Введите число: ");
// string input = Console.ReadLine();

// if (int.TryParse(input, out int number))
// {
//     if (number % 2 == 0)
//          Console.WriteLine("Число чётное");
//     else
//         Console.WriteLine("Число нечётное");
// }
// else
// {
//      Console.WriteLine("Ошибка: нужно ввести целое число");
// }


// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();
// if (string.IsNullOrEmpty(surname)) {
// Console.WriteLine("Фамилия не введена. Завершение работы.");
// return;
// }
// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
// var assigned = Enumerable.Range(1, 10)
// .OrderBy(_ => rnd.Next())
// .Take(2)
// .OrderBy(x => x)
// .ToList();
// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");



// //Вариант 9
// Console.WriteLine("Добро пожаловать в игру «Камень, Ножницы, Бумага»");
// Console.Write("Игрок 1, введите (К, Н, Б): ");
// string player1 = Console.ReadLine();

// Console.Write("Игрок 2, введите (К, Н, Б): ");
// string player2 = Console.ReadLine();

// if (player1 == player2)
// {
//     Console.WriteLine("Ничья!");
// }
// else if ((player1 == "К" && player2 == "Н") ||(player1 == "Н" && player2 == "Б") || (player1 == "Б" && player2 == "К"))
// {
//     Console.WriteLine("Игрок 1 победил!");
// }
// else if ((player2 == "К" && player1 == "Н") || (player2 == "Н" && player1 == "Б") || (player2 == "Б" && player1 == "К"))
// {
//     Console.WriteLine("Игрок 2 победил!");
// }
// else
// {
//     Console.WriteLine("Ошибка: нужно ввести только К, Н или Б.");
// }


// //Вариант 10
Console.Write("Введите возраст пассажира: ");
int age = int.Parse(Console.ReadLine());

Console.Write("Введите тип места (плацкарт, купе, СВ): ");
string seatType = Console.ReadLine();

double price;
switch (seatType)
{
    case "плацкарт":
        price = 1000;
        break;
    case "купе":
        price = 2000;
        break;
    case "СВ":
        price = 3000;
        break;
    default:
        Console.WriteLine("Ошибка: неизвестный тип места");
        return;
}

int discount = 0;

if (age < 10)
    discount = 50;
else if (age >= 18 && age <= 25)
    discount = 30;
else if (age >= 60)
    discount = 40;

double total = price * (100 - discount) / 100;

Console.WriteLine("Скидка: " + discount + "%");
Console.WriteLine("Итоговая стоимость: " + total + " руб.");