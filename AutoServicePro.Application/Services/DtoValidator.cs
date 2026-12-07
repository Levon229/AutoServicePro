using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace AutoServicePro.Application.Services;

internal static class DtoValidator
{
    // Same rules the controller checks. Record attributes sit on constructor parameters, so read them from there.
    public static void Validate(object dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var type = dto.GetType();
        var parameters = type.GetConstructors().MaxBy(ctor => ctor.GetParameters().Length)?.GetParameters() ?? [];

        foreach (var parameter in parameters)
        {
            var attributes = parameter.GetCustomAttributes<ValidationAttribute>().ToList();
            if (attributes.Count == 0)
                continue;

            var value = type.GetProperty(parameter.Name!)?.GetValue(dto);
            var context = new ValidationContext(dto) { MemberName = parameter.Name, DisplayName = parameter.Name! };
            Validator.ValidateValue(value!, context, attributes);
        }
    }
}
