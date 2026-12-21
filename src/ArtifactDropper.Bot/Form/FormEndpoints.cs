using ArtifactDropper.Bot.Configuration;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ArtifactDropper.Bot.Form;

internal static class FormEndpoints
{
    private const string Route = "/api/drops/{code}";

    /// <summary>Room for two messages of Telegram with all their formatting. The body is read before the signature.</summary>
    private const int MaxBodyBytes = 64 * 1024;

    extension(WebApplication app)
    {
        /// <summary>What the page asks the bot. A failure answers in the words of the settings, as it does in the chat.</summary>
        public void MapForm()
        {
            app.UseExceptionHandler(errors => errors.Run(context => context.Response.WriteAsJsonAsync(
                                                             new DropFormRefusal(
                                                                 context.RequestServices.GetRequiredService<IOptions<DropOptions>>()
                                                                        .Value.FailureText))));

            app.MapGet(
                Route,
                (string code, [FromHeader] string? authorization, DropForm form, CancellationToken cancellationToken) =>
                    form.ReadAsync(authorization, code, cancellationToken));

            app.MapPut(
                   Route,
                   (
                       string code, [FromHeader] string? authorization, DropFormInput input, DropForm form,
                       CancellationToken cancellationToken) =>
                       form.SaveAsync(authorization, code, input, cancellationToken))
               .WithMetadata(new RequestSizeLimitAttribute(MaxBodyBytes));
        }
    }
}
