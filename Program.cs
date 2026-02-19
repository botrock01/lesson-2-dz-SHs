using System;
using System.Threading;
using lesson_2_dz_SHs.library;

namespace lesson_2_dz_SHs
{
    internal class Program
    {
        static string connectionString =
        "Server=localhost;Database=TestDb;Trusted_Connection=True;TrustServerCertificate=True;";

        static void Main()
        {
            DatabaseService service = new DatabaseService(connectionString);

            Thread createThread = new Thread(() =>
            {
                try
                {
                    var user = new User { Name = "John", Email = "john@mail.com" };
                    service.Create(user);
                    Console.WriteLine("CREATE выполнен успешно.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка CREATE: {ex.Message}");
                }
            });

            Thread readThread = new Thread(() =>
            {
                try
                {
                    var user = service.Read(1);
                    Console.WriteLine(user != null
                        ? $"READ: {user.Name}, {user.Email}"
                        : "READ: пользователь не найден.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка READ: {ex.Message}");
                }
            });

            Thread updateThread = new Thread(() =>
            {
                try
                {
                    var user = new User { Id = 1, Name = "UpdatedName", Email = "updated@mail.com" };
                    service.Update(user);
                    Console.WriteLine("UPDATE выполнен успешно.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка UPDATE: {ex.Message}");
                }
            });

            Thread deleteThread = new Thread(() =>
            {
                try
                {
                    service.Delete(1);
                    Console.WriteLine("DELETE выполнен успешно.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка DELETE: {ex.Message}");
                }
            });

            createThread.Start();
            readThread.Start();
            updateThread.Start();
            deleteThread.Start();

            createThread.Join();
            readThread.Join();
            updateThread.Join();
            deleteThread.Join();

            Console.WriteLine("Все потоки завершены. Приложение завершает работу.");
        }
    }
}
