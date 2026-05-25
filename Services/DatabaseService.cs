using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using Fitatu.Models;
using System.Security.Cryptography.X509Certificates;
using System.Collections.ObjectModel;

namespace Fitatu.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _connection;

        public async Task Init()
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "baza.db");

            if (!File.Exists(path))
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync("baza.db");
                using var newStream = File.Create(path);
                await stream.CopyToAsync(newStream);
            }

            _connection = new SQLiteAsyncConnection(path);
        }
        public async Task<List<Produkt>> GetProdukty()
        {
            return await _connection.QueryAsync<Produkt>("SELECT * FROM produkty ORDER BY Nazwa");
        }
        
        public async Task<List<Zjedzone>> GetSniadanie()
        {
            return await _connection.QueryAsync<Zjedzone>("SELECT produkty.*, Sniadanie.Ilosc FROM produkty INNER JOIN Sniadanie ON produkty.id = Sniadanie.id_produktu;");
        }

        public async Task<List<Zjedzone>> GetObiad()
        {
            return await _connection.QueryAsync<Zjedzone>("SELECT produkty.*, Obiad.Ilosc FROM produkty INNER JOIN Obiad ON produkty.id = Obiad.id_produktu;");
        }

        public async Task<List<Zjedzone>> GetKolacja()
        {
            return await _connection.QueryAsync<Zjedzone>("SELECT produkty.*, Kolacja.Ilosc FROM produkty INNER JOIN Kolacja ON produkty.id = Kolacja.id_produktu;");
        }


        public async Task AddSniadanie(int id, int ilosc)
        {

            await _connection.ExecuteAsync("INSERT INTO Sniadanie (id_produktu, Ilosc) VALUES (?, ?)", id, ilosc);
        }
        public async Task AddObiad(int id, int ilosc)
        {

            await _connection.ExecuteAsync("INSERT INTO Obiad (id_produktu, Ilosc) VALUES (?, ?)", id, ilosc );
        }

        public async Task AddKolacja(int id, int ilosc)
        {

            await _connection.ExecuteAsync("INSERT INTO Kolacja (id_produktu, Ilosc) VALUES (?, ?)", id, ilosc );
        }
    }
}
