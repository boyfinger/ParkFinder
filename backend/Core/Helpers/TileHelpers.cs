using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Helpers
{
    /// <summary>
    /// Helper class to abstract inner logic of tile processing
    /// </summary>
    public class TileHelpers
    {
        private readonly static string CONNECTION_STRING = "Data Source=";

        //This is a helper class, don't instantiate
        private TileHelpers() { }

        /// <summary>
        /// Check if tile set exist or not
        /// </summary>
        /// <param name="filePath">tile set path</param>
        /// <returns>True if exist, False if false</returns>
        public static bool IsFileLegit(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return false;
            }

            if (!File.Exists(filePath) || !Path.GetExtension(filePath).Equals(".mbtiles"))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Get a tile using defined zoom, row, col and path
        /// </summary>
        /// <returns><see cref="Tile"/></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="Exception"></exception>
        public static async Task<Tile> GetTile(int zoom, int x, int y, string filePath)
        {
            await using TileRepository rep = new(CONNECTION_STRING + filePath);
            return await rep.FetchAsync(zoom, x, y);
        }

        /// <summary>
        /// Something something more effiency something something
        /// </summary>
        private class TileRepository : IAsyncDisposable
        {
            private readonly SqliteConnection _connection;

            public TileRepository(string connectionString)
            {
                _connection = new SqliteConnection(connectionString);
                _connection.Open();
            }

            public async Task<Tile> FetchAsync(int zoom, int x, int y)
            {
                try
                {

                    string query = @"SELECT tile_data FROM tiles WHERE zoom_level = @zoom AND tile_column = @col AND tile_row = @row;";
                    var command = _connection.CreateCommand();
                    command.CommandText = query;
                    command.Parameters.AddWithValue("@zoom", zoom);
                    command.Parameters.AddWithValue("@col", x);
                    command.Parameters.AddWithValue("@row", y);

                    using var reader = await command.ExecuteReaderAsync();
                    if (reader.Read())
                    {
                        long length = reader.GetBytes(0, 0, null, 0, 0);
                        byte[] data = new byte[length];
                        reader.GetBytes(0, 0, data, 0, (int)length);

                        return new Tile(zoom, x, y, data);
                    }
                    else
                    {
                        return new Tile(zoom, x, y);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Shit happens: {ex.Message}");
                }
            }

            public ValueTask DisposeAsync() => _connection.DisposeAsync();
        }
    }
}
