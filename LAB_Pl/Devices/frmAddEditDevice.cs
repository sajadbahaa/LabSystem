using LAB.ApiClient;
using LAB.ApiClient.Data;
using System;
using System.Windows.Forms;

namespace LAB_Pl.Devices
{
    public partial class frmAddEditDevice : DevExpress.XtraEditors.XtraForm
    {
        private readonly DevicesDto _item;
        public DevicesDto SavedItem { get; private set; }
        public frmAddEditDevice()
        {
            InitializeComponent();

        }
        public frmAddEditDevice(DevicesDto dto)
        {
            InitializeComponent();
            _item = dto;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var name = txtDeviceName.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("يرجى إدخال اسم التصنيف.");
                txtDeviceName.Focus();
                return;
            }

            if (_item is not null)
            {
                var dtoToUpdate = _item with { deviceName = name };

                var res = await clsDevices.UpdateAsync(dtoToUpdate);
                if (!res.IsSuccess)
                {
                    MessageBox.Show(res.Message ?? "فشل التعديل");
                    return;
                }

                SavedItem = dtoToUpdate;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                var res = await clsDevices.AddAsync(new DevicesDto(0, name));
                if (!res.IsSuccess)
                {
                    MessageBox.Show(res.Message ?? "فشل الحفظ");
                    return;
                }

                short newId = res.Value ?? 0;
                SavedItem = new DevicesDto(newId, name);
                MessageBox.Show(res.Message ?? "تم الحفظ");

                DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void frmAddEditDevice_Load(object sender, EventArgs e)
        {
            if (_item is not null)
            {
                Text = "تعديل الجهاز";
                txtDeviceName.Text = _item.deviceName;
            }
            else
            {
                Text = "إضافة جهاز";
            }
        }
    }
}