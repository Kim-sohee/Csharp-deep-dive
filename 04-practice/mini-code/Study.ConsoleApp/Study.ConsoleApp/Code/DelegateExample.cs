using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Study.ConsoleApp.Code
{
    public class DelegateExample
    {
        public static void Run()
        {
            var temperatureSensor = new TemperatureSensor();
            var closedScreens = new List<WeakReference>();

            for (int count = 0; count < 100; count++)
            {
                closedScreens.Add(OpenAndCloseScreen(temperatureSensor));
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            System.Console.WriteLine($"살아 있는 화면: {closedScreens.Count(screen => screen.IsAlive)}");

            temperatureSensor.Publish(25.0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static WeakReference OpenAndCloseScreen(
            TemperatureSensor temperatureSensor)
        {
            var viewModel = new SensorDetailViewModel(temperatureSensor);

            viewModel.Dispose();

            return new WeakReference(viewModel);
        }

        public sealed class TemperatureSensor
        {
            public event Action<double>? TemperatureChanged;

            public void Publish(double temperature)
                => TemperatureChanged?.Invoke(temperature);
        }

        public sealed class SensorDetailViewModel : IDisposable
        {
            private readonly TemperatureSensor _temperatureSensor;
            private readonly byte[] _trendBuffer = new byte[1024 * 1024];

            public double Temperature { get; private set; }

            public SensorDetailViewModel(
                TemperatureSensor temperatureSensor)
            {
                _temperatureSensor = temperatureSensor;
                _temperatureSensor.TemperatureChanged += OnTemperatureChanged;
            }

            public void Dispose()
            {
                _temperatureSensor.TemperatureChanged -= OnTemperatureChanged;
            }

            private void OnTemperatureChanged(double temperature)
                => Temperature = temperature;
        }
    }
}
