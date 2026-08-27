using System;
using System.Text;

namespace CalculatorApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("MÁY TÍNH CALCULATOR");

            Console.Write("Nhập số thứ nhất a: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nhập số thứ hai b: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nhập phép toán (+, -, *, /, %): ");
            char op = Convert.ToChar(Console.ReadLine());

            string result = (op, b) switch
            {
                ('/', 0) => "Lỗi: Không thể chia cho 0!",
                ('%', 0) => "Lỗi: Không thể chia lấy dư cho 0!",
                ('+', _) => (a + b).ToString("F2"),
                ('-', _) => (a - b).ToString("F2"),
                ('*', _) => (a * b).ToString("F2"),
                ('/', _) => (a / b).ToString("F2"),
                ('%', _) => (a % b).ToString("F2"),
                _ => "Phép toán không hợp lệ!"
            };

            Console.WriteLine($"\nKết quả: {result}");

            Console.ReadLine();
        }
    }
}