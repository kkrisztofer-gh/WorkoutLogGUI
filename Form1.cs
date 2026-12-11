namespace WorkoutLogGUI
{
    public partial class FrmWorkoutlog : Form
    { 
        private decimal totalMinutes = 0;
        public FrmWorkoutlog()
        {
            InitializeComponent();
            btnExit.Click += BtnExit_Click;
            btnAdd.Click += BtnAdd_Click;
            btnCheck.Click += BtnCheck_Click;

        }

        private void BtnCheck_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtGoal.Text, out int goal))
            {
                MessageBox.Show(
                caption: "Hiba",
                text: "A heti cél egy egész szám legyen!",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Error);
                txtGoal.SelectAll();
                txtGoal.Focus();
                return;
            }
            if (totalMinutes >= goal)
            {
                lblResult.Text = "Megvan a heti cél!";
            }
            else
            {
                lblResult.Text = $"Még {goal - totalMinutes} perc hiányzik.";
            }

        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtActivity.Text))
            {
                MessageBox.Show(
                caption: "Hiba",
                text: "Add meg a mozgásformát!",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Error);
                txtActivity.Focus();
                return;
            }
            lstWorkouts.Items.Add($"{txtActivity.Text} – {nudMinutes.Value} perc");
            txtActivity.Text = string.Empty;
            txtActivity.Focus();
            lblCount.Text = $"Edzések száma: {lstWorkouts.Items.Count}";
            totalMinutes += nudMinutes.Value;
            lblTotal.Text = $"Összesen: {totalMinutes} perc";
            if (totalMinutes >= 150)
            {
                lblTotal.ForeColor = Color.Green;
            }

        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
