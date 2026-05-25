namespace ERP.Application.Common.Exceptions;

public sealed class ConflictException(string entityName, string field, object value)
    : Exception($"{entityName} with {field} '{value}' already exists.");
