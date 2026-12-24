using System;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;

namespace KingdomZombies.Application.Codec;

/// <summary>
/// Writes messages and commands as bytes and reads them back. The bytes are JSON; a long message is compressed. The
/// first byte says which.
/// </summary>
public static class MessageCodec
{
    private const byte Plain = 0;
    private const byte Compressed = 1;
    private const int CompressFrom = 600;

    private static readonly JsonSerializerOptions _options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
    };

    public static byte[] Encode(HostMessage message)
    {
        return Pack(JsonSerializer.SerializeToUtf8Bytes(message, _options));
    }

    public static byte[] Encode(PlayerCommand command)
    {
        return Pack(JsonSerializer.SerializeToUtf8Bytes(command, _options));
    }

    public static HostMessage DecodeHost(byte[] bytes)
    {
        return JsonSerializer.Deserialize<HostMessage>(Unpack(bytes), _options)
            ?? throw new InvalidDataException("The message is empty.");
    }

    public static PlayerCommand DecodeCommand(byte[] bytes)
    {
        return JsonSerializer.Deserialize<PlayerCommand>(Unpack(bytes), _options)
            ?? throw new InvalidDataException("The command is empty.");
    }

    /// <summary>Writes a value as JSON text, for comparing what was sent before with what would be sent now.</summary>
    public static string ToText<T>(T value)
    {
        return JsonSerializer.Serialize(value, _options);
    }

    private static byte[] Pack(byte[] json)
    {
        using MemoryStream packed = new();
        if (json.Length < CompressFrom)
        {
            packed.WriteByte(Plain);
            packed.Write(json);
            return packed.ToArray();
        }

        packed.WriteByte(Compressed);
        using (DeflateStream deflate = new(packed, CompressionLevel.Fastest, leaveOpen: true))
        {
            deflate.Write(json);
        }

        return packed.ToArray();
    }

    private static byte[] Unpack(byte[] bytes)
    {
        if (bytes.Length == 0)
        {
            throw new InvalidDataException("The message has no bytes.");
        }

        if (bytes[0] == Plain)
        {
            return bytes.AsSpan(1).ToArray();
        }

        using MemoryStream packed = new(bytes, 1, bytes.Length - 1);
        using DeflateStream inflate = new(packed, CompressionMode.Decompress);
        using MemoryStream json = new();
        inflate.CopyTo(json);
        return json.ToArray();
    }
}
