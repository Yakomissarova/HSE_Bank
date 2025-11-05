namespace HSE_Bank_Console.Menus
{
    public interface IMenu
    {
        string Title { get; }
        void Show();
    }
}