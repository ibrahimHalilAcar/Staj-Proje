using Microsoft.Data.Sqlite;
using MusteriSiparisKaydi.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace MusteriSiparisKaydi.Data
{
    public class DatabaseHelper
    {
        private static string _connectionString = "Data Source=siparisler.db";

        public static void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Siparisler (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        MusteriAdi TEXT NOT NULL,
                        SiparisTarihi TEXT NOT NULL,
                        SiparisTutari REAL NOT NULL
                    )";
                command.ExecuteNonQuery();
            }
        }

        public static void SiparisEkle(Siparis siparis)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Siparisler (MusteriAdi, SiparisTarihi, SiparisTutari)
                    VALUES ($musteriAdi, $siparisTarihi, $siparisTutari)";
                command.Parameters.AddWithValue("$musteriAdi", siparis.MusteriAdi);
                command.Parameters.AddWithValue("$siparisTarihi", siparis.SiparisTarihi.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("$siparisTutari", siparis.SiparisTutari);
                command.ExecuteNonQuery();
            }
        }

        public static List<Siparis> TumSiparisleriGetir()
        {
            var siparisler = new List<Siparis>();
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, MusteriAdi, SiparisTarihi, SiparisTutari FROM Siparisler ORDER BY SiparisTarihi DESC";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        siparisler.Add(new Siparis
                        {
                            Id = reader.GetInt32(0),
                            MusteriAdi = reader.GetString(1),
                            SiparisTarihi = DateTime.Parse(reader.GetString(2)),
                            SiparisTutari = reader.GetDecimal(3)
                        });
                    }
                }
            }
            return siparisler;
        }
    }
}



