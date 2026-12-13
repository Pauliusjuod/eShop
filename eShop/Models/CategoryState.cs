namespace eShop.Models
{
    public class CategoryState
    {
        public string SelectedCategory { get; private set; } = "";

        public event Action? OnChange;

        public void Select(string category)
        {
            SelectedCategory = category;
            OnChange?.Invoke();
        }
    }
}