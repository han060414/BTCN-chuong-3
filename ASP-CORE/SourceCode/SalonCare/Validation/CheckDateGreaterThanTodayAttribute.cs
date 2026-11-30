using System.ComponentModel.DataAnnotations;
namespace MovieStore.Validation;
public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is DateTime date && date.Date >= DateTime.Today)
            return ValidationResult.Success;
        return new ValidationResult(ErrorMessage ?? "Ngày phát hành phải từ hôm nay trở đi.");
    }
}
