using System;
using System.Diagnostics.Metrics;
using OpenTelemetry;
using OpenTelemetry.Metrics;

public class Program {
	// Define a meter
	private static readonly Meter MyMeter = new("MyCompany.MyProduct.MyLibrary", "1.0");

	// Create a counter instrument
	private static readonly Counter<long> MyFruitCounter
		= MyMeter.CreateCounter<long>("MyFruitCounter", "fruit", "Counts fruit by name and color");

	public static void Main() {
		// Configure the OpenTelemetry MeterProvider
		using var meterProvider = Sdk.CreateMeterProviderBuilder()
			.AddMeter("MyCompany.MyProduct.MyLibrary")
			.AddConsoleExporter()
			.Build();

		// Record some measurements
		MyFruitCounter.Add(1, new("name", "apple"), new("color", "red"));
		MyFruitCounter.Add(2, new("name", "lemon"), new("color", "yellow"));
		MyFruitCounter.Add(1, new("name", "lemon"), new("color", "yellow"));
		MyFruitCounter.Add(2, new("name", "apple"), new("color", "green"));
		MyFruitCounter.Add(5, new("name", "apple"), new("color", "red"));
		MyFruitCounter.Add(4, new("name", "lemon"), new("color", "yellow"));

		Console.WriteLine("Press any key to exit");
		Console.ReadKey();

	}
}
