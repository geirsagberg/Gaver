using System;
using System.Threading.Tasks;
using AwesomeAssertions;
using Gaver.Data.Entities;
using Gaver.TestUtils;
using Gaver.Web.Features.MyList;
using Xunit;

namespace Gaver.Web.Tests.Features.MyList;

public class MyListHandlerTests : DbTestBase<MyListHandler> {
    [Fact]
    public async Task Can_read_my_list() {
        var user = new User {
            Name = "Bob",
            WishList =
                new WishList {
                    Title = "My list"
                }
        };
        Context.Add(user);
        Context.SaveChanges();

        var result = await TestSubject.Handle(new GetMyListRequest {
            UserId = user.Id
        });

        result.Title.Should().Be("My list");
    }

    [Fact]
    public async Task MyList_includes_wishes_and_options() {
        var user = new User {
            Name = "Bob",
            WishList = new WishList {
                Wishes = {
                    new Wish {
                        Title = "Sjokolade",
                        Options = {
                            new WishOption {
                                Title = "Lakris"
                            }
                        }
                    }
                }
            }
        };
        Context.Add(user);
        Context.SaveChanges();

        var result = await TestSubject.Handle(new GetMyListRequest {
            UserId = user.Id
        });

        result.Wishes.Should().ContainSingle().Which.Options.Should().ContainSingle().Which.Title.Should().Be("Lakris");
    }

    [Fact]
    public async Task Added_wish_has_created_date() {
        var user = new User {
            Name = "Bob",
            WishList = new WishList()
        };
        Context.Add(user);
        Context.SaveChanges();

        var added = await TestSubject.Handle(new AddWishRequest {
            Title = "Sjokolade",
            UserId = user.Id
        }, default);
        var result = await TestSubject.Handle(new GetMyListRequest {
            UserId = user.Id
        });

        added.Created.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));
        result.Wishes.Should().ContainSingle().Which.Created.Should().Be(added.Created);
    }
}
