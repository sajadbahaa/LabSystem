using LAB.ApiClient;
using LAB.ApiClient.Data;

using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB_Pl.Devices;

public partial class frmDevces : DevExpress.XtraEditors.XtraForm
{
    private BindingList<DevicesDto> _devices;
    private BindingSource _bs;
    public frmDevces()
    {
        InitializeComponent();
    }

    private void btnAddDevice_Click(object sender, EventArgs e)
    {
        frmAddEditDevice frm = new();
        frm.ShowDialog();
        _ = _LoadData();
    }
    private async Task _LoadData()
    {
        var devices = await clsDevices.GetAllAsync();
        if (!devices.IsSuccess)
        {
            MessageBox.Show($"حدث خطأ أثناء تحميل البيانات{devices.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _devices = new BindingList<DevicesDto>([.. devices.Value]);
        _bs = new BindingSource { DataSource = _devices };

        gcDevices.DataSource = _bs;
    }
    private async void frmDevces_Load(object sender, EventArgs e)
    {
        await _LoadData();
    }

    private async void repoDeletebtn_Click(object sender, EventArgs e)
    {
        var v = gvDevices;
        if (v == null) return;

        int rowHandle = v.FocusedRowHandle;
        if (rowHandle < 0) return;

        if (v.GetRow(rowHandle) is not DevicesDto item) return;

        var confirm = MessageBox.Show(
            $"هل تريد حذف '{item.deviceName}'؟",
            "تأكيد الحذف",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        var res = await clsDevices.DeleteAsync(item.deviceID);

        if (!res.IsSuccess)
        {
            var msg = res.Message ?? res.Error ?? "فشل حذف الجهاز.";
            MessageBox.Show(msg, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var ok = res.Message ?? res.Value ?? "تم الحذف بنجاح.";
        MessageBox.Show(ok, "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);

        _devices.Remove(item);
        v.RefreshData(); // DevExpress
    }

    private void repoEditbtn_Click(object sender, EventArgs e)
    {
        var v = gvDevices;
        if (v == null) return;

        int rowHandle = v.FocusedRowHandle;
        if (rowHandle < 0) return;

        DevicesDto item = v.GetRow(rowHandle) as DevicesDto;
        if (item is null) return;

        using var f = new frmAddEditDevice(item);
        if (f.ShowDialog(this) == DialogResult.OK && f.SavedItem is not null)
        {
            int idx = _devices.IndexOf(item);

            if (idx >= 0) _devices[idx] = f.SavedItem;
        }
    }
}