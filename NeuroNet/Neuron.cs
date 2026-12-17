
using static System.Math;

namespace MO31_Laptander_Wisp.NeuroNet
{
    class Neuron
    {
        // Поля
        private NeuronType type;
        private double[] weights;
        private double[] inputs;
        private double output;
        private double derivative;

        // Параметры обобщённой функции активации tanh
        // f(x) = alpha * tanh(beta * x)
        private double alpha = 1.0d;
        private double beta = 1.0d;

        // Свойства
        public double[] Weights { get => weights; set => weights = value; }
        public double[] Inputs { get => inputs; set => inputs = value; }

        public double Output { get => output; }
        public double Derivative { get => derivative; }

        public double Alpha { get => alpha; set => alpha = value; }
        public double Beta { get => beta; set => beta = value; }

        // Конструктор
        public Neuron(double[] memoryWeights, NeuronType typeNeuron)
        {
            type = typeNeuron;
            weights = memoryWeights;
        }

        // Метод активации нейрона
        public void Activator(double[] i)
        {
            inputs = i;

            double sum = weights[0];

            // Вычисление взвешенной суммы
            for (int j = 0; j < i.Length; j++)
            {
                sum += i[j] * weights[j + 1];
            }

            switch (type)
            {
                case NeuronType.Hidden:

                    // Общие промежуточные вычисления
                    double z = beta * sum;
                    double e = Exp(-2.0 * Abs(z));

                    // Активация и производная
                    output = Tanh(z, e);
                    derivative = Tanh_Derivator(z, e);

                    break;

                case NeuronType.Output:

                    output = Exp(sum);

                    break;
            }
        }

        // Обобщённая функция активации tanh
        private double Tanh(double z, double e)
        {
            return alpha * Sign(z) * (1.0 - e) / (1.0 + e);
        }

        // Производная обобщённой функции активации
        private double Tanh_Derivator(double z, double e)
        {
            double t = Sign(z) * (1.0 - e) / (1.0 + e);

            return alpha * beta * (1.0 - t * t);
        }
    }
}
