
using System;
using System.ComponentModel.DataAnnotations;

namespace StandardMetals.MODEL.CustomValidation
{
    public class CompareTwoAttribute : ValidationAttribute
    {
        private readonly string _otherProperty;
        private readonly string _operator;

        public CompareTwoAttribute(string otherProperty, string operation)
        {
            _otherProperty = otherProperty;
            _operator = operation;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var property = validationContext.ObjectType.GetProperty(_otherProperty);

            if (property == null)
            {
                return new ValidationResult("Property not found: " + _otherProperty);
            }

            object otherValue = property.GetValue(validationContext.ObjectInstance);

            if (value == null || otherValue == null)
                return ValidationResult.Success;

            int comparison = Comparer(value, otherValue);

            bool isValid = false;

            switch (_operator)
            {
                case ">":
                    isValid = comparison > 0;
                    break;

                case "<":
                    isValid = comparison < 0;
                    break;

                case ">=":
                    isValid = comparison >= 0;
                    break;

                case "<=":
                    isValid = comparison <= 0;
                    break;

                case "==":
                    isValid = comparison == 0;
                    break;

                case "!=":
                    isValid = comparison != 0;
                    break;
            }

            if (!isValid)
            {
                return new ValidationResult(ErrorMessage ?? "Comparison validation failed.");
            }

            return ValidationResult.Success;
        }

        private int Comparer(object value1, object value2)
        {
            decimal first = Convert.ToDecimal(value1);
            decimal second = Convert.ToDecimal(value2);

            return first.CompareTo(second);
        }
    }
}
