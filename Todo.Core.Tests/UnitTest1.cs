using static Todo.Core.TodoItem;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add(" task ");
            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
        }

        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");
            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }

        [Fact]
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");
            var found = list.Find("buy").ToList();
            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void SaveAndLoad_Works()
        {
            var list = new TodoList();
            list.Add("Test task");
            string path = "test.json";

            list.Save(path);
            Assert.True(File.Exists(path));

            var newList = new TodoList();
            newList.Load(path);
            Assert.Equal(1, newList.Count);
            Assert.Equal("Test task", newList.Items.First().Title);

            File.Delete(path);
        }
    }
}