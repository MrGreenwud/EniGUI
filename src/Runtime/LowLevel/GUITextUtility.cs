using System;
using System.Runtime.CompilerServices;
using EniGUI.LowLevel;
using UnityEngine;

namespace EniGUI
{
    public static class GUITextUtility
    {
        public static Vector2 CalculateTextLayout(
            short width,
            ReadOnlySpan<char> text,
            GUIFontAsset font,
            Vector2 scale,
            float characterSpacing,
            float wordSpacing,
            float lineSpacing,
            float paragraphSpacing,
            bool wrapping,
            TextLineSet set)
        {
            var lineOffset = 0;
            var wordOffset = 0;
            
            var textCoreFontAsset = font.TextCoreFontAsset;
            
            var scaleX = scale.x / textCoreFontAsset.faceInfo.pointSize;
            var scaleY = scale.y / textCoreFontAsset.faceInfo.pointSize;
            
            var lineHeight = font.TextCoreFontAsset.faceInfo.lineHeight * scaleY + lineSpacing;
            
            var lineSize = Vector2.zero;
            var textSize = Vector2.zero;
            var wordSize = new Vector2(wordSpacing, lineHeight);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            void commitLine(int end)
            {
                textSize.x = Mathf.Max(textSize.x, lineSize.x);
                textSize.y += lineSize.y;
                
                set.Add(new TextLine(
                    lineOffset,
                    end - lineOffset,
                    lineSize
                ));
                
                lineOffset = end;
                lineSize = Vector2.zero;
            }
            
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            void expandLineSize()
            {
                lineSize.x += wordSize.x - wordSpacing;
                lineSize.y = Mathf.Max(lineSize.y, wordSize.y);
            }
            
            for (int i = 0; i < text.Length; i++)
            {
                var character = text[i];
                
                if (textCoreFontAsset.characterLookupTable.TryGetValue(character, out var entry))
                {
                    var glyphValueRecord = 
                        i + 1 < text.Length 
                            ? font.GetGlyphPairAdjustmentRecord(character, text[i + 1])
                                .firstAdjustmentRecord.glyphValueRecord
                            : default;
                    
                    var glyph = entry.glyph;
                    var metrics = glyph.metrics;
                    
                    wordSize.x += (metrics.horizontalAdvance + glyphValueRecord.xAdvance) * scaleX + characterSpacing;
                }

                if (character == ' ' || character == '\n' || character == '\r')
                {
                    wordSize.x -= characterSpacing;
                    
                    if (wrapping && lineSize.x > 0 && lineSize.x + wordSize.x > width)
                        commitLine(wordOffset);
                    
                    expandLineSize();
                    
                    wordOffset = i + 1;
                    wordSize = new Vector2(wordSpacing, lineHeight);
                    
                    if (character == '\n' 
                        || (character == '\r' && text.Length > i + 1 && text[i + 1] == '\n'))
                    {
                        lineSize.y += paragraphSpacing;
                        commitLine(wordOffset);
                    }
                }
            }

            if (lineOffset < text.Length)
            {
                expandLineSize();
                commitLine(text.Length);
            }
            
            textSize.y -= lineSpacing;
            return textSize;
        }
    }
}