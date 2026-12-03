using LegacyIsam.Core.Decoding;
using System.Collections;
using System.Data;

namespace LegacyIsam.SqlServer;

public sealed class DecodedRecordDataReader : IDataReader
{
    private readonly IEnumerator<DecodedRecord> _enumerator;
    private readonly List<string> _columns;
    private DecodedRecord? _current;
    private bool _closed;

    public int RecordsRead { get; private set; }

    public DecodedRecordDataReader(IEnumerable<DecodedRecord> records, IReadOnlyList<string> columns)
    {
        _enumerator = records.GetEnumerator();
        _columns = columns is List<string> list ? list : columns.ToList();
    }

    public int FieldCount => _columns.Count;

    public object this[int i] => GetValue(i);
    public object this[string name] => GetValue(GetOrdinal(name));

    public bool Read()
    {
        if (_closed)
        {
            return false;
        }

        if (!_enumerator.MoveNext())
        {
            return false;
        }

        _current = _enumerator.Current;
        RecordsRead++;
        return true;
    }

    public object GetValue(int i)
    {
        var name = _columns[i];
        if (_current == null || !_current.Columns.TryGetValue(name, out var value) || value == null)
        {
            return DBNull.Value;
        }

        return value switch
        {
            DateOnly d => d.ToDateTime(TimeOnly.MinValue),
            TimeSpan t => t,
            _ => value
        };
    }

    public string GetName(int i) => _columns[i];
    public int GetOrdinal(string name) => _columns.IndexOf(name);
    public bool IsDBNull(int i) => GetValue(i) == DBNull.Value;
    public void Close() { _closed = true; _enumerator.Dispose(); }
    public DataTable? GetSchemaTable() => null;
    public bool NextResult() => false;
    public int Depth => 0;
    public bool IsClosed => _closed;
    public int RecordsAffected => -1;
    public void Dispose() => Close();
    public bool GetBoolean(int i) => (bool)GetValue(i);
    public byte GetByte(int i) => (byte)GetValue(i);
    public long GetBytes(int i, long fieldOffset, byte[]? buffer, int bufferoffset, int length) => throw new NotSupportedException();
    public char GetChar(int i) => (char)GetValue(i);
    public long GetChars(int i, long fieldoffset, char[]? buffer, int bufferoffset, int length) => throw new NotSupportedException();
    public IDataReader GetData(int i) => throw new NotSupportedException();
    public string GetDataTypeName(int i) => "object";
    public DateTime GetDateTime(int i) => (DateTime)GetValue(i);
    public decimal GetDecimal(int i) => (decimal)GetValue(i);
    public double GetDouble(int i) => (double)GetValue(i);
    public Type GetFieldType(int i) => GetValue(i).GetType();
    public float GetFloat(int i) => (float)GetValue(i);
    public Guid GetGuid(int i) => (Guid)GetValue(i);
    public short GetInt16(int i) => (short)GetValue(i);
    public int GetInt32(int i) => (int)GetValue(i);
    public long GetInt64(int i) => (long)GetValue(i);
    public string GetString(int i) => (string)GetValue(i);

    public int GetValues(object[] values)
    {
        var count = Math.Min(values.Length, FieldCount);
        for (var i = 0; i < count; i++)
        {
            values[i] = GetValue(i);
        }

        return count;
    }
}