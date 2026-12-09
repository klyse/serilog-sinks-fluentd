using System;
using MessagePack;
using SerializerFoundation;

namespace Serilog.Sinks.Fluentd
{
    public sealed partial class CustomResolver : MessagePackFormatterFactory
    {
        public static readonly CustomResolver Instance = new CustomResolver();

        private CustomResolver()
        {
        }

#if NET9_0_OR_GREATER
        public override object CreateFormatter<TWriteBuffer, TReadBuffer>(Type type)
#else
        public object CreateFormatter<TWriteBuffer, TReadBuffer>(Type type)
            where TWriteBuffer : struct, IWriteBuffer
            where TReadBuffer : struct, IReadBuffer
#endif
        {
            return type == typeof(FluentdMessage.EventTime)
                ? new FileInfoFormatter<TWriteBuffer, TReadBuffer>()
                : null;
        }
    }
}