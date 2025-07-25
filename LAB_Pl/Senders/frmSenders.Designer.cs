namespace LAB_Pl.Senders
{
    partial class frmSenders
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
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions3 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject9 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject10 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject11 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject12 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions4 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject13 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject14 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject15 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject16 = new DevExpress.Utils.SerializableAppearanceObject();
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            gcSenders = new DevExpress.XtraGrid.GridControl();
            gvSenders = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            repoEditbtn = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            repoDeletebtn = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            btnAddSender = new DevExpress.XtraEditors.SimpleButton();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gcSenders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvSenders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoEditbtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoDeletebtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(btnAddSender);
            layoutControl1.Controls.Add(gcSenders);
            layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl1.Location = new System.Drawing.Point(0, 0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new System.Drawing.Size(1364, 722);
            layoutControl1.TabIndex = 0;
            layoutControl1.Text = "layoutControl1";
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem2, emptySpaceItem1 });
            Root.Name = "Root";
            Root.Size = new System.Drawing.Size(1364, 722);
            Root.TextVisible = false;
            // 
            // gcSenders
            // 
            gcSenders.Location = new System.Drawing.Point(12, 68);
            gcSenders.MainView = gvSenders;
            gcSenders.Name = "gcSenders";
            gcSenders.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoEditbtn, repoDeletebtn });
            gcSenders.Size = new System.Drawing.Size(1340, 642);
            gcSenders.TabIndex = 2;
            gcSenders.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvSenders });
            // 
            // gvSenders
            // 
            gvSenders.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.ColumnFilterButton.Options.UseFont = true;
            gvSenders.Appearance.ColumnFilterButton.Options.UseTextOptions = true;
            gvSenders.Appearance.ColumnFilterButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.ColumnFilterButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            gvSenders.Appearance.ColumnFilterButtonActive.Options.UseTextOptions = true;
            gvSenders.Appearance.ColumnFilterButtonActive.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.ColumnFilterButtonActive.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.CustomizationFormHint.Options.UseFont = true;
            gvSenders.Appearance.CustomizationFormHint.Options.UseTextOptions = true;
            gvSenders.Appearance.CustomizationFormHint.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.CustomizationFormHint.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.DetailTip.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.DetailTip.Options.UseFont = true;
            gvSenders.Appearance.DetailTip.Options.UseTextOptions = true;
            gvSenders.Appearance.DetailTip.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.DetailTip.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.Empty.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.Empty.Options.UseFont = true;
            gvSenders.Appearance.Empty.Options.UseTextOptions = true;
            gvSenders.Appearance.Empty.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.Empty.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.EvenRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.EvenRow.Options.UseFont = true;
            gvSenders.Appearance.EvenRow.Options.UseTextOptions = true;
            gvSenders.Appearance.EvenRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.EvenRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.FilterCloseButton.Options.UseFont = true;
            gvSenders.Appearance.FilterCloseButton.Options.UseTextOptions = true;
            gvSenders.Appearance.FilterCloseButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.FilterCloseButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.FilterPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.FilterPanel.Options.UseFont = true;
            gvSenders.Appearance.FilterPanel.Options.UseTextOptions = true;
            gvSenders.Appearance.FilterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.FilterPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.FixedLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.FixedLine.Options.UseFont = true;
            gvSenders.Appearance.FixedLine.Options.UseTextOptions = true;
            gvSenders.Appearance.FixedLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.FixedLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.FocusedCell.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.FocusedCell.Options.UseFont = true;
            gvSenders.Appearance.FocusedCell.Options.UseTextOptions = true;
            gvSenders.Appearance.FocusedCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.FocusedCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.FocusedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.FocusedRow.Options.UseFont = true;
            gvSenders.Appearance.FocusedRow.Options.UseTextOptions = true;
            gvSenders.Appearance.FocusedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.FocusedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.FooterPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.FooterPanel.Options.UseFont = true;
            gvSenders.Appearance.FooterPanel.Options.UseTextOptions = true;
            gvSenders.Appearance.FooterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.FooterPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.GroupButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.GroupButton.Options.UseFont = true;
            gvSenders.Appearance.GroupButton.Options.UseTextOptions = true;
            gvSenders.Appearance.GroupButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.GroupButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.GroupFooter.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.GroupFooter.Options.UseFont = true;
            gvSenders.Appearance.GroupFooter.Options.UseTextOptions = true;
            gvSenders.Appearance.GroupFooter.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.GroupFooter.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.GroupPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.GroupPanel.Options.UseFont = true;
            gvSenders.Appearance.GroupPanel.Options.UseTextOptions = true;
            gvSenders.Appearance.GroupPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.GroupPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.GroupRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.GroupRow.Options.UseFont = true;
            gvSenders.Appearance.GroupRow.Options.UseTextOptions = true;
            gvSenders.Appearance.GroupRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.GroupRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.HeaderPanel.Font = new System.Drawing.Font("Cairo", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.HeaderPanel.Options.UseFont = true;
            gvSenders.Appearance.HeaderPanel.Options.UseTextOptions = true;
            gvSenders.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.HeaderPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.HideSelectionRow.Options.UseFont = true;
            gvSenders.Appearance.HideSelectionRow.Options.UseTextOptions = true;
            gvSenders.Appearance.HideSelectionRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.HideSelectionRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.HorzLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.HorzLine.Options.UseFont = true;
            gvSenders.Appearance.HorzLine.Options.UseTextOptions = true;
            gvSenders.Appearance.HorzLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.HorzLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.HotTrackedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.HotTrackedRow.Options.UseFont = true;
            gvSenders.Appearance.HotTrackedRow.Options.UseTextOptions = true;
            gvSenders.Appearance.HotTrackedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.HotTrackedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.NoSearchResults.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.NoSearchResults.Options.UseFont = true;
            gvSenders.Appearance.NoSearchResults.Options.UseTextOptions = true;
            gvSenders.Appearance.NoSearchResults.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.NoSearchResults.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.OddRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.OddRow.Options.UseFont = true;
            gvSenders.Appearance.OddRow.Options.UseTextOptions = true;
            gvSenders.Appearance.OddRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.OddRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.Preview.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.Preview.Options.UseFont = true;
            gvSenders.Appearance.Preview.Options.UseTextOptions = true;
            gvSenders.Appearance.Preview.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.Preview.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.Row.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.Row.Options.UseFont = true;
            gvSenders.Appearance.Row.Options.UseTextOptions = true;
            gvSenders.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.Row.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.RowSeparator.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.RowSeparator.Options.UseFont = true;
            gvSenders.Appearance.RowSeparator.Options.UseTextOptions = true;
            gvSenders.Appearance.RowSeparator.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.RowSeparator.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.SelectedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.SelectedRow.Options.UseFont = true;
            gvSenders.Appearance.SelectedRow.Options.UseTextOptions = true;
            gvSenders.Appearance.SelectedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.SelectedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.TopNewRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.TopNewRow.Options.UseFont = true;
            gvSenders.Appearance.TopNewRow.Options.UseTextOptions = true;
            gvSenders.Appearance.TopNewRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.TopNewRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.VertLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.VertLine.Options.UseFont = true;
            gvSenders.Appearance.VertLine.Options.UseTextOptions = true;
            gvSenders.Appearance.VertLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.VertLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Appearance.ViewCaption.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvSenders.Appearance.ViewCaption.Options.UseFont = true;
            gvSenders.Appearance.ViewCaption.Options.UseTextOptions = true;
            gvSenders.Appearance.ViewCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvSenders.Appearance.ViewCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvSenders.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gridColumn4, gridColumn2, gridColumn3 });
            gvSenders.GridControl = gcSenders;
            gvSenders.Name = "gvSenders";
            gvSenders.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn4
            // 
            gridColumn4.Caption = "اسم الجهة المرسلة";
            gridColumn4.MinWidth = 25;
            gridColumn4.Name = "gridColumn4";
            gridColumn4.Visible = true;
            gridColumn4.VisibleIndex = 0;
            gridColumn4.Width = 94;
            // 
            // gridColumn2
            // 
            gridColumn2.Caption = "تعديل";
            gridColumn2.ColumnEdit = repoEditbtn;
            gridColumn2.MaxWidth = 80;
            gridColumn2.MinWidth = 80;
            gridColumn2.Name = "gridColumn2";
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;
            gridColumn2.Width = 80;
            // 
            // repoEditbtn
            // 
            repoEditbtn.AutoHeight = false;
            editorButtonImageOptions3.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            editorButtonImageOptions3.SvgImage = Properties.Resources.edit_1479_svgrepo_com;
            editorButtonImageOptions3.SvgImageSize = new System.Drawing.Size(20, 20);
            repoEditbtn.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, editorButtonImageOptions3, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject9, serializableAppearanceObject10, serializableAppearanceObject11, serializableAppearanceObject12, "", null, null, DevExpress.Utils.ToolTipAnchor.Default) });
            repoEditbtn.Name = "repoEditbtn";
            repoEditbtn.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            // 
            // gridColumn3
            // 
            gridColumn3.Caption = "حذف";
            gridColumn3.ColumnEdit = repoDeletebtn;
            gridColumn3.MaxWidth = 80;
            gridColumn3.MinWidth = 80;
            gridColumn3.Name = "gridColumn3";
            gridColumn3.Visible = true;
            gridColumn3.VisibleIndex = 2;
            gridColumn3.Width = 80;
            // 
            // repoDeletebtn
            // 
            repoDeletebtn.AutoHeight = false;
            editorButtonImageOptions4.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            editorButtonImageOptions4.SvgImage = Properties.Resources.delete_svgrepo_com;
            editorButtonImageOptions4.SvgImageSize = new System.Drawing.Size(20, 20);
            repoDeletebtn.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, editorButtonImageOptions4, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject13, serializableAppearanceObject14, serializableAppearanceObject15, serializableAppearanceObject16, "", null, null, DevExpress.Utils.ToolTipAnchor.Default) });
            repoDeletebtn.Name = "repoDeletebtn";
            repoDeletebtn.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = gcSenders;
            layoutControlItem1.Location = new System.Drawing.Point(0, 56);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new System.Drawing.Size(1344, 646);
            layoutControlItem1.TextVisible = false;
            // 
            // btnAddSender
            // 
            btnAddSender.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            btnAddSender.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            btnAddSender.ImageOptions.SvgImage = Properties.Resources.add_svgrepo_com;
            btnAddSender.ImageOptions.SvgImageSize = new System.Drawing.Size(30, 30);
            btnAddSender.Location = new System.Drawing.Point(1303, 17);
            btnAddSender.Name = "btnAddSender";
            btnAddSender.Size = new System.Drawing.Size(44, 42);
            btnAddSender.StyleController = layoutControl1;
            btnAddSender.TabIndex = 0;
            btnAddSender.Text = "simpleButton1";
            btnAddSender.Click += btnAddSender_Click;
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = btnAddSender;
            layoutControlItem2.Location = new System.Drawing.Point(1286, 0);
            layoutControlItem2.MaxSize = new System.Drawing.Size(58, 56);
            layoutControlItem2.MinSize = new System.Drawing.Size(58, 56);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new System.Drawing.Size(58, 56);
            layoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem2.Spacing = new DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5);
            layoutControlItem2.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.Location = new System.Drawing.Point(0, 0);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new System.Drawing.Size(1286, 56);
            // 
            // frmSenders
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1364, 722);
            Controls.Add(layoutControl1);
            Name = "frmSenders";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "الجهات المرسلة";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)gcSenders).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvSenders).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoEditbtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoDeletebtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraGrid.GridControl gcSenders;
        private DevExpress.XtraGrid.Views.Grid.GridView gvSenders;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoEditbtn;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoDeletebtn;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraEditors.SimpleButton btnAddSender;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}