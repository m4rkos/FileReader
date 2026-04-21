using System;
using System.IO;
using FileReader.Core;

namespace FileReader.CLI;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Flexible File Reader CLI!");
        
        while (true)
        {
            Console.WriteLine("\n----------------------------------");
            Console.WriteLine("What type of file would you like to read?");
            Console.WriteLine("1. TEXT");
            Console.WriteLine("2. XML");
            Console.WriteLine("3. JSON");
            Console.WriteLine("0. Exit");
            Console.Write("Enter choice: ");
            
            var typeChoice = Console.ReadLine();
            if (typeChoice == "0") break;

            IFileReader baseReader = new TextFileReader(); // Everything reads text at its core

            Console.Write("Do you want to use the encryption system? (y/n): ");
            bool useEncryption = Console.ReadLine()?.ToLower() == "y";

            if (useEncryption)
            {
                baseReader = new EncryptedFileReader(baseReader, new ReverseEncryptionProvider());
            }

            IFileReader finalReader = typeChoice switch
            {
                "1" => baseReader,
                "2" => new XmlFileReader(baseReader),
                "3" => new JsonFileReader(baseReader),
                _ => null
            };

            if (finalReader == null)
            {
                Console.WriteLine("Invalid file type choice.");
                continue;
            }

            Console.Write("Do you want to use role-based security? (y/n): ");
            bool useSecurity = Console.ReadLine()?.ToLower() == "y";

            if (useSecurity)
            {
                Console.Write("Enter your role (e.g., admin, user): ");
                string role = Console.ReadLine();
                finalReader = new SecureFileReader(finalReader, new DummyRoleBasedSecurityProvider(), role);
            }

            Console.Write("Enter the file path to read (or leave empty to create a dummy test file automatically): ");
            string filePath = Console.ReadLine();

            bool isDummy = false;
            if (string.IsNullOrWhiteSpace(filePath))
            {
                isDummy = true;
                filePath = "dummy_cli_test" + (typeChoice switch { "2" => ".xml", "3" => ".json", _ => ".txt" });
                CreateDummyFile(filePath, typeChoice, useEncryption);
                Console.WriteLine($"[Created dummy file at {filePath} for testing]");
            }

            try
            {
                Console.WriteLine("\n--- File Content ---");
                string content = finalReader.Read(filePath);
                Console.WriteLine(content);
                Console.WriteLine("--------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[ERROR]: {ex.Message}");
            }
            finally
            {
                if (isDummy && File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }
        
        Console.WriteLine("Goodbye!");
    }

    static void CreateDummyFile(string path, string typeChoice, bool encrypted)
    {
        string content = typeChoice switch
        {
            "2" => "<root>hello CLI</root>",
            "3" => "{\"message\":\"hello CLI\"}",
            _ => "Hello CLI"
        };

        if (encrypted)
        {
            var arr = content.ToCharArray();
            Array.Reverse(arr);
            content = new string(arr);
        }

        File.WriteAllText(path, content);
    }
}
