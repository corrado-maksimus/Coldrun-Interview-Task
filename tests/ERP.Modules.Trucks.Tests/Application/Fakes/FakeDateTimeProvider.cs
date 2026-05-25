using ERP.SharedKernel.Interfaces;

namespace ERP.Modules.Trucks.Tests.Application.Fakes;

internal sealed class FakeDateTimeProvider(DateTime utcNow) : IDateTimeProvider
{
    public DateTime UtcNow => utcNow;
}
