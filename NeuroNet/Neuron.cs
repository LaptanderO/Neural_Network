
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

        // Свойства параметров активации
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

            // Вычисление индуцированного поля нейрона
            double sum = weights[0];

            for (int j = 0; j < inputs.Length; j++)
            {
                sum += inputs[j] * weights[j + 1];
            }

            switch (type)
            {
                case NeuronType.Hidden:

                    TanhAndDeriv(sum);

                    break;

                case NeuronType.Output:

                    output = Exp(sum);

                    break;
            }
        }

        // Обобщённая функция активации и её производная
        private void TanhAndDeriv(double sum)
        {
            double t = Tanh(beta * sum);

            output = alpha * t;

            derivative = alpha * beta * (1.0 - t * t);
        }
    }
}

