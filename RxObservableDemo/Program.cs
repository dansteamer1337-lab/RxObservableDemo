using System;
using System.Reactive.Linq;
using System.Threading.Tasks;

namespace RxSimpleDemo
{
    class SimpleProgram
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== ГЕНЕРАЦИЯ СЛУЧАЙНЫХ ЧИСЕЛ С ФИЛЬТРАЦИЕЙ ===\n");

            var random = new Random();

            // Создаем Observable
            var observable = Observable
                .Interval(TimeSpan.FromMilliseconds(500))  // Каждые 500 мс
                .Select(_ => random.Next(0, 101))          // Генерируем число 0-100
                .Where(value => value > 50)                 // Фильтруем > 50
                .Take(TimeSpan.FromSeconds(10));            // Ограничиваем 10 секундами

            Console.WriteLine("Запуск генерации на 10 секунд...\n");

            int count = 0;

            // Подписываемся и выводим результаты
            using (observable.Subscribe(
                number =>
                {
                    count++;
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Число: {number,3} (всего: {count})");
                },
                error => Console.WriteLine($"Ошибка: {error.Message}"),
                () => Console.WriteLine($"\n✅ Завершено! Получено чисел > 50: {count}")
            ))
            {
                await Task.Delay(TimeSpan.FromSeconds(11));
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}