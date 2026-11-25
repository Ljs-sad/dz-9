using MetodichkaTumakov.Cipher;
using MetodichkaTumakov.Geometry;
using System.Drawing;

namespace MetodichkaTumakov
{
    internal class Program
    {
        public static void Task101()
        {
            Console.WriteLine("\nУпражнение 10.1\n" +
                "Создать интерфейсы и классы, реализующие эти интерфейсы. Создать методы шифрования строкю\n" +
                "Продемонстрировать функционирование классов.\n");

            Console.WriteLine("Демонстрация шифрования путем сдвига каждого символа на одну «алфавитную» позицию выше:\n");
            string string1 = "Сдвиг"; 
            ACipher newSrting1 = new ACipher();
            Console.WriteLine($"Исходная строка: {string1}");
            Console.WriteLine($"Зашифрованная строка: {newSrting1.Encode(string1)}");
            Console.WriteLine($"Расшифрованная строка: {newSrting1.Decode(newSrting1.Encode(string1))}\n");

            Console.ReadKey();

            Console.WriteLine("Демонстрация шифрования, где выполняется замена каждой буквы," +
                "стоящей в алфавите на i-й позиции, на букву того же регистра," +
                "расположенную в алфавите на i-й позиции с конца алфавита:\n");
            string string2 = "Зеркальность";
            BCipher newSrting2 = new BCipher();
            Console.WriteLine($"Исходная строка: {string2}");
            Console.WriteLine($"Зашифрованная строка: {newSrting2.Encode(string2)}");
            Console.WriteLine($"Расшифрованная строка: {newSrting2.Decode(newSrting2.Encode(string2))}");

            Console.ReadKey();
        }

        public static void Homework101()
        {
            Console.WriteLine("\nДомашнее задание 10.1\n" +
                "Создать класс Figure, от него наследовать Point, от Point наследовать Circle и Rectangle.\n" +
                "Реализовать операции: передвижение геометрической фигуры по горизонтали, по вертикали, изменение\n" +
                "цвета, опрос состояния (видимый/невидимый).\n");

            Pointt point = new Pointt(5, 5, Color.Green, State.Visible);
            Circle circle = new Circle(5, 5, Color.Red, State.Visible, 6);
            Rectanglee rectangle = new Rectanglee(5, 5, Color.Blue, State.Visible, 20, 10);

            Figure[] figures = [point, circle, rectangle];

            Console.WriteLine("Вывод информации об исходном состоянии фигур:\n");
            foreach (Figure figure in figures)
            {
                figure.Print();
                Console.WriteLine();
            }

            point.GorizontalMovement(10);
            point.VerticalMovement(15);
            point.ChengeColor(Color.Black);

            circle.GorizontalMovement(10);
            circle.ChengeColor(Color.Yellow);

            rectangle.GorizontalMovement(5);
            rectangle.VerticalMovement(8);
            rectangle.ChengeState(State.Invisible);

            Console.WriteLine("Вывод изменений:\n");
            foreach (Figure figure in figures)
            {
                figure.Print();
                Console.WriteLine();
            }

        }
        static void Main(string[] args)
        {
            Task101();
            Homework101();
        }
    }
}
