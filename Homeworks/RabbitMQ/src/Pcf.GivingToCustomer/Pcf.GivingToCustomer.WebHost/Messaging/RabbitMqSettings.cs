namespace Pcf.GivingToCustomer.WebHost.Messaging;

public class RabbitMqSettings
{
    public string Host { get; set; } = "localhost";

    public int Port { get; set; } = 5672;

    public string User { get; set; }

    public string Password { get; set; }

    public string Exchange { get; set; } = "promocode-received";

    public string Queue { get; set; } = "giving-to-customer.promocode-received";
}
