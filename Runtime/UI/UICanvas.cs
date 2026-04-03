using GameFramework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.UI
{
    [RequireComponent(typeof(Canvas))]
    public class UICanvas : MonoBehaviour
    {
        public static UICanvas instance { get; private set; }

        private Canvas mCanvas;
        public Canvas Canvas
        {
            get
            {
                if (mCanvas == null) mCanvas = GetComponent<Canvas>();
                return mCanvas;
            }
        }

        private CanvasScaler mCanvasScaler;
        public CanvasScaler CanvasScaler
        {
            get
            {
                if (mCanvasScaler == null) mCanvasScaler = GetComponent<CanvasScaler>();
                return mCanvasScaler;
            }
        }

        private Camera mCamera;
        public Camera Camera
        {
            get
            {
                if (mCamera == null) mCamera = GetComponentInChildren<Camera>();
                return mCamera;
            }
        }

        private Camera mCamera3d;
        public Camera Camera3d
        {
            get
            {
                if (ui3dInstance && !mCamera3d) mCamera3d = ui3dInstance.GetComponentInChildren<Camera>();
                return mCamera3d;
            }
        }

        private Canvas mCanvas3d;
        public Canvas Canvas3d
        {
            get
            {
                if (ui3dInstance && !mCanvas3d) mCanvas3d = ui3dInstance.GetComponentInChildren<Canvas>();
                return mCanvas3d;
            }
        }

        public float width { get { return this.rectTransform.rect.width; } }
        public float height { get { return this.rectTransform.rect.height * heightScale; } }
        public RectTransform rectTransform { get; private set; }
        public float heightScale { get; private set; } = 1;

        public float safeAreaHeight { get; set; }

        [SerializeField] Transform ui3d;
        private Transform ui3dInstance;
        [SerializeField] RectTransform[] layers;
        [SerializeField] RectTransform topMask;
        private int[] layerArr;
        private int layerLen;

        private GameObject obj_mask;
        private float maskDelayClose;
        private float maskShowStartTime;


        private void Awake()
        {
            instance = this;

            rectTransform = GetComponent<RectTransform>();

            layerLen = layers.Length;

            obj_mask = transform.Find("mask").gameObject;

            float rawScale = 9.0f / 16.0f;
            float sceneScale = Screen.width / (float)Screen.height;
            CanvasScaler.matchWidthOrHeight = rawScale < sceneScale ? 1 : 0;

            layerArr = new int[layerLen];
            for (int i = 0; i < layerLen; i++)
            {
                var t = layers[i];
                var c = t.GetComponent<Canvas>();
                if (c) layerArr[i] = c.sortingOrder;
            }
        }

        void Start()
        {
            SetSafeArea();
            DontDestroyOnLoad(this.gameObject);

            float layerHeight = Canvas.GetComponent<RectTransform>().sizeDelta.y;
            topMask.sizeDelta = new Vector2(topMask.sizeDelta.x, (1f - heightScale) * layerHeight);
        }

        private void SetSafeArea()
        {
#if UNITY_ANDROID
            Rect safeArea = Screen.safeArea;
            if (width / height < 9f / 16.5f)
            {
                safeArea = new Rect(0, height / 25f, safeArea.width, safeArea.height);
            }
#elif UNITY_IOS
            Rect safeArea = Screen.safeArea;
            if (safeArea.y > 10f)
            {
                heightScale = 1f - safeArea.y / height;
                foreach (var t in layers)
                {
                    t.anchorMax = new Vector2(t.anchorMax.x, heightScale);
                }
                safeAreaHeight = safeArea.y;
            }
            else
            {
                heightScale = 1f;
            }
#endif
        }


        public int LayerToCanvasLayer(int layerIndex)
        {
            if (layerIndex == UILayer.ThreeD) return -1;
            if (layerIndex >= layerLen) return 0;
            return layerArr[layerIndex];
        }

        private Transform Get3DLayer()
        {
            if (ui3dInstance)
            {
                if (!ui3dInstance.gameObject.activeSelf) ui3dInstance.gameObject.SetActive(true);
                return Canvas3d.transform;
            }
            ui3dInstance = Instantiate(ui3d);
            ui3dInstance.gameObject.name = "Canvas3D";
            DontDestroyOnLoad(ui3dInstance.gameObject);
            ui3dInstance.transform.position = new Vector3(1000, 1000, 1000);
            var scaler = ui3dInstance.GetComponentInChildren<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.uiScaleMode;
            scaler.referenceResolution = CanvasScaler.referenceResolution;
            scaler.screenMatchMode = CanvasScaler.screenMatchMode;
            scaler.matchWidthOrHeight = CanvasScaler.matchWidthOrHeight;
            return Canvas3d.transform;
        }

        public void Hide3DLayer()
        {
            if (ui3dInstance)
                if (ui3dInstance.gameObject.activeSelf) ui3dInstance.gameObject.SetActive(false);
        }

        public Transform GetLayer(int layerIndex)
        {
            if (layerIndex == UILayer.ThreeD) return Get3DLayer();
            if (layerIndex >= layerLen) return layers[layerLen - 1];
            return layers[layerIndex];
        }

        public RectTransform[] GetAllLayer()
        {
            return layers;
        }

        ///世界坐标转UI坐标
        /// </summary>
        /// <param name="worldCam">世界相机</param>
        /// <param name="point">世界坐标点</param>
        /// <returns>UI坐标点</returns>
        public Vector2 WorldPointToUIPoint(Camera worldCam, Vector3 point)
        {
            Vector3 viewPoint = worldCam.WorldToViewportPoint(point);
            float x = viewPoint.x - 0.5f;
            float y = viewPoint.y - 0.5f;
            return new Vector2(width * x, height * y);
        }

        public Vector2 WorldPointToUIPoint(Vector3 point)
        {
            Vector3 localPoint = transform.InverseTransformPoint(point);
            return localPoint;
        }

        /// <summary>
        /// 鼠标坐标转UI坐标
        /// </summary>
        /// <param name="mousePoint"></param>
        /// <returns></returns>
        public Vector2 MousePointToUIPoint(Vector3 mousePoint)
        {
            float d_w = mousePoint.x / Screen.width - 0.5f;
            float d_h = mousePoint.y / Screen.height - 0.5f;

            return new Vector2(width * d_w, height * d_h);
        }

        /// <summary>
        ///  获取屏幕缩放比
        /// </summary>
        /// <returns></returns>
        public Vector2 GetScreenPointScale()
        {
            float ws = width / Screen.width;
            float hs = height / Screen.height;
            return new Vector2(ws, hs);
        }

        private Texture2D Cap(RenderTexture rt, int layerMask, Rect rect)
        {
#if URP
            Camera uiCam = Camera;
            int scrLayerMask = uiCam.cullingMask;
            if (layerMask != -1) uiCam.cullingMask = layerMask;
            Camera baseCam = Camera.main;
            if (uiCam == null || baseCam == null)
            {
                return null;
            }

            Texture2D t2d = new Texture2D((int)rect.width, (int)rect.height);
            try
            {
                RenderTexture.active = rt;
                baseCam.targetTexture = rt;
                foreach (var overlay in baseCam.GetComponent<UniversalAdditionalCameraData>().cameraStack)
                {
                    overlay.Render();
                }

                baseCam.Render();
                t2d.ReadPixels(rect, 0, 0);
                t2d.Apply();

            }
            catch (System.Exception e)
            {
                Log.err(e.ToString());
            }

            RenderTexture.active = null;
            baseCam.targetTexture = null;
            if (layerMask != -1) uiCam.cullingMask = scrLayerMask;

            return t2d;
#endif
            return null;
        }

        /// <summary>
        /// UI截图
        /// </summary>
        /// <param name="scale">比例</param>
        /// <returns></returns>
        public Texture2D CapImage(float scale, int layerMask = -1)
        {
            int w = (int)(Screen.width * scale);
            int h = (int)(Screen.height * scale);
            var rt = RenderTexture.GetTemporary(w, h, 16);
            var tex = Cap(rt, layerMask, new Rect(0, 0, w, h));
            RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        /// <summary>
        /// UI截图
        /// </summary>
        /// <param name="scale">比例</param>
        /// <returns></returns>
        public Texture2D CapImage(float scale, Vector3 worldPosition, int layerMask = -1)
        {
            Camera uiCam = Camera;
            Vector3 scrPos = uiCam.transform.position;
            uiCam.transform.position = worldPosition;
            Texture2D tex = CapImage(scale, layerMask);
            uiCam.transform.position = scrPos;
            return tex;
        }

        /// <summary>
        /// UI截图
        /// </summary>
        /// <param name="scale">比例</param>
        /// <returns></returns>
        public Texture2D CapImage(Vector2 size, int layerMask = -1)
        {
            int s_w = Screen.width;
            int s_h = Screen.height;
            float dt1 = (float)s_w / s_h;
            float dt2 = size.x / size.y;

            float scale;
            if (dt2 >= dt1) scale = size.x / s_w;
            else scale = size.y / s_h;

            s_w = (int)(s_w * scale);
            s_h = (int)(s_h * scale);

            var rt = RenderTexture.GetTemporary(s_w, s_h, 16);

            int rw = (int)size.x;
            int rh = (int)size.y;
            //Debug.Log(rw+"  "+rh+"  "+s_w+"  "+s_h);
            var tex = Cap(rt, layerMask, new Rect((s_w - rw) / 2, (s_h - rh) / 2, rw, rh));
            RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        /// <summary>
        /// UI截图
        /// </summary>
        /// <param name="scale">比例</param>
        /// <returns></returns>
        public Texture2D CapImage(Vector2 size, Vector3 worldPosition, int layerMask = -1)
        {
            Camera uiCam = Camera;
            Vector3 scrPos = uiCam.transform.position;
            uiCam.transform.position = worldPosition;
            Texture2D tex = CapImage(size, layerMask);
            uiCam.transform.position = scrPos;
            return tex;
        }


        public void SetMask(bool active = true, float delayClose = 5)
        {
            if (active)
            {
                maskDelayClose = delayClose;
                if (maskDelayClose > 0) maskShowStartTime = Time.time;
            }
            else
                maskDelayClose = -1;

            if (obj_mask.activeSelf != active)
                obj_mask.SetActive(active);
        }

        private void Update()
        {
            if (maskDelayClose > 0)
            {
                if (Time.time - maskShowStartTime > maskDelayClose)
                    SetMask(false);
            }
        }

        private void OnDisable()
        {
            Debug.Log("UICanvas Disable");
        }
    }
}