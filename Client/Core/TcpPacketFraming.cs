using System.Buffers.Binary;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KhoHang.Client.Core
{
    public static class TcpPacketFraming
    {
        public static async Task SendFrameAsync(NetworkStream stream, string json, CancellationToken ct)
        {
            byte[] body = Encoding.UTF8.GetBytes(json);
            byte[] header = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(header, body.Length);

            await stream.WriteAsync(header, ct);
            await stream.WriteAsync(body, ct);
            await stream.FlushAsync(ct);
        }

        public static async Task<string?> ReceiveFrameAsync(NetworkStream stream, CancellationToken ct)
        {
            byte[] header = new byte[4];
            if (!await ReadExactAsync(stream, header, ct)) return null;

            int len = BinaryPrimitives.ReadInt32BigEndian(header);
            if (len <= 0 || len > 10 * 1024 * 1024) throw new InvalidDataException("Invalid length");

            byte[] body = new byte[len];
            if (!await ReadExactAsync(stream, body, ct)) throw new EndOfStreamException("Disconnected mid-packet");

            return Encoding.UTF8.GetString(body);
        }

        private static async Task<bool> ReadExactAsync(NetworkStream stream, byte[] buf, CancellationToken ct)
        {
            int offset = 0;
            while (offset < buf.Length)
            {
                int n = await stream.ReadAsync(buf.AsMemory(offset, buf.Length - offset), ct);
                if (n == 0)
                {
                    if (offset == 0) return false;
                    throw new EndOfStreamException();
                }
                offset += n;
            }
            return true;
        }
    }
}