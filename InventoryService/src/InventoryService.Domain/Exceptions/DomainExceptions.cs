using System;

namespace InventoryService.Domain.Exceptions
{
    /// <summary>Thrown when a requested entity cannot be found.</summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }

        public static NotFoundException ForEntity(string entityName, object key) =>
            new NotFoundException($"{entityName} with id '{key}' was not found.");
    }

    /// <summary>Thrown when a request fails business/domain validation.</summary>
    public class ValidationAppException : Exception
    {
        public ValidationAppException(string message) : base(message) { }
    }
}
