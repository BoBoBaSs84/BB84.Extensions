// Copyright: 2023 Robert Peter Meyer
// License: MIT
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
namespace BB84.Extensions.Tests;

public sealed partial class ByteExtensionsTests
{
	[TestMethod]
	public void DecompressRoundTripTest()
	{
		byte[] data = new byte[1000];

		byte[] result = data.Compress().Decompress();

		CollectionAssert.AreEqual(data, result);
	}

	[TestMethod]
	public void DecompressAtMaxLengthTest()
	{
		byte[] data = new byte[1000];

		byte[] result = data.Compress().Decompress(1000);

		Assert.HasCount(1000, result);
	}

	[TestMethod]
	public void DecompressExceedsMaxLengthTest()
	{
		byte[] compressed = new byte[1001].Compress();

		Assert.ThrowsExactly<InvalidDataException>(() => compressed.Decompress(1000));
	}

	[TestMethod]
	public void DecompressNegativeMaxLengthTest()
	{
		byte[] compressed = new byte[1].Compress();

		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => compressed.Decompress(-1));
	}
}
