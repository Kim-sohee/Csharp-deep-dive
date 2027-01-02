using System;
using System.Collections.Generic;
using System.Text;

namespace Study.ConsoleApp.Code
{
    // 문제와 해답: mini-code/question/2027-01-02.md
    public struct SensorStruct { public double Temperature; }
    public class SensorClass { public double Temperature; }
    public static class ValueReferenceExample
    {
        public static void Example1()
        {
            var firstStruct = new SensorStruct { Temperature = 20 };
            var secondStruct = firstStruct;
            secondStruct.Temperature = 99;
            Console.WriteLine($"A: {firstStruct.Temperature}");

            var firstClass = new SensorClass { Temperature = 20 };
            var secondClass = firstClass;
            secondClass.Temperature = 99;
            Console.WriteLine($"B: {firstClass.Temperature}");
        }

        public static void Example2()
        {
            var sensorStruct = new SensorStruct { Temperature = 20 };
            ChangeStruct(sensorStruct);
            Console.WriteLine($"C: {sensorStruct.Temperature}");

            var changedSensor = new SensorClass { Temperature = 20 };
            ChangeClass(changedSensor);
            Console.WriteLine($"D: {changedSensor.Temperature}");

            var replacedSensor = new SensorClass { Temperature = 20 };
            ReplaceClass(replacedSensor);
            Console.WriteLine($"E: {replacedSensor.Temperature}");
        }

        // new가 1번뿐이라 리스트의 세 칸이 같은 객체를 가리킨다. 결과: 99, 99, 99
        public static void Example3_Before()
        {
            double[] receivedTemperatures = { 20, 50, 99 };

            var classHistory = new List<SensorClass>();
            var currentClass = new SensorClass();
            foreach (double temperature in receivedTemperatures)
            {
                currentClass.Temperature = temperature;
                classHistory.Add(currentClass);
            }
            Console.WriteLine($"F(수정 전): {string.Join(", ", classHistory.Select(sensor => sensor.Temperature))}");
        }

        // 반복마다 새 객체를 만든다. 결과: 20, 50, 99
        public static void Example3_Class()
        {
            double[] receivedTemperatures = { 20, 50, 99 };

            var classHistory = new List<SensorClass>();
            foreach (double temperature in receivedTemperatures)
            {
                var currentClass = new SensorClass { Temperature = temperature };
                classHistory.Add(currentClass);
            }
            Console.WriteLine($"F(class 유지): {string.Join(", ", classHistory.Select(sensor => sensor.Temperature))}");
        }

        // F는 온도(double)만 저장하고, G는 struct를 저장한다. 둘 다 값이 복사된다. 결과: 20, 50, 99
        public static void Example3()
        {
            double[] receivedTemperatures = { 20, 50, 99 };

            var classHistory = new List<double>();
            foreach (double temperature in receivedTemperatures)
            {
                classHistory.Add(temperature);
            }
            Console.WriteLine($"F: {string.Join(", ", classHistory.Select(sensor => sensor))}");

            var structHistory = new List<SensorStruct>();
            var currentStruct = new SensorStruct();
            foreach (double temperature in receivedTemperatures)
            {
                currentStruct.Temperature = temperature;
                structHistory.Add(currentStruct);
            }
            Console.WriteLine($"G: {string.Join(", ", structHistory.Select(sensor => sensor.Temperature))}");
        }

        // List의 struct는 꺼내서 바꾼 뒤 다시 넣는다. 결과: H 99, I 99
        public static void Example4()
        {
            var structList = new List<SensorStruct> { new SensorStruct { Temperature = 20 } };
            // structList[0].Temperature = 99;   // 컴파일 오류 CS1612: 돌려받은 복사본은 바꿔도 남지 않음
            var sensor = structList[0];
            sensor.Temperature = 99;
            structList[0] = sensor;
            Console.WriteLine($"H: {structList[0].Temperature}");

            var classList = new List<SensorClass> { new SensorClass { Temperature = 20 } };
            classList[0].Temperature = 99;
            Console.WriteLine($"I: {classList[0].Temperature}");
        }

        static void ChangeStruct(SensorStruct sensor) => sensor.Temperature = 99;
        static void ChangeClass(SensorClass sensor) => sensor.Temperature = 99;
        static void ReplaceClass(SensorClass sensor) => sensor = new SensorClass { Temperature = 99 };
    }
}
