using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Semana_06.Aplicacion;
using Semana_06.Dominio.Entidades;

namespace Semana_06.Presentacion;

public sealed class MainForm : Form
{
    private readonly CatalogService _catalogService;
    private readonly DataGridView _categoriesGrid = CreateGrid();
    private readonly DataGridView _subcategoriesGrid = CreateGrid();
    private readonly TextBox _categoryName = new();
    private readonly TextBox _subcategoryName = new();
    private readonly ComboBox _categoryPicker = new();
    private readonly Label _status = new();
    private int? _selectedCategoryId;
    private int? _selectedSubcategoryId;
    private bool _loading;

    public MainForm(CatalogService catalogService)
    {
        _catalogService = catalogService;
        Text = "AdventureWorks | Catálogo de productos";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(920, 600);
        Size = new Size(1120, 720);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(245, 247, 250);
        BuildLayout();
        Load += async (_, _) => await ReloadAsync();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(22),
            BackColor = BackColor
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        var heading = new Label
        {
            Text = "Catálogo de productos\nAdventureWorks2025 · Administración de categorías y subcategorías",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(27, 47, 74),
            TextAlign = ContentAlignment.MiddleLeft
        };
        root.Controls.Add(heading, 0, 0);

        var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(16, 8) };
        tabs.TabPages.Add(BuildCategoriesTab());
        tabs.TabPages.Add(BuildSubcategoriesTab());
        root.Controls.Add(tabs, 0, 1);

        _status.Dock = DockStyle.Fill;
        _status.TextAlign = ContentAlignment.MiddleLeft;
        _status.ForeColor = Color.FromArgb(75, 85, 99);
        _status.Text = "Listo";
        root.Controls.Add(_status, 0, 2);
        Controls.Add(root);
    }

    private TabPage BuildCategoriesTab()
    {
        var page = new TabPage("Categorías") { BackColor = Color.White, Padding = new Padding(14) };
        var split = CreateSplitContainer();
        split.Panel1.Controls.Add(_categoriesGrid);
        split.Panel2.Controls.Add(BuildEditor(
            "Datos de categoría",
            "Nombre",
            _categoryName,
            null,
            new ActionButton("Nuevo", (_, _) => ClearCategory()),
            new ActionButton("Guardar", async (_, _) => await SaveCategoryAsync()),
            new ActionButton("Eliminar", async (_, _) => await DeleteCategoryAsync()),
            new ActionButton("Actualizar", async (_, _) => await ReloadAsync())));
        page.Controls.Add(split);

        _categoriesGrid.Columns.Add(CreateTextColumn("ProductCategoryId", "Id", 70));
        _categoriesGrid.Columns.Add(CreateTextColumn("Name", "Categoría", 220));
        _categoriesGrid.SelectionChanged += (_, _) => SelectCategory();
        return page;
    }

    private TabPage BuildSubcategoriesTab()
    {
        var page = new TabPage("Subcategorías") { BackColor = Color.White, Padding = new Padding(14) };
        var split = CreateSplitContainer();
        split.Panel1.Controls.Add(_subcategoriesGrid);
        split.Panel2.Controls.Add(BuildEditor(
            "Datos de subcategoría",
            "Nombre",
            _subcategoryName,
            _categoryPicker,
            new ActionButton("Nuevo", (_, _) => ClearSubcategory()),
            new ActionButton("Guardar", async (_, _) => await SaveSubcategoryAsync()),
            new ActionButton("Eliminar", async (_, _) => await DeleteSubcategoryAsync()),
            new ActionButton("Actualizar", async (_, _) => await ReloadAsync())));
        page.Controls.Add(split);

        _subcategoriesGrid.Columns.Add(CreateTextColumn("Id", "Id", 70));
        _subcategoriesGrid.Columns.Add(CreateTextColumn("Name", "Subcategoría", 170));
        _subcategoriesGrid.Columns.Add(CreateTextColumn("CategoryName", "Categoría", 170));
        _subcategoriesGrid.SelectionChanged += (_, _) => SelectSubcategory();
        _categoryPicker.DropDownStyle = ComboBoxStyle.DropDownList;
        _categoryPicker.DisplayMember = nameof(ProductCategory.Name);
        _categoryPicker.ValueMember = nameof(ProductCategory.ProductCategoryId);
        _categoryPicker.Dock = DockStyle.Fill;
        return page;
    }

    private static SplitContainer CreateSplitContainer() => new()
    {
        Dock = DockStyle.Fill,
        Orientation = Orientation.Vertical,
        Size = new Size(1000, 500),
        SplitterDistance = 590,
        FixedPanel = FixedPanel.Panel2,
        BackColor = Color.White
    };

    private static Control BuildEditor(string title, string fieldLabel, TextBox textBox, ComboBox? comboBox, params ActionButton[] buttons)
    {
        var editor = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18, 8, 8, 8),
            ColumnCount = 1,
            RowCount = comboBox is null ? 7 : 9,
            BackColor = Color.White
        };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        if (comboBox is not null)
        {
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        }
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        editor.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(27, 47, 74),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        editor.Controls.Add(new Label { Text = fieldLabel, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 1);
        textBox.Dock = DockStyle.Fill;
        textBox.MaxLength = 50;
        editor.Controls.Add(textBox, 0, 2);

        var row = 3;
        if (comboBox is not null)
        {
            editor.Controls.Add(new Label { Text = "Categoría padre", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, row++);
            editor.Controls.Add(comboBox, 0, row++);
        }

        foreach (var button in buttons)
        {
            button.Control.Dock = DockStyle.Fill;
            button.Control.Height = 36;
            button.Control.Margin = new Padding(0, 5, 0, 5);
            editor.Controls.Add(button.Control, 0, row++);
        }
        return editor;
    }

    private async Task ReloadAsync()
    {
        if (_loading)
            return;

        _loading = true;
        try
        {
            var categories = await _catalogService.GetCategoriesAsync();
            _categoryPicker.DataSource = categories;
            _categoriesGrid.DataSource = categories;
            _subcategoriesGrid.DataSource = await _catalogService.GetSubcategoriesAsync();
            _status.Text = $"Conectado · {categories.Count} categorías · {_subcategoriesGrid.Rows.Count} subcategorías";
            ClearCategory();
            ClearSubcategory();
        }
        catch (SqlException exception)
        {
            ShowDatabaseError(exception.Message);
        }
        catch (DbUpdateException exception)
        {
            ShowDatabaseError(exception.GetBaseException().Message);
        }
        finally
        {
            _loading = false;
        }
    }

    private void SelectCategory()
    {
        if (_loading || _categoriesGrid.CurrentRow?.DataBoundItem is not ProductCategory category)
            return;
        _selectedCategoryId = category.ProductCategoryId;
        _categoryName.Text = category.Name;
    }

    private void SelectSubcategory()
    {
        if (_loading || _subcategoriesGrid.CurrentRow?.DataBoundItem is not SubcategoryListItem subcategory)
            return;
        _selectedSubcategoryId = subcategory.Id;
        _subcategoryName.Text = subcategory.Name;
        _categoryPicker.SelectedValue = subcategory.CategoryId;
    }

    private void ClearCategory()
    {
        _selectedCategoryId = null;
        _categoryName.Clear();
        _categoriesGrid.ClearSelection();
        _categoryName.Focus();
    }

    private void ClearSubcategory()
    {
        _selectedSubcategoryId = null;
        _subcategoryName.Clear();
        _subcategoriesGrid.ClearSelection();
        if (_categoryPicker.Items.Count > 0)
            _categoryPicker.SelectedIndex = 0;
        _subcategoryName.Focus();
    }

    private async Task SaveCategoryAsync()
    {
        var name = _categoryName.Text.Trim();
        if (!ValidateName(name))
            return;

        try
        {
            if (_selectedCategoryId is int id)
                await _catalogService.UpdateCategoryAsync(id, name);
            else
                await _catalogService.AddCategoryAsync(name);
            await ReloadAsync();
        }
        catch (SqlException exception)
        {
            ShowDatabaseError(exception.Message);
        }
        catch (DbUpdateException exception)
        {
            ShowDatabaseError(exception.GetBaseException().Message);
        }
        catch (InvalidOperationException exception)
        {
            ShowDatabaseError(exception.Message);
        }
    }

    private async Task DeleteCategoryAsync()
    {
        if (_selectedCategoryId is not int id)
        {
            MessageBox.Show(this, "Selecciona una categoría para eliminar.", "Catálogo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show(this, "¿Eliminar la categoría seleccionada? No se podrá eliminar si tiene subcategorías.", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            await _catalogService.DeleteCategoryAsync(id);
            await ReloadAsync();
        }
        catch (SqlException exception)
        {
            ShowDatabaseError(exception.Message);
        }
        catch (DbUpdateException exception)
        {
            ShowDatabaseError("No se pudo eliminar: la categoría puede tener subcategorías relacionadas. " + exception.GetBaseException().Message);
        }
        catch (InvalidOperationException exception)
        {
            ShowDatabaseError(exception.Message);
        }
    }

    private async Task SaveSubcategoryAsync()
    {
        var name = _subcategoryName.Text.Trim();
        if (!ValidateName(name))
            return;
        if (_categoryPicker.SelectedValue is not int categoryId)
        {
            MessageBox.Show(this, "Selecciona la categoría padre.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (_selectedSubcategoryId is int id)
                await _catalogService.UpdateSubcategoryAsync(id, name, categoryId);
            else
                await _catalogService.AddSubcategoryAsync(name, categoryId);
            await ReloadAsync();
        }
        catch (SqlException exception)
        {
            ShowDatabaseError(exception.Message);
        }
        catch (DbUpdateException exception)
        {
            ShowDatabaseError(exception.GetBaseException().Message);
        }
        catch (InvalidOperationException exception)
        {
            ShowDatabaseError(exception.Message);
        }
    }

    private async Task DeleteSubcategoryAsync()
    {
        if (_selectedSubcategoryId is not int id)
        {
            MessageBox.Show(this, "Selecciona una subcategoría para eliminar.", "Catálogo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (MessageBox.Show(this, "¿Eliminar la subcategoría seleccionada? No se podrá eliminar si tiene productos relacionados.", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try
        {
            await _catalogService.DeleteSubcategoryAsync(id);
            await ReloadAsync();
        }
        catch (SqlException exception)
        {
            ShowDatabaseError(exception.Message);
        }
        catch (DbUpdateException exception)
        {
            ShowDatabaseError("No se pudo eliminar: la subcategoría puede tener productos relacionados. " + exception.GetBaseException().Message);
        }
        catch (InvalidOperationException exception)
        {
            ShowDatabaseError(exception.Message);
        }
    }

    private bool ValidateName(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
            return true;
        MessageBox.Show(this, "El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    private void ShowDatabaseError(string message)
    {
        _status.Text = "No se pudo completar la operación.";
        MessageBox.Show(this, message, "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoGenerateColumns = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        RowHeadersVisible = false,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowTemplate = { Height = 34 }
    };

    private static DataGridViewTextBoxColumn CreateTextColumn(string property, string title, int minimumWidth) => new()
    {
        DataPropertyName = property,
        HeaderText = title,
        MinimumWidth = minimumWidth,
        SortMode = DataGridViewColumnSortMode.Automatic
    };

    private sealed record ActionButton(string Text, EventHandler Click)
    {
        public Button Control { get; } = CreateButton(Text, Click);
    }

    private static Button CreateButton(string text, EventHandler click)
    {
        var button = new Button
        {
            Text = text,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(35, 95, 155),
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += click;
        return button;
    }
}
