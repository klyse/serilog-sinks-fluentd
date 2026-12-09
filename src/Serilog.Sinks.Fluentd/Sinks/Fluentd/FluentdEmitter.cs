using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using MessagePack;

namespace Serilog.Sinks.Fluentd
{
    internal class FluentdEmitter
    {
        private readonly Stream _output;
        private static readonly MessagePackSerializerOptions Options = new MessagePackSerializerOptions(
            new MessagePackFormatterResolver(
                MessagePackFormatterFactory.Combine(
                    CustomResolver.Instance,
                    MessagePackFormatterFactory.Default)));

        public FluentdEmitter(Stream stream)
        {
            _output = stream;
        }

        public async Task EmitAsync(DateTimeOffset timestamp, string tag, IDictionary<string, object> data)
        {
            await MessagePackSerializer.SerializeAsync(
                _output,
                new FluentdMessage
                {
                    Tag = tag,
                    Time = new FluentdMessage.EventTime
                    {
                        Nanoseconds = timestamp.Millisecond * 1_000_000,
                        Seconds = (int)timestamp.ToUnixTimeSeconds()
                    },
                    Record = data,
                }, Options);
        }
    }
}