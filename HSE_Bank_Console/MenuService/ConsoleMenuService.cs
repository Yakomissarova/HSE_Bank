using System.Collections.Generic;
using HSE_Bank_Console.Menus;

namespace HSE_Bank_Console.MenuService
{
    public class ConsoleMenuService : IMenuService
    {
        private readonly Stack<IMenu> _stack = new();

        public IMenu Current => _stack.Count > 0 ? _stack.Peek() : null;

        public void Show(IMenu menu)
        {
            // Push and show
            _stack.Push(menu);
            menu.Show();
        }

        public void NavigateTo(IMenu menu)
        {
            _stack.Push(menu);
            Console.Clear();
            menu.Show();
        }

        public void GoBack()
        {
            if (_stack.Count > 1)
            {
                // pop current
                _stack.Pop();
                Console.Clear();
                _stack.Peek().Show();
            }
            else
            {
                // If only main menu remains, exit or just redraw
                Console.Clear();
                _stack.Peek().Show();
            }
        }
    }
}