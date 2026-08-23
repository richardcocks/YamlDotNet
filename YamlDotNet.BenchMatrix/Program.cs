using System;
using System.IO;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters.Json;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace YamlDotNet.Bench
{
    [MemoryDiagnoser]
    public class YamlBenchmarks
    {
        private string saltern = "";
        private string y100k = "";
        private string y1k = "";
        private IDeserializer deserializer = null!;

        [GlobalSetup]
        public void Setup()
        {
            var baseDir = AppContext.BaseDirectory;
            saltern = File.ReadAllText(Path.Combine(baseDir, "saltern.yml"));
            y100k = File.ReadAllText(Path.Combine(baseDir, "y_100k.yaml"));
            y1k = File.ReadAllText(Path.Combine(baseDir, "y_1k.yaml"));
            deserializer = new DeserializerBuilder()
                .WithoutNodeTypeResolver<YamlDotNet.Serialization.NodeTypeResolvers.PreventUnknownTagsNodeTypeResolver>()
                .Build();
        }

        private static long ScanAll(string text)
        {
            var scanner = new Scanner(new StringReader(text), skipComments: true);
            long n = 0;
            while (scanner.MoveNext())
            {
                n++;
            }
            return n;
        }

        [Benchmark]
        public long Scan_1k() => ScanAll(y1k);

        [Benchmark]
        public long Scan_100k() => ScanAll(y100k);

        [Benchmark]
        public long Scan_Saltern758k() => ScanAll(saltern);

        [Benchmark]
        public object Deserialize_1k() => deserializer.Deserialize<object>(new StringReader(y1k))!;

        [Benchmark]
        public object Deserialize_100k() => deserializer.Deserialize<object>(new StringReader(y100k))!;

        [Benchmark]
        public object Deserialize_Saltern758k() => deserializer.Deserialize<object>(new StringReader(saltern))!;
    }

    public static class Program
    {
        public static void Main(string[] args)
        {
            var artifacts = args.Length > 0 ? args[0] : "BenchmarkDotNet.Artifacts";
            var config = DefaultConfig.Instance
                .AddJob(Job.Default
                    .WithToolchain(InProcessEmitToolchain.Instance)
                    .WithWarmupCount(6)
                    .WithIterationCount(12))
                .AddExporter(JsonExporter.Brief)
                .WithArtifactsPath(artifacts)
                .WithOptions(ConfigOptions.DisableOptimizationsValidator);

            BenchmarkRunner.Run<YamlBenchmarks>(config);
        }
    }
}
