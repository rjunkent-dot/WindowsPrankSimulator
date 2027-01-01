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
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    private int elapsed;
    private int frame;
    private string phase = "cmd";

    public PrankForm()
    {
        Text = "Windows System Simulation";
        BackColor = Color.Black;
        ForeColor = Color.White;
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;
        TopMost = true;
        KeyPreview = true;
        DoubleBuffered = true;
        Cursor = Cursors.None;

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        };

        timer.Tick += (_, _) =>
        {
            elapsed++;
            frame++;
            if (phase == "cmd" && elapsed >= 10) SetPhase("black");
            else if (phase == "black" && elapsed >= 2) SetPhase("bsod");
            else if (phase == "bsod" && elapsed >= 5) SetPhase("restart");
            else if (phase == "restart" && elapsed >= 4) SetPhase("reveal");
            Invalidate();
        };

        Shown += (_, _) => timer.Start();
    }

    private void SetPhase(string next)
    {
        phase = next;
        elapsed = 0;
        if (phase == "reveal")
            Cursor = Cursors.Default;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.Clear(phase switch
        {
            "black" or "restart" => Color.Black,
            "bsod" => Color.FromArgb(0, 120, 215),
            "reveal" => Color.FromArgb(16, 16, 16),
            _ => Color.FromArgb(5, 5, 5)
        });

        if (phase == "cmd") DrawFakeTerminals(g);
        else if (phase == "black") DrawCentered(g, "", 28, Color.White);
        else if (phase == "bsod") DrawBlueScreen(g);
        else if (phase == "restart") DrawRestart(g);
        else if (phase == "reveal") DrawReveal(g);
    }

    private void DrawFakeTerminals(Graphics g)
    {
        int w = Math.Max(330, ClientSize.Width / 2 - 55);
        int h = Math.Max(145, ClientSize.Height / 3);
        Rectangle[] panels =
        {
            new(20, 25, w, h),
            new(ClientSize.Width - w - 20, 45, w, h),
            new(35, ClientSize.Height - h - 30, w, h),
            new(ClientSize.Width - w - 35, ClientSize.Height - h - 25, w, h)
        };

        string[] lines =
        {
            "> Initializing visual diagnostic...",
            "> Checking simulated components...",
            "> Loading display animation modules...",
            "> STATUS: SIMULATION ONLY",
            "> No system changes are being made..."
        };

        using var panelBrush = new SolidBrush(Color.FromArgb(8, 8, 8));
        using var titleBrush = new SolidBrush(Color.FromArgb(38, 38, 38));
        using var borderPen = new Pen(Color.Gray, 1);
        using var whiteBrush = new SolidBrush(Color.White);
        using var greenBrush = new SolidBrush(Color.FromArgb(54, 255, 117));
        using var font = new Font("Consolas", 10);
        using var titleFont = new Font("Consolas", 9);

        foreach (Rectangle r in panels)
        {
            g.FillRectangle(panelBrush, r);
            g.DrawRectangle(borderPen, r);
            g.FillRectangle(titleBrush, r.X, r.Y, r.Width, 26);
            g.DrawString("Administrator: Visual Simulation", titleFont, whiteBrush, r.X + 9, r.Y + 6);
            for (int i = 0; i < lines.Length; i++)
                g.DrawString(lines[(i + frame) % lines.Length], font, greenBrush,
                    r.X + 10, r.Y + 39 + i * 20);
        }

        DrawCentered(g, "SYSTEM DIAGNOSTICS", ClientSize.Height / 2,
            Color.White, 22, FontStyle.Bold);
        DrawCentered(g, $"Simulation sequence: {elapsed}/10 seconds",
            ClientSize.Height - 28, Color.LightGray, 11);
    }

    private void DrawBlueScreen(Graphics g)
    {
        using var face = new Font("Segoe UI", 88);
        using var body = new Font("Segoe UI", 19);
        using var small = new Font("Segoe UI", 12);
        using var brush = new SolidBrush(Color.White);

        g.DrawString(":(", face, brush, ClientSize.Width / 2 - 70, ClientSize.Height / 4);
        string message =
            "Your PC ran into a problem and needs to restart.\n\n" +
            "This is only a visual prank simulation.\nNo error occurred.";
        SizeF size = g.MeasureString(message, body);
        g.DrawString(message, body, brush,
            (ClientSize.Width - size.Width) / 2, ClientSize.Height / 2);
        DrawCentered(g, "Simulated progress: 100%   |   Press ESC to exit",
            ClientSize.Height - 90, Color.White, 12);
    }

    private void DrawRestart(Graphics g)
    {
        DrawCentered(g, "Windows", ClientSize.Height / 2 - 45, Color.White, 34);
        DrawCentered(g, "Restarting... (simulation only)",
            ClientSize.Height / 2 + 15, Color.White, 15);
        string dots = new string('●', (frame % 3) + 1);
        DrawCentered(g, dots, ClientSize.Height / 2 + 55, Color.White, 17);
        DrawCentered(g, "Press ESC to exit at any time",
            ClientSize.Height - 45, Color.LightGray, 11);
    }

    private void DrawReveal(Graphics g)
    {
        DrawCentered(g, "YOU'VE BEEN PRANKED!", ClientSize.Height / 2 - 35,
            Color.FromArgb(54, 255, 117), 34, FontStyle.Bold);
        DrawCentered(g, "Nothing happened to your computer.",
            ClientSize.Height / 2 + 25, Color.White, 19);
        DrawCentered(g, "Press ESC to close this prank.",
            ClientSize.Height / 2 + 70, Color.White, 14);
    }

    private void DrawCentered(Graphics g, string text, int y, Color color,
        float size = 18, FontStyle style = FontStyle.Regular)
    {
        using var font = new Font("Segoe UI", size, style);
        using var brush = new SolidBrush(color);
        SizeF measured = g.MeasureString(text, font);
        g.DrawString(text, font, brush, (ClientSize.Width - measured.Width) / 2, y);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        timer.Stop();
        timer.Dispose();
        base.OnFormClosed(e);
    }
}
