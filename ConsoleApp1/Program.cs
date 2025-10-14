int number;          // текущее число
int index = 0;       // номер числа
int lastIndex = -1;  // номер последнего, оканчивающегося на 7

do
{
    Console.Write("Введите число (0-конец):");
    string input = Console.ReadLine();
    //Проверяем, можно ли преобразовать ввод в число
    if (!int.TryParse(input, out number))
    {
        Console.WriteLine("Ошибка! Введите целое число.");
        continue; //возвращает к началу цикла
    }

    index++; // увеличиваем номер

    if (number % 10 == 7) // если число оканчивается на 7
    {
        lastIndex = index; // запоминаем номер
    }

} while (number != 0); // пока не введён 0

if (lastIndex != -1)
{
    Console.WriteLine("Есть число, оканчивающееся на 7.");
    Console.WriteLine("Номер последнего такого числа: " + lastIndex);
}
else
{
    Console.WriteLine("Нет чисел, оканчивающихся на 7.");
}