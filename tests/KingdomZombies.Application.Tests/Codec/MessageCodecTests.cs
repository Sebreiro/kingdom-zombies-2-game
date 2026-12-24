using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Sessions;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Survivors;
using Shouldly;
using Xunit;

namespace KingdomZombies.Application.Tests.Codec;

public sealed class MessageCodecTests
{
    [Fact]
    public void Encode_ACommand_ReadsBackTheSame()
    {
        PlayerCommand[] commands =
        [
            new PoseCommand(4, 1.5f, -2f, 0.3f, 0f, SurvivorAct.Crouch),
            new PoseCommand(4, 1.5f, -2f, 0.3f, 0f, SurvivorAct.Idle, IsElevated: true),
            new MoveItemCommand(7, StoreKind.PartSlot, 3, 0, "muzzle", -1, 0, true),
            new ReloadCommand(),
            new AlarmCommand(true),
            new FireCommand(200f, 210.5f, 12),
            new HitCommand(12, 44, BodyPart.Head, 81.5f),
        ];

        foreach (PlayerCommand command in commands)
        {
            MessageCodec.DecodeCommand(MessageCodec.Encode(command)).ShouldBe(command);
        }
    }

    [Fact]
    public void Encode_TheWholeWorld_IsCompressedAndReadsBackTheSame()
    {
        GameSession session = new(seed: 3);
        WorldMessage world = session.Join(1, "Ann");

        byte[] bytes = MessageCodec.Encode(world);
        HostMessage read = MessageCodec.DecodeHost(bytes);

        string text = MessageCodec.ToText<HostMessage>(world);
        bytes.Length.ShouldBeLessThan(text.Length / 3);
        MessageCodec.ToText(read).ShouldBe(text);
    }

    [Fact]
    public void Encode_AShortMessage_IsNotCompressed()
    {
        byte[] bytes = MessageCodec.Encode(new SnapshotMessage { Tick = 4 });

        bytes[0].ShouldBe((byte)0);
        MessageCodec.DecodeHost(bytes).ShouldBeOfType<SnapshotMessage>().Tick.ShouldBe(4);
    }

    [Fact]
    public void DecodeHost_NoBytes_Throws()
    {
        Should.Throw<System.IO.InvalidDataException>(() => MessageCodec.DecodeHost([]));
    }
}
