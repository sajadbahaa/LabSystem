namespace LAB_Pl.Notes
{
    partial class frmNotes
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
            btnAddNote = new DevExpress.XtraEditors.SimpleButton();
            gcNotes = new DevExpress.XtraGrid.GridControl();
            gvNotes = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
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
            ((System.ComponentModel.ISupportInitialize)gcNotes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gvNotes).BeginInit();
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
            layoutControl1.Controls.Add(btnAddNote);
            layoutControl1.Controls.Add(gcNotes);
            layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            layoutControl1.Location = new System.Drawing.Point(0, 0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new System.Drawing.Size(1364, 722);
            layoutControl1.TabIndex = 0;
            layoutControl1.Text = "layoutControl1";
            // 
            // btnAddNote
            // 
            btnAddNote.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            btnAddNote.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            btnAddNote.ImageOptions.SvgImage = Properties.Resources.add_svgrepo_com;
            btnAddNote.ImageOptions.SvgImageSize = new System.Drawing.Size(30, 30);
            btnAddNote.Location = new System.Drawing.Point(1303, 17);
            btnAddNote.Name = "btnAddNote";
            btnAddNote.Size = new System.Drawing.Size(44, 42);
            btnAddNote.StyleController = layoutControl1;
            btnAddNote.TabIndex = 0;
            btnAddNote.Text = "simpleButton1";
            btnAddNote.Click += btnAddNote_Click;
            // 
            // gcNotes
            // 
            gcNotes.Location = new System.Drawing.Point(12, 68);
            gcNotes.MainView = gvNotes;
            gcNotes.Name = "gcNotes";
            gcNotes.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoEditbtn, repoDeletebtn });
            gcNotes.Size = new System.Drawing.Size(1340, 642);
            gcNotes.TabIndex = 2;
            gcNotes.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvNotes });
            // 
            // gvNotes
            // 
            gvNotes.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.ColumnFilterButton.Options.UseFont = true;
            gvNotes.Appearance.ColumnFilterButton.Options.UseTextOptions = true;
            gvNotes.Appearance.ColumnFilterButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.ColumnFilterButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            gvNotes.Appearance.ColumnFilterButtonActive.Options.UseTextOptions = true;
            gvNotes.Appearance.ColumnFilterButtonActive.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.ColumnFilterButtonActive.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.CustomizationFormHint.Options.UseFont = true;
            gvNotes.Appearance.CustomizationFormHint.Options.UseTextOptions = true;
            gvNotes.Appearance.CustomizationFormHint.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.CustomizationFormHint.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.DetailTip.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.DetailTip.Options.UseFont = true;
            gvNotes.Appearance.DetailTip.Options.UseTextOptions = true;
            gvNotes.Appearance.DetailTip.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.DetailTip.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.Empty.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.Empty.Options.UseFont = true;
            gvNotes.Appearance.Empty.Options.UseTextOptions = true;
            gvNotes.Appearance.Empty.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.Empty.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.EvenRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.EvenRow.Options.UseFont = true;
            gvNotes.Appearance.EvenRow.Options.UseTextOptions = true;
            gvNotes.Appearance.EvenRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.EvenRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.FilterCloseButton.Options.UseFont = true;
            gvNotes.Appearance.FilterCloseButton.Options.UseTextOptions = true;
            gvNotes.Appearance.FilterCloseButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.FilterCloseButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.FilterPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.FilterPanel.Options.UseFont = true;
            gvNotes.Appearance.FilterPanel.Options.UseTextOptions = true;
            gvNotes.Appearance.FilterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.FilterPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.FixedLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.FixedLine.Options.UseFont = true;
            gvNotes.Appearance.FixedLine.Options.UseTextOptions = true;
            gvNotes.Appearance.FixedLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.FixedLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.FocusedCell.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.FocusedCell.Options.UseFont = true;
            gvNotes.Appearance.FocusedCell.Options.UseTextOptions = true;
            gvNotes.Appearance.FocusedCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.FocusedCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.FocusedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.FocusedRow.Options.UseFont = true;
            gvNotes.Appearance.FocusedRow.Options.UseTextOptions = true;
            gvNotes.Appearance.FocusedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.FocusedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.FooterPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.FooterPanel.Options.UseFont = true;
            gvNotes.Appearance.FooterPanel.Options.UseTextOptions = true;
            gvNotes.Appearance.FooterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.FooterPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.GroupButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.GroupButton.Options.UseFont = true;
            gvNotes.Appearance.GroupButton.Options.UseTextOptions = true;
            gvNotes.Appearance.GroupButton.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.GroupButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.GroupFooter.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.GroupFooter.Options.UseFont = true;
            gvNotes.Appearance.GroupFooter.Options.UseTextOptions = true;
            gvNotes.Appearance.GroupFooter.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.GroupFooter.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.GroupPanel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.GroupPanel.Options.UseFont = true;
            gvNotes.Appearance.GroupPanel.Options.UseTextOptions = true;
            gvNotes.Appearance.GroupPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.GroupPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.GroupRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.GroupRow.Options.UseFont = true;
            gvNotes.Appearance.GroupRow.Options.UseTextOptions = true;
            gvNotes.Appearance.GroupRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.GroupRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.HeaderPanel.Font = new System.Drawing.Font("Cairo", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.HeaderPanel.Options.UseFont = true;
            gvNotes.Appearance.HeaderPanel.Options.UseTextOptions = true;
            gvNotes.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.HeaderPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.HideSelectionRow.Options.UseFont = true;
            gvNotes.Appearance.HideSelectionRow.Options.UseTextOptions = true;
            gvNotes.Appearance.HideSelectionRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.HideSelectionRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.HorzLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.HorzLine.Options.UseFont = true;
            gvNotes.Appearance.HorzLine.Options.UseTextOptions = true;
            gvNotes.Appearance.HorzLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.HorzLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.HotTrackedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.HotTrackedRow.Options.UseFont = true;
            gvNotes.Appearance.HotTrackedRow.Options.UseTextOptions = true;
            gvNotes.Appearance.HotTrackedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.HotTrackedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.NoSearchResults.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.NoSearchResults.Options.UseFont = true;
            gvNotes.Appearance.NoSearchResults.Options.UseTextOptions = true;
            gvNotes.Appearance.NoSearchResults.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.NoSearchResults.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.OddRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.OddRow.Options.UseFont = true;
            gvNotes.Appearance.OddRow.Options.UseTextOptions = true;
            gvNotes.Appearance.OddRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.OddRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.Preview.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.Preview.Options.UseFont = true;
            gvNotes.Appearance.Preview.Options.UseTextOptions = true;
            gvNotes.Appearance.Preview.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.Preview.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.Row.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.Row.Options.UseFont = true;
            gvNotes.Appearance.Row.Options.UseTextOptions = true;
            gvNotes.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.Row.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.RowSeparator.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.RowSeparator.Options.UseFont = true;
            gvNotes.Appearance.RowSeparator.Options.UseTextOptions = true;
            gvNotes.Appearance.RowSeparator.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.RowSeparator.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.SelectedRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.SelectedRow.Options.UseFont = true;
            gvNotes.Appearance.SelectedRow.Options.UseTextOptions = true;
            gvNotes.Appearance.SelectedRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.SelectedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.TopNewRow.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.TopNewRow.Options.UseFont = true;
            gvNotes.Appearance.TopNewRow.Options.UseTextOptions = true;
            gvNotes.Appearance.TopNewRow.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.TopNewRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.VertLine.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.VertLine.Options.UseFont = true;
            gvNotes.Appearance.VertLine.Options.UseTextOptions = true;
            gvNotes.Appearance.VertLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.VertLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Appearance.ViewCaption.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gvNotes.Appearance.ViewCaption.Options.UseFont = true;
            gvNotes.Appearance.ViewCaption.Options.UseTextOptions = true;
            gvNotes.Appearance.ViewCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gvNotes.Appearance.ViewCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            gvNotes.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { gridColumn1, gridColumn4, gridColumn2, gridColumn3 });
            gvNotes.GridControl = gcNotes;
            gvNotes.Name = "gvNotes";
            gvNotes.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            gridColumn1.Caption = "العنوان";
            gridColumn1.MinWidth = 25;
            gridColumn1.Name = "gridColumn1";
            gridColumn1.OptionsColumn.AllowEdit = false;
            gridColumn1.Visible = true;
            gridColumn1.VisibleIndex = 0;
            gridColumn1.Width = 94;
            // 
            // gridColumn4
            // 
            gridColumn4.Caption = "الوصف";
            gridColumn4.MinWidth = 25;
            gridColumn4.Name = "gridColumn4";
            gridColumn4.Visible = true;
            gridColumn4.VisibleIndex = 1;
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
            gridColumn2.VisibleIndex = 2;
            gridColumn2.Width = 80;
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
            // gridColumn3
            // 
            gridColumn3.Caption = "حذف";
            gridColumn3.ColumnEdit = repoDeletebtn;
            gridColumn3.MaxWidth = 80;
            gridColumn3.MinWidth = 80;
            gridColumn3.Name = "gridColumn3";
            gridColumn3.Visible = true;
            gridColumn3.VisibleIndex = 3;
            gridColumn3.Width = 80;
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
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem2, emptySpaceItem1 });
            Root.Name = "Root";
            Root.Size = new System.Drawing.Size(1364, 722);
            Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = gcNotes;
            layoutControlItem1.Location = new System.Drawing.Point(0, 56);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new System.Drawing.Size(1344, 646);
            layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = btnAddNote;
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
            // frmNotes
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1364, 722);
            Controls.Add(layoutControl1);
            Name = "frmNotes";
            RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "الملاحظات";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gcNotes).EndInit();
            ((System.ComponentModel.ISupportInitialize)gvNotes).EndInit();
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
        private DevExpress.XtraGrid.GridControl gcNotes;
        private DevExpress.XtraGrid.Views.Grid.GridView gvNotes;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoEditbtn;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoDeletebtn;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraEditors.SimpleButton btnAddNote;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}