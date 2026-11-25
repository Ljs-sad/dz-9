using System.Drawing;

namespace MetodichkaTumakov.Geometry
{
    public abstract class Figure : IFigure
    {
        public Color Color { get; set; }
        public State State { get; set; }

        public Figure(Color color, State state)
        {
            Color = color;
            State = state;
        }
        public abstract void GorizontalMovement(double koordinatX);
        public abstract void VerticalMovement(double koordinatY);

        public void ChengeColor(Color newColor)
        {
            Color = newColor;
        }

        public void ChengeState(State newState)
        {
            State = newState;
        }
        public virtual void Print()
        {
            Console.WriteLine($"Цвет фигуры - {Color.Name}\nСостояние - {State}");
        }
    }
}
