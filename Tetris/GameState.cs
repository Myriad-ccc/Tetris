namespace Tetris
{
    public class GameState
    {
        private Block currentBlock;
        public Block CurrentBlock
        {
            get => currentBlock;
            private set
            {
                currentBlock = value;
                currentBlock.Reset();

                for (int i = 0; i < 2; i++)
                {
                    MoveBlockDown();
                }
            }
        }

        public GameGrid GameGrid { get; }
        public BlockQueue BlockQueue { get; }
        public bool GameRunning { get; set; }
        public bool GameOver { get; private set; }

        public Block HeldBlock { get; private set; }
        public bool CanHold { get; private set; } = true;

        public int Score { get; private set; }

        public GameState(int rows = 22, int cols = 10)
        {
            GameGrid = new GameGrid(rows, cols);
            BlockQueue = new BlockQueue();
            CurrentBlock = BlockQueue.GetAndUpdate();
        }

        private bool BlockFits()
        {
            foreach (Position p in CurrentBlock.TilePositions())
                if (!GameGrid.EmptyCell(p.Row, p.Col))
                    return false;
            return true;
        }

        public void RotateBlockCW()
        {
            CurrentBlock.RotateCW();
            if (!BlockFits())
                currentBlock.RotateCCW();
        }

        public void RotateBlockCCW()
        {
            CurrentBlock.RotateCCW();
            if (!BlockFits())
                currentBlock.RotateCW();
        }

        public void MoveBlockLeft()
        {
            CurrentBlock.Move(0, -1);
            if (!BlockFits())
                CurrentBlock.Move(0, 1);
        }

        public void MoveBlockRight()
        {
            CurrentBlock.Move(0, 1);
            if (!BlockFits())
                CurrentBlock.Move(0, -1);
        }

        public void HoldBlock()
        {
            if (!CanHold)
                return;

            if (HeldBlock == null)
            {
                HeldBlock = CurrentBlock;
                CurrentBlock = BlockQueue.GetAndUpdate();
            }
            else
                (CurrentBlock, HeldBlock) = (HeldBlock, CurrentBlock);

            CanHold = false;
        }

        private bool IsGameOver() => !GameGrid.EmptyRow(0) || !GameGrid.EmptyRow(1);

        public void PlaceBlock()
        {
            foreach (Position p in CurrentBlock.TilePositions())
                GameGrid[p.Row, p.Col] = CurrentBlock.Id;

            Score += GameGrid.ClearFullRows();

            if (IsGameOver())
                GameOver = true;
            else
            {
                CurrentBlock = BlockQueue.GetAndUpdate();
                CanHold = true;
            }
        }

        public void MoveBlockDown()
        {
            CurrentBlock.Move(1, 0);

            if (!BlockFits())
            {
                CurrentBlock.Move(-1, 0);
                PlaceBlock();
            }
        }

        private int EmptyRowsBelow(Position position)
        {
            int empty = 0;
            while (GameGrid.EmptyCell(position.Row + empty + 1, position.Col))
                empty++;
            return empty;
        }

        public int BlockDropDistance()
        {
            int drop = GameGrid.Rows;

            foreach (Position p in CurrentBlock.TilePositions())
                drop = Math.Min(drop, EmptyRowsBelow(p));
            return drop;
        }

        public void DropBlock()
        {
            CurrentBlock.Move(BlockDropDistance(), 0);
            PlaceBlock();
        }
    }
}
