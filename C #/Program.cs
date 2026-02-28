
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

class LogIn
{
    private string Login;
    private string Password;
    private string BirthDate;
    string path = "logins.txt";

    public LogIn(string login, string password, string birthDate)
    {
        Login = login;
        Password = password;
        BirthDate = birthDate;
    }





    public string GetLogin()
    {
        return Login;
    }
    public string GetPassword()
    { return Password; }
    public string GetBirthDate()
    { return BirthDate; }





    public bool Regis()
    {
        Console.WriteLine("1 LogIn\n2 LogOn");
        string asd = Console.ReadLine();
        if (asd == "1")
        {
            GetInfo();
            return true;  
        }
        else if (asd == "2")
        {
            bool success = LogOn();
            if (!success)
            {
                Console.WriteLine("Неверный логин или пароль. Попробуйте ещё раз.");
                return false;
            }
            return true;
        }
        else
        {
            Console.WriteLine("Error");
            return false;
        }
    }


    public void GetInfo()
    {
        Console.Write("Введите логин: ");
        string newLogin = Console.ReadLine();

        if (File.Exists(path))
        {
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length >= 1 && parts[0] == newLogin)
                {
                    Console.WriteLine("Ошибка: логин уже существует.");
                    return;
                  
                }
            }
        }

        Console.Write("Введите пароль: ");
        string newPassword = Console.ReadLine();

        Console.Write("Введите дату рождения (ДД.ММ.ГГГГ): ");
        string newBirthDate = Console.ReadLine();

        Login = newLogin;
        Password = newPassword;
        BirthDate = newBirthDate;

        string content = $"{Login},{Password},{BirthDate}\n";
        File.AppendAllText(path, content);

        Console.WriteLine("Регистрация прошла успешно.");
    }

    public bool LogOn()
    {
        Console.Write("Введите логин: ");
        string loginInput = Console.ReadLine();

        Console.Write("Введите пароль: ");
        string passwordInput = Console.ReadLine();

        if (File.Exists(path))
        {
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length >= 3 && parts[0] == loginInput && parts[1] == passwordInput)
                {
                    Login = parts[0];
                    Password = parts[1];
                    BirthDate = parts[2];
                    Console.WriteLine("Вход выполнен успешно.");
                    return true;
                }
            }
        }
        return false;
        Console.WriteLine("Error");
        
       
    }

    public void History()
    {
        int correctCount = 0;
        string content = File.ReadAllText("history.txt");
        Console.WriteLine(content);

        string correctAnswersPath = "answerhis.txt";
        string correctAnswersLine = File.ReadAllText(correctAnswersPath);
        string[] correctAnswers = correctAnswersLine.Trim().Split(' ');
        Console.WriteLine("Введите ваши ответы, разделённые пробелами:");
        string userInput = Console.ReadLine();
        string[] userAnswers = userInput.Trim().Split(' ');
        int total = correctAnswers.Length;

        for (int i = 0; i < total; i++)
        {
            if (i < userAnswers.Length && userAnswers[i].Equals(correctAnswers[i], StringComparison.OrdinalIgnoreCase))
            {
                correctCount++;
            }
        }

        Console.WriteLine($"Результат: {correctCount} из {total} правильных.");

        string path = "lastresults.txt";
        string path1 = "top20.txt";
        string newLine = $"{Login} Результат: {correctCount} из {total} правильных. По Истории\n";

        File.AppendAllText(path, newLine);
        File.AppendAllText(path1, newLine);
    }


    public void Geo()
    {
        int correctCount = 0;
        string content = File.ReadAllText("geo.txt");
        Console.WriteLine(content);
        string correctAnswersPath = "answergeo.txt";
        string correctAnswersLine = File.ReadAllText(correctAnswersPath);
        string[] correctAnswers = correctAnswersLine.Trim().Split(' ');
        Console.WriteLine("Введите ваши ответы, разделённые пробелами:");
        string userInput = Console.ReadLine();
        string[] userAnswers = userInput.Trim().Split(' ');
        int total = correctAnswers.Length;

        for (int i = 0; i < total; i++)
        {
            if (i < userAnswers.Length && userAnswers[i].Equals(correctAnswers[i], StringComparison.OrdinalIgnoreCase))
            {
                correctCount++;
            }
        }
        Console.WriteLine($"Результат: {correctCount} из {total} правильных.");



        string path = "lastresults.txt";
        string path1 = "top20.txt";

        string newLine = $"{Login} Результат: {correctCount} из {total} правильных. По Географии\n";

        File.AppendAllText(path, newLine);
        File.AppendAllText(path1, newLine);

    }


    public void Biology()
    {
        int correctCount = 0;
        string content_1 = File.ReadAllText("history.txt");
        Console.WriteLine(content_1);

        string correctAnswersPath = "answerhis.txt";
        string correctAnswersLine = File.ReadAllText(correctAnswersPath);
        string[] correctAnswers = correctAnswersLine.Trim().Split(' ');
        Console.WriteLine("Введите ваши ответы, разделённые пробелами:");
        string userInput = Console.ReadLine();
        string[] userAnswers = userInput.Trim().Split(' ');
        int total = correctAnswers.Length;

        for (int i = 0; i < total; i++)
        {
            if (i < userAnswers.Length && userAnswers[i].Equals(correctAnswers[i], StringComparison.OrdinalIgnoreCase))
            {
                correctCount++;
            }
        }
        Console.WriteLine($"Результат: {correctCount} из {total} правильных.");



        string path = "lastresults.txt";
        string path1 = "top20.txt";

        string newLine = $"{Login} Результат: {correctCount} из {total} правильных. По Истррии\n";

        File.AppendAllText(path, newLine);
        File.AppendAllText(path1, newLine);
    }



public void ReplacePassword()
{
    Console.Write("Введите старый пароль: ");
    string oldPassword = Console.ReadLine();

    if (oldPassword != Password)
    {
        Console.WriteLine("Старый пароль введён неверно.");
        return;
    }

    Console.Write("Введите новый пароль: ");
    string newPassword = Console.ReadLine();

    string[] lines = File.ReadAllLines(path);
    for (int i = 0; i < lines.Length; i++)
    {
        string[] parts = lines[i].Split(',');
        if (parts.Length >= 3 && parts[0] == Login && parts[1] == Password)
        {
            parts[1] = newPassword;
            lines[i] = string.Join(",", parts);
            Password = newPassword;
            break;
        }
    }

    File.WriteAllLines(path, lines);
    Console.WriteLine("Пароль обновлён.");
}



public void ReplaceDate()
{
    Console.Write("Введите старую дату рождения (ДД.ММ.ГГГГ): ");
    string oldDate = Console.ReadLine();

    if (oldDate != BirthDate)
    {
        Console.WriteLine("Дата рождения введена неверно.");
        return;
    }

    Console.Write("Введите новую дату рождения (ДД.ММ.ГГГГ): ");
    string newDate = Console.ReadLine();

    string[] lines = File.ReadAllLines(path);
    for (int i = 0; i < lines.Length; i++)
    {
        string[] parts = lines[i].Split(',');
        if (parts.Length >= 3 && parts[0] == Login && parts[2] == BirthDate)
        {
            parts[2] = newDate;
            lines[i] = string.Join(",", parts);
            BirthDate = newDate;
            break;
        }
    }

    File.WriteAllLines(path, lines);
    Console.WriteLine("Дата рождения обновлена.");
}


}



class Program
{
    static void Main()
    {
        LogIn user = new LogIn("", "","");

        bool loggedIn = false;
        while (!loggedIn)
        {
            loggedIn = user.Regis();
        }
        



        while (true)
        {
            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1. Пройти викторину");
            Console.WriteLine("2. Посмотреть последние результаты");
            Console.WriteLine("3. Посмотреть таблицу лидеров    ");
            Console.WriteLine("4. Поменять логин и пороль");
            Console.WriteLine("5. Выйти и войти заново");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Выберите тему викторины:");
                Console.WriteLine("1. Биология");
                Console.WriteLine("2. География");
                Console.WriteLine("3. История");

                string subject = Console.ReadLine();

                if (subject == "1")
                {
                    user.Biology();
                }
                else if (subject == "2")
                {
                    user.Geo();
                }
                else if (subject == "3")
                {
                    user.History();
                }
                else
                {
                    Console.WriteLine("Неверный выбор темы.");
                }
            }
            else if (choice == "2")
            {
                Console.WriteLine("Последние результаты:");
                if (File.Exists("lastresults.txt"))
                    Console.WriteLine(File.ReadAllText("lastresults.txt"));
                else
                    Console.WriteLine("Нет данных.");
            }
            else if (choice == "3")
            {
                Console.WriteLine("Топ 20 игроков:");
                if (File.Exists("top20.txt"))
                    Console.WriteLine(File.ReadAllText("top20.txt"));
                else
                    Console.WriteLine("Нет данных.");
            }
            else if (choice == "4")
            {
                Console.WriteLine("Что вы хотите изменить?");
                Console.WriteLine("1. Пароль");
                Console.WriteLine("2. Дату рождения");
                string a = Console.ReadLine();

                if (a == "1")
                {
                    user.ReplacePassword();
                }
                else if (a == "2")
                {
                    user.ReplaceDate();
                }
                else
                {
                    Console.WriteLine("Неверный выбор.");
                }
            }

            else if (choice == "5")
            {
                Console.Clear();
                user.Regis();
            }
            else
            {
                Console.WriteLine("Неверный ввод.");
            }
        }
    }
}
