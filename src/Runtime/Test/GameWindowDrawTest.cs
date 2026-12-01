using EniGUI.LowLevel;
using EniLife;
using UnityEngine;
using UnityEngine.UI;

namespace EniGUI
{
    //RuntimeGUIInputHandler
    //RuntimeGUIHitHandler

    public class GameWindowDrawTest : MonoBehaviour
    {
        [SerializeField] private RawImage m_RawImage;
        [SerializeField] private RawImage m_RawImage1;
        [SerializeField] private Texture m_TestTexture;
        [SerializeField] private Texture m_TestTexture2;

        private GUIContext m_Context;
        private Material m_Material;

        [SerializeField] private float timer = 2;
        [SerializeField] private float timerDelay = 2;

        private short startPos = 0;
        private Layer m_Layer;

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

            m_Material = new(Shader.Find("EniGUI/Default"));
            m_Material.SetTexture("_MainTex", m_TestTexture);
            m_Material.hideFlags = HideFlags.DontSave;
            m_Material.AutoDispose(RuntimeLifetime.Global);

            m_RawImage.texture = m_Context.Color;
            m_RawImage1.texture = m_Context.ID;

            m_Layer = m_Context.AcquireLayer();
        }

        private void Update()
        {
            timer += Time.deltaTime;
            
            GUI.BeginFrame(m_Context);
            
            //m_Layer.MarkDirty();
            if (GUI.BeginLayer(m_Layer))
            {
                short y = startPos;
                short x = startPos;

                GUILowLevel.SetMaterial(m_Material);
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

                for (uint i = 0; i < 500; i++)
                {
                    //if (i == 250)
                    //{
                        //GUILowLevel.SetCamera(Matrix4x4.identity); // Flush: первая половина уходит в cmd, ElementSet очищается
                        //x = 2000;                                  // вторая половина в другом месте экрана
                    //}

                    //var r = Random.Range(0, 250000);
                    
                    for (int j = 0; j < 500; j++)
                    {
                        //var texture = i*j < r ? m_TestTexture2 : m_TestTexture;
                        
                        if(GUI.Button(new ShortRect(x, y, 8, 8), m_TestTexture2, (uint)(i + j)))
                            Debug.Log(i*j);
                        
                        y += 8;
                    }

                    y = 0;
                    x += 8;
                }

                timer = 0;
            }
            GUI.EndLayer();
            
            GUI.EndFrame();
            
        }
    }
}