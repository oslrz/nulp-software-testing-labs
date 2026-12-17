using System.Reflection;
using AnalaizerClassLibrary;
using Microsoft.Data.SqlClient;
using NUnit.Framework;

namespace Calculator.Tests;

[TestFixture]
public sealed class AnalyzerTests
{
    private const BindingFlags PrivateStatic = BindingFlags.NonPublic | BindingFlags.Static;
    private static readonly Func<string, bool> IsOperatorImpl =
        typeof(AnalaizerClass).GetMethod("IsOperator", PrivateStatic)!
            .CreateDelegate<Func<string, bool>>();
    private static readonly Func<string, char, int, string> InsertSymbolImpl =
        typeof(AnalaizerClass).GetMethod("InsertSymbol", PrivateStatic)!
            .CreateDelegate<Func<string, char, int, string>>();

    public static IEnumerable<TestCaseData> IsOperatorCases() =>
        ReadCases(
            "SELECT CaseId, Label, Input, Expected FROM dbo.IsOperatorCases ORDER BY CaseId",
            reader => Case("IsOperator", reader, reader.GetValue(2), reader.GetValue(3)));

    public static IEnumerable<TestCaseData> InsertSymbolCases() =>
        ReadCases(
            "SELECT CaseId, Label, Input, Symbol, Position, Expected FROM dbo.InsertSymbolCases ORDER BY CaseId",
            reader => Case("InsertSymbol", reader, reader.GetValue(2), reader.GetString(3)[0],
                reader.GetInt32(4), reader.GetValue(5)));

    [TestCaseSource(nameof(IsOperatorCases))]
    public void IsOperator(string? input, bool? expected)
    {
        if (expected is null)
            Assert.Throws<NullReferenceException>(() => IsOperatorImpl(input!));
        else
            Assert.That(IsOperatorImpl(input!), Is.EqualTo(expected.Value));
    }

    [TestCaseSource(nameof(InsertSymbolCases))]
    public void InsertSymbol(string? input, char symbol, int position, string? expected)
    {
        if (expected is null)
            Assert.Throws<NullReferenceException>(() => InsertSymbolImpl(input!, symbol, position));
        else
            Assert.That(InsertSymbolImpl(input!, symbol, position), Is.EqualTo(expected));
    }

    private static IEnumerable<TestCaseData> ReadCases(string query, Func<SqlDataReader, TestCaseData> map)
    {
        var connectionString = Environment.GetEnvironmentVariable("CALCULATOR_TEST_DB")
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=CalculatorLab23;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10";
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        if (!reader.HasRows)
            throw new InvalidOperationException("No test data. Run Seed.sql before testing.");

        while (reader.Read())
            yield return map(reader);
    }

    private static TestCaseData Case(string method, SqlDataReader reader, params object[] arguments) =>
        new TestCaseData(arguments.Select(value => value is DBNull ? null : value).ToArray())
            .SetName($"{method} #{reader.GetInt32(0):00} - {reader.GetString(1)}");
}
