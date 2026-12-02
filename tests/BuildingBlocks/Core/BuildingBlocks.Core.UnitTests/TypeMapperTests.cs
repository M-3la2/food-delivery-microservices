using FluentAssertions;
using Squirrel.Core.Events.Internal;
using Squirrel.Core.Types;

namespace Squirrel.Core.UnitTests;

public class TypeMapperTests
{
    [Fact]
    public void get_type_should_return_correct_type()
    {
        TypeMapper.AddFullTypeName(typeof(OrderCreated));
        TypeMapper.GetType(nameof(OrderCreated)).Should().Be(typeof(OrderCreated));
    }
}

public record OrderCreated : DomainEvent;