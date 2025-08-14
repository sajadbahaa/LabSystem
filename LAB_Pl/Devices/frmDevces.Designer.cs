namespace LAB_Pl.Devices
{
    partial class frmDevces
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
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions1 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject4 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions2 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject5 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject6 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject7 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject8 = new DevExpress.Utils.SerializableAppearanceObject();
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            btnAddDevice = new DevExpress.XtraEditors.SimpleButton();
            gcDevices = new DevExpress.XtraGrid.GridControl();
            gvDevices = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            repoEditbtn = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            repoDeletebtn = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gcDevices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvDevices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoEditbtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoDeletebtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(btnAddDevice);
            layoutControl1.Controls.Add(gcDevices);
            layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl1.Location = new System.Drawing.Point(0, 0);
            layoutControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new System.Drawing.Size(1169, 587);
            layoutControl1.TabIndex = 0;
            layoutControl1.Text = "layoutControl1";
            // 
            // btnAddDevice
            // 
            btnAddDevice.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            btnAddDevice.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            btnAddDevice.ImageOptions.SvgImage = Properties.Resources.add_svgrepo_com;
            btnAddDevice.ImageOptions.SvgImageSize = new System.Drawing.Size(30, 30);
            btnAddDevice.Location = new System.Drawing.Point(1120, 12);
            btnAddDevice.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            btnAddDevice.Name = "btnAddDevice";
            btnAddDevice.Size = new System.Drawing.Size(37, 33);
            btnAddDevice.StyleController = layoutControl1;
            btnAddDevice.TabIndex = 0;
            btnAddDevice.Text = "simpleButton1";
            btnAddDevice.Click += btnAddDevice_Click;
            // 
            // gcDevices
            // 
            gcDevices.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            gcDevices.Location = new System.Drawing.Point(12, 49);
            gcDevices.MainView = gvDevices;
            gcDevices.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            gcDevices.Name = "gcDevices";
            gcDevices.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoEditbtn, repoDeletebtn });
            gcDevices.Size = new System.Drawing.Size(1145, 526);
            gcDevices.TabIndex = 2;
            gcDevices.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvDevices });
            // 
            // gvDevices
            // 
            gvDevices.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.ColumnFilterButton.Options.UseFont = true;
            gvDevices.Appearance.ColumnFilterButton.Options.UseTextOptions = true;
            gvDevices.Appearance.ColumnFilterButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.ColumnFilterButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            gvDevices.Appearance.ColumnFilterButtonActive.Options.UseTextOptions = true;
            gvDevices.Appearance.ColumnFilterButtonActive.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.ColumnFilterButtonActive.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.CustomizationFormHint.Options.UseFont = true;
            gvDevices.Appearance.CustomizationFormHint.Options.UseTextOptions = true;
            gvDevices.Appearance.CustomizationFormHint.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.CustomizationFormHint.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.DetailTip.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.DetailTip.Options.UseFont = true;
            gvDevices.Appearance.DetailTip.Options.UseTextOptions = true;
            gvDevices.Appearance.DetailTip.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.DetailTip.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.Empty.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.Empty.Options.UseFont = true;
            gvDevices.Appearance.Empty.Options.UseTextOptions = true;
            gvDevices.Appearance.Empty.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.Empty.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.EvenRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.EvenRow.Options.UseFont = true;
            gvDevices.Appearance.EvenRow.Options.UseTextOptions = true;
            gvDevices.Appearance.EvenRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.EvenRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.FilterCloseButton.Options.UseFont = true;
            gvDevices.Appearance.FilterCloseButton.Options.UseTextOptions = true;
            gvDevices.Appearance.FilterCloseButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.FilterCloseButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.FilterPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.FilterPanel.Options.UseFont = true;
            gvDevices.Appearance.FilterPanel.Options.UseTextOptions = true;
            gvDevices.Appearance.FilterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.FilterPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.FixedLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.FixedLine.Options.UseFont = true;
            gvDevices.Appearance.FixedLine.Options.UseTextOptions = true;
            gvDevices.Appearance.FixedLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.FixedLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.FocusedCell.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.FocusedCell.Options.UseFont = true;
            gvDevices.Appearance.FocusedCell.Options.UseTextOptions = true;
            gvDevices.Appearance.FocusedCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.FocusedCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.FocusedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.FocusedRow.Options.UseFont = true;
            gvDevices.Appearance.FocusedRow.Options.UseTextOptions = true;
            gvDevices.Appearance.FocusedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.FocusedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.FooterPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.FooterPanel.Options.UseFont = true;
            gvDevices.Appearance.FooterPanel.Options.UseTextOptions = true;
            gvDevices.Appearance.FooterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.FooterPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.GroupButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.GroupButton.Options.UseFont = true;
            gvDevices.Appearance.GroupButton.Options.UseTextOptions = true;
            gvDevices.Appearance.GroupButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.GroupButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.GroupFooter.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.GroupFooter.Options.UseFont = true;
            gvDevices.Appearance.GroupFooter.Options.UseTextOptions = true;
            gvDevices.Appearance.GroupFooter.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.GroupFooter.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.GroupPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.GroupPanel.Options.UseFont = true;
            gvDevices.Appearance.GroupPanel.Options.UseTextOptions = true;
            gvDevices.Appearance.GroupPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.GroupPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.GroupRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.GroupRow.Options.UseFont = true;
            gvDevices.Appearance.GroupRow.Options.UseTextOptions = true;
            gvDevices.Appearance.GroupRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.GroupRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.HeaderPanel.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.HeaderPanel.Options.UseFont = true;
            gvDevices.Appearance.HeaderPanel.Options.UseTextOptions = true;
            gvDevices.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.HeaderPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.HideSelectionRow.Options.UseFont = true;
            gvDevices.Appearance.HideSelectionRow.Options.UseTextOptions = true;
            gvDevices.Appearance.HideSelectionRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.HideSelectionRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.HorzLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.HorzLine.Options.UseFont = true;
            gvDevices.Appearance.HorzLine.Options.UseTextOptions = true;
            gvDevices.Appearance.HorzLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.HorzLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.HotTrackedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.HotTrackedRow.Options.UseFont = true;
            gvDevices.Appearance.HotTrackedRow.Options.UseTextOptions = true;
            gvDevices.Appearance.HotTrackedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.HotTrackedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.NoSearchResults.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.NoSearchResults.Options.UseFont = true;
            gvDevices.Appearance.NoSearchResults.Options.UseTextOptions = true;
            gvDevices.Appearance.NoSearchResults.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.NoSearchResults.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.OddRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.OddRow.Options.UseFont = true;
            gvDevices.Appearance.OddRow.Options.UseTextOptions = true;
            gvDevices.Appearance.OddRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.OddRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.Preview.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.Preview.Options.UseFont = true;
            gvDevices.Appearance.Preview.Options.UseTextOptions = true;
            gvDevices.Appearance.Preview.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.Preview.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.Row.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.Row.Options.UseFont = true;
            gvDevices.Appearance.Row.Options.UseTextOptions = true;
            gvDevices.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.Row.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.RowSeparator.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.RowSeparator.Options.UseFont = true;
            gvDevices.Appearance.RowSeparator.Options.UseTextOptions = true;
            gvDevices.Appearance.RowSeparator.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.RowSeparator.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.SelectedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.SelectedRow.Options.UseFont = true;
            gvDevices.Appearance.SelectedRow.Options.UseTextOptions = true;
            gvDevices.Appearance.SelectedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.SelectedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.TopNewRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.TopNewRow.Options.UseFont = true;
            gvDevices.Appearance.TopNewRow.Options.UseTextOptions = true;
            gvDevices.Appearance.TopNewRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.TopNewRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.VertLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.VertLine.Options.UseFont = true;
            gvDevices.Appearance.VertLine.Options.UseTextOptions = true;
            gvDevices.Appearance.VertLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.VertLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Appearance.ViewCaption.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvDevices.Appearance.ViewCaption.Options.UseFont = true;
            gvDevices.Appearance.ViewCaption.Options.UseTextOptions = true;
            gvDevices.Appearance.ViewCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvDevices.Appearance.ViewCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvDevices.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gridColumn1, gridColumn2, gridColumn3 });
            gvDevices.DetailHeight = 284;
            gvDevices.GridControl = gcDevices;
            gvDevices.Name = "gvDevices";
            gvDevices.OptionsEditForm.PopupEditFormWidth = 686;
            gvDevices.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "اسم الجهاز";
            gridColumn1.FieldName = "deviceName";
            gridColumn1.MinWidth = 21;
            gridColumn1.Name = "gridColumn1";
            gridColumn1.OptionsColumn.AllowEdit = false;
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 0;
            gridColumn1.Width = 81;
            // 
            // gridColumn2
            // 
            gridColumn2.Caption = "تعديل";
            gridColumn2.ColumnEdit = repoEditbtn;
            gridColumn2.MaxWidth = 69;
            gridColumn2.MinWidth = 69;
            gridColumn2.Name = "gridColumn2";
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;
            gridColumn2.Width = 69;
            // 
            // repoEditbtn
            // 
            repoEditbtn.AutoHeight = false;
            editorButtonImageOptions1.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            editorButtonImageOptions1.SvgImage = Properties.Resources.edit_1479_svgrepo_com;
            editorButtonImageOptions1.SvgImageSize = new System.Drawing.Size(20, 20);
            repoEditbtn.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, editorButtonImageOptions1, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, serializableAppearanceObject2, serializableAppearanceObject3, serializableAppearanceObject4, "", null, null, DevExpress.Utils.ToolTipAnchor.Default) });
            repoEditbtn.Name = "repoEditbtn";
            repoEditbtn.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            repoEditbtn.Click += repoEditbtn_Click;
            // 
            // gridColumn3
            // 
            gridColumn3.Caption = "حذف";
            gridColumn3.ColumnEdit = repoDeletebtn;
            gridColumn3.MaxWidth = 69;
            gridColumn3.MinWidth = 69;
            gridColumn3.Name = "gridColumn3";
            gridColumn3.Visible = true;
            gridColumn3.VisibleIndex = 2;
            gridColumn3.Width = 69;
            // 
            // repoDeletebtn
            // 
            repoDeletebtn.AutoHeight = false;
            editorButtonImageOptions2.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            editorButtonImageOptions2.SvgImage = Properties.Resources.delete_svgrepo_com;
            editorButtonImageOptions2.SvgImageSize = new System.Drawing.Size(20, 20);
            repoDeletebtn.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, editorButtonImageOptions2, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject5, serializableAppearanceObject6, serializableAppearanceObject7, serializableAppearanceObject8, "", null, null, DevExpress.Utils.ToolTipAnchor.Default) });
            repoDeletebtn.Name = "repoDeletebtn";
            repoDeletebtn.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            repoDeletebtn.Click += repoDeletebtn_Click;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem2, emptySpaceItem1 });
            Root.Name = "Root";
            Root.Size = new System.Drawing.Size(1169, 587);
            Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = gcDevices;
            layoutControlItem1.Location = new System.Drawing.Point(0, 37);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new System.Drawing.Size(1149, 530);
            layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = btnAddDevice;
            layoutControlItem2.Location = new System.Drawing.Point(1108, 0);
            layoutControlItem2.MaxSize = new System.Drawing.Size(41, 37);
            layoutControlItem2.MinSize = new System.Drawing.Size(41, 37);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new System.Drawing.Size(41, 37);
            layoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem2.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.Location = new System.Drawing.Point(0, 0);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new System.Drawing.Size(1108, 37);
            // 
            // frmDevces
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1169, 587);
            Controls.Add(layoutControl1);
            Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            Name = "frmDevces";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "الاجهزة";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Load += frmDevces_Load;
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gcDevices).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvDevices).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoEditbtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoDeletebtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraGrid.GridControl gcDevices;
        private DevExpress.XtraGrid.Views.Grid.GridView gvDevices;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraEditors.SimpleButton btnAddDevice;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoEditbtn;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoDeletebtn;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}