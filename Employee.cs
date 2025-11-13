using System;
namespace Практика_13
{
    public class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public DateTime Date { get; set; }
        public Employee(string name, string position, decimal salary, DateTime date)
        {
            Name = name;
            Position = position;
            Salary = salary;
            Date = date;
        }
        public class Manager : Employee
        {
            public int TeamSize { get; set; }
            public Manager(string name, string position, decimal salary, DateTime hireDate, int teamSize) : base(name, position, salary, hireDate)
            {
                TeamSize = teamSize;
            }
            public string Sobranie()
            {
                return $"{Name} проводит собрание с командой из {TeamSize} человек.";
            }
        }
        public class Developer : Employee
        {
            public string Yazykprogrammirovania { get; set; }

            public Developer(string name, string position, decimal salary, DateTime hireDate, string yazikprogramirovania) : base(name, position, salary, hireDate)
            {
                Yazykprogrammirovania = yazikprogramirovania;
            }
            public string WriteCode()
            {
                return $"{Name} пишет код на {Yazykprogrammirovania}.";
            }
        }
        public class Director : Employee
        {
            public string Otdel { get; set; }

            public Director(string name, string position, decimal salary, DateTime hireDate, string otdel) : base(name, position, salary, hireDate)
            {
                Otdel = otdel;
            }
            public string Raspilbydzheta()
            {
                return $"{Name}, директор отдела {Otdel}, утверждает бюджет.";
            }
        }
    }
}

