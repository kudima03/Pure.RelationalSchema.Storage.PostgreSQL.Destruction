using System.Data;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Bool;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Destruction;

public sealed record PostgreSqlDroppedSchema : ISchema
{
    private readonly ISchema _schema;

    private readonly Lazy<IBool> _dropped;

    public PostgreSqlDroppedSchema(ISchema schema, IDbConnection connection)
    {
        _schema = schema;
        _dropped = new Lazy<IBool>(() =>
        {
            using IDbCommand command = connection.CreateCommand();
            command.CommandText = new SchemaDropStatement(_schema).TextValue;
            _ = command.ExecuteNonQuery();
            return new True();
        });
    }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IString Name =>
        _dropped.Value.BoolValue ? _schema.Name : throw new ArgumentException();

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IEnumerable<ITable> Tables =>
        _dropped.Value.BoolValue ? _schema.Tables : throw new ArgumentException();

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IEnumerable<IForeignKey> ForeignKeys =>
        _dropped.Value.BoolValue ? _schema.ForeignKeys : throw new ArgumentException();

    public bool Equals(PostgreSqlDroppedSchema? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }

    [SuppressMessage(
        "CodeQuality",
        "IDE0051",
        Justification = "Replaces the generated PrintMembers, which reads the properties"
            + " and so would drop the schema."
    )]
    private bool PrintMembers(StringBuilder builder)
    {
        throw new NotSupportedException();
    }
}
