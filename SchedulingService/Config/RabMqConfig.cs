using System.ComponentModel.DataAnnotations;

namespace SchedulingService.Config;

public class RabMqConfig
{
    string host;
    string username;
    string password;
    string queue;
}