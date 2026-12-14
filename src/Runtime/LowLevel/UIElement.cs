namespace EniGUI.LowLevel
{

    public static class UIElementLayout
    {
        // POSITION LAYOUT
        public const int POSITION_X_SHIFT = 16;
        public const int POSITION_Y_SHIFT = 0;

        public const uint POSITION_X_MASK = 0x0000FFFFu;
        public const uint POSITION_Y_MASK = 0x0000FFFFu;

        // SIZE LAYOUT
        public const int SIZE_WIDTH_SHIFT = 16;
        public const int SIZE_HEIGHT_SHIFT = 0;

        public const uint SIZE_WIDTH_MASK = 0x0000FFFFu;
        public const uint SIZE_HEIGHT_MASK = 0x0000FFFFu;

        // TRANSFORM LAYOUT (AREA X 10 | AREA Y 10 | ROTATION 12)
        public const int AREA_X_SHIFT = 22;
        public const int AREA_Y_SHIFT = 12;
        public const int ROTATION_SHIFT = 0;

        public const uint AREA_X_MASK = 0x000003FFu;
        public const uint AREA_Y_MASK = 0x000003FFu;
        public const uint ROTATION_MASK = 0x00000FFFu;

        // UV LAYOUT
        public const int UV_MIN_V_SHIFT = 16;
        public const int UV_MIN_U_SHIFT = 0;

        public const uint UV_MIN_V_MASK = 0x0000FFFFu;
        public const uint UV_MIN_U_MASK = 0x0000FFFFu;

        public const int UV_MAX_V_SHIFT = 16;
        public const int UV_MAX_U_SHIFT = 0;

        public const uint UV_MAX_V_MASK = 0x0000FFFFu;
        public const uint UV_MAX_U_MASK = 0x0000FFFFu;

        // META 0 LAYOUT (TYPE 4 | EFFECTS MASK 8 | ID 20)
        public const int META0_TYPE_SHIFT = 28;
        public const int META0_EFFECTS_SHIFT = 20;
        public const int META0_ID_SHIFT = 0;

        public const uint META0_TYPE_MASK = 0x0000000Fu;
        public const uint META0_EFFECTS_MASK = 0x000000FFu;
        public const uint META0_ID_MASK = 0x000FFFFFu;

        // META 1 LAYOUT (CLIPS 8 | TEXTURE 4 | COLOR 20)
        public const int META1_CLIPS_SHIFT = 24;
        public const int META1_TEXTURE_SHIFT = 20;
        public const int META1_COLOR_SHIFT = 0;

        public const uint META1_CLIPS_MASK = 0x000000FFu;
        public const uint META1_TEXTURE_MASK = 0x0000000Fu;
        public const uint META1_COLOR_MASK = 0x000FFFFFu;

        // META 2 LAYOUT (TYPE-DEPENDENT PAYLOAD)
        
        //ROUNDED RECT OR NINE SLICE
        public const int META2_TOP_LEFT_SHIFT     = 0;
        public const int META2_TOP_RIGHT_SHIFT    = 8;
        public const int META2_BOTTOM_RIGHT_SHIFT = 16;
        public const int META2_BOTTOM_LEFT_SHIFT  = 24;
        
        public const uint META2_CORNER_MASK = 0xFFu;

        // META 3 LAYOUT SHADOW
        // (OPACITY 4 | OFFSET X 6 | OFFSET Y 6 | SOFTNESS 6 | COLOR 10)
        public const int META3_OPACITY_SHIFT = 28;
        public const int META3_OFFSET_X_SHIFT = 22;
        public const int META3_OFFSET_Y_SHIFT = 16;
        public const int META3_SOFTNESS_SHIFT = 10;
        public const int META3_COLOR_SHIFT = 0;

        public const uint META3_OPACITY_MASK = 0x0000000Fu;
        public const uint META3_OFFSET_X_MASK = 0x0000003Fu;
        public const uint META3_OFFSET_Y_MASK = 0x0000003Fu;
        public const uint META3_SOFTNESS_MASK = 0x0000003Fu;
        public const uint META3_COLOR_MASK = 0x000003FFu;

        // META 4 LAYOUT (THICKNESS 8 | OUTLINE THICKNESS 8 | OUTLINE COLOR 16)
        public const int META4_THICKNESS_SHIFT = 24;
        public const int META4_OUTLINE_THICKNESS_SHIFT = 16;
        public const int META4_OUTLINE_COLOR_SHIFT = 0;

        public const uint META4_THICKNESS_MASK = 0x000000FFu;
        public const uint META4_OUTLINE_THICKNESS_MASK = 0x000000FFu;
        public const uint META4_OUTLINE_COLOR_MASK = 0x0000FFFFu;
    }

    public struct UIElement
    {
        public uint Position; //16 bit X, 16 bit Y
        public uint Size; //16 bit Width, 16 bit Height.
        public uint Transform; //20Ye  bit pos Area (10 per axis), 12 bit rotation
        
        public uint UVMin; //16 bit xMin, 16 bit yMin.
        public uint UVMax; //16 bit xMax, 16 bit yMax.
        
        public uint Meta0; //4 bit type, 8 bit effects (effects mask), 20 bit id.
        public uint Meta1; //8 bit clips, 4 bit texture/font, 20 bit color (r5g6b5a4).
        public uint Meta2; //32 bit tangent or radius (8 bit per corner) or nine-slice data (8 bit per border).
        public uint Meta3; //4 bit shadow opacity (1 ~ 6.25%), 12 bit shadow offset (6 bit per axis), 6 bit shadow softness, 10 bit shadow color (r3g4b3).
        public uint Meta4; //8 bit thickness (font, line, bezer), 8 outline thickness, 16 bit outline color (r5g6b5).
    }
}