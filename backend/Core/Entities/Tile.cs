using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    /// <summary>
    /// Wrapper class for <see cref="Mapbox.Vector.Tile"/> with addtional logic.
    /// </summary>
    public class Tile
    {
        private static readonly int BUFFER_SIZE = 81920;

        public string Id { get; set; } // May delete if obsolete
        public int Zoom { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public byte[] Data { get; set; }
        public bool IsCompressed { get; set; } = true;
        public bool NeedUpdate { get; set; } = false;

        public Tile() { }

        public Tile(int z, int x, int y)
        {
            Id = "" + z + x + y;
            Zoom = z;
            X = x;
            Y = y;
        }

        public Tile(int z, int x, int y, byte[] data) : this(z, x, y)
        {
            Data = data;
        }

        public bool IsVectorTile()
        {
            return this.Data != null && !this.IsCompressed;
        }

        /// <summary>
        /// Decompress the tile data using GZip and set it back to the <see cref="Tile.Data"/> property.
        /// </summary>
        /// <remarks>
        /// This method checks if the tile is compressed before attempting to decompress.
        /// If <see cref="IsCompressed"/> is false or <see cref="Data"/> is null, it returns immediately.
        /// </remarks>
        public void Decompress()
        {
            if(this.Data == null || this.Data.Length == 0 || !this.IsCompressed)
            {
                return;
            }

            using var compressedStream = new MemoryStream(this.Data);
            using var gzipStream = new GZipStream(compressedStream, CompressionMode.Decompress);
            using var resultStream = new MemoryStream();

            gzipStream.CopyTo(resultStream, BUFFER_SIZE);

            this.Data = resultStream.ToArray();
            this.IsCompressed = false;
        }

        /// <summary>
        /// Compresses the tile data using GZip and updates the <see cref="Data"/> property.
        /// </summary>
        /// <remarks>
        /// This method compresses the current uncompressed <see cref="Data"/> value using GZip.
        /// If <see cref="Data"/> is null or <see cref="IsCompressed"/> is already true, it returns immediately.
        /// </remarks>
        public void Compress()
        {
            if (this.Data == null || this.Data.Length == 0 || this.IsCompressed)
            {
                return;
            }

            using var originalStream = new MemoryStream(this.Data);
            using var compressedStream = new MemoryStream();
            using (var gzipStream = new GZipStream(compressedStream, CompressionMode.Compress, leaveOpen: true))
            {
                originalStream.CopyTo(gzipStream, BUFFER_SIZE);
            }

            this.Data = compressedStream.ToArray();
            this.IsCompressed = true;
        }
    }
}
