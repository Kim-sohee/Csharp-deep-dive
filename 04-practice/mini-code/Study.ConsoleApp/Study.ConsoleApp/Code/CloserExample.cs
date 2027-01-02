using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Study.ConsoleApp.Code
{
    // 문제와 해답: mini-code/question/2027-01-01.md
    public class CloserExample
    {
        //========================================================
        // 1. for의 index는 1개이고, 람다 3개가 함께 쓴다. 결과: 3, 3, 3
        public static void Example1_Before()
        {
            var actions = new List<Action>();

            for (int index = 0; index < 3; index++)
                actions.Add(() => System.Console.WriteLine(index));

            foreach (var action in actions)
                action();
        }

        // 반복마다 새 변수를 만들어 붙잡는다. 결과: 0, 1, 2
        public static void Example1()
        {
            var actions = new List<Action>();

            for (int index = 0; index < 3; index++)
            {
                int capturedIndex = index;
                actions.Add(() => System.Console.WriteLine(capturedIndex));
            }

            foreach (var action in actions)
                action();
        }

        // foreach는 반복마다 새 변수를 만든다. 결과: 0, 1, 2
        public static void Example1_Foreach()
        {
            var actions = new List<Action>();

            foreach (int number in new[] { 0, 1, 2 })
                actions.Add(() => System.Console.WriteLine(number));

            foreach (var action in actions)
                action();
        }

        //========================================================
        // 2. 람다가 바깥 변수를 직접 바꾼다. 결과: 2
        public static void Example2()
        {
            int alarmCount = 0;
            Action increaseAlarmCount = () => alarmCount++;

            increaseAlarmCount();
            increaseAlarmCount();

            System.Console.WriteLine(alarmCount);
        }

        //========================================================
        // 3. 화면을 닫은 뒤 센서값을 한 번 보낸다.

        // A: 람다가 필드를 사용. 결과: 살아 있는 화면 3개, 출력 3줄
        public static void Run_BeforeA() => CheckClosedScreens(OpenScreenCapturingThis);

        // B: 람다가 매개변수만 사용. 결과: 살아 있는 화면 0개, 출력 3줄
        public static void Run_BeforeB() => CheckClosedScreens(OpenScreenCapturingParameter);

        // 해결: 같은 메서드로 구독하고 해제. 결과: 살아 있는 화면 0개, 출력 0줄
        public static void Run() => CheckClosedScreens(OpenAndCloseScreen);

        private static void CheckClosedScreens(Func<TemperatureSensor, string, WeakReference> openAndCloseScreen)
        {
            var temperatureSensor = new TemperatureSensor();
            var closedScreens = new List<WeakReference>();

            for (int count = 0; count < 3; count++)
                closedScreens.Add(openAndCloseScreen(temperatureSensor, $"센서 {count}"));

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            System.Console.WriteLine($"살아 있는 화면: {closedScreens.Count(screen => screen.IsAlive)}");
            temperatureSensor.Publish(25.0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference OpenScreenCapturingThis(TemperatureSensor temperatureSensor, string sensorName)
            => new WeakReference(new TrendScreenCapturingThis(temperatureSensor, sensorName));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference OpenScreenCapturingParameter(TemperatureSensor temperatureSensor, string sensorName)
            => new WeakReference(new TrendScreenCapturingParameter(temperatureSensor, sensorName));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference OpenAndCloseScreen(TemperatureSensor temperatureSensor, string sensorName)
        {
            var trendScreen = new TrendScreen(temperatureSensor, sensorName);
            trendScreen.Dispose();   // 화면을 닫는 시점
            return new WeakReference(trendScreen);
        }

        public sealed class TemperatureSensor
        {
            public event Action<double>? TemperatureChanged;
            public void Publish(double temperature) => TemperatureChanged?.Invoke(temperature);
        }

        // A: _sensorName은 this._sensorName이므로 화면 전체를 붙잡는다.
        public sealed class TrendScreenCapturingThis
        {
            private readonly byte[] _trendBuffer = new byte[10 * 1024 * 1024];
            private readonly string _sensorName;

            public TrendScreenCapturingThis(TemperatureSensor temperatureSensor, string sensorName)
            {
                _sensorName = sensorName;
                temperatureSensor.TemperatureChanged +=
                    temperature => System.Console.WriteLine($"{_sensorName}: {temperature}");
            }
        }

        // B: 문자열만 붙잡으므로 화면은 회수되지만 구독은 남는다.
        public sealed class TrendScreenCapturingParameter
        {
            private readonly byte[] _trendBuffer = new byte[10 * 1024 * 1024];

            public TrendScreenCapturingParameter(TemperatureSensor temperatureSensor, string sensorName)
            {
                temperatureSensor.TemperatureChanged +=
                    temperature => System.Console.WriteLine($"{sensorName}: {temperature}");
            }
        }

        // 해결: +=와 -=가 같은 Target과 Method를 가리킨다.
        public sealed class TrendScreen : IDisposable
        {
            private readonly byte[] _trendBuffer = new byte[10 * 1024 * 1024];
            private readonly TemperatureSensor _temperatureSensor;
            private readonly string _sensorName;

            public TrendScreen(TemperatureSensor temperatureSensor, string sensorName)
            {
                _temperatureSensor = temperatureSensor;
                _sensorName = sensorName;
                _temperatureSensor.TemperatureChanged += OnTemperatureChanged;
            }

            private void OnTemperatureChanged(double temperature) => System.Console.WriteLine($"{_sensorName}: {temperature}");

            public void Dispose() => _temperatureSensor.TemperatureChanged -= OnTemperatureChanged;
        }
    }
}
