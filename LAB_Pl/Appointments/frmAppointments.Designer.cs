namespace LAB_Pl.Appointments
{
    partial class frmAppointments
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
            btnAddAnalysis = new DevExpress.XtraEditors.SimpleButton();
            gcAppointments = new DevExpress.XtraGrid.GridControl();
            gvAppointments = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            repoEditbtn = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            repoDeletebtn = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gcAppointments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvAppointments).BeginInit();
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
            layoutControl1.Controls.Add(btnAddAnalysis);
            layoutControl1.Controls.Add(gcAppointments);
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
            btnAddAnalysis.Location = new System.Drawing.Point(1308, 12);
            btnAddAnalysis.Name = "btnAddAnalysis";
            btnAddAnalysis.Size = new System.Drawing.Size(44, 42);
            btnAddAnalysis.StyleController = layoutControl1;
            btnAddAnalysis.TabIndex = 0;
            btnAddAnalysis.Text = "simpleButton1";
            // 
            // gcAppointments
            // 
            gcAppointments.Location = new System.Drawing.Point(12, 58);
            gcAppointments.MainView = gvAppointments;
            gcAppointments.Name = "gcAppointments";
            gcAppointments.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoEditbtn, repoDeletebtn });
            gcAppointments.Size = new System.Drawing.Size(1340, 652);
            gcAppointments.TabIndex = 2;
            gcAppointments.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvAppointments });
            // 
            // gvAppointments
            // 
            gvAppointments.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.ColumnFilterButton.Options.UseFont = true;
            gvAppointments.Appearance.ColumnFilterButton.Options.UseTextOptions = true;
            gvAppointments.Appearance.ColumnFilterButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.ColumnFilterButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            gvAppointments.Appearance.ColumnFilterButtonActive.Options.UseTextOptions = true;
            gvAppointments.Appearance.ColumnFilterButtonActive.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.ColumnFilterButtonActive.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.CustomizationFormHint.Options.UseFont = true;
            gvAppointments.Appearance.CustomizationFormHint.Options.UseTextOptions = true;
            gvAppointments.Appearance.CustomizationFormHint.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.CustomizationFormHint.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.DetailTip.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.DetailTip.Options.UseFont = true;
            gvAppointments.Appearance.DetailTip.Options.UseTextOptions = true;
            gvAppointments.Appearance.DetailTip.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.DetailTip.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.Empty.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.Empty.Options.UseFont = true;
            gvAppointments.Appearance.Empty.Options.UseTextOptions = true;
            gvAppointments.Appearance.Empty.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.Empty.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.EvenRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.EvenRow.Options.UseFont = true;
            gvAppointments.Appearance.EvenRow.Options.UseTextOptions = true;
            gvAppointments.Appearance.EvenRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.EvenRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.FilterCloseButton.Options.UseFont = true;
            gvAppointments.Appearance.FilterCloseButton.Options.UseTextOptions = true;
            gvAppointments.Appearance.FilterCloseButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.FilterCloseButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.FilterPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.FilterPanel.Options.UseFont = true;
            gvAppointments.Appearance.FilterPanel.Options.UseTextOptions = true;
            gvAppointments.Appearance.FilterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.FilterPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.FixedLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.FixedLine.Options.UseFont = true;
            gvAppointments.Appearance.FixedLine.Options.UseTextOptions = true;
            gvAppointments.Appearance.FixedLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.FixedLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.FocusedCell.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.FocusedCell.Options.UseFont = true;
            gvAppointments.Appearance.FocusedCell.Options.UseTextOptions = true;
            gvAppointments.Appearance.FocusedCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.FocusedCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.FocusedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.FocusedRow.Options.UseFont = true;
            gvAppointments.Appearance.FocusedRow.Options.UseTextOptions = true;
            gvAppointments.Appearance.FocusedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.FocusedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.FooterPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.FooterPanel.Options.UseFont = true;
            gvAppointments.Appearance.FooterPanel.Options.UseTextOptions = true;
            gvAppointments.Appearance.FooterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.FooterPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.GroupButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.GroupButton.Options.UseFont = true;
            gvAppointments.Appearance.GroupButton.Options.UseTextOptions = true;
            gvAppointments.Appearance.GroupButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.GroupButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.GroupFooter.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.GroupFooter.Options.UseFont = true;
            gvAppointments.Appearance.GroupFooter.Options.UseTextOptions = true;
            gvAppointments.Appearance.GroupFooter.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.GroupFooter.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.GroupPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.GroupPanel.Options.UseFont = true;
            gvAppointments.Appearance.GroupPanel.Options.UseTextOptions = true;
            gvAppointments.Appearance.GroupPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.GroupPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.GroupRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.GroupRow.Options.UseFont = true;
            gvAppointments.Appearance.GroupRow.Options.UseTextOptions = true;
            gvAppointments.Appearance.GroupRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.GroupRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.HeaderPanel.Font = new System.Drawing.Font("Cairo", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.HeaderPanel.Options.UseFont = true;
            gvAppointments.Appearance.HeaderPanel.Options.UseTextOptions = true;
            gvAppointments.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.HeaderPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.HideSelectionRow.Options.UseFont = true;
            gvAppointments.Appearance.HideSelectionRow.Options.UseTextOptions = true;
            gvAppointments.Appearance.HideSelectionRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.HideSelectionRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.HorzLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.HorzLine.Options.UseFont = true;
            gvAppointments.Appearance.HorzLine.Options.UseTextOptions = true;
            gvAppointments.Appearance.HorzLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.HorzLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.HotTrackedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.HotTrackedRow.Options.UseFont = true;
            gvAppointments.Appearance.HotTrackedRow.Options.UseTextOptions = true;
            gvAppointments.Appearance.HotTrackedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.HotTrackedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.NoSearchResults.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.NoSearchResults.Options.UseFont = true;
            gvAppointments.Appearance.NoSearchResults.Options.UseTextOptions = true;
            gvAppointments.Appearance.NoSearchResults.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.NoSearchResults.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.OddRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.OddRow.Options.UseFont = true;
            gvAppointments.Appearance.OddRow.Options.UseTextOptions = true;
            gvAppointments.Appearance.OddRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.OddRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.Preview.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.Preview.Options.UseFont = true;
            gvAppointments.Appearance.Preview.Options.UseTextOptions = true;
            gvAppointments.Appearance.Preview.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.Preview.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.Row.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.Row.Options.UseFont = true;
            gvAppointments.Appearance.Row.Options.UseTextOptions = true;
            gvAppointments.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.Row.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.RowSeparator.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.RowSeparator.Options.UseFont = true;
            gvAppointments.Appearance.RowSeparator.Options.UseTextOptions = true;
            gvAppointments.Appearance.RowSeparator.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.RowSeparator.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.SelectedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.SelectedRow.Options.UseFont = true;
            gvAppointments.Appearance.SelectedRow.Options.UseTextOptions = true;
            gvAppointments.Appearance.SelectedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.SelectedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.TopNewRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.TopNewRow.Options.UseFont = true;
            gvAppointments.Appearance.TopNewRow.Options.UseTextOptions = true;
            gvAppointments.Appearance.TopNewRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.TopNewRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.VertLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.VertLine.Options.UseFont = true;
            gvAppointments.Appearance.VertLine.Options.UseTextOptions = true;
            gvAppointments.Appearance.VertLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.VertLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Appearance.ViewCaption.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvAppointments.Appearance.ViewCaption.Options.UseFont = true;
            gvAppointments.Appearance.ViewCaption.Options.UseTextOptions = true;
            gvAppointments.Appearance.ViewCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvAppointments.Appearance.ViewCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvAppointments.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gridColumn1, gridColumn2, gridColumn3, gridColumn4, gridColumn5 });
            gvAppointments.GridControl = gcAppointments;
            gvAppointments.Name = "gvAppointments";
            gvAppointments.OptionsView.ShowAutoFilterRow = true;
            gvAppointments.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "وقت البدء";
            gridColumn1.MinWidth = 25;
            gridColumn1.Name = "gridColumn1";
            gridColumn1.OptionsColumn.AllowEdit = false;
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 0;
            gridColumn1.Width = 290;
            // 
            // gridColumn2
            // 
            gridColumn2.Caption = "وقت الانتهاء";
            gridColumn2.MinWidth = 25;
            gridColumn2.Name = "gridColumn2";
            gridColumn2.OptionsColumn.AllowEdit = false;
            gridColumn2.Visible = true;
            gridColumn2.VisibleIndex = 1;
            gridColumn2.Width = 232;
            // 
            // gridColumn3
            // 
            gridColumn3.Caption = "الملاحظات";
            gridColumn3.MinWidth = 25;
            gridColumn3.Name = "gridColumn3";
            gridColumn3.OptionsColumn.AllowEdit = false;
            gridColumn3.Visible = true;
            gridColumn3.VisibleIndex = 2;
            gridColumn3.Width = 94;
            // 
            // gridColumn4
            // 
            gridColumn4.Caption = "تعديل";
            gridColumn4.ColumnEdit = repoEditbtn;
            gridColumn4.MaxWidth = 80;
            gridColumn4.MinWidth = 80;
            gridColumn4.Name = "gridColumn4";
            gridColumn4.Visible = true;
            gridColumn4.VisibleIndex = 3;
            gridColumn4.Width = 80;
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
            // gridColumn5
            // 
            gridColumn5.Caption = "حذف";
            gridColumn5.ColumnEdit = repoDeletebtn;
            gridColumn5.MaxWidth = 80;
            gridColumn5.MinWidth = 80;
            gridColumn5.Name = "gridColumn5";
            gridColumn5.Visible = true;
            gridColumn5.VisibleIndex = 4;
            gridColumn5.Width = 80;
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
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem2, emptySpaceItem1 });
            Root.Name = "Root";
            Root.Size = new System.Drawing.Size(1364, 722);
            Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = gcAppointments;
            layoutControlItem1.Location = new System.Drawing.Point(0, 46);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new System.Drawing.Size(1344, 656);
            layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = btnAddAnalysis;
            layoutControlItem2.Location = new System.Drawing.Point(1296, 0);
            layoutControlItem2.MaxSize = new System.Drawing.Size(48, 46);
            layoutControlItem2.MinSize = new System.Drawing.Size(48, 46);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new System.Drawing.Size(48, 46);
            layoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem2.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.Location = new System.Drawing.Point(0, 0);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new System.Drawing.Size(1296, 46);
            // 
            // frmAppointments
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1364, 722);
            Controls.Add(layoutControl1);
            Name = "frmAppointments";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "المواعيد";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gcAppointments).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvAppointments).EndInit();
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
        private DevExpress.XtraGrid.GridControl gcAppointments;
        private DevExpress.XtraGrid.Views.Grid.GridView gvAppointments;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoEditbtn;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoDeletebtn;
        private DevExpress.XtraEditors.SimpleButton btnAddAnalysis;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}