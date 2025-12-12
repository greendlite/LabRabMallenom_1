using Microsoft.Extensions.Configuration;
using Serilog;

namespace LabRabMallenom_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создание папки для логов если её нет
            Directory.CreateDirectory("logs");

            // Создание конфигурационного файла при первом запуске
            CreateConfigIfNotExists();

            // Задание 4 - Загрузка конфигурации
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Настройка Serilog из конфигурации
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            try
            {
                Log.Information("Запуск программы");


                var N = int.Parse(configuration.GetSection("Settings:N").Value!);
                var L = int.Parse(configuration.GetSection("Settings:L").Value!);

                Log.Debug($"Загружены значения N={N}, L={L}");

                var oddNumbers = Task_1(); // Задание 1
                var randomValues = Task_2(); // Задание 2
                var k = Task_3(randomValues, oddNumbers); // Задание 3

                // Задание 5
                int i = N % 8; // номер строки
                int j = L % 13; // номер столбца

                Log.Debug($"Рассчитаны индексы: i={i} (N%8), j={j} (L%13)");

                double minInRow = FindMinInRow(k, i);
                Log.Debug($"Минимальный элемент в строке {i}: {minInRow}");

                double avgInColumn = FindAverageInColumn(k, j);
                Log.Debug($"Среднее значение в столбце {j}: {avgInColumn}");

                // Задание 6
                double result = Math.Round(minInRow + avgInColumn, 4);

                Log.Information($"Результат вычислений: {result}");
                Console.WriteLine("\nЗадание #6");
                Console.WriteLine($"Результат: {result}\n");

                Log.Information("Программа успешно завершена");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка при выполнении программы");
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        static void CreateConfigIfNotExists()
        {
            string configFile = "appsettings.json";

            if (!File.Exists(configFile))
            {
                Log.Warning("Конфигурационный файл не найден. Создаю новый...");

                string defaultConfigJson = @"{
                  ""Settings"": {
                    ""N"": 6,
                    ""L"": 5
                  },
                  ""Serilog"": {
                    ""MinimumLevel"": {
                      ""Default"": ""Debug"",
                      ""Override"": {
                        ""Microsoft"": ""Warning"",
                        ""System"": ""Warning""
                      }
                    },
                    ""WriteTo"": [
                      {
                        ""Name"": ""File"",
                        ""Args"": {
                          ""path"": ""logs/debug.log"",
                          ""rollingInterval"": ""Day"",
                          ""restrictedToMinimumLevel"": ""Debug"",
                          ""outputTemplate"": ""{Timestamp:dd-MM-yyyy HH:mm:ss} [{Level:u3}] {Message}{NewLine}{Exception}""
                        }
                      },
                      {
                        ""Name"": ""File"",
                        ""Args"": {
                          ""path"": ""logs/info.log"",
                          ""rollingInterval"": ""Day"",
                          ""restrictedToMinimumLevel"": ""Information"",
                          ""outputTemplate"": ""{Timestamp:dd-MM-yyyy HH:mm:ss} [{Level:u3}] {Message}{NewLine}{Exception}""
                        }
                      },
                      {
                        ""Name"": ""File"",
                        ""Args"": {
                          ""path"": ""logs/warning.log"",
                          ""rollingInterval"": ""Day"",
                          ""restrictedToMinimumLevel"": ""Warning"",
                          ""outputTemplate"": ""{Timestamp:dd-MM-yyyy HH:mm:ss} [{Level:u3}] {Message}{NewLine}{Exception}""
                        }
                      },
                      {
                        ""Name"": ""File"",
                        ""Args"": {
                          ""path"": ""logs/error.log"",
                          ""rollingInterval"": ""Day"",
                          ""restrictedToMinimumLevel"": ""Error"",
                          ""outputTemplate"": ""{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message}{NewLine}{Exception}""
                        }
                      },
                      {
                        ""Name"": ""Console"",
                        ""Args"": {
                          ""outputTemplate"": ""{Timestamp:HH:mm:ss} [{Level:u3}] {Message}{NewLine}{Exception}""
                        }
                      }
                    ]
                  }
                }";

                File.WriteAllText(configFile, defaultConfigJson);
                Console.WriteLine($"Создан конфигурационный файл: {configFile}");
            }
        }

        static int[] Task_1()
        {
            Log.Information("Выполнение задания 1");

            int a = 5;
            int b = 19;
            List<int> lst = new();

            for (int i = a; i <= b; i += 2)
            {
                lst.Add(i);
            }

            int[] array = lst.ToArray();

            Console.WriteLine("\nЗадание #1");
            Console.WriteLine($"Массив: [{string.Join(", ", array)}]");

            Log.Debug($"Создан массив нечетных чисел: {string.Join(", ", array)}");

            return array;
        }

        static double[] Task_2()
        {
            Log.Information("Выполнение задания 2");

            double[] array = new double[13];
            var rangeMin = -12.0;
            var rangeMax = 15.0;
            Random rn = new();

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = Math.Round(rangeMin + (rangeMax - rangeMin) * rn.NextDouble(), 2);
            }

            Console.WriteLine("\nЗадание #2");
            Console.WriteLine($"Массив: [{string.Join(", ", array)}]");

            Log.Debug($"Создан массив случайных чисел: {string.Join(", ", array)}");

            return array;
        }

        static double[,] Task_3(double[] array_1, int[] array_2)
        {
            Log.Information("Выполнение задания 3");

            double[,] array = new double[8, 13];
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    var x = array_1[j];

                    if (array_2[i] == 9)
                    {
                        array[i, j] = Math.Sin(Math.Sin(Math.Pow(x / (x + 0.5), x)));
                    }
                    else if (array_2[i] == 5 || array_2[i] == 7 || array_2[i] == 11 || array_2[i] == 15)
                    {
                        array[i, j] = Math.Pow(Math.Abs(0.5 / (Math.Tan(2.0 * x) + 2.0 / 3.0)), Math.Cbrt(Math.Cbrt(x)));
                    }
                    else
                    {
                        array[i, j] = Math.Pow(Math.Tan(Math.Exp((1.0 - x) / Math.PI) / 12), 3);
                    }
                }
            }

            Console.WriteLine("\nЗадание #3");
            Console.WriteLine("Массив: ");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.WriteLine($"k[{i}, {j}]: {array[i, j]}");
                }
                Console.WriteLine();
            }

            Log.Debug("Создана матрица 8x13");

            return array;
        }

        static double FindMinInRow(double[,] array, int numberRow)
        {
            int cols = array.GetLength(1);
            double min = array[numberRow, 0];

            for (int j = 1; j < cols; j++)
            {
                if (array[numberRow, j] < min)
                {
                    min = array[numberRow, j];
                }
            }

            return min;
        }

        static double FindAverageInColumn(double[,] array, int numberCol)
        {
            int rows = array.GetLength(0);
            double sum = 0;

            for (int i = 0; i < rows; i++)
            {
                sum += array[i, numberCol];
            }

            return sum / rows;
        }
    }
}