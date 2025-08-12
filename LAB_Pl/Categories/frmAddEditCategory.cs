using LAB.ApiClient;
using LAB.ApiClient.Data;
using System;
using System.Windows;

namespace LAB_Pl.Categories;

public partial class frmAddEditCategory : DevExpress.XtraEditors.XtraForm
{
    private readonly CategoriesDto _item;
    public CategoriesDto SavedItem { get; private set; }

    public frmAddEditCategory(CategoriesDto item) { InitializeComponent(); _item = item; }

    public frmAddEditCategory() { InitializeComponent(); }

    private void frmAddEditCategory_Load(object sender, EventArgs e)
    {
        if (_item is not null)
        {
            Text = "تعديل تصنيف";
            textEdit1.Text = _item.categoryName;
        }
        else
        {
            Text = "إضافة تصنيف";
        }
    }

    private async void btnSave_Click(object sender, EventArgs e)
    {
        var name = textEdit1.Text?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("يرجى إدخال اسم التصنيف.");
            textEdit1.Focus();
            return;
        }

        if (_item is not null)
        {
            var dtoToUpdate = _item with { categoryName = name };

            var res = await clsCategory.UpdateAsync(dtoToUpdate);
            if (!res.IsSuccess)
            {
                MessageBox.Show(res.Error?.Message ?? "فشل التعديل");
                return;
            }

            SavedItem = dtoToUpdate;

            clsCategory.InvalidateCache();
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }
        else
        {
            var dto = new CategoriesDto(0, name);
            var res = await clsCategory.AddAsync(dto);
            if (!res.IsSuccess)
            {
                MessageBox.Show(res.Error!.Message);
                return;
            }

            SavedItem = new CategoriesDto(res.Value.Id ?? 0, name);

            MessageBox.Show(res.Value.Message);
            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }
    }

}