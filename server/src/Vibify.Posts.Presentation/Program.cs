using Vibify.Common.Infrastructure.Features.Telemetries.Extensions;
using Vibify.Common.Presentation.Features.Common.Extensions;
using Vibify.Common.Presentation.Features.Telemetries.Extensions;
using Vibify.Posts.Application.Features.Common.Extensions;
using Vibify.Posts.Domain.Features.Common.Extensions;
using Vibify.Posts.Infrastructure.Features.Common.Extensions;
using Vibify.Posts.Presentation.Features.Common.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSecrets();

builder.Services
	.AddDomain()
	.AddApplication()
	.AddInfrastructure(builder.Configuration, builder.Environment)
	.AddPresentation(builder.Configuration);

builder.Host
	.UseTelemetries()
	.UseServiceProviders();

builder.Logging.AddTelemetries(builder.Configuration, builder.Environment);

var app = builder.Build();

await app
	.UsePresentation()
	.RunPresentationAsync(CancellationToken.None);


// Utils for testing
public partial class Program
{
	private Program()
	{
	}
}
