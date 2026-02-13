using System;
using System.Diagnostics.Metrics;
using System.Threading;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;

class Program {
	public static void Main(string[] args) {
		var myMeter = new Meter("MyCompany.MyProduct.MyLibrary", "1.0");

		// Create a counter instrument
		var myFruitCounter = myMeter.CreateCounter<long>("MyFruitCounter");

		// Configure the OpenTelemetry MeterProvider with OTLP export
		using var meterProvider = Sdk.CreateMeterProviderBuilder()
			.AddMeter("MyCompany.MyProduct.MyLibrary")
			.AddOtlpExporter((exporterOptions, metricReaderOptions) => {
				exporterOptions.Endpoint = new Uri("http://localhost:9090/api/v1/otlp/v1/metrics");
				exporterOptions.Protocol = OtlpExportProtocol.HttpProtobuf;
				metricReaderOptions.PeriodicExportingMetricReaderOptions.ExportIntervalMilliseconds = 1000;
			})
		.Build();

		Console.WriteLine("Press any key to exit");

		// Keep generating metrics until user presses a key
		Random random = new Random();
		while (!Console.KeyAvailable)
		{
			myFruitCounter.Add(random.Next(1, 10), new("name", "apple"), new("color", "red"));
			myFruitCounter.Add(random.Next(1, 10), new("name", "lemon"), new("color", "yellow"));
			myFruitCounter.Add(random.Next(1, 10), new("name", "lemon"), new("color", "yellow"));
			myFruitCounter.Add(random.Next(1, 10), new("name", "apple"), new("color", "green"));
			myFruitCounter.Add(random.Next(1, 10), new("name", "apple"), new("color", "red"));
			myFruitCounter.Add(random.Next(1, 10), new("name", "lemon"), new("color", "yellow"));

			Thread.Sleep(300);
		}

		// Dispose meter provider before the application ends.
		// This will flush the remaining metrics and shutdown the metrics pipeline.
		meterProvider.Dispose();
	}
}
