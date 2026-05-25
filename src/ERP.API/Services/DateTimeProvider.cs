using ERP.SharedKernel.Interfaces;

namespace ERP.API.Services;

internal sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
