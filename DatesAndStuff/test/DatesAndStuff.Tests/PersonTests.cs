using FluentAssertions;

namespace DatesAndStuff.Tests;

public class PersonTests
{
    Person sut;

    [SetUp]
    public void Setup()
    {
        //this.sut = new Person("Test Pista", 54);
        sut = PersonFactory.CreateTestPerson();

        string newName = "Test-Eleso Pista";
        double salaryBeforeMarriage = sut.Salary;
        var beforeChanges = Person.Clone(sut);

        // Act
        sut.GotMarried(newName);

    }

    public class GotMarriedTests
    {
        private Person sut;

        [SetUp]
        public void Setup()
        {
            //this.sut = new Person("Test Pista", 54);
            sut = PersonFactory.CreateTestPerson();

            string newName = "Test-Eleso Pista";
            double salaryBeforeMarriage = sut.Salary;
            var beforeChanges = Person.Clone(sut);

            // Act
            //sut.GotMarried(newName);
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
            sut.GotMarried("Testj-Eleso Pista");

            var task = Task.Run(() => sut.GotMarried("Another Name"));
            task.Invoking(t => t.Wait())
                .Should().Throw<Exception>();
        }
    }
    
    public class IncreaseSalaryTests
    {
        private Person sut;

        [SetUp]
        public void Setup()
        {
            //this.sut = new Person("Test Pista", 54);
            sut = PersonFactory.CreateTestPerson();

            string newName = "Test-Eleso Pista";
            double salaryBeforeMarriage = sut.Salary;
            var beforeChanges = Person.Clone(sut);

            // Act
            sut.GotMarried(newName);
        }

        [Test]
        public void PositiveIncrease_ShouldIncrease()//4
        {
            var initialSalary = sut.Salary;
            sut.IncreaseSalary(10);
            sut.Salary.Should().BeGreaterThan(initialSalary);
        }

        [Test]
        public void ZeroPercentIncrease_ShouldNotChange()//4
        {
            var initialSalary = sut.Salary;
            sut.IncreaseSalary(0);
            sut.Salary.Should().Be(initialSalary);
        }

        [Test]
        public void NegativeIncrease_ShouldDecrease()
        {
            var initialSalary = sut.Salary;
            sut.IncreaseSalary(-5);
            sut.Salary.Should().BeLessThan(initialSalary);
        }

        [Test]
        public void SmallerThanMinusTenPercent_ShouldFail()
        {
            sut.Invoking(s => s.IncreaseSalary(-15))
                .Should().Throw<ArgumentException>()
                .WithMessage("Salary reduction exceeds limit");
        }
    }
}