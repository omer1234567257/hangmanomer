using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hangmanomer
{
    internal class Word
    {
        private string theWord;
        private char[] displayWord;
        public Word(string _theWord)
        {
            this.theWord = _theWord;
            this.displayWord = new char[this.theWord.Length]; 
            for (int i = 0; i < this.theWord.Length; i++)
            {
                this.displayWord[i] ='_';
            }

        }
        public string GetDisplayWord()
        {
            string displayword2 = "";
            for(int z=0; z < this.displayWord.Length;z++)
            {
                displayword2 = displayword2 + this.displayWord[z] + ' ';
            }
            return displayword2;
        }
        public bool CheckLeter(char letter)
        {
            int flag_count = 0;
            for (int i = 0; i < this.displayWord.Length; i++)
            {
                if(letter == this.displayWord[i])
                {
                    this.displayWord[i]=letter;
                }
                else
                    flag_count++;
            }
            if (flag_count == this.displayWord.Length)
                return false;
            else
                return true;
        }
        public bool Check4Victory()
        {
            for (int m=0; m < this.displayWord.Length; m++)
            {
                if (this.displayWord[m] == '_')
                    return false;
            }
            return true;

        }
    }
}
