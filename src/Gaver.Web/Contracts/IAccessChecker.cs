using JetBrains.Annotations;

namespace Gaver.Web.Contracts;

public interface IAccessChecker {
    [AssertionMethod]
    Task CheckWishListAccess(int wishListId, int userId, CancellationToken cancellationToken = default);

    [AssertionMethod]
    Task CheckNotOwner(int wishListId, int userId, CancellationToken cancellationToken = default);

    [AssertionMethod]
    Task CheckOwner(int wishListId, int userId, CancellationToken cancellationToken = default);

    [AssertionMethod]
    Task CheckWishOwner(int wishId, int userId, CancellationToken cancellationToken = default);

    Task<bool> HasWishListAccess(int wishListId, int userId, CancellationToken cancellationToken = default);

    /// <summary>Everyone who can see the wish list: the owner's friends and the members of the owner's groups. Never the owner.</summary>
    Task<List<int>> GetUserIdsWithAccess(int wishListId, CancellationToken cancellationToken = default);
}
