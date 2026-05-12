using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp
{
    internal class TodoService
    {
        private readonly ToDoRepository _repository = new();
        public List<Todo> GetAll() => _repository.GetAll();
        public Todo AddTodo(string title) => _repository.AddTodo(title);
        public bool UpdateTodo(int id, string newTitle) => _repository.UpdateTodo(id, newTitle);
        public bool ToggleTodo(int id) => _repository.ToggleTodo(id);
        public bool DeleteTodo(int id) => _repository.DeleteTodo(id);

    }
}