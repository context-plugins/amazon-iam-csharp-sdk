using System.Net.Http;
using AmazonIam.Api;
using AmazonIam.Core;
using AmazonIam.Core.Configuration;
using AmazonIam.Core.Logging;
using AmazonIam.Core.Models;

namespace AmazonIam;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Identity and Access Management. 4 operation(s).
/// </summary>
public sealed class AmazonIamClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonIamClient(HttpClient httpClient, AmazonIamClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonIamClient/2010-05-08 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2010-05-08"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_IAM_LOG"),
            "AmazonIamClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AccessKeys AccessKeys => field ??= new AccessKeys(_rawClient, _server, _auth);

    public AccountPasswordPolicy AccountPasswordPolicy =>
        field ??= new AccountPasswordPolicy(_rawClient, _server, _auth);

    public Crl Crl => field ??= new Crl(_rawClient, _server, _auth);

    public DelegationRequestApi DelegationRequestApi => field ??= new DelegationRequestApi(_rawClient, _server, _auth);

    public Disable Disable => field ??= new Disable(_rawClient, _server, _auth);

    public Enable Enable => field ??= new Enable(_rawClient, _server, _auth);

    public GroupPolicy GroupPolicy => field ??= new GroupPolicy(_rawClient, _server, _auth);

    public Groups Groups => field ??= new Groups(_rawClient, _server, _auth);

    public InstanceProfileApi InstanceProfileApi => field ??= new InstanceProfileApi(_rawClient, _server, _auth);

    public LoginProfileApi LoginProfileApi => field ??= new LoginProfileApi(_rawClient, _server, _auth);

    public MfaDeviceApi MfaDeviceApi => field ??= new MfaDeviceApi(_rawClient, _server, _auth);

    public OpenIdConnectProvider OpenIdConnectProvider =>
        field ??= new OpenIdConnectProvider(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Policies Policies => field ??= new Policies(_rawClient, _server, _auth);

    public PolicyVersionApi PolicyVersionApi => field ??= new PolicyVersionApi(_rawClient, _server, _auth);

    public Profile Profile => field ??= new Profile(_rawClient, _server, _auth);

    public RolePolicy RolePolicy => field ??= new RolePolicy(_rawClient, _server, _auth);

    public Roles Roles => field ??= new Roles(_rawClient, _server, _auth);

    public SamlProvider SamlProvider => field ??= new SamlProvider(_rawClient, _server, _auth);

    public ServerCertificateApi ServerCertificateApi => field ??= new ServerCertificateApi(_rawClient, _server, _auth);

    public ServiceLastAccessedDetail ServiceLastAccessedDetail =>
        field ??= new ServiceLastAccessedDetail(_rawClient, _server, _auth);

    public ServiceSpecificCredentialApi ServiceSpecificCredentialApi =>
        field ??= new ServiceSpecificCredentialApi(_rawClient, _server, _auth);

    public SigningCertificateApi SigningCertificateApi =>
        field ??= new SigningCertificateApi(_rawClient, _server, _auth);

    public SshPublicKeyApi SshPublicKeyApi => field ??= new SshPublicKeyApi(_rawClient, _server, _auth);

    public Trustanchor Trustanchor => field ??= new Trustanchor(_rawClient, _server, _auth);

    public UserPolicy UserPolicy => field ??= new UserPolicy(_rawClient, _server, _auth);

    public Users Users => field ??= new Users(_rawClient, _server, _auth);

    public VirtualMfaDeviceApi VirtualMfaDeviceApi => field ??= new VirtualMfaDeviceApi(_rawClient, _server, _auth);
}
