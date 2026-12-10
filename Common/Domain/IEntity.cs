using System.Data;

namespace Common.Domain;

public interface IEntity
{
    string TableName { get; }
    string IdColumn { get; }
    object IdValue { get; }

    // Kolone za INSERT/UPDATE (bez IDENTITY ključa)
    Dictionary<string, object?> GetValues();

    // Popunjava objekat iz trenutnog reda reader-a
    void Map(IDataReader reader);
}
