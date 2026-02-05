
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Timers;

namespace MouseAutoMove
{
    internal class MouseMovementBehavior
    {
        [DllImport("user32.dll")]
        static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        static extern bool GetCursorPos(ref Point point);

        private System.ComponentModel.BackgroundWorker? bg = null;
        private readonly Form1 form1;
        public MouseMovementBehavior(Form1 form)
        {
            this.form1 = form;
            OnMovementFinalized += MouseMovementBehavior_OnMovementFinalized;
        }

        private void MouseMovementBehavior_OnMovementFinalized(object sender, MovementFinalizedEventArgs e)
        {
            Console.WriteLine(e.ResultMessage);
        }

        private void MouseMovementBehavior_MovementFinalized(MovementFinalizedEventArgs args)
        {
            if (OnMovementFinalized == null) return;
            OnMovementFinalized(this, args);
        }

        public delegate void MovementFinalizedEventHandler(object sender, MovementFinalizedEventArgs e);
        public event MovementFinalizedEventHandler OnMovementFinalized;
        public void Cancel() {
            bg?.CancelAsync();
        }
        public void Stop()
        {
            bg?.ReportProgress(50);
            bg?.CancelAsync();
            Stopped = true;
        }

        public bool Doing { get; set; }
        public bool Stopped { get; set; }



        public void DoMovement() { 
            Doing = true;
            Stopped = false;
            bg = new System.ComponentModel.BackgroundWorker
            {
                WorkerSupportsCancellation = true,
                WorkerReportsProgress = true
            };
            bg.DoWork += Bg_DoWork;
            bg.RunWorkerCompleted += Bg_RunWorkerCompleted;
            bg.ProgressChanged += Bg_ProgressChanged;
            bg.RunWorkerAsync();
        }

        private void Bg_ProgressChanged(object? sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            var mfea = new MovementFinalizedEventArgs();

            if (e.ProgressPercentage == 20) {
                Point current = new();
                GetCursorPos(ref current); 
                bool isInside = form1.Bounds.Contains(current);
                if (isInside && form1.StopWhenMouseOver)
                {
                    form1.Cancel();
                    mfea = new MovementFinalizedEventArgs("Movement Finalized");
                }
            }
            else if (e.ProgressPercentage == 10)
            {
                mfea = new MovementFinalizedEventArgs("There is no screen attached!");
            }
            else if (e.ProgressPercentage == 50) {
                mfea = new MovementFinalizedEventArgs("Movement Stoped");
            }
            else if (e.ProgressPercentage == 100)
            {
                mfea = new MovementFinalizedEventArgs("Movement Finalized");
            }
            MouseMovementBehavior_MovementFinalized(mfea);
        }

        private void Bg_RunWorkerCompleted(object? sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            Doing = false;
            bg?.Dispose();
            bg = null;
            form1.Cancel();
        }

        private void Bg_DoWork(object? sender, System.ComponentModel.DoWorkEventArgs e)
        {
            var screen = Screen.PrimaryScreen;
            var bg1 = new BackgroundWorker();
            if (sender != null) bg1 = (BackgroundWorker)sender;
            if (screen == null) {
                bg1.ReportProgress(10);
                e.Cancel = true;
                bg1.CancelAsync();
                e.Result = false;
                return;
            }
            var timer = new System.Timers.Timer(2000); // Every 2 seconds
            while (e.Cancel == false && bg1.CancellationPending == false)
            {
                
                if (e.Cancel == true || bg1.CancellationPending) {
                    timer?.Enabled = false;
                    timer?.Stop();
                    timer?.Elapsed -= null;
                    return;
                }
                bg1.ReportProgress(20);
                var change = new Point(1, 1);
                timer?.Enabled = true;
                Point last = Point.Empty;
                int cuentaMovimientosManuales = 0;
                timer?.Elapsed += (o, e) =>
                {
                    bool mustMove = true;
                    var tm = o as System.Timers.Timer;
                    if (bg1.CancellationPending)
                    {
                        mustMove = false;
                    }
                    Point current = new();
                    GetCursorPos(ref current);
                    if (last != Point.Empty) {
                        bool cambiadomanual = false;
                        if ((last.X - current.X) > 20
                        || (current.X - last.X) > 20
                        || (last.Y - current.Y) > 20
                        || (current.Y - last.Y) > 20)
                        {
                            cambiadomanual = true;
                        }
                        if (cambiadomanual) {
                            cuentaMovimientosManuales++;
                            if (cuentaMovimientosManuales > 3) {
                                mustMove = false;
                            }
                        }
                    }
                    if (mustMove)
                    {
                        int newX = current.X + change.X;
                        int newY = current.Y + change.Y;

                        // Reverse direction if hitting screen edge
                        if (newX >= screen.Bounds.Width || newX < 0)
                            change.X *= -1;
                        if (newY >= screen.Bounds.Height || newY < 0)
                            change.Y *= -1;
                        SetCursorPos(newX, newY);
                        last = current;
                    }
                    else
                    {
                        tm?.Enabled = false;
                        tm?.Stop();
                        tm?.Elapsed -= null;
                        timer.Enabled = false;
                        timer.Stop();
                        timer?.Elapsed -= null;
                        return;
                    }
                };              
            }
            timer?.Enabled = false;
            timer?.Stop();
            bg1.ReportProgress(100);
            e.Result = true;
        }

       
    }
}
