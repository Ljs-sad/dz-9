using System.Drawing;

namespace MetodichkaTumakov.Geometry
{
    public class Rectanglee : Pointt
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public Rectanglee(double x, double y, Color color, State state, double length, double width) : base (x, y, color, state)
        {
            Length = length;
            Width = width;
        }

        public double GetAreaRectangle()
        {
            return Length * Width;
        }

        public override void Print()
        {
            Console.WriteLine("Прямоугольник:");
            base.Print();
            Console.WriteLine($"Длина - {Length}\nШирина - {Width}\nПлощадь - {GetAreaRectangle()}");
        }
    }
}
