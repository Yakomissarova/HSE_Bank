using HSE_Bank_Console.Menus;

namespace HSE_Bank_Console.MenuService
{
    public interface IMenuService
    {
        void Show(IMenu menu);
        void NavigateTo(IMenu menu);
        void GoBack();
        IMenu Current { get; }
    }
}