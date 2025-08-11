using LAB.ApiClient;
using System.Threading.Tasks;

namespace LAB_Pl.Categories;

public partial class frmCategories : DevExpress.XtraEditors.XtraForm
{
    public frmCategories()
    {
        InitializeComponent();
    }
    private async Task _LoadData()
    {
        var data = await clsCategory.GetAllAsync();
        if (!data.IsSuccess)
        {
            System.Windows.MessageBox.Show(data.Error?.Message ?? "حدث خطأ أثناء تحميل البيانات");
            return;
        }

        gridColumn1.FieldName = "categoryName";
        gc.DataSource = data.Value;

    }

    private void frmCategories_LoadAsync(object sender, System.EventArgs e) => _ = _LoadData();

    private void btnAddCategory_Click(object sender, System.EventArgs e)
    {
        frmAddEditCategory frm = new();
        frm.ShowDialog();

        _ = _LoadData();
    }
}