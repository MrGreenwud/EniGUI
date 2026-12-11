using System;

namespace EniGUI
{
    public sealed class TextLineSet
    {
        private TextLine[] m_Lines = new TextLine[128];
        
        public int Count { get; private set; }
        public ReadOnlySpan<TextLine> Lines => m_Lines.AsSpan(0, Count);
        
        public void Add(TextLine line)
        {
            if (Count >= m_Lines.Length)
                Array.Resize(ref m_Lines, m_Lines.Length * 2);
            
            m_Lines[Count++] = line;
        }
        
        public void Clear()
        {
            Count = 0;
        }
    }
}