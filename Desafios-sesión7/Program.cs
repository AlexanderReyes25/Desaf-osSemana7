namespace DesafiosSesión7;
    public class Calculadora
    {
        public string Marca { get; set; }
        public string Serie { get; set; }

        public Calculadora(string marca, string serie)
        {
            Marca = marca;
            Serie = serie;
        }

        public virtual double Sumar(double a, double b) => a + b;
        public virtual double Restar(double a, double b) => a - b;
        public virtual double Multiplicar(double a, double b) => a * b;

        public virtual double Dividir(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("No se puede dividir entre cero");
            return a / b;
        }

        public override string ToString() => $"Calculadora [{Marca} - Serie: {Serie}]";
    }

    public class CalculadoraCientifica : Calculadora
    {
        public CalculadoraCientifica(string marca, string serie) : base(marca, serie)
        {
        }

        public double Potencia(double baseNum, double exponente) => Math.Pow(baseNum, exponente);
        public double Raiz(double numero) => Math.Sqrt(numero);
        public double Modulo(double a, double b) => a % b;
        public double Logaritmo(double numero, double baselog = Math.E) => Math.Log(numero, baselog);

        public override string ToString() => $"Calculadora Cientifica [{Marca} - Serie: {Serie}]";
    }

    class Program
    {
        static void Main()
        {
            var calc = new Calculadora("Casio", "FX-100");
            Console.WriteLine(calc);
            Console.WriteLine($" Suma: {calc.Sumar(10, 5)}");
            Console.WriteLine($" Resta: {calc.Restar(1292, 122)}");
            Console.WriteLine($" Multiplica: {calc.Multiplicar(39332, 28)}");
            Console.WriteLine($"Dividir: {calc.Dividir(1292, 122)}");

            Console.WriteLine();

            var cient = new CalculadoraCientifica("HP", "50g");
            Console.WriteLine(cient);
            Console.WriteLine($" Potencia: {cient.Potencia(10, 5)}");
            Console.WriteLine($" Raiz: {cient.Raiz(1292)}");
            Console.WriteLine($" Modulo: {cient.Modulo(17, 5)}");
            Console.WriteLine($" Logaritmo: {cient.Logaritmo(Math.E): F4}");
        }
    }