using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using Microsoft.VSDiagnostics;

namespace CRUDAppUsingAspCoreWebAPI.Benchmarks
{
    [CPUUsageDiagnoser]
    public class StudentJsonDeserializationBenchmark
    {
        private string json;
        [GlobalSetup]
        public void Setup()
        {
            var students = new List<Models.Student>();
            for (int i = 0; i < 100; i++)
            {
                students.Add(new Models.Student { Id = i, Name = "Name" + i, Age = 20 });
            }

            json = System.Text.Json.JsonSerializer.Serialize(students);
        }

        [Benchmark]
        public List<Models.Student>? DeserializeSystemTextJson()
        {
            return System.Text.Json.JsonSerializer.Deserialize<List<Models.Student>>(json);
        }
    }
}