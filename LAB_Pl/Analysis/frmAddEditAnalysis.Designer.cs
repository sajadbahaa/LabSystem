namespace LAB_Pl.Analysis
{
    partial class frmAddEditAnalysis
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            spDuration = new DevExpress.XtraEditors.SpinEdit();
            spPrice = new DevExpress.XtraEditors.SpinEdit();
            luCategories = new DevExpress.XtraEditors.LookUpEdit();
            txtRange = new System.Windows.Forms.TextBox();
            txtUnit = new System.Windows.Forms.TextBox();
            txtAnalysisName = new System.Windows.Forms.TextBox();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spDuration.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spPrice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)luCategories.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(btnSave);
            layoutControl1.Controls.Add(spDuration);
            layoutControl1.Controls.Add(spPrice);
            layoutControl1.Controls.Add(luCategories);
            layoutControl1.Controls.Add(txtRange);
            layoutControl1.Controls.Add(txtUnit);
            layoutControl1.Controls.Add(txtAnalysisName);
            layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl1.Location = new System.Drawing.Point(0, 0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new System.Drawing.Size(522, 367);
            layoutControl1.TabIndex = 0;
            layoutControl1.Text = "layoutControl1";
            // 
            // btnSave
            // 
            btnSave.Appearance.Font = new System.Drawing.Font("Cairo", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnSave.Appearance.Options.UseFont = true;
            btnSave.Location = new System.Drawing.Point(17, 299);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(157, 51);
            btnSave.StyleController = layoutControl1;
            btnSave.TabIndex = 7;
            btnSave.Text = "حفظ";
            // 
            // spDuration
            // 
            spDuration.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spDuration.Location = new System.Drawing.Point(17, 251);
            spDuration.Name = "spDuration";
            spDuration.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            spDuration.Properties.Appearance.Options.UseFont = true;
            spDuration.Properties.Appearance.Options.UseTextOptions = true;
            spDuration.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            spDuration.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            spDuration.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spDuration.Properties.DisplayFormat.FormatString = "n0";
            spDuration.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            spDuration.Properties.EditFormat.FormatString = "n0";
            spDuration.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            spDuration.Properties.MaskSettings.Set("mask", "n0");
            spDuration.Properties.UseMaskAsDisplayFormat = true;
            spDuration.Size = new System.Drawing.Size(357, 34);
            spDuration.StyleController = layoutControl1;
            spDuration.TabIndex = 6;
            // 
            // spPrice
            // 
            spPrice.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spPrice.Location = new System.Drawing.Point(17, 157);
            spPrice.Name = "spPrice";
            spPrice.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            spPrice.Properties.Appearance.Options.UseFont = true;
            spPrice.Properties.Appearance.Options.UseTextOptions = true;
            spPrice.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            spPrice.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            spPrice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spPrice.Properties.DisplayFormat.FormatString = "n0";
            spPrice.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            spPrice.Properties.EditFormat.FormatString = "n0";
            spPrice.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            spPrice.Properties.MaskSettings.Set("mask", "n0");
            spPrice.Properties.UseMaskAsDisplayFormat = true;
            spPrice.Size = new System.Drawing.Size(357, 34);
            spPrice.StyleController = layoutControl1;
            spPrice.TabIndex = 4;
            // 
            // luCategories
            // 
            luCategories.Location = new System.Drawing.Point(17, 63);
            luCategories.Name = "luCategories";
            luCategories.Properties.Appearance.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            luCategories.Properties.Appearance.Options.UseFont = true;
            luCategories.Properties.Appearance.Options.UseTextOptions = true;
            luCategories.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            luCategories.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            luCategories.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            luCategories.Properties.DropDownRows = 10;
            luCategories.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            luCategories.Size = new System.Drawing.Size(357, 34);
            luCategories.StyleController = layoutControl1;
            luCategories.TabIndex = 2;
            // 
            // txtRange
            // 
            txtRange.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            txtRange.Location = new System.Drawing.Point(17, 205);
            txtRange.Name = "txtRange";
            txtRange.Size = new System.Drawing.Size(357, 32);
            txtRange.TabIndex = 5;
            // 
            // txtUnit
            // 
            txtUnit.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            txtUnit.Location = new System.Drawing.Point(17, 111);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new System.Drawing.Size(357, 32);
            txtUnit.TabIndex = 3;
            // 
            // txtAnalysisName
            // 
            txtAnalysisName.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            txtAnalysisName.Location = new System.Drawing.Point(17, 17);
            txtAnalysisName.Name = "txtAnalysisName";
            txtAnalysisName.Size = new System.Drawing.Size(357, 32);
            txtAnalysisName.TabIndex = 0;
            // 
            // Root
            // 
            Root.AppearanceItemCaption.Font = new System.Drawing.Font("Cairo", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Root.AppearanceItemCaption.ForeColor = System.Drawing.Color.DimGray;
            Root.AppearanceItemCaption.Options.UseFont = true;
            Root.AppearanceItemCaption.Options.UseForeColor = true;
            Root.AppearanceItemCaption.Options.UseTextOptions = true;
            Root.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { emptySpaceItem1, layoutControlItem1, layoutControlItem3, layoutControlItem5, layoutControlItem7, layoutControlItem4, layoutControlItem6, layoutControlItem2 });
            Root.Name = "Root";
            Root.Size = new System.Drawing.Size(522, 367);
            Root.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.Location = new System.Drawing.Point(171, 282);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new System.Drawing.Size(331, 65);
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = txtAnalysisName;
            layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new System.Drawing.Size(502, 46);
            layoutControlItem1.Spacing = new DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5);
            layoutControlItem1.Text = "اسم التحليل";
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.Control = txtUnit;
            layoutControlItem3.Location = new System.Drawing.Point(0, 94);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Size = new System.Drawing.Size(502, 46);
            layoutControlItem3.Spacing = new DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5);
            layoutControlItem3.Text = "الوحدة";
            // 
            // layoutControlItem5
            // 
            layoutControlItem5.Control = txtRange;
            layoutControlItem5.Location = new System.Drawing.Point(0, 188);
            layoutControlItem5.Name = "layoutControlItem5";
            layoutControlItem5.Size = new System.Drawing.Size(502, 46);
            layoutControlItem5.Spacing = new DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5);
            layoutControlItem5.Text = "النسبة الطبيعية";
            // 
            // layoutControlItem7
            // 
            layoutControlItem7.Control = luCategories;
            layoutControlItem7.Location = new System.Drawing.Point(0, 46);
            layoutControlItem7.Name = "layoutControlItem7";
            layoutControlItem7.Size = new System.Drawing.Size(502, 48);
            layoutControlItem7.Spacing = new DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5);
            layoutControlItem7.Text = "التصنيف";
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.Control = spPrice;
            layoutControlItem4.Location = new System.Drawing.Point(0, 140);
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.Size = new System.Drawing.Size(502, 48);
            layoutControlItem4.Spacing = new DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5);
            layoutControlItem4.Text = "السعر";
            // 
            // layoutControlItem6
            // 
            layoutControlItem6.Control = spDuration;
            layoutControlItem6.Location = new System.Drawing.Point(0, 234);
            layoutControlItem6.Name = "layoutControlItem6";
            layoutControlItem6.Size = new System.Drawing.Size(502, 48);
            layoutControlItem6.Spacing = new DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5);
            layoutControlItem6.Text = "المدة";
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = btnSave;
            layoutControlItem2.Location = new System.Drawing.Point(0, 282);
            layoutControlItem2.MinSize = new System.Drawing.Size(101, 41);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new System.Drawing.Size(171, 65);
            layoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem2.Spacing = new DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5);
            layoutControlItem2.TextVisible = false;
            // 
            // frmAddEditAnalysis
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(522, 367);
            Controls.Add(layoutControl1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddEditAnalysis";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "اضافة او تعديل تحليل";
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)spDuration.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spPrice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)luCategories.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem7).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem6).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private System.Windows.Forms.TextBox txtAnalysisName;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private System.Windows.Forms.TextBox txtRange;
        private System.Windows.Forms.TextBox txtUnit;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraEditors.LookUpEdit luCategories;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
        private DevExpress.XtraEditors.SpinEdit spPrice;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraEditors.SpinEdit spDuration;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
    }
}