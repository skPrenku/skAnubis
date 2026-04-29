using System.Threading.Channels;
using skAnubis.Shared.Models;

namespace skAnubis.Collector.Pipeline;

public static class MetricQueue
{
    public static Channel<MetricSnapshot> Queue =
        Channel.CreateUnbounded<MetricSnapshot>();
}