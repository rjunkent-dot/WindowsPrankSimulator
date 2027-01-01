
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsPrankSimulator;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new PrankForm());
    }
}

public sealed class PrankForm : Form
{
    private enum Phase
    {
        Countdown,
        Terminal,
        Black,
        Blue,
        Restart,
        Reveal
    }

    private Phase currentPhase = Phase.Countdown;
    private readonly Timer timer = new() { Interval = 1000 };
    private int remaining = 10;
    private int elapsed = 0;

    public PrankForm()
    {
        Text = "Windows Prank Simulator";
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;
        TopMost = true;
        KeyPreview = true;
        Cursor = Cursors.Default;
        DoubleBuffered = true;
        BackColor = Color.Black;

        timer.Tick += Timer_Tick;
        timer.Start();

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        };
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            Close();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        elapsed++;
        remaining--;

        if (remaining <= 0)
        {
            switch (currentPhase)
            {
                case Phase.Countdown:
                    ChangePhase(Phase.Terminal, 5);
                    break;

                case Phase.Terminal:
                    ChangePhase(Phase.Black, 2);
                    break;

                case Phase.Black:
                    ChangePhase(Phase.Blue, 5);
                    break;

                case Phase.Blue:
                    ChangePhase(Phase.Restart, 4);
                    break;

                case Phase.Restart:
                    ChangePhase(Phase.Reveal, 0);
                    timer.Stop();
                    break;
            }
        }

        Invalidate();
    }

    private void ChangePhase(Phase phase, int seconds)
    {
        currentPhase = phase;
        remaining = seconds;
        elapsed = 0;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.Clear(Color.Black);

        switch (currentPhase)
        {
            case Phase.Countdown:
                DrawCentered(g, "WINDOWS SECURITY SIMULATION",
                    30, Color.Cyan, 0.25f);

                DrawCentered(g, "Initializing...",
                    24, Color.White, 0.40f);

                DrawCentered(g, remaining.ToString(),
                    75, Color.Lime, 0.52f);
                break;

            case Phase.Terminal:
                DrawTerminal(g);
                break;

            case Phase.Black:
                g.Clear(Color.Black);
                break;

            case Phase.Blue:
                g.Clear(Color.FromArgb(0, 90, 180));

                DrawCentered(g, ":(",
                    100, Color.White, 0.25f);

                DrawCentered(g, "SIMULATED SYSTEM ERROR",
                    30, Color.White, 0.43f);

                DrawCentered(g, "This is a visual prank only.",
                    20, Color.White, 0.55f);

                DrawCentered(g, "No real system error occurred.",
                    17, Color.White, 0.62f);
                break;

            case Phase.Restart:
                DrawCentered(g, "Restarting simulation...",
                    32, Color.White, 0.40f);

                DrawCentered(g, remaining + " seconds",
                    24, Color.Lime, 0.52f);

                DrawProgress(g, elapsed, 4);
                break;

            case Phase.Reveal:
                g.Clear(Color.Black);

                DrawCentered(g, "HAHA! PRANK LANG! 😂",
                    48, Color.Lime, 0.35f);

                DrawCentered(g, "WALA GYUD NAHITABO SA IMONG COMPUTER!",
                    23, Color.White, 0.48f);

                DrawCentered(g, "Press ESC to exit",
                    20, Color.Yellow, 0.62f);
                break;
        }

        if (currentPhase != Phase.Reveal)
        {
            DrawCentered(g, "VISUAL SIMULATION ONLY  |  PRESS ESC TO EXIT",
                13, Color.LightGray, 0.94f);
        }
    }

    private void DrawTerminal(Graphics g)
    {
        using Font font = new("Consolas", 20, FontStyle.Regular);

        string[] lines =
        {
            "Microsoft Windows [Version 10.0]",
            "(c) Microsoft Corporation. All rights reserved.",
            "",
            "C:\\Users\\Guest> Starting visual simulation...",
            "Checking fictional system status...",
            "Loading pretend security interface...",
            "Scanning demo files...",
            "STATUS: SIMULATION RUNNING",
            "",
            "This is NOT a real command prompt."
        };

        float y = 50;

        foreach (string line in lines)
        {
            g.DrawString(line, font, Brushes.LimeGreen, 45, y);
            y += 38;
        }
    }

    private void DrawProgress(Graphics g, int progress, int total)
    {
        int width = Math.Min(500, ClientSize.Width - 80);
        int x = (ClientSize.Width - width) / 2;
        int y = (int)(ClientSize.Height * 0.65);

        using Pen border = new(Color.White, 2);
        using SolidBrush fill = new(Color.LimeGreen);

        g.DrawRectangle(border, x, y, width, 25);

        int filled = (int)(width * Math.Clamp(
            (float)progress / total, 0f, 1f));

        g.FillRectangle(fill, x + 2, y + 2,
            Math.Max(0, filled - 4), 21);
    }

    private void DrawCentered(
        Graphics g,
        string text,
        float fontSize,
        Color color,
        float verticalPosition)
    {
        using Font font = new(
            "Arial", fontSize, FontStyle.Bold);

        using SolidBrush brush = new(color);

        SizeF size = g.MeasureString(text, font);

        float x = (ClientSize.Width - size.Width) / 2;
        float y = ClientSize.Height * verticalPosition;

        g.DrawString(text, font, brush, x, y);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        timer.Stop();
        timer.Dispose();
        base.OnFormClosed(e);
    }
}
