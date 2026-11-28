using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Diagnostics;
namespace clock;

public partial class stopwatch_page : ContentPage {

    private Stopwatch stopwatch = new Stopwatch();

    public stopwatch_page() {
        InitializeComponent();

        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(100), TimerTick);
    }

    private void on_start(object sender, EventArgs e) {
        stopwatch.Start();
    }

    private void on_stop(object sender, EventArgs e) {
        stopwatch.Stop();
    }

    private void on_reset(object sender, EventArgs e) {
        stopwatch.Reset();
    }

    private bool TimerTick() {
        x_stopwatch.Text = stopwatch.Elapsed.ToString(@"hh\:mm\:ss");
        return true;
    }
}