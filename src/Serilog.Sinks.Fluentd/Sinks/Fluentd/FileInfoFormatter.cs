using System;
using MessagePack;

namespace Serilog.Sinks.Fluentd
{
    public sealed partial class FileInfoFormatter<TWriteBuffer, TReadBuffer>
        : IMessagePackFormatter<TWriteBuffer, TReadBuffer, FluentdMessage.EventTime>
    {
        public void Initialize(MessagePackFormatterResolver resolver)
        {
        }

        public void Serialize(
            ref TWriteBuffer buffer, ref SerializeState state, FluentdMessage.EventTime value)
        {
            /*
                https://github.com/fluent/fluentd/wiki/Forward-Protocol-Specification-v1#eventtime-ext-format
                +-------+----+----+----+----+----+----+----+----+----+
                |     1 |  2 |  3 |  4 |  5 |  6 |  7 |  8 |  9 | 10 |
                +-------+----+----+----+----+----+----+----+----+----+
                |    D7 | 00 | second from epoch |     nanosecond    |
                +-------+----+----+----+----+----+----+----+----+----+
                |fixext8|type| 32bits integer BE | 32bits integer BE |
                +-------+----+----+----+----+----+----+----+----+----+
                 */

            buffer.WriteExtHeader(0, 8);

            Span<byte> payload = stackalloc byte[8];
            payload[0] = (byte)(value.Seconds >> 24);
            payload[1] = (byte)(value.Seconds >> 16);
            payload[2] = (byte)(value.Seconds >> 8);
            payload[3] = (byte)value.Seconds;
            payload[4] = (byte)(value.Nanoseconds >> 24);
            payload[5] = (byte)(value.Nanoseconds >> 16);
            payload[6] = (byte)(value.Nanoseconds >> 8);
            payload[7] = (byte)value.Nanoseconds;

            buffer.WriteRaw(payload);
        }

        public void Deserialize(
            ref TReadBuffer buffer, ref DeserializeState state, ref FluentdMessage.EventTime value)
        {
            throw new NotSupportedException("Only serialization is supported.");
        }
    }
}