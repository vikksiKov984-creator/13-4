using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var videoCourse = new VideoCourse(
            "Основы C#",
            "Полный курс по языку C# для начинающих",
            "Иван Петров",
            2990,
            25,
            new TimeSpan(10, 30, 0)
        );

            var textCourse = new TextCourse(
                "Английский для программистов",
                "Текстовый курс по технической лексике",
                "Анна Смирнова",
                1990,
                15,
                50000
            );

            var interactiveCourse = new InteractiveCourse(
                "Алгоритмы и структуры данных",
                "Интерактивный курс с задачами и автопроверкой",
                "Сергей Иванов",
                3990,
                50,
                true
            );

           
            Console.WriteLine("=== Информация о курсах ===\n");

            videoCourse.DisplayInfo();
            Console.WriteLine();

            textCourse.DisplayInfo();
            Console.WriteLine();

            interactiveCourse.DisplayInfo();
            Console.WriteLine();

           
            Console.WriteLine("=== Цены со скидкой (20%) ===\n");

            Console.WriteLine($"Видеокурс: {videoCourse.GetDiscountedPrice(20):C}");
            Console.WriteLine($"Текстовый курс: {textCourse.GetDiscountedPrice(20):C}");
            Console.WriteLine($"Интерактивный курс: {interactiveCourse.GetDiscountedPrice(20):C}");
        }
    }
}
    

