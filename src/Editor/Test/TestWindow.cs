using EniGUI.Editor;
using EniGUI.LowLevel;
using EniLife;
using UnityEngine;
using UnityEditor;

namespace EniGUI.Test
{
    public class TestWindow : EniWindow
    {
        private Material Material;
        private Texture m_TestTexture;
        
        private Layer m_Layer;
        private Layer m_Layer2;

        [MenuItem("EniGUI/Test")]
        private static void Open()
        {
            var window = GetWindow(typeof(TestWindow));
            window.titleContent = new GUIContent("Test Window");
            window.Show();
        }

        protected override void OnOpen()
        {
            m_TestTexture = Resources.Load<Texture>("TestBlueButton");
            SwitchDrawMod(DrawMod.Color);
            
            m_Layer = Context.AcquireLayer();
            m_Layer2 = Context.AcquireLayer();
        }

        protected override void OnDraw()
        {
            //LowLevel.GUIDrawer.DrawQuad(new Rect(0, 0, 100, 100), Material);
            //LowLevel.GUIDrawer.DrawQuad(new Rect(120, 0, 100, 100), Material);
            //LowLevel.GUIDrawer.DrawQuad(new Rect(100, 100, 20, 20), Material);
            //LowLevel.GUIDrawer.DrawQuad(new Rect(60, 130, 15, 15), Material);

            //GUILowLevel.BeginFrame(m_Context);

            //GUI.Button(new ShortRect(x, y, 640, 320), texture, 1);
            //GUI.Button(new ShortRect(x, 50, 640, 320), texture, 2);

            //GUILowLevel.BindTexture(new LowLevel.GUITexture(1, m_TestTexture));
            //GUILowLevel.UnbindTexture();

            //GUILowLevel.PushID(100);
            //GUILowLevel.BindTexture(texture);
            //GUILowLevel.DrawQuad(new ShortRect(0, 0, 100, 200));
            //GUILowLevel.UnbindTexture();
            //GUILowLevel.PopID();
            //GUILowLevel.PushID(300);
            //GUILowLevel.DrawQuad();
            //GUILowLevel.PopID();
            
            if (GUI.BeginLayer(m_Layer))
            {
                GUILowLevel.SetMaterial(DefaultMaterial);
                
                Debug.Log("Layer0");
                if (GUI.Button(new(100f, 200000f, 300f, 150f), m_TestTexture, 1))
                {
                    Debug.Log(1);
                }
                
                GUI.Image(new(0f, -1f, 300f, 150f), 0, m_TestTexture, 1);
            }
            GUI.EndLayer();
            
            if (GUI.BeginLayer(m_Layer2))
            {
                GUILowLevel.SetMaterial(DefaultMaterial);
                
                Debug.Log("Layer1");
                //if (GUI.Button(new(150, 50, 300, 150, 0), m_TestTexture, 10))
                //{
                //    Debug.Log(2);
                //}
            }
            GUI.EndLayer();
            
            //for (uint i = 0; i < 100; i++)
            //{
            //    GUI.PushID(i);
            //    for (int j = 0; j < 100; j++)
            //    {
            //        GUI.Button(new ShortRect(x, y, 8, 8), texture, (uint)(i + j));
            //        y += 8;
            //    }
            //    GUI.PopID();

            //    y = 0;
            //    x += 8;
            //}

            //GUILowLevel.EndFrame();
        }
    }
}