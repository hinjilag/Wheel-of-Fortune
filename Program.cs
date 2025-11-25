using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
public class MainClass
{
    public static void Main()
    {
        string hidden = GenerateRandomWord();

        int points = 0;


        int numberFromSector = 0;

        string[] sectors = { "П", "+", "100", "200", "300", "400", "500", "Б", "x2", "150", "250", "350", "450" };
        string[] presents = { "ферреро роше", "милка", "комп", "пирожок с капустой", "новое кимоно", "уважение", "крепкий салам", "ниче (чоб жизнь малиной не казалась)" };

        string userCurrentWord = GenerateUserCurrentWord(hidden);

        int flagOfFull = 0;
        int flagOfDouble = 0;

        Console.WriteLine($"Если захочешь попробовать угадать слово целиком, напиши:" + "'угадываю'");
        Console.WriteLine();

        int diff = 0;// Оно  должно быть именно здесь,если будет внутри цикла будет обнуляться
        while (userCurrentWord != hidden)
        {
            Console.WriteLine($"Текущее количество очков: {points} ");
            Console.WriteLine();

            string casuallyChosedSector = sectors[new Random().Next(0, sectors.Length)];
            if (casuallyChosedSector == "Б")
            {
                Console.WriteLine();
                Console.WriteLine($"Сектор банкрот на барабане,Вы банкрот!");
                Console.WriteLine("К сожалению,игра закончена.");
                points = 0;
                break;
            }

            if (casuallyChosedSector == "+")
            {
                Console.WriteLine();
                Console.WriteLine(userCurrentWord);
                Console.WriteLine("Сектор ПЛЮС на барабане,я могу открыть одну любую букву,выбери какую");
                int letterNumber = int.Parse(Console.ReadLine());
                string changedUserString = SectorPLus(letterNumber, hidden, userCurrentWord);
                userCurrentWord = changedUserString;
                Console.WriteLine(userCurrentWord);
                continue;
            }


            if (casuallyChosedSector == "x2")
            {
                Console.WriteLine("Сектор УДВАИВАНИЯ на барабане,угадайте следующую буквы и ваши очки удвоятся");
                flagOfDouble = 1;
                continue;
            }

            else if (casuallyChosedSector == "П")
            {
                int prize_points = 500;
                int repeat = 0;
                Console.WriteLine();
                Console.WriteLine("Сектор ПРИЗ на барабане!");
                string present = presents[new Random().Next(0, presents.Length)];
                Console.WriteLine($"{prize_points} ОЧКОВ или ПРИЗ?");
                string choice = Console.ReadLine();
                while ((choice != "очки") && (repeat < 3))
                {
                    prize_points *= 2;
                    repeat++;
                    Console.WriteLine($"{prize_points} ОЧКОВ или ПРИЗ?");
                    choice = Console.ReadLine();
                }
                if (choice == "очки")
                {
                    Console.WriteLine($"ПОЗДРАВЛЯЕМ! НА ВАШ СЧЕТ НАЧИСЛИЛОСТЬ {prize_points} ОЧКОВ");
                    points = points + prize_points;
                    continue;
                }
                else
                {
                    Console.WriteLine($"ПОЗДРАВЛЯЕМ! ВАШ ПРИЗ - {present}");
                    break;
                }

            }
            else
            {
                numberFromSector = int.Parse(casuallyChosedSector);

            }
            Console.WriteLine($"Вам выпало {numberFromSector} очков.");
            Console.WriteLine("Введите следующую букву:");


            string command = Console.ReadLine();

            if (command == "угадываю")
            {
                Console.WriteLine("Введите слово целиком");

                string fullAnswer = Console.ReadLine();
                if (fullAnswer == hidden)
                {
                    Console.WriteLine($"И у нас есть победитель,слово отгадано!");
                    flagOfFull = 1;
                    break;
                }
                else
                {
                    Console.WriteLine("Нужно было подумать над ответом");
                    Console.WriteLine("Слово вы не угадали прощайте!");
                    break;
                }

            }
            else
            {
                char user_letter = command[0];
                string guess = "";
                for (int j = 0; j < hidden.Length; j++)
                {
                    if (hidden[j] == user_letter)
                    {

                        guess = guess + user_letter;
                    }
                    else
                    {
                        guess = guess + userCurrentWord[j];

                    }
                }

                if (guess != userCurrentWord)
                {
                    if (flagOfDouble == 1)
                    {
                        Console.WriteLine("Удваивание за прошлый ход сработало!");
                        points += 2 * numberFromSector;
                        diff++;
                        flagOfDouble = 0;
                    }
                    else
                    {

                        Console.WriteLine("Вы угадали букву!Баллы начисляются!");
                        points += numberFromSector;
                        diff++;
                    }
                }
                else
                {
                    diff = 0;

                }
                if (diff == 3)
                {

                    diff = 0;
                    bool isGuessed = ThreeBoxes();
                    if (isGuessed == true)
                    {
                        points += 5000;
                    }

                }
                Console.WriteLine(guess);
                userCurrentWord = guess;
            }

        }
        if ((userCurrentWord == hidden) || (flagOfFull == 1))
        {
            Console.WriteLine("И у нас есть победитель,и он угадал слово " + hidden);
            ChoosingGifts(points);
        }


    }
    static string GenerateRandomWord()
    {
        string listOfWords = "черемша умник джокер лабрадор роналду тайна негодяй";
        string[] oneOfList = listOfWords.Split(' ');
        string hidden = oneOfList[new Random().Next(0, oneOfList.Length)];
        return hidden;
    }
    static string GenerateUserCurrentWord(string hidden)
    {
        string userCurrentWord = "";
        for (int i = 0; i < hidden.Length; i++)
        {
            userCurrentWord += "*";
        }
        return userCurrentWord;
    }
    static string SectorPLus(int letterNumber, string hidden, string userCurrentWord)
    {
        string changedUserString = "";
        for (int i = 0; i < userCurrentWord.Length; i++)
        {
            if (i == letterNumber - 1)
            {
                changedUserString += hidden[letterNumber - 1];
            }
            else
            {
                changedUserString += userCurrentWord[i];
            }
        }
        return changedUserString;
    }
    static bool ThreeBoxes()
    {
        Console.WriteLine();
        Console.WriteLine("ТРИ ПОДРЯД угаданные буквы , дают вам право на ТРИ ШКАТУЛКИ");
        Console.WriteLine("ТРИ ШКАТУЛКИ В СТУДИЮ");
        Console.WriteLine("Какую шкатулку выбираете?");

        string option = Console.ReadLine();

        int[] secret = { 0, 5000, 0 };
        if (option == "2")
        {
            Console.WriteLine("ВЫ УГАДАЛИ, 5000 очков на Ваш счет");

            return true;
        }
        else
        {
            Console.WriteLine("К СОЖАЛЕНИЮ ВЫ ОШИБЛИСЬ С ВЫБОРОМ");
            return false;
        }
    }
    static void ChoosingGifts(int points)
    {
        Console.WriteLine("На вашем счету " + points + " баллов");
        Console.WriteLine("Выберите приз:");
        string[] finalGifts = { "бмв е34", "марк 2", "ауди к7", "гранта(((","мерс глс" };
        int[] valueOfFinals = { 1000, 5000, 3500, 4000, 3000 };
        List<string> chosedGifts = new List<string>();
        for (int i = 0; i < finalGifts.Length; i++)
        {
            Console.WriteLine($"{i + 1}) {finalGifts[i]} - {valueOfFinals[i]}");
        }
        while (points > 1000)
        {
            int finalChoice = int.Parse(Console.ReadLine());
            if (valueOfFinals[finalChoice - 1] <= points)
            {
                chosedGifts.Add(finalGifts[finalChoice - 1]);
                points -= valueOfFinals[finalChoice - 1];

            }
            else
            {
                Console.WriteLine("Выберите другой приз!На этот вам не хватает!");
                //continue;

            }
        }
        Console.WriteLine("Ваши призы:");
        for (int i = 0; i < chosedGifts.Count; i++)
        {
            Console.WriteLine(chosedGifts[i]);
        }
        Console.WriteLine();
        Console.WriteLine("Поздравляем!Игра завершена,удачи в следующей тройке игроков!");

    }
}