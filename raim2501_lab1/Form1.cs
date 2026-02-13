using System;
using System.Data;
using System.Windows.Forms;
using raim2501_lab1.DAL;

namespace raim2501_lab1
{
    public partial class Form1 : Form
    {
        private string userRole;
        private string loggedInUser;
        private string loggedInPassword;
        private readonly DataAccess dataAccess;
        private int selectedFilmID;
        private int originalPrice;
        private int userNewPrice;
        private int? loggedInCsoportID;
        

        public Form1()
        {
            InitializeComponent();
            string connectionString = "Data Source=DESKTOP-ILI4VEV\\MSSQLSERVER01;Initial Catalog=Filmkolcsonzo;Integrated Security=True";
            dataAccess = new DataAccess(connectionString);
            userRole = "guest";//alapertelmezett
        }

        public Form1(string username,int csoportID, string role)
        {
            InitializeComponent();
            string connectionString = "Data Source=DESKTOP-ILI4VEV\\MSSQLSERVER01;Initial Catalog=Filmkolcsonzo;Integrated Security=True";
            dataAccess = new DataAccess(connectionString);

            loggedInUser = username;
            loggedInCsoportID = csoportID;   
            userRole = role;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                pnlKeres.Visible = true;
                pnlTorles.Visible = false;
                pnlModositas.Visible = false;

                rbRegi.Visible = false;
                rbUj.Visible = false;
                rbAktualis.Visible = false;
                btnKonfliktusMegold.Visible = false;

                FillGenreComboBox();
                DisplayMovies();

                //felhasznaloi jogosultsagok kezelese:

                if (loggedInCsoportID.HasValue && loggedInCsoportID.Value!=0)
                {
                    ApplyPermissions(loggedInCsoportID.Value);
                }
                if (userRole == "guest")
                {
                    módositásToolStripMenuItem.Visible = false;
                    törlésToolStripMenuItem.Visible = false;
                    logoutToolStripMenuItem1.Visible = true;
                }
                else if (userRole == "user")
                {
                    törlésToolStripMenuItem.Visible = false;
                    módositásToolStripMenuItem.Visible = true;
                    logoutToolStripMenuItem1.Visible = true;
                }
                else if (userRole == "admin")
                {
                    törlésToolStripMenuItem.Visible = true;
                    módositásToolStripMenuItem.Visible = true;
                    logoutToolStripMenuItem1.Visible = true;
                }
                MessageBox.Show("Sikeres kapcsolat az adatbázishoz!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }

        //ComboBox feltoltese mufajokkal
        private void FillGenreComboBox()
        {
            DataTable genres = dataAccess.GetGenres();
            //Alapertelmezett "Osszes mufaj" sor hozzaadasa
            DataRow defaultRow = genres.NewRow();
            defaultRow["MufajID"] = 0;
            defaultRow["MufajNev"] = "Összes műfaj";
            genres.Rows.InsertAt(defaultRow, 0);

            cmbMufajok.DataSource = genres;
            cmbMufajok.DisplayMember = "MufajNev";
            cmbMufajok.ValueMember = "MufajID";
        }

        //Filmek megjelenitese a DataGridView-ben
        private void DisplayMovies(int genreId = 0, string titleFilter = "")
        {
            DataTable movies = dataAccess.GetMovies(genreId, titleFilter);
            dgvFilmek.DataSource = movies;
            dgvFilmek.Columns["FilmID"].HeaderText = "ID";
            dgvFilmek.Columns["Cim"].HeaderText = "Cím";
            dgvFilmek.Columns["KiadasiEV"].HeaderText = "Kiadási év";
            dgvFilmek.Columns["Ar"].HeaderText = "Ár (Ft)";
            dgvFilmek.Columns["MufajNev"].HeaderText = "Műfaj";
        }
        private void btnFilter_Click(object sender, EventArgs e)
        {
            int genreId = (int)cmbMufajok.SelectedValue;
            string titleFilter = txtTitleFilter.Text.Trim();
            DisplayMovies(genreId, titleFilter);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblMufaj_Click(object sender, EventArgs e)
        {

        }

        private void ShowPanel(Panel panelToShow)
        {
            pnlKeres.Visible = false;
            pnlTorles.Visible = false;
            pnlModositas.Visible = false;

            panelToShow.Visible = true;
            panelToShow.BringToFront();
        }

        private void menuKereses_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlKeres);
            dgvFilmek.DataSource = dataAccess.GetMovies();
            btnFilter.Visible = true;
            btnTorles.Visible = false;
            txtTitleFilter.Visible = true;
            cmbMufajok.Visible = true;
        }

        private void menuModositas_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlModositas);
        }

        private void menuTorles_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlTorles);
            dgvFilmek.DataSource = dataAccess.GetMovies();
            btnTorles.Visible = true;
            txtTitleFilter.Visible = false;
            cmbMufajok.Visible = false;
        }

        private void btnTorles_Click(object sender, EventArgs e)
        {
            if (dgvFilmek.SelectedRows.Count == 0)
            {
                MessageBox.Show("Válassz ki egy filmet amit törölni szeretnél", "Figyelem!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int filmID = Convert.ToInt32(dgvFilmek.SelectedRows[0].Cells["FilmID"].Value);
            string cim = dgvFilmek.SelectedRows[0].Cells["Cim"].Value.ToString();
            DialogResult result = MessageBox.Show(
                $"Biztosan törölni szeretnéd a következő filmet?\n\n{cim}\n\n" +
                "Figyelem: a film törlésével a hozzá kapcsolódó adatok is törlődnek!",
                "Megerősítés", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                bool success = dataAccess.DeleteMovie(filmID);
                if (success)
                {
                    MessageBox.Show("A film és a hozzá kapcsolodó adatok törölve lettek.", "Figyelem!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvFilmek.DataSource = dataAccess.GetMovies();
                }
                else
                {
                    MessageBox.Show("A törlés sikertelen!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnStartModositas_Click(object sender, EventArgs e)
        {
            if (dgvFilmek.SelectedRows.Count == 0)
            {
                MessageBox.Show("Válassz ki egy filmet a módositáshoz");
                return;
            }

            selectedFilmID = Convert.ToInt32(dgvFilmek.SelectedRows[0].Cells["FilmID"].Value);
            string cim = dgvFilmek.SelectedRows[0].Cells["Cim"].Value.ToString();
            originalPrice = Convert.ToInt32(dgvFilmek.SelectedRows[0].Cells["Ar"].Value);

            txtFilmCim.Text = cim;
            txtRegiAr.Text = originalPrice.ToString();
            txtUjAr.Text = "";

            rbRegi.Visible = false;
            rbUj.Visible = false;
            rbAktualis.Visible = false;
            btnKonfliktusMegold.Visible = false;

            pnlKeres.Visible = false;
            pnlTorles.Visible = false;
            pnlModositas.Visible = true;

        }

        private void rbRegi_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbUj_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnMentes_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtUjAr.Text, out userNewPrice))
            {
                MessageBox.Show("Adj meg egy érvényes új árat!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //beolvas felhaszn altal uj ar
            int result = dataAccess.UpdatePriceWithCheck(selectedFilmID, originalPrice, userNewPrice);

            if (result > 0)
            {
                MessageBox.Show("Sikeres modositas!", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pnlModositas.Visible = false;
                pnlKeres.Visible = true;
                DisplayMovies();
                return;
            }
            else if (result == -1)
            {
                int aktualisAr = dataAccess.GetCurrentPrice(selectedFilmID);
                rbRegi.Text = "Regi ertek: " + originalPrice;
                rbUj.Text = "Sajar ertek: " + userNewPrice;
                rbAktualis.Text = "Aktualis ertek: " + aktualisAr;

                rbRegi.Visible = true;
                rbUj.Visible = true;
                rbAktualis.Visible = true;
                btnKonfliktusMegold.Visible = true;
                rbUj.Checked = true;

                MessageBox.Show("Konkurenciakonfliktus történt — válassz a három opció közül.", "Konfliktus", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else //result == 0 , ID nem letezik
            {
                MessageBox.Show("A film már nem létezik", "HIba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKonfliktusMegold_Click(object sender, EventArgs e)
        {

            int price = 0;
            if (rbRegi.Checked)
                price = originalPrice;
            else if (rbUj.Checked)
                price = userNewPrice;
            else if (rbAktualis.Checked)
                price = dataAccess.GetCurrentPrice(selectedFilmID);
            else
            {
                MessageBox.Show("Valassz egy opciot", "Figyelem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rows = dataAccess.UpdatePrice(selectedFilmID, price);
            if (rows > 0)
            {
                MessageBox.Show("Módosítás elmentve a választott értékkel.", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);

                rbRegi.Visible = false;
                rbUj.Visible = false;
                rbAktualis.Visible = false;
                btnKonfliktusMegold.Visible = false;

                pnlModositas.Visible = false;
                pnlKeres.Visible = true;
                DisplayMovies();
            }
            else
            {
                MessageBox.Show("A módosítás nem sikerült.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyPermissions(int csoportID)
        {
            DataTable perms = dataAccess.GetFormPermissions(csoportID);
            pnlKeres.Enabled = false;
            btnFilter.Enabled = false;
            pnlModositas.Enabled = false;
            btnModMent.Enabled = false;
            btnTorles.Enabled = false;
            foreach (DataRow row in perms.Rows)
            {
                int formID = Convert.ToInt32(row["FormID"]);
                bool canView = Convert.ToBoolean(row["CanView"]);
                bool canEdit = Convert.ToBoolean(row["CanEdit"]);
                bool canDelete = Convert.ToBoolean(row["CanDelete"]);

                switch (formID)
                {
                    case 1: // FormKereses
                        pnlKeres.Enabled = canView;
                        btnFilter.Enabled = canView;
                        break;
                    case 2: // FormTorles
                        btnTorles.Enabled = canDelete;
                        break;
                    case 3: // FormModositas
                        pnlModositas.Enabled = canView;
                        btnModMent.Enabled = canEdit;
                        break;
                }
            }
        }

        private void logoutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}
