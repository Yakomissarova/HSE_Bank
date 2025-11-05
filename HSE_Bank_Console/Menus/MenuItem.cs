using System;

namespace HSE_Bank_Console.Menus
{
    public class MenuItem
    {
        public string Text { get; }
        public Action Action { get; }
        public bool IsEnabled { get; }

        public MenuItem(string text, Action action, bool isEnabled = true)
        {
            Text = text;
            Action = action;
            IsEnabled = isEnabled;
        }
    }
}