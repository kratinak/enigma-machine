using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace enigma_machine
{
    internal class Animace
    {
        private int Y = 0;
        private int X = 0;
        //Animace(System.Windows.Forms.Label label)
        //{
        //    Y = label.Location.Y;
        //    X = label.Location.X;
        //}
        public Animace()
        {
        }
        public void prirazeni(System.Windows.Forms.Label label)
        {
            Y = label.Location.Y;
            X = label.Location.X;
        }
        public async void posunDoPlugboardu(System.Windows.Forms.Label label, char c)
        {
            label.Text = c.ToString();
            int Y = 255;
            while (label.Location.Y != 215)
            {
                label.Location = new Point(275, Y);
                await Task.Delay(10);
                Y -= 2;
            }
            while (label.Location.X != 525)
            {
                label.Location = new Point(X, Y);
                await Task.Delay(10);
                X += 2;
            }
            while (label.Location.Y != 453)
            {
                label.Location = new Point(X, Y);
                await Task.Delay(10);
                Y += 2;
            }
            while (label.Location.X != 277)
            {
                label.Location = new Point(X, Y);
                await Task.Delay(10);
                X -= 2;
            }
            while (label.Location.Y != 458)
            {
                label.Location = new Point(X, Y);
                await Task.Delay(10);
                Y += 2;
            }
        }
    }
}
