using System;

class Program
{
    
    static double Add(double a, double b) => a + b;
    static double Subtract(double a, double b) => a - b;
    static double Multiply(double a, double b) => a * b;
    static double Divide(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Деление на ноль невозможно!");
        }
        return a / b;
    }
    static double Power(double a, double b) => Math.Pow(a, b);

    
    static void CalculatorApp()
    {
        Console.WriteLine("РАСШИРЕННЫЙ КАЛЬКУЛЯТОР");
        Console.WriteLine("Доступные операции: +, -, *, /, ^ (степень)");
        Console.WriteLine("Введите 'exit' для выхода");

        while (true)
        {
            try
            {
                Console.Write("\nВведите выражение (например: 5 + 3): ");
                string input = Console.ReadLine();

                if (input.ToLower() == "exit")
                {
                    Console.WriteLine("Выход из калькулятора...");
                    break;
                }

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 3)
                {
                    Console.WriteLine("Ошибка: неверный формат. Используйте: число операция число");
                    continue;
                }

                double num1 = double.Parse(parts[0]);
                string operation = parts[1];
                double num2 = double.Parse(parts[2]);

                double result;

                switch (operation)
                {
                    case "+":
                        result = Add(num1, num2);
                        break;
                    case "-":
                        result = Subtract(num1, num2);
                        break;
                    case "*":
                        result = Multiply(num1, num2);
                        break;
                    case "/":
                        result = Divide(num1, num2);
                        break;
                    case "^":
                        result = Power(num1, num2);
                        break;
                    default:
                        Console.WriteLine("Ошибка: неизвестная операция");
                        continue;
                }

                Console.WriteLine($"Результат: {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите числа в правильном формате");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
            }
        }
    }

    
    static void SafeDivisionApp()
    {
        Console.WriteLine("\nБЕЗОПАСНОЕ ДЕЛЕНИЕ");

        Console.Write("Введите делимое: ");
        double dividend = double.Parse(Console.ReadLine());

        double divisor;
        while (true)
        {
            Console.Write("Введите делитель: ");
            string input = Console.ReadLine();

            if (double.TryParse(input, out divisor))
            {
                if (divisor != 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("На ноль делить нельзя. Повторите ввод делителя:");
                }
            }
            else
            {
                Console.WriteLine("Ошибка: введите число. Повторите ввод делителя:");
            }
        }

        double result = dividend / divisor;
        Console.WriteLine($"Результат деления: {result}");
    }

    
    static void InputValidationApp()
    {
        Console.WriteLine("\nПРОВЕРКА КОРРЕКТНОСТИ ВВОДА");
        Console.WriteLine("Введите целое число (для выхода введите 'quit'):");

        while (true)
        {
            try
            {
                Console.Write("Ввод: ");
                string input = Console.ReadLine();

                if (input.ToLower() == "quit")
                {
                    Console.WriteLine("Завершение программы...");
                    break;
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ArgumentException("Ввод не может быть пустым!");
                }

                int number = int.Parse(input);
                Console.WriteLine($"Вы ввели корректное число: {number}");

                
                Console.WriteLine("Хотите ввести еще число? (y/n): ");
                if (Console.ReadLine().ToLower() != "y")
                    break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите целое число в правильном формате!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: число слишком большое или слишком маленькое!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
            }
        }
    }

    
    static void DebuggedCalculatorApp()
    {
        Console.WriteLine("\nКАЛЬКУЛЯТОР С ИСПРАВЛЕННЫМИ ОШИБКАМИ");

        // ИСПРАВЛЕННАЯ ОШИБКА 1: Было неправильное присваивание переменной
        // Было: int result = num1 + num2; (оба int, хотя могли быть double)
        // Стало: правильное преобразование типов

        Console.WriteLine("Введите первое число: ");
        string input1 = Console.ReadLine();

        Console.WriteLine("Введите второе число: ");
        string input2 = Console.ReadLine();

        try
        {
            // ИСПРАВЛЕННАЯ ОШИБКА 2: Добавлена проверка формата
            // Было: Convert.ToInt32(input1) без проверки
            // Стало: использование TryParse для безопасного преобразования
            if (!double.TryParse(input1, out double num1))
            {
                throw new FormatException("Первое число введено неверно!");
            }

            if (!double.TryParse(input2, out double num2))
            {
                throw new FormatException("Второе число введено неверно!");
            }

            Console.WriteLine("Выберите операцию (+, -, *, /): ");
            string operation = Console.ReadLine();

            double result;

            switch (operation)
            {
                case "+":
                    result = num1 + num2; 
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    // ошибка Добавлена проверка деления на ноль
                    // Было result = num1 / num2; без проверки
                    // Стало проверка перед делением
                    if (num2 == 0)
                    {
                        throw new DivideByZeroException("Деление на ноль невозможно!");
                    }
                    result = num1 / num2;
                    break;
                default:
                    throw new InvalidOperationException("Неизвестная операция!");
            }

            Console.WriteLine($"Результат: {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    
    static void DebuggingInfo()
    {
        Console.WriteLine("\n=== ИНФОРМАЦИЯ ОБ ОТЛАДКЕ ===");
        Console.WriteLine("Для отладки в Visual Studio:");
        Console.WriteLine("1. Установите точку останова - щелкните слева от строки кода");
        Console.WriteLine("2. Нажмите F5 для запуска в режиме отладки");
        Console.WriteLine("3. Используйте F10 для шага с обходом, F11 для шага с заходом");
        Console.WriteLine("4. Наведите курсор на переменную, чтобы увидеть её значение");
        Console.WriteLine("5. Используйте окно 'Локальные' для просмотра всех переменных");

        Console.WriteLine("\nОтличия VS Code и Visual Studio 2022:");
        Console.WriteLine("- Visual Studio 2022: более удобный интерфейс, лучшие подсказки");
        Console.WriteLine("- Visual Studio Code: легковесный, быстрее запускается");
        Console.WriteLine("- VS 2022: встроенная конфигурация для .NET, не требует настройки");
        Console.WriteLine("- VS Code: требует установки расширения C# и настройки launch.json");
        Console.WriteLine("- VS 2022: лучше интеграция с системой контроля версий");
    }

    
    static void Main()
    {
        Console.WriteLine("=== ЛАБОРАТОРНАЯ РАБОТА ПО C# ===");

        while (true)
        {
            Console.WriteLine("\nВыберите задание:");
            Console.WriteLine("1. Расширенный калькулятор");
            Console.WriteLine("2. Информация об отладке");
            Console.WriteLine("3. Безопасное деление");
            Console.WriteLine("4. Проверка корректности ввода");
            Console.WriteLine("5. Исправленный калькулятор (отладка)");
            Console.WriteLine("0. Выход");

            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CalculatorApp();
                    break;
                case "2":
                    DebuggingInfo();
                    break;
                case "3":
                    SafeDivisionApp();
                    break;
                case "4":
                    InputValidationApp();
                    break;
                case "5":
                    DebuggedCalculatorApp();
                    break;
                case "0":
                    Console.WriteLine("Завершение программы...");
                    return;
                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }
        }
    }
}