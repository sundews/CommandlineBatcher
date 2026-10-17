// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConditionEvaluatorTests.cs" company="Hukano">
// Copyright (c) Hukano. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace CommandlineBatcher.Development.Tests.Internal;

using AwesomeAssertions;
using CommandlineBatcher.Internal;
using Moq;
using TUnit.Core;

public class ConditionEvaluatorTests
{
    [Test]
    [Arguments("lhs=={0}", "lhs", true)]
    [Arguments("lhs=={0}", "rhs", false)]
    [Arguments("lhs == {0}", "lhs", true)]
    [Arguments("lhs == {0}", "rhs", false)]
    [Arguments("lhs =={0}", "lhs", true)]
    [Arguments("lhs =={0}", "rhs", false)]
    [Arguments("lhs with space =={0}", "lhs with space", true)]
    [Arguments("lhs with space =={0}", "rhs with space", false)]
    [Arguments("lhs with space !={0}", "lhs with space", false)]
    [Arguments("lhs with space     =={0}", "lhs with space    ", true)]
    [Arguments("CI:LHS=={0}", "lhs", true)]
    [Arguments("CI:LHS!={0}", "lhs", false)]
    [Arguments("CI:I have LHS in me><{0}", "lhs", true)]
    [Arguments("CI:I have LHS in me >< {0}", "lhs", true)]
    public void Evaluate_Then_ResultShouldBeExpectedResult(string condition, string value, bool expectedResult)
    {
        var testee = new ConditionEvaluator(New.Mock<IConditionEvaluatorReporter>());

        var result = testee.Evaluate(condition, Values.From(value, "|"));

        result.Should().Be(expectedResult);
    }
}