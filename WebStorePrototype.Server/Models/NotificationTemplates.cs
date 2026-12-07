namespace WebStorePrototype.Server.Models
{
    public static class NotificationTemplates
    {
        public static (String Subject, String Body) Email(String text, IReadOnlyDictionary<String, String> dictionary) => text switch
        {
            "email-change-code" => ("WebStore: Email Change Code", $"Your email change code is: {dictionary["code"]}. It will expire in 10 minutes."),
            "email-change-request" => ("WebStore: Email Change Request", "You have requested to change your email address. If it's not you, please ignore this message."),
            "email-changed" => ("WebStore: Email Changed", "Your email address has been changed. If you didn't initiate this change, please contact support."),
            "phone-changed" => ("WebStore: Phone Number Changed", "Your phone number has been changed. If you didn't initiate this change, please contact support."),
            "password-changed" => ("WebStore: Password Changed", "Your password has been changed. If you didn't initiate this change, please contact support."),
            _ => throw new ArgumentOutOfRangeException(nameof(text), text, "Unknown email template")
        };

        public static String Sms(String text, IReadOnlyDictionary<String, String> dictionary) => text switch
        {
            "phone-change-code" => $"WebStore: verification code: {dictionary["code"]}. Don't share this code with anyone.",
            "phone-changed-old" => "WebStore: Your phone number on your account has been changed.",
            _ => throw new ArgumentOutOfRangeException(nameof(text), text, "Unknown SMS template")
        };
    }
}
