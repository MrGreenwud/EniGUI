using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;

namespace EniGUI.LowLevel
{
    [CreateAssetMenu(menuName = "EniGUI/GUI Font Asset")]
    public sealed class GUIFontAsset : ScriptableObject
    {
        [SerializeField] private FontAsset m_TextCoreFontAsset;

        private static readonly FieldInfo s_LookupField = typeof(FontFeatureTable)
            .GetField("m_GlyphPairAdjustmentRecordLookup", BindingFlags.NonPublic | BindingFlags.Instance); 
        
        private static readonly MethodInfo s_ReadDefinitionMethod = typeof(FontAsset).GetMethod(
            "ReadFontAssetDefinition",
            BindingFlags.NonPublic | BindingFlags.Instance );
        
        [NonSerialized] private bool m_IsInitialized;
        [NonSerialized] private Dictionary<uint, GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords;
        
        public FontAsset TextCoreFontAsset => m_TextCoreFontAsset;

        public GlyphPairAdjustmentRecord GetGlyphPairAdjustmentRecord(char first, char second)
        {
            var charTable = m_TextCoreFontAsset.characterLookupTable;

            if (charTable != null &&
                charTable.TryGetValue(first, out var firstChar) &&
                charTable.TryGetValue(second, out var secondChar))
            {
                uint pairKey = (secondChar.glyphIndex << 16) | (firstChar.glyphIndex & 0xFFFF);
                return GetGlyphPairAdjustmentRecord(pairKey);
            }

            return default;
        }
        
        public GlyphPairAdjustmentRecord GetGlyphPairAdjustmentRecord(uint pair)
        {
            Init();

            if (!m_GlyphPairAdjustmentRecords.TryGetValue(pair, out GlyphPairAdjustmentRecord record))
                record = default;
            
            return record;
        }

        private void Init()
        {
            if(m_IsInitialized)
                return;

            m_IsInitialized = true;
            
            if(m_TextCoreFontAsset == null)
                return;
            
            if(s_LookupField == null)
                return;
            
            if(m_TextCoreFontAsset.fontFeatureTable == null)
                s_ReadDefinitionMethod?.Invoke(m_TextCoreFontAsset, null);

            m_GlyphPairAdjustmentRecords = m_TextCoreFontAsset.fontFeatureTable != null
                ? s_LookupField.GetValue(m_TextCoreFontAsset.fontFeatureTable)
                    as Dictionary<uint, GlyphPairAdjustmentRecord>
                : new();
        }
    }
}