// ============= Файл: Applicant.cs =============
using System;

namespace DormitoryLibrary
{
    // ПР3, п.6: Наследование от абстрактного класса
    public class Applicant : UniversityMember
    {
        // Поля класса
        private int _priorityScore;
        private string _fullName;
        
        // ПР3, п.6: Реализация абстрактного свойства
        public override string FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }
        
        // Свойство для баллов
        public int PriorityScore
        {
            get { return _priorityScore; }
            set { _priorityScore = value; }
        }
        
        // Конструктор
        public Applicant()
        {
            _priorityScore = 0;
            _fullName = "Не указано";
        }
        
        // Конструктор с параметрами
        public Applicant(string name, int score)
        {
            _fullName = name;
            _priorityScore = score;
        }
        
        // Метод для вывода информации
        public override void DisplayInfo()
        {
            Console.WriteLine($"Абитуриент: {_fullName}, Балл ЕГЭ: {_priorityScore}");
        }
        
        // ПР3, п.5: Метод для форматирования имени
        public override void FormatName()
        {
            if (!string.IsNullOrEmpty(_fullName))
            {
                string[] nameParts = _fullName.Split(' ');
                for (int i = 0; i < nameParts.Length; i++)
                {
                    if (nameParts[i].Length > 0)
                    {
                        string formattedPart = char.ToUpper(nameParts[i][0]) + 
                                                nameParts[i].Substring(1).ToLower();
                        nameParts[i] = formattedPart;
                    }
                }
                _fullName = string.Join(" ", nameParts);
                Console.WriteLine($"Имя отформатировано: {_fullName}");
            }
        }
    }
}