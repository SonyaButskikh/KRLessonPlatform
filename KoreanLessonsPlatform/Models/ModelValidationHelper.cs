using System.ComponentModel.DataAnnotations;

namespace KoreanLessonsPlatform.Services
{
    public static class ModelValidationHelper
    {
        public static void ValidateAndThrow(object model)
        {
            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                model,
                context,
                results,
                validateAllProperties: true);

            if (!isValid)
            {
                var error = results.FirstOrDefault()?.ErrorMessage
                            ?? "Проверьте корректность введённых данных.";

                throw new ValidationException(error);
            }
        }
    }
}