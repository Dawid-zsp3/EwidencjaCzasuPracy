namespace EwidencjaCzasuPracy;

public partial class MainPage : ContentPage
{
   double frekwencja = 0;
    public MainPage()
    {
        InitializeComponent();

    }

    private void StartButton_Click(object sender, EventArgs e)
    {

        StartCzasuLabel.Text = DateTime.Now.ToString("HH:mm");
        frekwencja += 0.1;
        if (frekwencja > 1) frekwencja = 1;
        FrekwencjaBar.Progress = frekwencja;
        if (frekwencja == 1)
            FrekwencjaBar.ProgressColor = Colors.Green;

    }

    private void EndButton_Click(object sender, EventArgs e)
    {

        EndCzasuLabel.Text = DateTime.Now.ToString("HH:mm");
        frekwencja += 0.1;
        if (frekwencja > 1) frekwencja = 1;
        FrekwencjaBar.Progress = frekwencja;
        if (frekwencja == 1)
            FrekwencjaBar.ProgressColor = Colors.Green;

    }

}
