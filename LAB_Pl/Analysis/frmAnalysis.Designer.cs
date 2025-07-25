namespace LAB_Pl
{
    partial class frmAnalysis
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
            btnAddAnalysis = new DevExpress.XtraEditors.SimpleButton();
            gcAnalysis = new DevExpress.XtraGrid.GridControl();
            gvAnalysis = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            repoEditbtn = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            repoDeletebtn = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gcAnalysis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvAnalysis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoEditbtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoDeletebtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(btnAddAnalysis);
            layoutControl1.Controls.Add(gcAnalysis);
            layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl1.Location = new System.Drawing.Point(0, 0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new System.Drawing.Size(1364, 722);
            layoutControl1.TabIndex = 0;
            layoutControl1.Text = "layoutControl1";
            // 
            // btnAddAnalysis
            // 
            btnAddAnalysis.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            btnAddAnalysis.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            btnAddAnalysis.ImageOptions.SvgImage = Properties.Resources.add_svgrepo_com;
            btnAddAnalysis.ImageOptions.SvgImageSize = new System.Drawing.Size(30, 30);
            btnAddAnalysis.Location = new System.Drawing.Point(1303, 17);
            btnAddAnalysis.Name = "btnAddAnalysis";
            btnAddAnalysis.Size = new System.Drawing.Size(44, 42);
            btnAddAnalysis.StyleController = layoutControl1;
            btnAddAnalysis.TabIndex = 3;
            btnAddAnalysis.Text = "simpleButton1";
            btnAddAnalysis.Click += btnAddAnalysis_Click;
            // 
            // gcAnalysis
            // 
            gcAnalysis.Location = new System.Drawing.Point(12, 68);
            gcAnalysis.MainView = gvAnalysis;
            gcAnalysis.Name = "gcAnalysis";
            gcAnalysis.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoEditbtn, repoDeletebtn });
            gcAnalysis.Size = new System.Drawing.Size(1340, 642);
            gcAnalysis.TabIndex = 0;
            gcAnalysis.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvAnalysis });
            // 
            // gvAnalysis
            // 
            gvAnalysis.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.ColumnFilterButton.Options.UseFont = true;
            gvAnalysis.Appearance.ColumnFilterButton.Options.UseTextOptions = true;
            gvAnalysis.Appearance.ColumnFilterButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.ColumnFilterButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            gvAnalysis.Appearance.ColumnFilterButtonActive.Options.UseTextOptions = true;
            gvAnalysis.Appearance.ColumnFilterButtonActive.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.ColumnFilterButtonActive.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.CustomizationFormHint.Options.UseFont = true;
            gvAnalysis.Appearance.CustomizationFormHint.Options.UseTextOptions = true;
            gvAnalysis.Appearance.CustomizationFormHint.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.CustomizationFormHint.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.DetailTip.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.DetailTip.Options.UseFont = true;
            gvAnalysis.Appearance.DetailTip.Options.UseTextOptions = true;
            gvAnalysis.Appearance.DetailTip.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.DetailTip.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.Empty.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.Empty.Options.UseFont = true;
            gvAnalysis.Appearance.Empty.Options.UseTextOptions = true;
            gvAnalysis.Appearance.Empty.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.Empty.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.EvenRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.EvenRow.Options.UseFont = true;
            gvAnalysis.Appearance.EvenRow.Options.UseTextOptions = true;
            gvAnalysis.Appearance.EvenRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.EvenRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.FilterCloseButton.Options.UseFont = true;
            gvAnalysis.Appearance.FilterCloseButton.Options.UseTextOptions = true;
            gvAnalysis.Appearance.FilterCloseButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.FilterCloseButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.FilterPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.FilterPanel.Options.UseFont = true;
            gvAnalysis.Appearance.FilterPanel.Options.UseTextOptions = true;
            gvAnalysis.Appearance.FilterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.FilterPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.FixedLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.FixedLine.Options.UseFont = true;
            gvAnalysis.Appearance.FixedLine.Options.UseTextOptions = true;
            gvAnalysis.Appearance.FixedLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.FixedLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.FocusedCell.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.FocusedCell.Options.UseFont = true;
            gvAnalysis.Appearance.FocusedCell.Options.UseTextOptions = true;
            gvAnalysis.Appearance.FocusedCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.FocusedCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.FocusedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.FocusedRow.Options.UseFont = true;
            gvAnalysis.Appearance.FocusedRow.Options.UseTextOptions = true;
            gvAnalysis.Appearance.FocusedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.FocusedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.FooterPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.FooterPanel.Options.UseFont = true;
            gvAnalysis.Appearance.FooterPanel.Options.UseTextOptions = true;
            gvAnalysis.Appearance.FooterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.FooterPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.GroupButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.GroupButton.Options.UseFont = true;
            gvAnalysis.Appearance.GroupButton.Options.UseTextOptions = true;
            gvAnalysis.Appearance.GroupButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.GroupButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.GroupFooter.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.GroupFooter.Options.UseFont = true;
            gvAnalysis.Appearance.GroupFooter.Options.UseTextOptions = true;
            gvAnalysis.Appearance.GroupFooter.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.GroupFooter.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.GroupPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.GroupPanel.Options.UseFont = true;
            gvAnalysis.Appearance.GroupPanel.Options.UseTextOptions = true;
            gvAnalysis.Appearance.GroupPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.GroupPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.GroupRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.GroupRow.Options.UseFont = true;
            gvAnalysis.Appearance.GroupRow.Options.UseTextOptions = true;
            gvAnalysis.Appearance.GroupRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.GroupRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.HeaderPanel.Font = new System.Drawing.Font("Cairo", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.HeaderPanel.Options.UseFont = true;
            gvAnalysis.Appearance.HeaderPanel.Options.UseTextOptions = true;
            gvAnalysis.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.HeaderPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.HideSelectionRow.Options.UseFont = true;
            gvAnalysis.Appearance.HideSelectionRow.Options.UseTextOptions = true;
            gvAnalysis.Appearance.HideSelectionRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.HideSelectionRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.HorzLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.HorzLine.Options.UseFont = true;
            gvAnalysis.Appearance.HorzLine.Options.UseTextOptions = true;
            gvAnalysis.Appearance.HorzLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.HorzLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.HotTrackedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.HotTrackedRow.Options.UseFont = true;
            gvAnalysis.Appearance.HotTrackedRow.Options.UseTextOptions = true;
            gvAnalysis.Appearance.HotTrackedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.HotTrackedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.NoSearchResults.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.NoSearchResults.Options.UseFont = true;
            gvAnalysis.Appearance.NoSearchResults.Options.UseTextOptions = true;
            gvAnalysis.Appearance.NoSearchResults.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.NoSearchResults.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.OddRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.OddRow.Options.UseFont = true;
            gvAnalysis.Appearance.OddRow.Options.UseTextOptions = true;
            gvAnalysis.Appearance.OddRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.OddRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.Preview.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.Preview.Options.UseFont = true;
            gvAnalysis.Appearance.Preview.Options.UseTextOptions = true;
            gvAnalysis.Appearance.Preview.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.Preview.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.Row.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.Row.Options.UseFont = true;
            gvAnalysis.Appearance.Row.Options.UseTextOptions = true;
            gvAnalysis.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.Row.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.RowSeparator.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.RowSeparator.Options.UseFont = true;
            gvAnalysis.Appearance.RowSeparator.Options.UseTextOptions = true;
            gvAnalysis.Appearance.RowSeparator.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.RowSeparator.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.SelectedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.SelectedRow.Options.UseFont = true;
            gvAnalysis.Appearance.SelectedRow.Options.UseTextOptions = true;
            gvAnalysis.Appearance.SelectedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.SelectedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.TopNewRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.TopNewRow.Options.UseFont = true;
            gvAnalysis.Appearance.TopNewRow.Options.UseTextOptions = true;
            gvAnalysis.Appearance.TopNewRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.TopNewRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.VertLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.VertLine.Options.UseFont = true;
            gvAnalysis.Appearance.VertLine.Options.UseTextOptions = true;
            gvAnalysis.Appearance.VertLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.VertLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Appearance.ViewCaption.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAnalysis.Appearance.ViewCaption.Options.UseFont = true;
            gvAnalysis.Appearance.ViewCaption.Options.UseTextOptions = true;
            gvAnalysis.Appearance.ViewCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAnalysis.Appearance.ViewCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAnalysis.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gridColumn1, gridColumn2, gridColumn3, gridColumn4, gridColumn5, gridColumn6, gridColumn7, gridColumn8 });
            gvAnalysis.GridControl = gcAnalysis;
            gvAnalysis.Name = "gvAnalysis";
            gvAnalysis.OptionsView.ShowAutoFilterRow = true;
            gvAnalysis.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "اسم التحليل";
            gridColumn1.MinWidth = 25;
            gridColumn1.Name = "gridColumn1";
            gridColumn1.OptionsColumn.AllowEdit = false;
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 0;
            gridColumn1.Width = 375;
            // 
            // gridColumn2
            // 
            gridColumn2.Caption = "التصنيف";
            gridColumn2.MinWidth = 25;
            gridColumn2.Name = "gridColumn2";
            gridColumn2.OptionsColumn.AllowEdit = false;
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;
            gridColumn2.Width = 140;
            // 
            // gridColumn3
            // 
            gridColumn3.Caption = "الوحدة";
            gridColumn3.MinWidth = 25;
            gridColumn3.Name = "gridColumn3";
            gridColumn3.OptionsColumn.AllowEdit = false;
            gridColumn3.Visible = true;
            gridColumn3.VisibleIndex = 2;
            gridColumn3.Width = 155;
            // 
            // gridColumn4
            // 
            gridColumn4.Caption = "السعر";
            gridColumn4.MinWidth = 25;
            gridColumn4.Name = "gridColumn4";
            gridColumn4.OptionsColumn.AllowEdit = false;
            gridColumn4.Visible = true;
            gridColumn4.VisibleIndex = 3;
            gridColumn4.Width = 109;
            // 
            // gridColumn5
            // 
            gridColumn5.Caption = "النسبة الطبيعيىة";
            gridColumn5.MinWidth = 25;
            gridColumn5.Name = "gridColumn5";
            gridColumn5.OptionsColumn.AllowEdit = false;
            gridColumn5.Visible = true;
            gridColumn5.VisibleIndex = 4;
            gridColumn5.Width = 165;
            // 
            // gridColumn6
            // 
            gridColumn6.Caption = "المدة";
            gridColumn6.MinWidth = 25;
            gridColumn6.Name = "gridColumn6";
            gridColumn6.OptionsColumn.AllowEdit = false;
            gridColumn6.Visible = true;
            gridColumn6.VisibleIndex = 5;
            gridColumn6.Width = 206;
            // 
            // gridColumn7
            // 
            gridColumn7.Caption = "تعديل";
            gridColumn7.ColumnEdit = repoEditbtn;
            gridColumn7.MaxWidth = 80;
            gridColumn7.MinWidth = 80;
            gridColumn7.Name = "gridColumn7";
            gridColumn7.Visible = true;
            gridColumn7.VisibleIndex = 6;
            gridColumn7.Width = 80;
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
            // 
            // gridColumn8
            // 
            gridColumn8.Caption = "حذف";
            gridColumn8.ColumnEdit = repoDeletebtn;
            gridColumn8.MaxWidth = 80;
            gridColumn8.MinWidth = 80;
            gridColumn8.Name = "gridColumn8";
            gridColumn8.Visible = true;
            gridColumn8.VisibleIndex = 7;
            gridColumn8.Width = 80;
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
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, emptySpaceItem1, layoutControlItem2 });
            Root.Name = "Root";
            Root.Size = new System.Drawing.Size(1364, 722);
            Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = gcAnalysis;
            layoutControlItem1.Location = new System.Drawing.Point(0, 56);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new System.Drawing.Size(1344, 646);
            layoutControlItem1.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.Location = new System.Drawing.Point(0, 0);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new System.Drawing.Size(1286, 56);
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = btnAddAnalysis;
            layoutControlItem2.Location = new System.Drawing.Point(1286, 0);
            layoutControlItem2.MaxSize = new System.Drawing.Size(58, 56);
            layoutControlItem2.MinSize = new System.Drawing.Size(58, 56);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new System.Drawing.Size(58, 56);
            layoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem2.Spacing = new DevExpress.XtraLayout.Utils.Padding(5, 5, 5, 5);
            layoutControlItem2.TextVisible = false;
            // 
            // frmAnalysis
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1364, 722);
            Controls.Add(layoutControl1);
            Name = "frmAnalysis";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "التحاليل";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gcAnalysis).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvAnalysis).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoEditbtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoDeletebtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraGrid.GridControl gcAnalysis;
        private DevExpress.XtraGrid.Views.Grid.GridView gvAnalysis;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraEditors.SimpleButton btnAddAnalysis;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoEditbtn;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoDeletebtn;
    }
}