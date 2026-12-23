using KingdomZombies.Application.Sessions;
using Shouldly;
using Xunit;

namespace KingdomZombies.Application.Tests.Sessions;

public sealed class GameSessionTests
{
    [Fact]
    public void Step_NewSession_AdvancesTickToOne()
    {
        GameSession session = new();

        session.Step();

        session.Tick.ShouldBe(1);
    }
}
