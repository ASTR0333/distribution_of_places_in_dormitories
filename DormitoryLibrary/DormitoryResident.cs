// ============= Файл: DormitoryResident.cs =============
using System;

namespace DormitoryLibrary
{
    // ПР3, п.1: Класс-наследник
    public class DormitoryResident : Applicant
    {
        // ПР3, п.1: Дополнительное поле
        private int _roomNumber;
        
        // ПР3, п.1: Свойство для номера комнаты
        public int RoomNumber
        {
            get { return _roomNumber; }
            set { _roomNumber = value; }
        }
        
        // ПР3, п.1: Конструктор с параметрами
        public DormitoryResident(string name, int score, int room) : base(name, score)
        {
            _roomNumber = room;
        }
        
        // ПР3, п.1: Переопределение метода с использованием base
        public override void DisplayInfo()
        {
            base.DisplayInfo(); // Использование метода базового класса
            Console.WriteLine($"Номер комнаты в общежитии: {_roomNumber}");
        }
    }
}