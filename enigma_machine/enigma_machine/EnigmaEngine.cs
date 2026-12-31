using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace enigma_machine
{
    internal class EnigmaEngine
    {
        private char c = ' ';
        Plugboard plug = new Plugboard();
        Rotor rotor = new Rotor();
        Reflector reflector = new Reflector();
        Animace animace = new Animace();
        public EnigmaEngine() 
        {

        }
        public EnigmaEngine(char c)
        {
            this.c = c;
        }
        public char SifrovaniDesifrovani(ComboBox comboBox1 , ComboBox comboBox2,ComboBox comboBox3, System.Windows.Forms.Label label)
        {
            animace.prirazeni(label);
            animace.posunDoPlugboardu(label,c);
            c = plug.ZmenaPismena(c);
            c = rotor.rotor1(c,comboBox1,comboBox2,comboBox3);
            c = rotor.rotor2(c, comboBox2, comboBox3);
            c = rotor.rotor3(c, comboBox3);
            c = reflector.ReflectorObvodu(c,comboBox1, comboBox2,comboBox3);
            c = plug.ZmenaPismena(c);
            return c;
        }

    }
}
