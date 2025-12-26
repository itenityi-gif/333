using System;
using System.Threading;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

class Program : Form
{
    TextBox txtFrom, txtTo;
    ListBox listPrime, listFib;
    Button btnStart, btnStopPrime, btnStopFib, btnPauseFib, btnResumeFib, btnRestart;

    Thread primeThread;
    Thread fibThread;

    bool primeRun = false;
    bool fibRun = false;
    bool fibPause = false;

    [STAThread]
    static void Main()
    {
        Application.Run(new Program());
    }


  // ЗАВДАННЯ 1 
    void GeneratePrimes()
    {
        int from = txtFrom.Text == "" ? 2 : int.Parse(txtFrom.Text);
        int to = txtTo.Text == "" ? int.MaxValue : int.Parse(txtTo.Text);

        for (int i = from; i <= to && primeRun; i++)
        {
            if (IsPrime(i))
            {
                Invoke(new Action(() => listPrime.Items.Add(i)));
                Thread.Sleep(300);
            }
        }
    }

    bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i * i <= n; i++)
            if (n % i == 0) return false;
        return true;
    }

    // ЗАВДАННЯ 2 
    void GenerateFibonacci()
    {
        int a = 0, b = 1;

        while (fibRun)
        {
            if (!fibPause)
            {
                int c = a + b;
                a = b;
                b = c;

                Invoke(new Action(() => listFib.Items.Add(c)));
            }
            Thread.Sleep(500);
        }
    }

    void StartThreads(object sender, EventArgs e)
    {
        primeRun = true;
        fibRun = true;

        primeThread = new Thread(GeneratePrimes);
        fibThread = new Thread(GenerateFibonacci);

        primeThread.Start();
        fibThread.Start();
    }

    // ЗАВДАННЯ 5 
    void RestartThreads(object sender, EventArgs e)
    {
        primeRun = false;
        fibRun = false;

        listPrime.Items.Clear();
        listFib.Items.Clear();

        Thread.Sleep(300);
        StartThreads(null, null);
    }
}
