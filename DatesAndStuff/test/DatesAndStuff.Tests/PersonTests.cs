using FluentAssertions;

namespace DatesAndStuff.Tests;

public class PersonTests
{
    Person sut;

    [SetUp]
    public void Setup()
    {
        this.sut = new Person("Test Pista", 54);
    }

    public class GotMarriedTests
    {
        private Person sut;

        [SetUp]
        public void Setup()
        {
            this.sut = new Person("Test Pista", 54);
        }

        [Test]
        public void FirstMarriage_ShouldChangeName()
        {
            string newName = "Test-Eleso Pista";
            var beforeChanges = Person.Clone(sut);

            sut.GotMarried(newName);

            sut.Name.Should().Be(newName);
            sut.Should().BeEquivalentTo(beforeChanges, o => o.Excluding(p => p.Name));
        }

        [Test]
        public void SecondMarriage_ShouldFail()
        {
            sut.GotMarried("Test-Eleso Pista");

            var task = Task.Run(() => sut.GotMarried("Another Name"));
            try { task.Wait(); } catch { }

            Assert.IsTrue(task.IsFaulted);
        }
    }
    
    public class IncreaseSalaryTests
    {
        private Person sut;

        [SetUp]
        public void Setup()
        {
            this.sut = new Person("Test Pista", 54);
        }

        [Test]
        public void PositiveIncrease_ShouldIncrease()
        {
            throw new NotImplementedException();
        }

        [Test]
        public void ZeroPercentIncrease_ShouldNotChange()
        {
            throw new NotImplementedException();
        }

        [Test]
        public void NegativeIncrease_ShouldDecrease()
        {
            throw new NotImplementedException();
        }

        [Test]
        public void SmallerThanMinusTenPercent_ShouldFail()
        {
            throw new NotImplementedException();
        }
    }
}