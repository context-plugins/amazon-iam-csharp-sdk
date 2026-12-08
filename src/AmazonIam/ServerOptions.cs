using AmazonIam.Servers;

namespace AmazonIam;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAwsIdentityAndAccessManagementCrlApiOptions DefaultAwsIdentityAndAccessManagementCrlApi { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
}
