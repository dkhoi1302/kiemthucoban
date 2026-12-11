using System;
using NUnit.Framework;
using EduReg.Core;

namespace EduReg.Tests
{
    [TestFixture]
    public class BangDiemTests
    {
        private BangDiem _bangDiem = null!;
        private const double Tolerance = 1e-4;

        [SetUp]
        public void Setup()
        {
            _bangDiem = new BangDiem();
        }

        [Test]
        public void TinhDiemTB_EmptyArrays_ReturnsZero()
        {
            double result = _bangDiem.TinhDiemTB(Array.Empty<double>(), Array.Empty<int>());
            Assert.That(result, Is.EqualTo(0.0).Within(Tolerance));
        }

        [Test]
        public void TinhDiemTB_OneElement_ReturnsWeightedScore()
        {
            double result = _bangDiem.TinhDiemTB(new[] { 8.456 }, new[] { 3 });
            Assert.That(result, Is.EqualTo(8.46).Within(Tolerance));
        }

        [Test]
        public void TinhDiemTB_TwoElements_ReturnsWeightedAverageRounded()
        {
            double result = _bangDiem.TinhDiemTB(new[] { 8.0, 7.0 }, new[] { 3, 2 });
            Assert.That(result, Is.EqualTo(7.60).Within(Tolerance));
        }

        [Test]
        public void TinhDiemTB_MultipleElements_ReturnsWeightedAverageWithTolerance()
        {
            double[] diem = { 9.0, 7.5, 8.0, 6.5 };
            int[] tinChi = { 3, 4, 2, 3 };

            double result = _bangDiem.TinhDiemTB(diem, tinChi);
            Assert.That(result, Is.EqualTo(7.71).Within(Tolerance));
        }

        [Test]
        public void TinhDiemTB_DifferentArrayLengths_ThrowsArgumentException()
        {
            double[] diem = { 8.5, 9.0, 7.0 };
            int[] tinChi = { 3, 2 };

            Assert.Throws<ArgumentException>(() => _bangDiem.TinhDiemTB(diem, tinChi));
        }
    }
}
