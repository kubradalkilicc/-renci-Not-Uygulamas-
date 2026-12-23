namespace OgrenciNotOrtalamasi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculate_Click(object sender, EventArgs e)
        {
            string studentname = nametxt.Text;
            string studentsurname = surnametxt.Text;
            if (string.IsNullOrWhiteSpace(studentname)||string.IsNullOrWhiteSpace(studentsurname))
            {
                MessageBox.Show("Öğrenci adı/soyadı boş olamaz.");
                return;
            }
            string midterm = midtermtxt.Text;
            bool basarili = double.TryParse(midterm, out double studentmidtermscore);
            string final = finaltxt.Text;
            bool basarili1 = double.TryParse(final, out double studentfinalscore);
            if (!basarili || !basarili1)
            {
                MessageBox.Show("Lütfen sayısal bir ifade girin!!");
                return;
            }
            if (studentmidtermscore<0 || studentmidtermscore>100 || studentfinalscore<0 || studentfinalscore>100)
            {
                MessageBox.Show("Hatalı not girişi!!");
                return;
            }
            double studentaverage = (studentmidtermscore*0.4)+(studentfinalscore*0.6);
            averagelbl.Text=studentaverage.ToString();
            if (studentaverage >= 90 && studentaverage <= 100)
                lettergradelbl.Text = "AA";
            else if (studentaverage >= 85 && studentaverage < 90)
                lettergradelbl.Text = "BA";
            else if (studentaverage >= 80 && studentaverage < 85)
                lettergradelbl.Text = "BB";
            else if (studentaverage >= 75 && studentaverage < 80)
                lettergradelbl.Text = "CB";
            else if (studentaverage >= 70 && studentaverage < 75)
                lettergradelbl.Text = "CC";
            else if (studentaverage >= 65 && studentaverage < 70)
                lettergradelbl.Text = "DC";
            else if (studentaverage >= 60 && studentaverage < 65)
                lettergradelbl.Text = "DD";
            else if (studentaverage >= 50 && studentaverage < 60)
                lettergradelbl.Text = "FD";
            else if (studentaverage >= 0 && studentaverage < 50)
                lettergradelbl.Text = "FF";
            else
            {
                MessageBox.Show("Geçersiz işlem.");
                return;
            }
            if (studentfinalscore>=50 &&studentaverage>=50)
                situationlbl.Text="GEÇTİ";
            else
                situationlbl.Text= "KALDI";
        }

        private void clear_Click(object sender, EventArgs e)
        {
            nametxt.Clear();
            surnametxt.Clear();
            midtermtxt.Clear();
            finaltxt.Clear();
            averagelbl.Text="";
            lettergradelbl.Text="";
            situationlbl.Text="";
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
