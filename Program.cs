// // // // // // // // Задание 1.1
// // // // // // // for (int i = 10; i >= 1; i--)
// // // // // // // {
// // // // // // //     Console.WriteLine(i);
// // // // // // // }

// // // // // // // // Задание 1.2
// // // // // // // for (int i = 2; i <= 50; i += 2)
// // // // // // // {
// // // // // // //     Console.WriteLine(i);
// // // // // // // }

// // // // // // // Задание 2
// // // // // // int sum = 0;
// // // // // // int count = 0;
// // // // // // for (int i = 1; i <= 100; i++)
// // // // // // {
// // // // // //     if (i % 3 == 0)
// // // // // //     {
// // // // // //         sum += i;
// // // // // //     }
// // // // // //     if (i % 7 == 0)
// // // // // //     {
// // // // // //         count++;
// // // // // //     }
// // // // // // }
// // // // // // Console.WriteLine($"Сумма кратных 3: {sum}");
// // // // // // Console.WriteLine($"Количество чисел, кратных 7: {count}");


// // // // // // Задание 3
// // // // // int number = Convert.ToInt32(Console.ReadLine());
// // // // // int positiveCount = 0;
// // // // // int negativeCount = 0;

// // // // // while (number != 0) {
// // // // //     if (number > 0) {
// // // // //         positiveCount++;
// // // // //     }
// // // // //     if (number < 0) {
// // // // //         negativeCount++;
// // // // //     }
// // // // //     number = Convert.ToInt32(Console.ReadLine());
// // // // // }

// // // // // Console.WriteLine($"Положительных: {positiveCount}");
// // // // // Console.WriteLine($"Отрицательных: {negativeCount}");

// // // // // Задание 4
// // // // string password;
// // // // bool flag = false;
// // // // int attempts = 0;

// // // // do
// // // // {
// // // //     Console.Write("Введите пароль: ");
// // // //     password = Console.ReadLine();
// // // //     attempts++;

// // // //     if (password == "qwerty")
// // // //     {
// // // //         Console.WriteLine("Доступ разрешён");
// // // //         flag = true;
// // // //         break;
// // // //     }
// // // // }
// // // // while (attempts < 3);

// // // // if (flag == false)
// // // // {
// // // //     Console.WriteLine("Доступ заблокирован");
// // // // }


// // // // Задание 5
// // // Console.Write("Введите число n (от 1 до 9): ");
// // // int n = Convert.ToInt32(Console.ReadLine());

// // // for (int i = 1; i <= 10; i++)
// // // {
// // //     Console.WriteLine($"{n} x {i} = {n * i}");
// // // }

// // // Задание 6
// // for (int i = 1; i <= 30; i++)
// // {
// //     if (i % 3 == 0)
// //     {
// //         continue;
// //     }
// //     if (i % 10 == 0 && i > 20)
// //     {
// //         break;
// //     }
// //     Console.WriteLine(i);
// // }


// // Итоговая задача. «Угадай число»
// int secret = 42;
// bool flag = false;

// for (int i = 1; i <= 5; i++)
// {
//     Console.Write("Введите число: ");
//     int digit = Convert.ToInt32(Console.ReadLine());

//     if (digit == secret)
//     {
//         Console.WriteLine($"Победа! Попыток: {i}");
//         flag = true;
//         break;
//     }
//     else if (digit > secret)
//     {
//         Console.WriteLine("Меньше");
//     }
//     else
//     {
//         Console.WriteLine("Больше");
//     }
// }

// if (flag == false)
// {
//     Console.WriteLine($"Вы проиграли, число было {secret}");
// }

// Дополнительное задание 
Console.Write("Введите целое положительное число: ");
int num = Convert.ToInt32(Console.ReadLine());
int sum = 0;
int count = 0;
while (num > 0)
{
    int lastDigit = num % 10;
    sum += lastDigit;
    count++;
    num = num / 10;
}
Console.WriteLine($"Сумма цифр: {sum}");
Console.WriteLine($"Количество цифр: {count}");