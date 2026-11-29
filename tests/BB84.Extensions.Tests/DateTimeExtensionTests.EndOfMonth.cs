// Copyright: 2023 Robert Peter Meyer
// License: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
namespace BB84.Extensions.Tests;

public sealed partial class DateTimeExtensionTests
{
	[TestMethod]
	[DynamicData(nameof(GetEndOfMonthTestData))]
	public void EndOfMonthTest(DateTime value, DateTime expected)
		=> Assert.AreEqual(expected, value.EndOfMonth());

	[TestMethod]
	[DataRow(DateTimeKind.Unspecified), DataRow(DateTimeKind.Utc), DataRow(DateTimeKind.Local)]
	public void EndOfMonthKeepsKindTest(DateTimeKind kind)
		=> Assert.AreEqual(kind, new DateTime(2026, 11, 15, 12, 0, 0, kind).EndOfMonth().Kind);
}
