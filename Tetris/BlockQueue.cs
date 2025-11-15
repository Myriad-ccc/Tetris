using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Tetris
{
    public class BlockQueue
    {
        private readonly Block[] blocks =
        [
            new IBlock(),
            new JBlock(),
            new LBlock(),
            new OBlock(),
            new SBlock(),
            new TBlock(),
            new ZBlock()
        ];

        private readonly Random random = new Random();
        public Block NextBlock { get; private set; } //or array

        private Block RandomBlock() => blocks[random.Next(blocks.Length)];

        public BlockQueue() => NextBlock = RandomBlock();

        public Block GetAndUpdate()
        {
            Block block = NextBlock;

            while (block.Id == NextBlock.Id)
                NextBlock = RandomBlock();

            return block;
        }
    }
}
