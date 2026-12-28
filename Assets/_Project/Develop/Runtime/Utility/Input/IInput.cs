namespace Runtime.Utility.Input
{
    public interface IInput
    {
        public bool MoveLeft { get; }
        public bool MoveRight { get; }
        public bool MoveDown { get; }
        public bool Drop { get; }

        public bool RotateRight { get; }
        public bool RotateLeft { get; }
    }
}
