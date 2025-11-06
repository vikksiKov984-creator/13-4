using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_4
{
    internal class TextCourse
    {
        public int ChapterCount { get; set; }
        public int TotalWordCount { get; set; }

        public TextCourse(string title, string description, string author, decimal price,
                        int chapterCount, int totalWordCount)
            : base(title, description, author, price)
        {
            ChapterCount = chapterCount;
            TotalWordCount = totalWordCount;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Количество глав: {ChapterCount}");
            Console.WriteLine($"Общий объём текста: {TotalWordCount} слов");
        }

        public override decimal GetDiscountedPrice(decimal discountPercent)
        {
            // Для текстовых курсов скидка на 5% больше
            decimal adjustedDiscount = discountPercent + 5;
            return Price * (1 - Math.Min(adjustedDiscount, 100) / 100);
        }
    }
}

