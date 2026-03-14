// ============= Файл: UniversityMember.cs =============
using System;

namespace DormitoryLibrary
{
    // ПР3, п.6: Абстрактный класс
    public abstract class UniversityMember
    {
        // Добавляем абстрактное свойство FullName, которое будут реализовывать наследники
        public abstract string FullName { get; set; }
        
        
        
        public abstract void DisplayInfo();
        public abstract void FormatName();
    }
}