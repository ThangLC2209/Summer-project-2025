using System.Drawing;

namespace GameCaro
{
    public class Player
    {
        public string Name { get; set; }
        public Image Mark { get; set; }

        public Player(string name, Image mark)
        {
            Name = name;
            Mark = mark;
        }
    }
}
