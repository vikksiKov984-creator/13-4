using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_4
{
    internal class VideoCourse
    {
        public int VideoCount { get; set; }
        public TimeSpan TotalDuration { get; set; }

        public VideoCourse(string title, string description, string author, decimal price,
                         int videoCount, TimeSpan totalDuration)
            : base(title, description, author, price)
        {
            VideoCount = videoCount;
            TotalDuration = totalDuration;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Количество видео: {VideoCount}");
            Console.WriteLine($"Общая длительность: {TotalDuration:hh\\:mm\\:ss}");
        }

        public override decimal GetDiscountedPrice(decimal discountPercent)
        {
            return Price * (1 - discountPercent / 100);
        }
    }
}

