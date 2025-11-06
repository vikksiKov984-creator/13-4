using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_4
{
    internal class InteractiveCourse
    {
        public int ExerciseCount { get; set; }
        public bool HasAutoChecking { get; set; }

        public InteractiveCourse(string title, string description, string author, decimal price,
                              int exerciseCount, bool hasAutoChecking)
            : base(title, description, author, price)
        {
            ExerciseCount = exerciseCount;
            HasAutoChecking = hasAutoChecking;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Количество упражнений: {ExerciseCount}");
            Console.WriteLine($"Автоматическая проверка: {(HasAutoChecking ? "Да" : "Нет")}");
        }

        public override decimal GetDiscountedPrice(decimal discountPercent)
        {
            // Интерактивные курсы получают дополнительную скидку 10%
            decimal totalDiscount = discountPercent + 10;
            return Price * (1 - Math.Min(totalDiscount, 100) / 100);
        }
    }
}

