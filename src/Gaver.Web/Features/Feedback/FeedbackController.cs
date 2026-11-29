using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Gaver.Web.Features.Feedback;

public class FeedbackController(IMediator mediator) : GaverControllerBase {
    [HttpPost]
    public async Task SubmitFeedback(SubmitFeedbackRequest request) => await mediator.Send(request);
}
