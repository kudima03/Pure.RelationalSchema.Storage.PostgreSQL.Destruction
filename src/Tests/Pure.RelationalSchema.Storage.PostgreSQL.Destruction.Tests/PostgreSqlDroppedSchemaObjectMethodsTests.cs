using System.Diagnostics;
using System.Reflection;
using System.Text;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Storage.PostgreSQL.Creation;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Destruction.Tests;

using Schema = Schema.Schema;

public sealed record PostgreSqlDroppedSchemaObjectMethodsTests
    : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public PostgreSqlDroppedSchemaObjectMethodsTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void ThrowsOnToStringWithoutDroppingSchema()
    {
        ISchema schema = Created("ThrowsOnToStringWithoutDroppingSchema");

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlDroppedSchema(schema, _fixture.Connection).ToString()
        );
        Assert.True(_fixture.SchemaExists(schema));
    }

    [Fact]
    public void ThrowsOnGetHashCodeWithoutDroppingSchema()
    {
        ISchema schema = Created("ThrowsOnGetHashCodeWithoutDroppingSchema");

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlDroppedSchema(schema, _fixture.Connection).GetHashCode()
        );
        Assert.True(_fixture.SchemaExists(schema));
    }

    [Fact]
    public void ThrowsOnEqualsWithoutDroppingSchema()
    {
        ISchema schema = Created("ThrowsOnEqualsWithoutDroppingSchema");

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlDroppedSchema(schema, _fixture.Connection).Equals(
                new PostgreSqlDroppedSchema(schema, _fixture.Connection)
            )
        );
        Assert.True(_fixture.SchemaExists(schema));
    }

    [Fact]
    public void ThrowsOnEqualsWithItself()
    {
        PostgreSqlDroppedSchema dropped = new PostgreSqlDroppedSchema(
            Model("ThrowsOnEqualsWithItself"),
            _fixture.Connection
        );

        _ = Assert.Throws<NotSupportedException>(() => dropped.Equals(dropped));
    }

    [Fact]
    public void ThrowsOnEqualsWithNull()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlDroppedSchema(
                Model("ThrowsOnEqualsWithNull"),
                _fixture.Connection
            ).Equals(null)
        );
    }

    [Fact]
    public void ThrowsOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlDroppedSchema(
                Model("ThrowsOnEqualsWithAnotherType"),
                _fixture.Connection
            ).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsOnPrintMembersWithoutDroppingSchema()
    {
        ISchema schema = Created("ThrowsOnPrintMembersWithoutDroppingSchema");
        MethodInfo printMembers = typeof(PostgreSqlDroppedSchema).GetMethod(
            "PrintMembers",
            BindingFlags.Instance | BindingFlags.NonPublic
        )!;

        TargetInvocationException exception = Assert.Throws<TargetInvocationException>(
            () =>
                printMembers.Invoke(
                    new PostgreSqlDroppedSchema(schema, _fixture.Connection),
                    [new StringBuilder()]
                )
        );
        _ = Assert.IsType<NotSupportedException>(exception.InnerException);
        Assert.True(_fixture.SchemaExists(schema));
    }

    [Theory]
    [InlineData(nameof(PostgreSqlDroppedSchema.Name))]
    [InlineData(nameof(PostgreSqlDroppedSchema.Tables))]
    [InlineData(nameof(PostgreSqlDroppedSchema.ForeignKeys))]
    public void HidesPropertyFromDebugger(string property)
    {
        Assert.Equal(
            DebuggerBrowsableState.Never,
            typeof(PostgreSqlDroppedSchema)
                .GetProperty(property)!
                .GetCustomAttribute<DebuggerBrowsableAttribute>()!
                .State
        );
    }

    private ISchema Created(string name)
    {
        ISchema schema = Model(name);
        _ = new PostgreSqlCreatedSchema(schema, _fixture.Connection).Name;
        return schema;
    }

    private static Schema Model(string name)
    {
        return new Schema(new String(name), [], []);
    }
}
