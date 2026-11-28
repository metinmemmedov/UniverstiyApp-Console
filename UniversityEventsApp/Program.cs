using System;
using System.Collections.Generic;
using System.Globalization;

namespace UniversityEventsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            EventManager manager = new EventManager();
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n=== UNİVERSİTET TƏDBİRLƏRİNİN İDARƏ EDİLMƏSİ ===");
                Console.WriteLine("1. Yeni tədbir əlavə et");
                Console.WriteLine("2. Bütün tədbirləri göstər");
                Console.WriteLine("3. ID-yə görə tədbir tap");
                Console.WriteLine("4. Çıxış");
                Console.Write("Seçiminiz: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        HandleAddEvent(manager);
                        break;
                    case "2":
                        HandleListEvents(manager);
                        break;
                    case "3":
                        HandleFindEvent(manager);
                        break;
                    case "4":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim! 1-4 arası rəqəm daxil edin.");
                        break;
                }
            }
        }

        static void HandleAddEvent(EventManager manager)
        {
            try
            {
                Console.Write("Tədbirin adı: ");
                string name = Console.ReadLine();

                Console.Write("Tədbirin tarixi (yyyy-MM-dd HH:mm): ");
                string dateInput = Console.ReadLine();
                if (!DateTime.TryParseExact(dateInput, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime eventDate))
                {
                    throw new InvalidEventException("Tarix formatı yanlışdır (Məs: 2026-12-15 14:00).");
                }

                Console.Write("Maksimum iştirakçı sayı: ");
                if (!int.TryParse(Console.ReadLine(), out int maxParticipants))
                {
                    throw new FormatException("İştirakçı sayı tam rəqəm olmalıdır.");
                }

                Event created = manager.AddEvent(name, eventDate, maxParticipants);
                Console.WriteLine($"Uğurla əlavə olundu: {created}");
                FileLogger.Log("Add Event", "Success");
            }
            catch (InvalidEventException ex)
            {
                Console.WriteLine($"[Validasiya Xətası]: {ex.Message}");
                FileLogger.Log("Add Event", $"Error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"[Format Xətası]: {ex.Message}");
                FileLogger.Log("Add Event", $"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Gözlənilməz Xəta]: {ex.Message}");
                FileLogger.Log("Add Event", $"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("-> Tədbir əlavə etmə əməliyyatı tamamlandı.");
            }
        }

        static void HandleListEvents(EventManager manager)
        {
            try
            {
                var events = manager.GetAllEvents();
                if (events.Count == 0)
                {
                    Console.WriteLine("Hazırda heç bir tədbir yoxdur.");
                }
                else
                {
                    Console.WriteLine("\n--- Tədbirlərin Siyahısı ---");
                    foreach (var ev in events)
                    {
                        Console.WriteLine(ev);
                    }
                }
                FileLogger.Log("List Events", "Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Xəta]: {ex.Message}");
                FileLogger.Log("List Events", $"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("-> Siyahılama əməliyyatı tamamlandı.");
            }
        }

        static void HandleFindEvent(EventManager manager)
        {
            try
            {
                Console.Write("Axtarılan tədbirin ID-si: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int id))
                {
                    throw new FormatException("ID yalnız rəqəmdən ibarət olmalıdır.");
                }

                Event found = manager.FindEventById(id);
                Console.WriteLine($"Tapılan tədbir -> {found}");
                FileLogger.Log("Find Event", "Success");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"[Format Xətası]: {ex.Message}");
                FileLogger.Log("Find Event", $"Error: {ex.Message}");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"[Axtarış Xətası]: {ex.Message}");
                FileLogger.Log("Find Event", $"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Xəta]: {ex.Message}");
                FileLogger.Log("Find Event", $"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("-> Axtarış əməliyyatı tamamlandı.");
            }
        }
    }
}