using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace LoskutovaDemka4
{
        class Program
        {
                static void Main(string[] args)
                {

                }
        }

        public class UserValidator
        {
                public ValidationResult ValidateUser(string username, string password, string email)
                {
                        var result = new ValidationResult { IsValid = true };

                        if (string.IsNullOrWhiteSpace(username))
                        {
                                result.AddError("Имя пользователя не может быть пустым");
                        }
                        else if (username.Length > 30)
                        {
                                result.AddError("Имя пользователя не может превышать 30 символов");
                        }

                        if (string.IsNullOrWhiteSpace(password))
                        {
                                result.AddError("Пароль не может быть пустым");
                        }
                        else
                        {
                                if (password.Length < 8)
                                        result.AddError("Пароль должен содержать минимум 8 символов");

                                if (!Regex.IsMatch(password, "[A-ZА-Я]"))
                                        result.AddError("Пароль должен содержать заглавную букву");

                                if (!Regex.IsMatch(password, "[a-zа-я]"))
                                        result.AddError("Пароль должен содержать строчную букву");

                                if (!Regex.IsMatch(password, "[0-9]"))
                                        result.AddError("Пароль должен содержать цифру");

                                if (!Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>]"))
                                        result.AddError("Пароль должен содержать специальный символ");
                        }

                        if (string.IsNullOrWhiteSpace(email))
                        {
                                result.AddError("Email не может быть пустым");
                        }
                        else if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
                        {
                                result.AddError("Некорректный формат email");
                        }

                        return result;
                }
        }

        public class ValidationResult
        {
                public bool IsValid { get; set; }
                public List<string> Errors { get; set; } = new List<string>();

                public void AddError(string error)
                {
                        Errors.Add(error);
                        IsValid = false;
                }
        }
}
