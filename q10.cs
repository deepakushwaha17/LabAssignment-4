using System;

namespace DelegateExample
{
    public delegate void Notifier(string message);

    class Program
    {
        public static void SendEmail(string message)
        {
            Console.WriteLine("Email sent: " + message);
        }

        public static void SendSMS(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }

        static void Main(string[] args)
        {
            Notifier notify = SendEmail;
            notify += SendSMS;

            notify("Assignment Submitted Successfully");

            Console.ReadLine();
        }
    }
}
