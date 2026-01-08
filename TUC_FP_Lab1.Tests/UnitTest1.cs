using Xunit;
using TUC_FP_lab1;

namespace TUC_FP_Lab1.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void LäggTillUppgift_SkaLäggaTill_WhenTextÄrGiltig()
        {
            var todo = new TodoList();

            bool ok = todo.LäggTillUppgift("Handla mjölk");

            Assert.True(ok);
            Assert.Single(todo.Uppgifter);
            Assert.Equal("Handla mjölk", todo.Uppgifter[0]);
        }

        [Fact]
        public void LäggTillUppgift_SkaInteLäggaTill_WhenTextÄrTom()
        {
            var todo = new TodoList();

            bool ok = todo.LäggTillUppgift("   ");

            Assert.False(ok);
            Assert.Empty(todo.Uppgifter);
        }

        [Fact]
        public void TaBortUppgift_SkaTaBort_WhenIndexÄrGiltigt()
        {
            var todo = new TodoList();
            todo.LäggTillUppgift("A");
            todo.LäggTillUppgift("B");

            todo.TaBortUppgift(0);

            Assert.Single(todo.Uppgifter);
            Assert.Equal("B", todo.Uppgifter[0]);
        }

        [Fact]
        public void TaBortUppgift_SkaInteKrascha_WhenIndexÄrOgiltigt()
        {
            var todo = new TodoList();

            todo.TaBortUppgift(5);

            Assert.Empty(todo.Uppgifter);
        }
    }
}
