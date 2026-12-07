using System;

namespace Uplink.Contracts;

public readonly record struct GateCrossing(DateTime Utc, double AcrossM, double UpM);
