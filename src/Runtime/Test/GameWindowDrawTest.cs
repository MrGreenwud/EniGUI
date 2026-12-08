using System;
using EniGUI.LowLevel;
using EniLife;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace EniGUI
{
    public class GameWindowDrawTest : MonoBehaviour
    {
        [SerializeField] private RawImage m_Color;
        [SerializeField] private RawImage m_ID;
        
        [SerializeField] private Texture m_TestTexture;
        [SerializeField] private Texture m_TestTexture2;
        
        [SerializeField] private GUIFontAsset m_Font;
        
        [SerializeField] private float m_Scale;
        [SerializeField] private float m_CharSpacing;
        [SerializeField] private float m_WordSpacing;
        [SerializeField] private float m_LineSpacing;
        [SerializeField] private float m_ParagraphSpacing;
        
        [SerializeField] private float m_HorizontalAlignment;
        [SerializeField] private float m_VerticalAlignment;
        
        private GUIContext m_Context;
        private Material m_Material;

        [SerializeField] private float timer = 2;
        [SerializeField] private float timerDelay = 2;

        private int count;

        private short startPos = 0;
        private Layer m_Layer;

        [SerializeField] [TextArea] private string m_TextTest;

        private string[] textTests;
        
        private float m_CashedHorizontalAlignment;
        private float m_CashedVerticalAlignment;
        
        private void Awake()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var backend = RuntimeInputHandler.Backend.New;
#else
            var backend = RuntimeInputHandler.Backend.Legacy;
#endif
            
            m_Context = new(
                Matrix4x4.identity,
                1, 
                1, 
                5000,
                RuntimeInputHandler.Create(backend),
                new GUIHitHandler());
            
            m_Context.Resize((uint)Screen.width, (uint)Screen.height);
            m_Context.AutoDispose(RuntimeLifetime.Global);

            m_Material = GUI.CreateDefaultMaterial();
            m_Material.SetTexture("_MainTex", m_TestTexture);
            m_Material.hideFlags = HideFlags.DontSave;
            m_Material.AutoDispose(RuntimeLifetime.Global);
            
            m_Color.texture = m_Context.Color;
            m_ID.texture = m_Context.ID;
            
            m_Layer = m_Context.AcquireLayer(); 
            //m_TextTest = new string('*', 100);
            Debug.Log(m_TextTest.Length);
        }

        private void Update()
        {
            //timer += Time.deltaTime;
            
            GUI.BeginFrame(m_Context);

            if (m_CashedHorizontalAlignment != m_HorizontalAlignment
                || m_CashedVerticalAlignment != m_VerticalAlignment)
            {
                m_CashedHorizontalAlignment = m_HorizontalAlignment;
                m_CashedVerticalAlignment = m_VerticalAlignment;
                
                m_Layer.MarkDirty();
            }
            
            if (GUI.BeginLayer(m_Layer))
            {
                GUILowLevel.SetMaterial(m_Material);

                if (timer > timerDelay)
                {
                    timer = 0;
                    
                    if(count < m_TextTest.Length)
                        count++;
                }
                
                short y = startPos;
                short x = startPos;

                var rect =
                    new ShortRect(
                        0,
                        0,
                        (short)Screen.width,
                        (short)Screen.height);
                
                GUI.Image(rect, m_TestTexture);
                
                GUI.Text(rect, m_TextTest.AsSpan(), m_Font,
                    Vector2.one * m_Scale, default, default, 
                    m_CharSpacing, m_WordSpacing, m_LineSpacing, m_ParagraphSpacing,
                    true, m_HorizontalAlignment, m_VerticalAlignment);
                
                //GUI.Button(new ShortRect(-5, 0, 300, 100), m_TestTexture, 10);
                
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

                //uint width = (uint)Screen.width / 8;
                //uint height = (uint)Screen.height / 8;

                //GUI.Button(new(x, y, 100, 100), m_TestTexture);

                //for (uint i = 0; i < 500; i++)
                //{
                    //if (i == 250)
                    //{
                        //GUILowLevel.SetCamera(Matrix4x4.identity); // Flush: первая половина уходит в cmd, ElementSet очищается
                        //x = 2000;                                  // вторая половина в другом месте экрана
                    //}

                    //var r = Random.Range(0, 250000);
                    
                    //GUI.PushID(i);
                    //for (int j = 0; j < 500; j++)
                    //{
                        //var texture = i*j < r ? m_TestTexture2 : m_TestTexture;
                        
                        //if(GUI.Button(new ShortRect(x, y, 8, 8), m_TestTexture2, (uint)(i + j)))
                            //Debug.Log(i*j);
                        
                        //y += 8;
                    //}
                    //GUI.PopID();

                    //y = 0;
                    //x += 8;
                //}

                //timer = 0;
            }
            GUI.EndLayer();
            
            GUI.EndFrame();
            
        }
    }
}