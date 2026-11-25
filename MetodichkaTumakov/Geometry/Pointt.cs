using System.Drawing;

namespace MetodichkaTumakov.Geometry
{
    public class Pointt : Figure
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Pointt(double x, double y, Color color, State state) : base(color, state)
        {
            X = x;
            Y = y;
        }

        public override void GorizontalMovement(double koordinatX)
        {
             X += koordinatX;
        }

        public override void VerticalMovement(double koordinatY)
        {
            Y += koordinatY;
        }

        public override void Print()
        {
            Console.WriteLine($"Точка:");
            base.Print();
            Console.WriteLine($"Координаты: ({X};{Y})");
        }
    }
}
