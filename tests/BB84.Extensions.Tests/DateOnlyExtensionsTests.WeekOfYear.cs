// Copyright: 2023 Robert Peter Meyer
// License: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
#if NET6_0_OR_GREATER
using System.Globalization;

namespace BB84.Extensions.Tests;

public sealed partial class DateOnlyExtensionsTests
{
	[TestMethod]
	[DynamicData(nameof(GetWeekOfYearTestData))]
	public void WeekOfYearTest(DateOnly value, int expected)
		=> Assert.AreEqual(expected, value.WeekOfYear());

	[TestMethod]
	[DataRow(2024, 12, 30, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday, 1)]
	[DataRow(2024, 12, 30, CalendarWeekRule.FirstDay, DayOfWeek.Monday, 53)]
	public void WeekOfYearWithRuleTest(int year, int month, int day, CalendarWeekRule rule, DayOfWeek firstDayOfWeek, int expected)
		=> Assert.AreEqual(expected, new DateOnly(year, month, day).WeekOfYear(rule, firstDayOfWeek));
}
#endif
