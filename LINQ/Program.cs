using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Firm[] firms =
           {
                new Firm("China Town", new DateTime(2019, 04, 12), "Food", "John Smith", 12, "Sadovaya, 21 "),
                new Firm("WhiteWEB-industry", new DateTime(2017,02,06), "IT", "Leon Black", 124, "Novoselskogo, 27 "),
                new Firm("ITGlobal", new DateTime(2025,12,01), "IT", "Patrick Green", 92, "Torgovaya, 11 "),
                new Firm("MarketingProWhite", new DateTime(2007,08,07), "Marketing", "Ann Smooth", 35, "Astashkina, 37 "),
                new Firm("OdesSeo", new DateTime(2012,09,25), "Marketing", "Rick White", 232, "Ostrovidova, 3 "),
                new Firm("Green Food", new DateTime(2024,09,25), "Food", "Otto Hateway", 21, "London, 12A ")

                
            };

            firms[0].Staff.Add(new Employee("Lionel White", "Manager", "0677091234", "lionel14@gmail.com ", 3500));
            firms[0].Staff.Add(new Employee("Robert Pattinson", "Designer", "2347091234", "pattinson21@gmail.com ", 2200));
            firms[1].Staff.Add(new Employee("Ulrik Johnson", "Manager", "2367091234", "diulrik48@gmail.com ", 4200));
            firms[2].Staff.Add(new Employee("Lionel Wathlt", "Manager", "0677091234", "dilionel38@gmail.com ", 3000));


            Console.WriteLine("ВСЕ ФИРМЫ : ");
            Console.WriteLine();
            foreach (var firm in firms)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            Console.WriteLine("ФИРМЫ, У КОТОРЫХ В НАЗВАНИИ ЕСТЬ 'FOOD': ");
            Console.WriteLine();

            var query2 = from firm in firms
                         where firm.Name.Contains("Food")
                         select firm;

            foreach (var firm in query2)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            Console.WriteLine("РАБОТАЮТ В МАРКЕТИНГЕ: ");
            Console.WriteLine();

            var query3 = from firm in firms
                         where firm.Profile == "Marketing"
                         select firm;

            foreach (var firm in query3)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            Console.WriteLine("МАРКЕТИНГ ИЛИ  IT:");
            Console.WriteLine();

            var query4 = from firm in firms
                         where firm.Profile == "Marketing" || firm.Profile == "IT"
                         select firm;

            foreach (var firm in query4)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            Console.WriteLine("РАБОТНИКОВ БОЛЬШЕ 100: ");
            Console.WriteLine();

            var query5 = from firm in firms
                         where firm.Employees > 100
                         select firm;

            foreach (var firm in query5)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            Console.WriteLine("РАБОТНИКОВ  ОТ  100 до 300: ");
            Console.WriteLine();

            var query6 = from firm in firms
                         where firm.Employees >= 100 && firm.Employees <= 300
                         select firm;

            foreach (var firm in query6)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            Console.WriteLine("ФИРМЫ КОТ. В ЛОНДОНЕ: ");
            Console.WriteLine();

            var query7 = from firm in firms
                         where firm.Address == "London"
                         select firm;


            foreach (var firm in query7)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            Console.WriteLine("ФИРМЫ, В КОТ. ИМЯ ДИРЕКТОРА - WHITE: ");
            Console.WriteLine();

            var query8 = from firm in firms
                         let lastName = firm.DirectorName.Split(' ').Last()
                         where lastName == "White"
                         select firm;


            foreach (var firm in query8)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            Console.WriteLine("ФИРМЫ, ОСНОВАННЫЕ БОЛЬШЕ 2-Х ЛЕТ НАЗАД: ");
            Console.WriteLine();

            var query9 = from firm in firms
                         where (DateTime.Now - firm.Data).TotalDays > 365 * 2
                         select firm;

            foreach (var firm in query9)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            Console.WriteLine("ПРОШЛО  С ДАТЫ ОСНОВАНИЯ  123 ДНЯ: ");
            Console.WriteLine();

            var query10 = from firm in firms
                         where (DateTime.Now - firm.Data).TotalDays >= 123
                         select firm;

            foreach (var firm in query10)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            Console.WriteLine("Директор Black и название содержит White: ");
            Console.WriteLine();

            var query11 = from firm in firms
                          let lastName = firm.DirectorName.Split(' ').Last()
                          where lastName == "Black" && firm.Name.Contains("White")
                          select firm;

            foreach (var firm in query11)
            {
                Console.WriteLine(firm.Name);
            }

            Console.WriteLine();
            

            var employeesOfFirm = from f in firms
                                  where f.Name == "China Town"
                                  from e in f.Staff
                                  select e;

            Console.WriteLine("Сотрудники China Town: ");
            foreach (var e in employeesOfFirm)
            {
                Console.WriteLine($"Имя: {e.Name}, Должность: {e.Position}, Телефон: {e.Salary}, Email: {e.Email}, Зарплата: {e.Salary}");
            }

            

            var richEmployees = from f in firms
                                  where f.Name == "China Town"
                                  from e in f.Staff
                                  where e.Salary > 3000
                                  select e;

            Console.WriteLine("Сотрудники China Town с зарплатой > 3000: ");
            foreach (var e in richEmployees)
            {
                Console.WriteLine($"Имя: {e.Name}, Должность: {e.Position}, Телефон: {e.Salary}, Email: {e.Email}, Зарплата: {e.Salary}");
            }

            var managers = from f in firms
                                from e in f.Staff
                                where e.Position == "Manager"
                                select e;

            Console.WriteLine("Менеджеры всех фирм: ");
            foreach (var e in managers)
            {
                Console.WriteLine($"Имя: {e.Name}, Должность: {e.Position}, Телефон: {e.Salary}, Email: {e.Email}, Зарплата: {e.Salary}");
            }


            var phone = from f in firms
                           from e in f.Staff
                           where e.Phone.StartsWith("23")
                           select e;

            Console.WriteLine("Сотрудники с телефоном на '23': ");
            foreach (var e in phone)
            {
                Console.WriteLine($"Имя: {e.Name}, Должность: {e.Position}, Телефон: {e.Salary}, Email: {e.Email}, Зарплата: {e.Salary}");
            }


            var employeeEmail = from f in firms
                                from e in f.Staff
                                where e.Email.StartsWith("di")
                                select e;

            Console.WriteLine("Сотрудники c email на 'di': ");
            foreach (var e in employeeEmail)
            {
                Console.WriteLine($"Имя: {e.Name}, Должность: {e.Position}, Телефон: {e.Salary}, Email: {e.Email}, Зарплата: {e.Salary}");
            }


            var nameLionel = from f in firms
                                from e in f.Staff
                                where e.Name.StartsWith("Lionel")
                                select e;


            Console.WriteLine("Сотрудники c именем Lionel: ");
            foreach (var e in nameLionel)
            {
                Console.WriteLine($"Имя: {e.Name}, Должность: {e.Position}, Телефон: {e.Salary}, Email: {e.Email}, Зарплата: {e.Salary}");
            }


        }
    }
}
        
