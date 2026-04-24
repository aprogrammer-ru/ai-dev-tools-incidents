namespace buggy_api_csharp.Contracts;

public sealed record FuelResponse(int Mass, int Fuel, bool Recursive);

public sealed record PathsResponse(int AdaptersCount, long PathsCount);

public sealed record FrequencyResponse(int Frequency, int? FirstRepeat);

public sealed record FrequencyStateResponse(int Frequency, int SeenCount, int? FirstRepeat);
