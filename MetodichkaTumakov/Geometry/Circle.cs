using System.Drawing;

namespace MetodichkaTumakov.Geometry
{
    public class Circle : Pointt
    {
        public double Radius { get; set; }

        public Circle(double x, double y, Color color, State state, double radius) : base(x, y, color, state)
        {
            Radius = radius;
        }

        public double GetAreaCircle()
        {
            return Math.PI * Radius * Radius;
        }

        public override void Print()
        {
            Console.WriteLine("Круг:");
            base.Print();
            Console.WriteLine($"Радиус - {Radius}\nПлощадь - {GetAreaCircle()}");
        }
    }
}
