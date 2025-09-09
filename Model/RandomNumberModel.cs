using System;

namespace RandomNumberGenerator.Model
{
    internal class RandomNumberModel
    {
        private Random _rng;
        public int Num { get; private set; }
        public event EventHandler NumberGenerated;
        public RandomNumberModel()
        {
            _rng = new Random();
        }
        public void GenerateNumber()
        {
            Num = _rng.Next(1, 101);
            NumberGenerated.Invoke(this, new EventArgs());
        }
    }
}
