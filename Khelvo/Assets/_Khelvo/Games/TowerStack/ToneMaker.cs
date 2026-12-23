using System;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Makes short sounds from numbers, following section 8 of the spec, so no sound files are needed.
    /// Plain C# with no Unity code.
    /// </summary>
    public sealed class ToneMaker
    {
        private const double Silent = 0.0001;
        private const double RiseSeconds = 0.005;
        private const double FullTurn = Math.PI * 2;

        private readonly float[] samples;
        private readonly int rate;

        public ToneMaker(double seconds, int samplesPerSecond)
        {
            rate = samplesPerSecond;
            samples = new float[(int)Math.Ceiling(seconds * samplesPerSecond)];
        }

        public float[] Samples => samples;

        /// <summary>A soft, round tone that glides from one pitch to another.</summary>
        public ToneMaker Sine(double from, double to, double seconds, double volume, double delay = 0) =>
            Add(from, to, seconds, volume, delay, (turn, pitch) => Math.Sin(turn));

        /// <summary>A rough, buzzing tone.</summary>
        public ToneMaker Buzz(double from, double to, double seconds, double volume, double delay = 0) =>
            Add(from, to, seconds, volume, delay, Sawtooth);

        /// <summary>White noise that fades to nothing, keeping only the sounds near one pitch.</summary>
        public ToneMaker Click(double seconds, double pitch, double sharpness, double volume)
        {
            var random = new Random(1);
            double angle = FullTurn * pitch / rate;
            double alpha = Math.Sin(angle) / (2 * sharpness);
            double in1 = 0, in2 = 0, out1 = 0, out2 = 0;
            int count = Math.Min(samples.Length, (int)Math.Ceiling(seconds * rate));
            for (int i = 0; i < count; i++)
            {
                double noise = (random.NextDouble() * 2 - 1) * (1 - (double)i / count);
                double result = (alpha * (noise - in2) + 2 * Math.Cos(angle) * out1 - (1 - alpha) * out2)
                    / (1 + alpha);
                in2 = in1;
                in1 = noise;
                out2 = out1;
                out1 = result;
                samples[i] += (float)(result * volume);
            }

            return this;
        }

        private ToneMaker Add(double from, double to, double seconds, double volume, double delay,
            Func<double, double, double> wave)
        {
            int start = (int)(delay * rate);
            int count = Math.Min(samples.Length - start, (int)(seconds * rate));
            double turn = 0;
            for (int i = 0; i < count; i++)
            {
                double time = (double)i / rate;
                double pitch = from * Math.Pow(to / from, time / seconds);
                double loudness = time < RiseSeconds
                    ? Silent * Math.Pow(volume / Silent, time / RiseSeconds)
                    : volume * Math.Pow(Silent / volume, (time - RiseSeconds) / (seconds - RiseSeconds));
                samples[start + i] += (float)(wave(turn, pitch) * loudness);
                turn += FullTurn * pitch / rate;
            }

            return this;
        }

        // Built from sine waves, leaving out those too high for the speaker, so it does not hiss.
        private double Sawtooth(double turn, double pitch)
        {
            double sum = 0;
            for (int wave = 1; wave * pitch < rate / 2.0; wave++)
            {
                sum += (wave % 2 == 1 ? 1 : -1) * Math.Sin(wave * turn) / wave;
            }

            return sum * 2 / Math.PI;
        }
    }
}
