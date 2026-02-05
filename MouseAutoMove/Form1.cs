using System.ComponentModel;

namespace MouseAutoMove
{
    public partial class Form1 : Form
    {
        private MouseMovementBehavior? _movementBehavior;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool StopWhenMouseOver { get; set; }

        private bool Doing { get {
                return _movementBehavior != null && _movementBehavior.Doing;
            }
        }
        public Form1()
        {
            InitializeComponent();

        }

        private void MovementBehavior_OnMovementFinalized(object sender, MovementFinalizedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.ResultMessage)){
                label1.Text = e.ResultMessage;
                Cancel();
                _movementBehavior = null;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
        }

        private void ButtonDoingStyle()
        {
            label1.Text = string.Format("Started moving at time {0}", DateTime.Now);
            button1.ForeColor = Color.MediumAquamarine;
            button1.BackColor = Color.SaddleBrown;
            button1.Text = "Stop";
        }
        private void ButtonCanceledStyle()
        {
            button1.BackColor = Color.MediumAquamarine;
            button1.ForeColor = Color.SaddleBrown;
            button1.Text = "Start";
        }


        public void Start()
        {
            ButtonDoingStyle();
            _movementBehavior = new MouseMovementBehavior(this);
            _movementBehavior.OnMovementFinalized += MovementBehavior_OnMovementFinalized;
            this.Refresh();
            _movementBehavior.DoMovement();

        }
        public void Cancel()
        {
            ButtonCanceledStyle();
            this.Refresh();
            _movementBehavior?.Cancel();
            _movementBehavior = null;
        }

        private void Button1_Click(object sender, EventArgs e)
        { 
            if (Doing)
            {
                Cancel();
            }
            else
            {
                Start();
            }
        }

        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            StopWhenMouseOver = checkBox1.Checked;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();
            }
        }
        private void Form1_GotFocus(object sender, EventArgs e)
        {
            button1.Focus();
            button1.Select();
        }
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (Doing && StopWhenMouseOver) {
                Cancel();
            }
        }
    }
}
