
using LAB.ApiClient;
using LAB.ApiClient.Data;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB_Pl.Categories;

public partial class frmCategories : DevExpress.XtraEditors.XtraForm
{
    private BindingList<CategoriesDto> _categories;
    private BindingSource _bs;

    public frmCategories()
    {
        InitializeComponent();
    }
    private async Task _LoadData()
    {
        var res = await clsCategory.GetAllAsync();
        if (!res.IsSuccess)
        {
            MessageBox.Show($"حدث خطأ أثناء تحميل البيانات: {res.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _categories = new BindingList<CategoriesDto>([.. res.Value]);
        _bs = new BindingSource { DataSource = _categories };

        gc.DataSource = _bs;
    }

    private void frmCategories_LoadAsync(object sender, System.EventArgs e) => _ = _LoadData();

    private void btnAddCategory_Click(object sender, System.EventArgs e)
    {
        frmAddEditCategory frm = new();
        frm.ShowDialog();

        _categories.Add(frm.SavedItem);
    }

    private async void repoDeletebtn_Click(object sender, System.EventArgs e)
    {
        var view = gv;
        if (view == null) return;

        int rowHandle = view.FocusedRowHandle;
        if (rowHandle < 0) return;

        CategoriesDto item = view.GetRow(rowHandle) as CategoriesDto;
        if (item is null) return;

        var confirm = MessageBox.Show(
            $"هل تريد حذف '{item.categoryName}'؟",
            "تأكيد الحذف",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
             var res =  await clsCategory.DeleteAsync(item.categoryID);

            //if (!res.IsSuccess)
            //{
            //    string extra = "";
            //    if (res.Error?.StatusCode != null) extra += $" (HTTP {res.Error.StatusCode})";

            //    MessageBox.Show($"فشل الحذف: {res.Error?.Message}{extra}", "خطأ",
            //        MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}
            if (!res.IsSuccess)
            {
                var msg = res.Message ?? res.Error ?? "فشل الحذف.";
                MessageBox.Show(msg, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var ok = res.Message ?? res.Value ?? "تم الحذف بنجاح.";
            MessageBox.Show(ok, "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _categories.Remove(item);
        }
        catch (TaskCanceledException)
        {
            MessageBox.Show("انتهت مهلة الطلب.", "Timeout", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("فشل الحذف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void repoEditbtn_Click(object sender, System.EventArgs e)
    {
        var view = gv;
        int rowHandle = view.FocusedRowHandle;
        if (rowHandle < 0) return;

        var item = view.GetRow(rowHandle) as CategoriesDto;
        if (item is null) return;

        using var f = new frmAddEditCategory(item);
        if (f.ShowDialog(this) == DialogResult.OK && f.SavedItem is not null)
        {
            int idx = _categories.IndexOf(item);
            if (idx >= 0) _categories[idx] = f.SavedItem;
        }
    }
}