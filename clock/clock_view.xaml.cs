using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clock;

public partial class clock_view : ContentView
{
    // public clock_view() {
    //     InitializeComponent();
    //     Dispatcher.StartTimer(TimeSpan.FromMilliseconds(100), TimerTick);
    // }
    //
    // private bool TimerTick() {
    //     TimeLabel.Text = DateTime.Now.ToString("HH:mm:ss");
    //     return true;
    // }
    
    public clock_view() {
        InitializeComponent();

        clock_dr.Drawable = new ClockDrawable();

        Dispatcher.StartTimer(TimeSpan.FromMilliseconds(100), TimerTick);
    }

    private bool TimerTick() {
        clock_dr.Invalidate();
        return true;
    }
}