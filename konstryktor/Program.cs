using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace konstryktor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            Student student2 = new Student("Anna");
            Student student3 = new Student("Ivan", 22, "223");

            student1.PrintInfo();
            student2.PrintInfo();
            student3.PrintInfo();
        }
    }
    class Student
    {
        public string Name;
        public int Age;
        public string Group;

        public Student()
        {
            Name = "Без имени";
            Age = 0;
            Group = "Без группы";
            Console.WriteLine("Студент создан по умолчанию");
        }
        public Student(string name) : this()
        {
            Name = name;
            Console.WriteLine("Студенту было присвоено имя");
        }
        public Student(string name, int age, string group)
        {
            Name = name;
            Age = age;
            Group = group;
            Console.WriteLine("Сработал конструктор со всеми параметрами");
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Имя студента: {Name}. Возраст студента: {Age}. Группа студента: {Group}.");
        }
    }
}
