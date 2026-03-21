using System;
using DormitoryLibrary; // ПР3, п.4: Подключение библиотеки классов

namespace CommunityDistribution
{
    class Program
    {
        // ПР3, п.2: Метод, не являющийся членом класса (с out параметрами)
        static void InputApplicantData(out int score, out string name)
        {
            Console.WriteLine("Введите ФИО абитуриента:");
            name = Console.ReadLine();
            
            Console.WriteLine("Введите балл ЕГЭ (0-300):");
            while (!int.TryParse(Console.ReadLine(), out score) || score < 0 || score > 300)
            {
                Console.WriteLine("Некорректный ввод. Введите число от 0 до 300:");
            }
        }
        
        // ПР3, п.3: Метод для поиска фамилии с использованием Split и Compare 
        static bool FindSurnameInString(string input, string surname)
        {
            // Разделение строки на слова
            string[] words = input.Split(new char[] { ' ', '.', ',', '!', '?', ';', ':', '-' }, 
                                         StringSplitOptions.RemoveEmptyEntries);
            
            foreach (string word in words)
            {
                // Использование только Compare (запрещены Contains, Equals и др.)
                if (string.Compare(word, surname, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    return true;
                }
            }
            return false;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(" ПРАКТИЧЕСКАЯ РАБОТА 1 ");

            
            // ПР1: Создание объекта класса из библиотеки
            Applicant applicant1 = new Applicant();
            
            // ПР1: Ввод значений полей с клавиатуры с проверкой
            Console.WriteLine("Введите ФИО абитуриента:");
            string inputName = Console.ReadLine();
            
            int inputScore;
            Console.WriteLine("Введите балл ЕГЭ (0-300):");
            
            while (!int.TryParse(Console.ReadLine(), out inputScore) || inputScore < 0 || inputScore > 300)
            {
                Console.WriteLine("Некорректный ввод. Введите число от 0 до 300:");
            }
            
            applicant1.FullName = inputName;
            applicant1.PriorityScore = inputScore;
            
            Console.WriteLine("\nИнформация об абитуриенте:");
            applicant1.DisplayInfo();
            
            Console.WriteLine("\n ПРАКТИЧЕСКАЯ РАБОТА 2 \n");
            
            // ПР2, п.2а: Ввод размерности и элементов целочисленного массива
            Console.WriteLine("Введите размерность целочисленного массива:");
            int arraySize;
            while (!int.TryParse(Console.ReadLine(), out arraySize) || arraySize <= 0)
            {
                Console.WriteLine("Введите положительное целое число:");
            }
            
            int[] intArray = new int[arraySize];
            Console.WriteLine($"Введите {arraySize} элементов массива:");
            for (int i = 0; i < arraySize; i++)
            {
                while (!int.TryParse(Console.ReadLine(), out intArray[i]))
                {
                    Console.WriteLine("Введите целое число:");
                }
            }
            
            // Нахождение наибольшего значения с помощью foreach
            int maxValue = intArray[0];
            foreach (int num in intArray)
            {
                if (num > maxValue)
                {
                    maxValue = num;
                }
            }
            Console.WriteLine($"Наибольшее значение в массиве: {maxValue}");
            
            // ПР2, п.2б: Формирование массива строк
            string[] stringArray = new string[arraySize];
            string surname = "Герик"; 
            
            for (int i = 0; i < arraySize; i++)
            {
                stringArray[i] = surname + intArray[i];
            }
            
            Console.WriteLine("\nСформированный массив строк:");
            foreach (string str in stringArray)
            {
                Console.WriteLine(str);
            }
            
            // ПР2, п.2в: Заполнение полей объекта найденными значениями
            int maxIndex = 0;
            for (int i = 1; i < arraySize; i++)
            {
                if (intArray[i] > intArray[maxIndex])
                {
                    maxIndex = i;
                }
            }
            
            Applicant applicant2 = new Applicant();
            applicant2.PriorityScore = intArray[maxIndex];
            applicant2.FullName = stringArray[maxIndex];
            
            Console.WriteLine("\nОбъект с заполненными полями (макс. значение):");
            applicant2.DisplayInfo();
            
            // ПР2, п.4: Создание и заполнение массива объектов
            Console.WriteLine("\nВведите количество абитуриентов:");
            int applicantsCount;
            while (!int.TryParse(Console.ReadLine(), out applicantsCount) || applicantsCount <= 0)
            {
                Console.WriteLine("Введите положительное целое число:");
            }
            
            Applicant[] applicants = new Applicant[applicantsCount];
            
            for (int i = 0; i < applicantsCount; i++)
            {
                Console.WriteLine($"\nВвод данных для абитуриента {i + 1}:");
                applicants[i] = new Applicant();
                
                Console.WriteLine("Введите ФИО:");
                applicants[i].FullName = Console.ReadLine();
                
                Console.WriteLine("Введите балл ЕГЭ (0-300):");
                int score;
                while (!int.TryParse(Console.ReadLine(), out score) || score < 0 || score > 300)
                {
                    Console.WriteLine("Введите число от 0 до 300:");
                }
                applicants[i].PriorityScore = score;
            }
            
            Console.WriteLine("\nИнформация о всех абитуриентах:");
            foreach (Applicant a in applicants)
            {
                a.DisplayInfo();
            }
            
            // Поиск объекта с наибольшим целочисленным значением
            Applicant maxScoreApplicant = applicants[0];
            foreach (Applicant a in applicants)
            {
                if (a.PriorityScore > maxScoreApplicant.PriorityScore)
                {
                    maxScoreApplicant = a;
                }
            }
            
            Console.WriteLine("\nАбитуриент с наибольшим баллом ЕГЭ:");
            maxScoreApplicant.DisplayInfo();
            
            Console.WriteLine("\n ПРАКТИЧЕСКАЯ РАБОТА 3 \n");
            
            // ПР3, п.1: Демонстрация класса-наследника из библиотеки
            Console.WriteLine("ПР3, п.1: Класс-наследник (DormitoryResident из библиотеки):");
            DormitoryResident resident = new DormitoryResident("Герик Алексей", 285, 101);
            resident.DisplayInfo();
            
            // ПР3, п.2: Использование метода с out параметрами
            int newScore;
            string newName;
            InputApplicantData(out newScore, out newName);
            
            Applicant applicant3 = new Applicant();
            applicant3.PriorityScore = newScore;
            applicant3.FullName = newName;
            
            Console.WriteLine("\nСозданный объект из введенных данных (метод с out):");
            applicant3.DisplayInfo();
            
            // ПР3, п.3: Поиск фамилии в строке
            Console.WriteLine("\nВведите строку для поиска фамилии:");
            string searchString = Console.ReadLine();
            string studentSurname = "Герик"; 
            
            bool found = FindSurnameInString(searchString, studentSurname);
            Console.WriteLine($"Фамилия '{studentSurname}' {(found ? "найдена" : "не найдена")} в строке");
            
            // ПР3, п.4: Использование объектов из библиотеки (уже используется выше)
            Console.WriteLine("\nПР3, п.4: Использование библиотеки классов:");
            Console.WriteLine("Классы Applicant и DormitoryResident подключены из DormitoryLibrary");
            
            // ПР3, п.5: Форматирование имени (метод из библиотеки)
            Console.WriteLine("\nПР3, п.5: Форматирование имени (метод FormatName из библиотеки):");
            Applicant applicant4 = new Applicant();
            applicant4.FullName = "ГЕРик АЛексей андрЕЕВИЧ";
            Console.WriteLine($"Исходное имя: {applicant4.FullName}");
            applicant4.FormatName();
            

            // ПР3, п.6: Использование абстрактного класса из библиотеки
            Console.WriteLine("\nПР3, п.6: Использование абстрактного класса (UniversityMember из библиотеки):");
            UniversityMember member = new Applicant(); 
            member.FullName = "ГЕРик АЛЕКсей"; 
            
            member.FormatName();
            member.DisplayInfo();
        }
    }
}