using Gaver.Data;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Gaver.Web.Features.Home;

public class WakeDatabaseHandler(GaverContext gaverContext) : IRequestHandler<WakeDatabaseRequest> {
    public async ValueTask<Unit> Handle(WakeDatabaseRequest request, CancellationToken cancellationToken) {
        await gaverContext.Database.ExecuteSqlRawAsync("SELECT 1", cancellationToken);
        return Unit.Value;
    }
}
