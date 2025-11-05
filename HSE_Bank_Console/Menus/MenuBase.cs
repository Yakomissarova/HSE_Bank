
using HSE_Bank_Console.Helpers;

namespace HSE_Bank_Console.Menus
{
    public abstract class MenuBase : IMenu
    {
        protected readonly IList<MenuItem> Items = new List<MenuItem>();
        public abstract string Title { get; }

        protected void Add(string text, Action action, bool isEnabled = true)
        {
            Items.Add(new MenuItem(text, action, isEnabled));
        }

        public virtual void Show()
        {
            if (Items.Count == 0)
            {
                Console.WriteLine("Нет пунктов меню.");
                return;
            }

            int selected = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== {Title} ===\n");
                for (int i = 0; i < Items.Count; i++)
                {
                    var prefix = i == selected ? "▶ " : "  ";
                    var text = Items[i].Text;
                    if (!Items[i].IsEnabled)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine($"{prefix}{text}");
                        Console.ResetColor();
                    }
                    else
                    {
                        if (i == selected)
                        {
                            Console.BackgroundColor = ConsoleColor.DarkGray;
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"{prefix}{text}");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.WriteLine($"{prefix}{text}");
                        }
                    }
                }

                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    // move up to previous enabled
                    do
                    {
                        selected = (selected - 1 + Items.Count) % Items.Count;
                    } while (!Items[selected].IsEnabled);
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    do
                    {
                        selected = (selected + 1) % Items.Count;
                    } while (!Items[selected].IsEnabled);
                }
                else if (key == ConsoleKey.Enter)
                {
                    // invoke action
                    var item = Items[selected];
                    if (item.IsEnabled)
                    {
                        try
                        {
                            item.Action?.Invoke();
                        }
                        catch (Exception ex)
                        {
                            ConsoleHelper.WriteError($"Ошибка: {ex.Message}");
                            ConsoleHelper.Pause();
                        }
                    }
                    // after action returns, redraw menu (unless action navigated away)
                }
                else if (key == ConsoleKey.Escape)
                {
                    // attempt to go back: derived classes should wire action to GoBack
                    OnEscape();
                    break;
                }
            }
        }

        /// <summary>
        /// Called when user presses Escape. Default: return to previous menu via MenuService if available.
        /// Derived menus can override for custom behavior.
        /// </summary>
        protected virtual void OnEscape()
        {
            // If a MenuService is used, derived menus will call its GoBack in their actions.
        }
    }
}
