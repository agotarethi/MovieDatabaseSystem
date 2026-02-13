
namespace raim2501_lab1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbMufajok = new ComboBox();
            txtTitleFilter = new TextBox();
            dgvFilmek = new DataGridView();
            btnFilter = new Button();
            lblMufaj = new Label();
            lblCim = new Label();
            lblFilmek = new Label();
            menuStrip1 = new MenuStrip();
            keresésToolStripMenuItem = new ToolStripMenuItem();
            törlésToolStripMenuItem = new ToolStripMenuItem();
            módositásToolStripMenuItem = new ToolStripMenuItem();
            felhasznaloToolStripMenuItem = new ToolStripMenuItem();
            logoutToolStripMenuItem1 = new ToolStripMenuItem();
            pnlKeres = new Panel();
            pnlTorles = new Panel();
            btnTorles = new Button();
            pnlModositas = new Panel();
            txtUjAr = new TextBox();
            lblUjAr = new Label();
            txtRegiAr = new TextBox();
            txtFilmCim = new TextBox();
            btnModMent = new Button();
            btnKonfliktusMegold = new Button();
            rbAktualis = new RadioButton();
            rbUj = new RadioButton();
            rbRegi = new RadioButton();
            lblRegiAr = new Label();
            lblCimFelirat = new Label();
            btnStartModositas = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFilmek).BeginInit();
            menuStrip1.SuspendLayout();
            pnlKeres.SuspendLayout();
            pnlTorles.SuspendLayout();
            pnlModositas.SuspendLayout();
            SuspendLayout();
            // 
            // cmbMufajok
            // 
            cmbMufajok.FormattingEnabled = true;
            cmbMufajok.Location = new Point(0, 41);
            cmbMufajok.Name = "cmbMufajok";
            cmbMufajok.Size = new Size(121, 23);
            cmbMufajok.TabIndex = 0;
            // 
            // txtTitleFilter
            // 
            txtTitleFilter.Location = new Point(0, 85);
            txtTitleFilter.Name = "txtTitleFilter";
            txtTitleFilter.Size = new Size(100, 23);
            txtTitleFilter.TabIndex = 1;
            txtTitleFilter.TextChanged += txtTitleFilter_TextChanged;
            // 
            // dgvFilmek
            // 
            dgvFilmek.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFilmek.Location = new Point(12, 221);
            dgvFilmek.Name = "dgvFilmek";
            dgvFilmek.Size = new Size(438, 147);
            dgvFilmek.TabIndex = 2;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(86, 132);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(75, 23);
            btnFilter.TabIndex = 3;
            btnFilter.Text = "Szűrés";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // lblMufaj
            // 
            lblMufaj.AutoSize = true;
            lblMufaj.Location = new Point(3, 23);
            lblMufaj.Name = "lblMufaj";
            lblMufaj.Size = new Size(41, 15);
            lblMufaj.TabIndex = 4;
            lblMufaj.Text = "Műfaj:";
            // 
            // lblCim
            // 
            lblCim.AutoSize = true;
            lblCim.Location = new Point(3, 67);
            lblCim.Name = "lblCim";
            lblCim.Size = new Size(63, 15);
            lblCim.TabIndex = 5;
            lblCim.Text = "Cím szűrő:";
            // 
            // lblFilmek
            // 
            lblFilmek.AutoSize = true;
            lblFilmek.Location = new Point(12, 203);
            lblFilmek.Name = "lblFilmek";
            lblFilmek.Size = new Size(78, 15);
            lblFilmek.TabIndex = 6;
            lblFilmek.Text = "Filmek listája:";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { keresésToolStripMenuItem, törlésToolStripMenuItem, módositásToolStripMenuItem, felhasznaloToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // keresésToolStripMenuItem
            // 
            keresésToolStripMenuItem.Name = "keresésToolStripMenuItem";
            keresésToolStripMenuItem.Size = new Size(58, 20);
            keresésToolStripMenuItem.Text = "Keresés";
            keresésToolStripMenuItem.Click += menuKereses_Click;
            // 
            // törlésToolStripMenuItem
            // 
            törlésToolStripMenuItem.Name = "törlésToolStripMenuItem";
            törlésToolStripMenuItem.Size = new Size(50, 20);
            törlésToolStripMenuItem.Text = "Törlés";
            törlésToolStripMenuItem.Click += menuTorles_Click;
            // 
            // módositásToolStripMenuItem
            // 
            módositásToolStripMenuItem.Name = "módositásToolStripMenuItem";
            módositásToolStripMenuItem.Size = new Size(74, 20);
            módositásToolStripMenuItem.Text = "Módositás";
            módositásToolStripMenuItem.Click += menuModositas_Click;
            // 
            // felhasznaloToolStripMenuItem
            // 
            felhasznaloToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logoutToolStripMenuItem1 });
            felhasznaloToolStripMenuItem.Name = "felhasznaloToolStripMenuItem";
            felhasznaloToolStripMenuItem.Size = new Size(80, 20);
            felhasznaloToolStripMenuItem.Text = "Felhasználó";
            // 
            // logoutToolStripMenuItem1
            // 
            logoutToolStripMenuItem1.Name = "logoutToolStripMenuItem1";
            logoutToolStripMenuItem1.Size = new Size(112, 22);
            logoutToolStripMenuItem1.Text = "Logout";
            logoutToolStripMenuItem1.Click += logoutToolStripMenuItem1_Click;
            // 
            // pnlKeres
            // 
            pnlKeres.Controls.Add(cmbMufajok);
            pnlKeres.Controls.Add(lblMufaj);
            pnlKeres.Controls.Add(btnFilter);
            pnlKeres.Controls.Add(lblCim);
            pnlKeres.Controls.Add(txtTitleFilter);
            pnlKeres.Location = new Point(12, 51);
            pnlKeres.Name = "pnlKeres";
            pnlKeres.Size = new Size(164, 158);
            pnlKeres.TabIndex = 8;
            // 
            // pnlTorles
            // 
            pnlTorles.Controls.Add(btnTorles);
            pnlTorles.Location = new Point(229, 48);
            pnlTorles.Name = "pnlTorles";
            pnlTorles.Size = new Size(116, 158);
            pnlTorles.TabIndex = 9;
            // 
            // btnTorles
            // 
            btnTorles.Location = new Point(18, 132);
            btnTorles.Name = "btnTorles";
            btnTorles.Size = new Size(75, 23);
            btnTorles.TabIndex = 0;
            btnTorles.Text = "Törlés";
            btnTorles.UseVisualStyleBackColor = true;
            btnTorles.Click += btnTorles_Click;
            // 
            // pnlModositas
            // 
            pnlModositas.Controls.Add(txtUjAr);
            pnlModositas.Controls.Add(lblUjAr);
            pnlModositas.Controls.Add(txtRegiAr);
            pnlModositas.Controls.Add(txtFilmCim);
            pnlModositas.Controls.Add(btnModMent);
            pnlModositas.Controls.Add(btnKonfliktusMegold);
            pnlModositas.Controls.Add(rbAktualis);
            pnlModositas.Controls.Add(rbUj);
            pnlModositas.Controls.Add(rbRegi);
            pnlModositas.Controls.Add(lblRegiAr);
            pnlModositas.Controls.Add(lblCimFelirat);
            pnlModositas.Controls.Add(btnStartModositas);
            pnlModositas.Location = new Point(456, 51);
            pnlModositas.Name = "pnlModositas";
            pnlModositas.Size = new Size(335, 327);
            pnlModositas.TabIndex = 0;
            // 
            // txtUjAr
            // 
            txtUjAr.Location = new Point(3, 124);
            txtUjAr.Name = "txtUjAr";
            txtUjAr.Size = new Size(100, 23);
            txtUjAr.TabIndex = 10;
            // 
            // lblUjAr
            // 
            lblUjAr.AutoSize = true;
            lblUjAr.Location = new Point(3, 107);
            lblUjAr.Name = "lblUjAr";
            lblUjAr.Size = new Size(35, 15);
            lblUjAr.TabIndex = 11;
            lblUjAr.Text = "ÚJ ár:";
            // 
            // txtRegiAr
            // 
            txtRegiAr.Location = new Point(3, 74);
            txtRegiAr.Name = "txtRegiAr";
            txtRegiAr.Size = new Size(100, 23);
            txtRegiAr.TabIndex = 10;
            // 
            // txtFilmCim
            // 
            txtFilmCim.Location = new Point(3, 30);
            txtFilmCim.Name = "txtFilmCim";
            txtFilmCim.Size = new Size(100, 23);
            txtFilmCim.TabIndex = 10;
            // 
            // btnModMent
            // 
            btnModMent.Location = new Point(202, 124);
            btnModMent.Name = "btnModMent";
            btnModMent.Size = new Size(122, 23);
            btnModMent.TabIndex = 8;
            btnModMent.Text = "Modositás mentése";
            btnModMent.UseVisualStyleBackColor = true;
            btnModMent.Click += btnMentes_Click;
            // 
            // btnKonfliktusMegold
            // 
            btnKonfliktusMegold.Location = new Point(194, 226);
            btnKonfliktusMegold.Name = "btnKonfliktusMegold";
            btnKonfliktusMegold.Size = new Size(130, 23);
            btnKonfliktusMegold.TabIndex = 7;
            btnKonfliktusMegold.Text = "Konfliktus megoldása";
            btnKonfliktusMegold.UseVisualStyleBackColor = true;
            btnKonfliktusMegold.Click += btnKonfliktusMegold_Click;
            // 
            // rbAktualis
            // 
            rbAktualis.AutoSize = true;
            rbAktualis.Location = new Point(3, 226);
            rbAktualis.Name = "rbAktualis";
            rbAktualis.Size = new Size(148, 19);
            rbAktualis.TabIndex = 6;
            rbAktualis.TabStop = true;
            rbAktualis.Text = "Aktuális adatbázis érték";
            rbAktualis.UseVisualStyleBackColor = true;
            // 
            // rbUj
            // 
            rbUj.AutoSize = true;
            rbUj.Location = new Point(3, 201);
            rbUj.Name = "rbUj";
            rbUj.Size = new Size(163, 19);
            rbUj.TabIndex = 5;
            rbUj.TabStop = true;
            rbUj.Text = "Általam megadott új érték";
            rbUj.UseVisualStyleBackColor = true;
            rbUj.CheckedChanged += rbUj_CheckedChanged;
            // 
            // rbRegi
            // 
            rbRegi.AutoSize = true;
            rbRegi.Location = new Point(3, 176);
            rbRegi.Name = "rbRegi";
            rbRegi.Size = new Size(139, 19);
            rbRegi.TabIndex = 4;
            rbRegi.TabStop = true;
            rbRegi.Text = "Régi érték megtartása";
            rbRegi.UseVisualStyleBackColor = true;
            rbRegi.CheckedChanged += rbRegi_CheckedChanged;
            // 
            // lblRegiAr
            // 
            lblRegiAr.AutoSize = true;
            lblRegiAr.Location = new Point(3, 56);
            lblRegiAr.Name = "lblRegiAr";
            lblRegiAr.Size = new Size(46, 15);
            lblRegiAr.TabIndex = 3;
            lblRegiAr.Text = "Régi ár:";
            // 
            // lblCimFelirat
            // 
            lblCimFelirat.AutoSize = true;
            lblCimFelirat.Location = new Point(3, 12);
            lblCimFelirat.Name = "lblCimFelirat";
            lblCimFelirat.Size = new Size(62, 15);
            lblCimFelirat.TabIndex = 2;
            lblCimFelirat.Text = "Film cime:";
            // 
            // btnStartModositas
            // 
            btnStartModositas.Location = new Point(185, 289);
            btnStartModositas.Name = "btnStartModositas";
            btnStartModositas.Size = new Size(75, 23);
            btnStartModositas.TabIndex = 1;
            btnStartModositas.Text = "Módositás";
            btnStartModositas.UseVisualStyleBackColor = true;
            btnStartModositas.Click += btnStartModositas_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlModositas);
            Controls.Add(pnlTorles);
            Controls.Add(pnlKeres);
            Controls.Add(lblFilmek);
            Controls.Add(dgvFilmek);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFilmek).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlKeres.ResumeLayout(false);
            pnlKeres.PerformLayout();
            pnlTorles.ResumeLayout(false);
            pnlModositas.ResumeLayout(false);
            pnlModositas.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void txtTitleFilter_TextChanged(object sender, EventArgs e)
        {
          
        }

        #endregion

        private ComboBox cmbMufajok;
        private TextBox txtTitleFilter;
        private DataGridView dgvFilmek;
        private Button btnFilter;
        private Label lblMufaj;
        private Label lblCim;
        private Label lblFilmek;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem keresésToolStripMenuItem;
        private ToolStripMenuItem törlésToolStripMenuItem;
        private ToolStripMenuItem módositásToolStripMenuItem;
        private Panel pnlKeres;
        private Panel pnlTorles;
        private Panel pnlModositas;
        private Button btnTorles;
        private Button btnStartModositas;
        private Label lblCimFelirat;
        private RadioButton rbRegi;
        private Label lblRegiAr;
        private Button btnKonfliktusMegold;
        private RadioButton rbAktualis;
        private RadioButton rbUj;
        private Button btnModMent;
        private TextBox txtFilmCim;
        private TextBox txtUjAr;
        private Label lblUjAr;
        private TextBox txtRegiAr;
        private ToolStripMenuItem felhasznaloToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem1;
    }
}
