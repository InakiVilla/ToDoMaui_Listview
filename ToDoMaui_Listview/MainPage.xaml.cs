using System.Collections.ObjectModel;

namespace ToDoMaui_Listview;

public partial class MainPage : ContentPage
{
    // ObservableCollection required by your instructions
    private readonly ObservableCollection<ToDoClass> _todoItems = new();

    // Track selected item for editing
    private ToDoClass? _selectedItem;

    // Simple ID generator
    private int _nextId = 1;

    public MainPage()
    {
        InitializeComponent();

        // Bind ListView to ObservableCollection
        todoLV.ItemsSource = _todoItems;
    }

    // ADD
    private async void AddToDoItem(object sender, EventArgs e)
    {
        var title = titleEntry.Text?.Trim();
        var detail = detailsEditor.Text?.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlert("Missing Title", "Please enter a title.", "OK");
            return;
        }

        // details can be empty, but keep it safe
        detail ??= "";

        _todoItems.Add(new ToDoClass
        {
            id = _nextId++,
            title = title,
            detail = detail
        });

        ClearInputs();
    }

    // When item selected: load into inputs + show edit buttons
    private void TodoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not ToDoClass item) return;

        _selectedItem = item;

        titleEntry.Text = item.title;
        detailsEditor.Text = item.detail;

        addBtn.IsVisible = false;
        editBtn.IsVisible = true;
        cancelBtn.IsVisible = true;
    }

    // optional: keep this so your XAML handler exists
    private void todoLV_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        // no extra logic needed, selection already handles it
    }

    // EDIT
    private async void EditToDoItem(object sender, EventArgs e)
    {
        if (_selectedItem == null)
        {
            await DisplayAlert("No Selection", "Please select a to-do item first.", "OK");
            return;
        }

        var newTitle = titleEntry.Text?.Trim();
        var newDetail = detailsEditor.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(newTitle))
        {
            await DisplayAlert("Missing Title", "Please enter a title.", "OK");
            return;
        }

        // Update the selected item (INotifyPropertyChanged will update UI)
        _selectedItem.title = newTitle;
        _selectedItem.detail = newDetail;

        // Exit edit mode
        ExitEditMode();
        ClearInputs();
    }

    // CANCEL EDIT
    private void CancelEdit(object sender, EventArgs e)
    {
        ExitEditMode();
        ClearInputs();
    }

    // DELETE (button inside each row)
    private async void DeleteToDoItem(object sender, EventArgs e)
    {
        if (sender is not Button btn) return;

        // ClassId contains the id from XAML: ClassId="{Binding id}"
        if (!int.TryParse(btn.ClassId, out int idToDelete)) return;

        var item = _todoItems.FirstOrDefault(x => x.id == idToDelete);
        if (item == null) return;

        bool confirm = await DisplayAlert("Delete", $"Delete \"{item.title}\"?", "Yes", "No");
        if (!confirm) return;

        // If deleting the currently selected item, exit edit mode
        if (_selectedItem?.id == item.id)
        {
            ExitEditMode();
            ClearInputs();
        }

        _todoItems.Remove(item);
    }

    private void ExitEditMode()
    {
        _selectedItem = null;
        todoLV.SelectedItem = null;

        addBtn.IsVisible = true;
        editBtn.IsVisible = false;
        cancelBtn.IsVisible = false;
    }

    private void ClearInputs()
    {
        titleEntry.Text = "";
        detailsEditor.Text = "";
        titleEntry.Focus();
    }
}