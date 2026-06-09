using System;
using System.Threading;
using System.Windows.Forms;

namespace Multithreading
{
    public partial class Form1 : Form
    {
        private Thread thread1;
        private Thread thread2;
        private Thread thread3;

        private volatile bool stop1;
        private volatile bool stop2;
        private volatile bool stop3;

        private ManualResetEventSlim pause1 = new ManualResetEventSlim(true);
        private ManualResetEventSlim pause2 = new ManualResetEventSlim(true);
        private ManualResetEventSlim pause3 = new ManualResetEventSlim(true);

        private bool paused1;
        private bool paused2;
        private bool paused3;

        private SynchronizationContext ui;

        public Form1()
        {
            InitializeComponent();
            ui = SynchronizationContext.Current;
        }

        private void ThreadFunk_1()
        {
            Random rnd = new Random();

            ui.Send(_ =>
            {
                progressBar1.Minimum = 0;
                progressBar1.Maximum = 230;
                progressBar1.Value = 0;
            }, null);

            while (!stop1)
            {
                pause1.Wait();
                Thread.Sleep(50);

                int value = rnd.Next(0, 231);

                ui.Send(_ =>
                {
                    if (!stop1)
                        progressBar1.Value = value;
                }, null);
            }
        }

        private void ThreadFunk_2()
        {
            Random rnd = new Random();

            ui.Send(_ =>
            {
                progressBar2.Minimum = 0;
                progressBar2.Maximum = 230;
                progressBar2.Value = 0;
            }, null);

            while (!stop2)
            {
                pause2.Wait();
                Thread.Sleep(30);

                int value = rnd.Next(0, 231);

                ui.Send(_ =>
                {
                    if (!stop2)
                        progressBar2.Value = value;
                }, null);
            }
        }

        private void ThreadFunk_3()
        {
            Random rnd = new Random();

            ui.Send(_ =>
            {
                progressBar3.Minimum = 0;
                progressBar3.Maximum = 230;
                progressBar3.Value = 0;
            }, null);

            while (!stop3)
            {
                pause3.Wait();
                Thread.Sleep(70);

                int value = rnd.Next(0, 231);

                ui.Send(_ =>
                {
                    if (!stop3)
                        progressBar3.Value = value;
                }, null);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (thread1 == null || !thread1.IsAlive)
            {
                stop1 = false;
                paused1 = false;
                pause1.Set();

                thread1 = new Thread(ThreadFunk_1);
                thread1.IsBackground = true;
                thread1.Start();

                button1.Text = "Pause";
                return;
            }

            if (!paused1)
            {
                pause1.Reset();
                paused1 = true;

                button1.Text = "Continue";
            }
            else
            {
                pause1.Set();
                paused1 = false;

                button1.Text = "Pause";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            stop1 = true;
            pause1.Set();
            paused1 = false;

            ui.Send(_ =>
            {
                progressBar1.Value = 0;
            }, null);

            button1.Text = "Start";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (thread2 == null || !thread2.IsAlive)
            {
                stop2 = false;
                paused2 = false;
                pause2.Set();

                thread2 = new Thread(ThreadFunk_2);
                thread2.IsBackground = true;
                thread2.Start();

                button3.Text = "Pause";
                return;
            }

            if (!paused2)
            {
                pause2.Reset();
                paused2 = true;

                button3.Text = "Continue";
            }
            else
            {
                pause2.Set();
                paused2 = false;

                button3.Text = "Pause";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            stop2 = true;
            pause2.Set();
            paused2 = false;

            ui.Send(_ =>
            {
                progressBar2.Value = 0;
            }, null);

            button3.Text = "Start";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (thread3 == null || !thread3.IsAlive)
            {
                stop3 = false;
                paused3 = false;
                pause3.Set();

                thread3 = new Thread(ThreadFunk_3);
                thread3.IsBackground = true;
                thread3.Start();

                button5.Text = "Pause";
                return;
            }

            if (!paused3)
            {
                pause3.Reset();
                paused3 = true;

                button5.Text = "Continue";
            }
            else
            {
                pause3.Set();
                paused3 = false;

                button5.Text = "Pause";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            stop3 = true;
            pause3.Set();
            paused3 = false;

            ui.Send(_ =>
            {
                progressBar3.Value = 0;
            }, null);

            button5.Text = "Start";
        }
    }
}