namespace MouseAutoMove
{
    public class MovementFinalizedEventArgs : EventArgs
    {

        public string ResultMessage { get; private set; }

        public MovementFinalizedEventArgs(string resultMessage) { 
            this.ResultMessage = resultMessage;
        }
        public MovementFinalizedEventArgs() { 
            this.ResultMessage = string.Empty;
        }

    }
}