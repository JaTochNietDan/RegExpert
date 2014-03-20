using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegExpert
{
    class RegexBox : RichTextBox
    {
        public void ResetHighlight()
        {
            HighlightText(0, Text.Length, Color.Black, Color.White);
        }

        public void HighlightText(int start, int length)
        {
            HighlightText(
                start, 
                length, 
                Properties.Settings.Default.TextColour, 
                Properties.Settings.Default.HighlightColour
            );
        }

        public void HighlightText(int start, int length, Color text, Color highlight)
        {
            int current = SelectionStart;

            Select(start, length);

            SelectionColor = text;
            SelectionBackColor = highlight;

            Select(current, 0);
        }
    }
}
