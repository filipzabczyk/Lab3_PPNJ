using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab3_PPNJ.Services;
using Lab3_PPNJ.Data;
using Lab3_PPNJ.Models;
using Lab3_PPNJ.Services;
using Microsoft.EntityFrameworkCore;

namespace Lab3_PPNJ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new WeatherDbContext())
            {
                db.Database.EnsureCreated();
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== MENU =====");
                Console.WriteLine("1. Pobierz pogodę dla miasta");
                Console.WriteLine("2. Wyświetl wszystkie zapisane rekordy");
                Console.WriteLine("3. Pokaż rekordy posortowane po temperaturze");
                Console.WriteLine("4. Pokaż rekordy z wilgotnością powyżej 70%");
                Console.WriteLine("5. Usuń wszystkie rekordy");
                Console.WriteLine("0. Wyjście");
                Console.WriteLine();
                Console.Write("Wybierz opcję: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DownloadWeather();
                        break;
                    case "2":
                        ShowAllRecords();
                        break;
                    case "3":
                        ShowSortedByTemperature();
                        break;
                    case "4":
                        ShowHighHumidity();
                        break;
                    case "5":
                        DeleteAllRecords();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Nieprawidłowa opcja.");
                        break;
                }
            }
        }

        static void DownloadWeather()
        {
            Console.Write("Podaj miasto: ");
            string? cityName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(cityName))
            {
                Console.WriteLine("Nie podano miasta.");
                return;
            }

            using var db = new WeatherDbContext();

            string normalizedCity = cityName.Trim().ToLower();
            DateTime today = DateTime.Today;

            bool existsToday = db.WeatherRecords
                .Include(w => w.City)
                .Any(w => w.City.Name.ToLower() == normalizedCity && w.DownloadDate.Date == today);

            if (existsToday)
            {
                Console.WriteLine("Dane dla tego miasta zostały już dziś pobrane z API. Wyświetlam zapis z bazy.");

                var existingRecord = db.WeatherRecords
                    .Include(w => w.City)
                    .First(w => w.City.Name.ToLower() == normalizedCity && w.DownloadDate.Date == today);

                DisplayRecord(existingRecord);
                return;
            }

            APITest api = new APITest();

            try
            {
                WeatherResponse? weather = api.GetData(cityName).Result;

                if (weather == null)
                {
                    Console.WriteLine("Nie udało się pobrać danych.");
                    return;
                }

                City? city = db.Cities.FirstOrDefault(c => c.Name.ToLower() == normalizedCity);

                if (city == null)
                {
                    city = new City
                    {
                        Name = cityName.Trim()
                    };

                    db.Cities.Add(city);
                    db.SaveChanges();
                }

                WeatherRecord record = new WeatherRecord
                {
                    Temperature = weather.Main.Temp,
                    Humidity = weather.Main.Humidity,
                    Description = weather.Weather != null && weather.Weather.Count > 0
                        ? weather.Weather[0].Description
                        : "Brak opisu",
                    DownloadDate = DateTime.Now,
                    CityId = city.Id
                };

                db.WeatherRecords.Add(record);
                db.SaveChanges();

                Console.WriteLine("Pobrano dane z API i zapisano do bazy.");
                DisplayRecord(record, city.Name);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Wystąpił błąd:");
                Console.WriteLine(ex.Message);
            }
        }

        static void ShowAllRecords()
        {
            using var db = new WeatherDbContext();

            var records = db.WeatherRecords
                .Include(w => w.City)
                .OrderByDescending(w => w.DownloadDate)
                .ToList();

            if (records.Count == 0)
            {
                Console.WriteLine("Brak rekordów w bazie.");
                return;
            }

            foreach (var record in records)
            {
                DisplayRecord(record);
                Console.WriteLine("----------------------------");
            }
        }

        static void ShowSortedByTemperature()
        {
            using var db = new WeatherDbContext();

            var records = db.WeatherRecords
                .Include(w => w.City)
                .OrderByDescending(w => w.Temperature)
                .ToList();

            if (records.Count == 0)
            {
                Console.WriteLine("Brak rekordów w bazie.");
                Console.WriteLine();
                return;
            }

            foreach (var record in records)
            {
                DisplayRecord(record);
                Console.WriteLine("----------------------------");
            }
        }

        static void ShowHighHumidity()
        {
            using var db = new WeatherDbContext();

            var records = db.WeatherRecords
                .Include(w => w.City)
                .Where(w => w.Humidity > 70)
                .OrderByDescending(w => w.DownloadDate)
                .ToList();

            if (records.Count == 0)
            {
                Console.WriteLine("Brak rekordów spełniających warunek.");
                Console.WriteLine();
                return;
            }

            foreach (var record in records)
            {
                DisplayRecord(record);
                Console.WriteLine("----------------------------");
            }
        }

        static void DeleteAllRecords()
        {
            using var db = new WeatherDbContext();

            db.WeatherRecords.RemoveRange(db.WeatherRecords);
            db.SaveChanges();

            Console.WriteLine("Usunięto wszystkie rekordy pogodowe.");
        }

        static void DisplayRecord(WeatherRecord record, string? cityName = null)
        {
            string name = cityName ?? record.City?.Name ?? "Nieznane miasto";

            Console.WriteLine();
            Console.WriteLine($"Miasto: {name}");
            Console.WriteLine($"Temperatura: {record.Temperature} °C");
            Console.WriteLine($"Wilgotność: {record.Humidity}%");
            Console.WriteLine($"Opis pogody: {record.Description}");
            Console.WriteLine($"Data pobrania: {record.DownloadDate}");
            Console.WriteLine();
        }
    }
}