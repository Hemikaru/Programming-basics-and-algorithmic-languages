using System;
using System.IO;

class Program
{
    static void Main()
    {
        // === БАЗОВИЙ РІВЕНЬ ===

        // 1. Створення файлу info.txt
        string infoPath = "info.txt";
        if (!File.Exists(infoPath))
        {
            File.Create(infoPath).Close();
            Console.WriteLine("Файл info.txt створено!");
        }
        else
        {
            Console.WriteLine("Файл info.txt вже існує!");
        }

        // 2. Створення каталогу Data
        string dataDir = "Data";
        if (!Directory.Exists(dataDir))
        {
            Directory.CreateDirectory(dataDir);
            Console.WriteLine("Каталог Data створено!");
        }
        else
        {
            Console.WriteLine("Каталог Data вже існує!");
        }

        // 3. Видалення файлу info.txt
        if (File.Exists(infoPath))
        {
            File.Delete(infoPath);
            Console.WriteLine("Файл info.txt видалено!");
        }

        // 4. Видалення каталогу Data
        if (Directory.Exists(dataDir))
        {
            Directory.Delete(dataDir, true);
            Console.WriteLine("Каталог Data видалено разом зі вмістом!");
        }

        // 5. Створення та запис чисел у numbers.txt
        using (StreamWriter writer = new StreamWriter("numbers.txt"))
        {
            for (int i = 1; i <= 10; i++)
            {
                writer.WriteLine(i);
            }
        }
        Console.WriteLine("Числа від 1 до 10 записані у numbers.txt!");


        // === СЕРЕДНІЙ РІВЕНЬ ===

        // 1. Перейменування файлу numbers.txt -> digits.txt
        string digitsPath = "digits.txt";
        if (File.Exists("numbers.txt"))
        {
            File.Move("numbers.txt", digitsPath);
            Console.WriteLine("Файл перейменовано на digits.txt!");
        }

        // 2. Переміщення у каталог Backup
        string backupDir = "Backup";
        if (!Directory.Exists(backupDir))
        {
            Directory.CreateDirectory(backupDir);
            Console.WriteLine("Каталог Backup створено!");
        }
        string destBackupFile = Path.Combine(backupDir, Path.GetFileName(digitsPath));
        File.Move(digitsPath, destBackupFile);
        Console.WriteLine("Файл digits.txt переміщено у Backup!");

        // 3. Копіювання у CopyData
        string copyDir = "CopyData";
        Directory.CreateDirectory(copyDir);
        string destCopyFile = Path.Combine(copyDir, Path.GetFileName(destBackupFile));
        File.Copy(destBackupFile, destCopyFile, true);
        Console.WriteLine("Файл скопійовано у CopyData!");

        // 4. Інформація про файл
        Console.Write("\nВведіть шлях до файлу: ");
        string filePath = Console.ReadLine();
        if (File.Exists(filePath))
        {
            FileInfo fi = new FileInfo(filePath);
            Console.WriteLine($"Ім'я файлу: {fi.Name}");
            Console.WriteLine($"Розмір: {fi.Length} байт");
            Console.WriteLine($"Дата створення: {fi.CreationTime}");
            Console.WriteLine($"Останній доступ: {fi.LastAccessTime}");
        }
        else
        {
            Console.WriteLine("Файл не існує!");
        }


        // === ПІДВИЩЕНИЙ РІВЕНЬ ===
        Console.WriteLine("\n=== ТЕСТУВАННЯ РЕКУРСИВНОГО КОПІЮВАННЯ ===");
        Console.Write("Введіть шлях вихідної папки: ");
        string sourceDir = Console.ReadLine();
        Console.Write("Введіть шлях цільової папки: ");
        string destDir = Console.ReadLine();

        if (Directory.Exists(sourceDir))
        {
            CopyDirectory(sourceDir, destDir);
            Console.WriteLine("Каталог успішно скопійовано!");
        }
        else
        {
            Console.WriteLine("Вихідна папка не існує!");
        }
    }

    // Метод рекурсивного копіювання каталогів
    static void CopyDirectory(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);

        foreach (string file in Directory.GetFiles(sourceDir))
        {
            string fileName = Path.GetFileName(file);
            string destFile = Path.Combine(destDir, fileName);
            File.Copy(file, destFile, true);
        }

        foreach (string subDir in Directory.GetDirectories(sourceDir))
        {
            string dirName = Path.GetFileName(subDir);
            string destSubDir = Path.Combine(destDir, dirName);
            CopyDirectory(subDir, destSubDir);
        }
    }
}
