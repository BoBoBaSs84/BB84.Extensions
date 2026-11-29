// Copyright: 2023 Robert Peter Meyer
// License: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
namespace BB84.Extensions.Tests;

public sealed partial class IntegerExtensionsTests
{
	[TestMethod]
	[Description("Should create an array of integers to a given maximum.")]
	public void ArrayDown()
	{
		int value = 15;
		int minValue = 0;

		int[] array = value.ArrayDown(minValue);

		Assert.HasCount(16, array);
	}

	[TestMethod]
	[Description("Should throw an exception.")]
	public void ArrayDownException()
	{
		int value = 0;
		int minValue = 15;
		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = value.ArrayDown(minValue));
	}

	[TestMethod]
	[Description("Should end at the given minimum instead of padding the array with zeros.")]
	public void ArrayDownShouldNotPadWithLeadingZeros()
	{
		int value = 10;
		int minValue = 5;

		int[] array = value.ArrayDown(minValue);

		Assert.HasCount(6, array);
		Assert.AreEqual(10, array[0]);
		Assert.AreEqual(5, array[5]);
	}

	[TestMethod]
	[Description("Should support a negative minimum value.")]
	public void ArrayDownShouldSupportNegativeValues()
	{
		int value = 2;
		int minValue = -2;

		int[] array = value.ArrayDown(minValue);

		int[] expected = { 2, 1, 0, -1, -2 };
		CollectionAssert.AreEqual(expected, array);
	}

	[TestMethod]
	[Description("Should return the values in descending order.")]
	public void ArrayDownShouldBeDescending()
	{
		int[] array = 10.ArrayDown(5);

		int[] expected = { 10, 9, 8, 7, 6, 5 };
		CollectionAssert.AreEqual(expected, array);
	}
}
