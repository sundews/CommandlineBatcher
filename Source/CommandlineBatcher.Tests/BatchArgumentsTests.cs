namespace CommandlineBatcher.Development.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using AwesomeAssertions;
using Sundew.Base;
using Sundew.CommandLine;
using TUnit.Core;

public class BatchArgumentsTests
{
    [Test]
    [MethodDataSource(nameof(Values))]
    public void Parse_Then_ArgumentsShouldBeParsed(Data data)
    {
        var testee = new CommandLineParser<int, int>();
        var arguments = testee.WithArguments(new BatchArguments(), arguments => R.Success(0));

        testee.Parse(data.CommandLine);

        arguments.Batches.Should().Equal(data.ExpectedResult, (a, e) => a.Arguments.SequenceEqual(e));
    }

    public static IEnumerable<Func<Data>> Values()
    {
        yield return () => new Data("-c git -bvs | -b 1.0.1|Sundew.CommandLine 2.0.1|Sundew.Base", new[] { new[] { "1.0.1", "Sundew.CommandLine" }, new[] { "2.0.1", "Sundew.Base" } });
    }

    public record Data(string CommandLine, string[][] ExpectedResult);
}