namespace NumberIntegration
{
    internal class Program
    {

        const double BeginSegment = 0;
        const double EndSegment = 1;

        const double Exaction = 1.71828;


        static double ReturnMath(double value)
        {
            return Math.Exp(value);
        }

        static double MediumTriangleMethod(int Number)
        {
            double Sum = 0;
            double h = (EndSegment - BeginSegment) / Number;

            for (int i = 0; i < Number; i++)
            {
                double x = BeginSegment + (i + 0.5) * h;
                Sum = Sum + ReturnMath(x);
            }

            return Sum * h;
        }




        static double Trapezoid(int Number)
        {
            double h = (EndSegment - BeginSegment) / Number;
            double Sum = (ReturnMath(BeginSegment) + ReturnMath(EndSegment)) / 2;

            for (int i = 1; i < Number; i++)
            {
                double x = BeginSegment + i * h;
                Sum = Sum + ReturnMath(x);
            }

            return Sum * h;
        }


        static double Simpson(int Number)
        {
            double h = (EndSegment - BeginSegment) / Number;
            double Sum = ReturnMath(BeginSegment) + ReturnMath(EndSegment);

            for (int i = 1; i < Number; i++)
            {
                double x = BeginSegment + i * h;

                if (i % 2 == 1)
                {
                    Sum = Sum + 4 * ReturnMath(x);
                }
                else
                {
                    Sum = Sum + 2 * ReturnMath(x);
                }
            }

           return Sum * h / 3;
        }


        static void Main(string[] args)
        {
            
        }
    }
}
