using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Практика_13.Animals.Animal;
using static Практика_13.Course;
using static Практика_13.Employee;

namespace Практика_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager mgr = new Manager("Соков Кирилл", "Менеджер", 80000, new DateTime(2010, 12, 8), 42);
            Developer dev = new Developer("Гудов Данил", "Разработчик", 70000, new DateTime(2008, 11, 9), "C#");
            Director dir = new Director("Гущин Cергей", "Директор", 150000, new DateTime(2011, 1, 20), "Topus");
            Console.WriteLine(mgr.Sobranie());
            Console.WriteLine(dev.WriteCode());
            Console.WriteLine(dir.Raspilbydzheta());
            Console.WriteLine();
            CheckingAccount checking = new CheckingAccount(1488, 200000, "Гудов Данил", 10000);
            SavingsAccount savings = new SavingsAccount(6578, 300000, "Соков Кирилл", 1);
            CreditAccount credit = new CreditAccount(1234, -15000, "Сергей Гущин", 30000, "05.01.2026");
            Console.WriteLine("Текущий счет:");
            checking.ShowInfo();
            Console.WriteLine("Сберегательный счет:");
            savings.ShowInfo();
            Console.WriteLine("Кредитный счет:");
            credit.ShowInfo();
            Console.WriteLine();
            Book book = new Book("Серебрянный глаз", "Скот Коутен", 2015, 184, "228-1488");
            Magazine magazine = new Magazine("Анекдоты", "Петросян", 2020, 58, "Еженедельный");
            DVD dvd = new DVD("Аватар", "Джеймс Кэмерон", 2009, 162, "7.9");
            Audiobook audiobook = new Audiobook("Повести Даниэля гудини", "Моргенштерн", 2023, 42, "BABY MELO");
            Console.WriteLine("Книга:");
            book.ShowInfo();
            Console.WriteLine("Журнал:");
            magazine.ShowInfo();
            Console.WriteLine("DVD:");
            dvd.ShowInfo();
            Console.WriteLine("Аудиокнига:");
            audiobook.ShowInfo();
            Console.WriteLine();
            VideoCourse mgg = new VideoCourse("Арсен Маркарян", "курсы видео", "Арсен", 1000000, 48, "96ч");
            TextCourse deg = new TextCourse("Кизару", "текстовые курсы", "Олег", 16, 500000, 13);
            InteractiveCourse dig = new InteractiveCourse("Даниэло Гудини", "интерактивные курсы", "Даниэло", 424242, 19, 10);
            Console.WriteLine(mgg.VideoCourseInfo());
            Console.WriteLine(deg.TextCourseInfo());
            Console.WriteLine(dig.InteractiveCourseInfo());
            Console.WriteLine();
            Mammal mgd = new Mammal("Амурский тигр", 12, "дальний восток", "мясо", "жёстая и пышная", "105 дней");
            Bird dec = new Bird("Орел", 2, "горы", "мыши", "165", "гнездо");
            Reptile div = new Reptile("Аллегатор", 16, "реки", "мелкие млекопитающие", "мягкая и эластичная", 19);
            Fish anm = new Fish("Щука", 3, "реки и озера", "плотоядная", "мелкие рыбы", 4);
            Console.WriteLine(mgd.MammalInfo());
            Console.WriteLine(dec.BirdInfo());
            Console.WriteLine(div.ReptileInfo());
            Console.WriteLine(anm.FishInfo());
            Console.ReadLine();
        }
    }
}