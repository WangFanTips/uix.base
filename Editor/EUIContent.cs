using UnityEngine;
using UnityEditor;

namespace GameEditor
{
    public static class EUIContent
    {
        #region Editor GUIStyle
        private static GUIContent mFolder;
        public static GUIContent Folder
        {
            get
            {
                if (mFolder == null)
                    mFolder = EditorGUIUtility.IconContent("d_Folder Icon");
                return mFolder;
            }
        }

        private static GUIContent mFolderEmpty;
        public static GUIContent FolderEmpty
        {
            get
            {
                if (mFolderEmpty == null)
                    mFolderEmpty = EditorGUIUtility.IconContent("d_FolderEmpty Icon");
                return mFolderEmpty;
            }
        }

        private static GUIContent mFolderOpened;
        public static GUIContent FolderOpened
        {
            get
            {
                if (mFolderOpened == null)
                    mFolderOpened = EditorGUIUtility.IconContent("d_FolderOpened Icon");
                return mFolderOpened;
            }
        }

        private static GUIContent mDel;
        public static GUIContent Del
        {
            get
            {
                if (mDel == null)
                    mDel = EditorGUIUtility.IconContent("d_TreeEditor.Trash");
                return mDel;
            }
        }

        private static GUIContent mClear;
        public static GUIContent Clear
        {
            get
            {
                if (mClear == null)
                    mClear = EditorGUIUtility.IconContent("d_Refresh");
                return mClear;
            }
        }

        private static GUIContent mParam;
        public static GUIContent Param
        {
            get
            {
                if (mParam == null)
                    mParam = EditorGUIUtility.IconContent("d_ScriptableObject Icon");
                return mParam;
            }
        }



        private static GUIContent mMaterial;
        public static GUIContent Material
        {
            get
            {
                if (mMaterial == null)
                    mMaterial = EditorGUIUtility.IconContent("d_Material Icon");
                return mMaterial;
            }
        }

        private static GUIContent mPrefab;
        public static GUIContent Prefab
        {
            get
            {
                if (mPrefab == null)
                    mPrefab = EditorGUIUtility.IconContent("d_Prefab Icon");
                return mPrefab;
            }
        }

        private static GUIContent mScript;
        public static GUIContent Script
        {
            get
            {
                if (mScript == null)
                    mScript = EditorGUIUtility.IconContent("d_cs Script Icon");
                return mScript;
            }
        }

        private static GUIContent mFont;
        public static GUIContent Font
        {
            get
            {
                if (mFont == null)
                    mFont = EditorGUIUtility.IconContent("d_Font Icon");
                return mFont;
            }
        }

        private static GUIContent mShader;
        public static GUIContent Shader
        {
            get
            {
                if (mShader == null)
                    mShader = EditorGUIUtility.IconContent("d_Shader Icon");
                return mShader;
            }
        }

        private static GUIContent mScriptableObject;
        public static GUIContent ScriptableObject
        {
            get
            {
                if (mScriptableObject == null)
                    mScriptableObject = EditorGUIUtility.IconContent("d_ScriptableObject Icon");
                return mScriptableObject;
            }
        }

        private static GUIContent mSceneAsset;
        public static GUIContent SceneAsset
        {
            get
            {
                if (mSceneAsset == null)
                    mSceneAsset = EditorGUIUtility.IconContent("d_SceneAsset Icon");
                return mSceneAsset;
            }
        }

        private static GUIContent mMeshFilter;
        public static GUIContent MeshFilter
        {
            get
            {
                if (mMeshFilter == null)
                    mMeshFilter = EditorGUIUtility.IconContent("d_MeshFilter Icon");
                return mMeshFilter;
            }
        }

        private static GUIContent mRawImage;
        public static GUIContent RawImage
        {
            get
            {
                if (mRawImage == null)
                    mRawImage = EditorGUIUtility.IconContent("d_RawImage Icon");
                return mRawImage;
            }
        }

        private static GUIContent mRenderTexture;
        public static GUIContent RenderTexture
        {
            get
            {
                if (mRenderTexture == null)
                    mRenderTexture = EditorGUIUtility.IconContent("d_RenderTexture Icon");
                return mRenderTexture;
            }
        }

        private static GUIContent mAnimationClip;
        public static GUIContent AnimationClip
        {
            get
            {
                if (mAnimationClip == null)
                    mAnimationClip = EditorGUIUtility.IconContent("d_AnimationClip Icon");
                return mAnimationClip;
            }
        }

        private static GUIContent mAnimatorController;
        public static GUIContent AnimatorController
        {
            get
            {
                if (mAnimatorController == null)
                    mAnimatorController = EditorGUIUtility.IconContent("d_AnimatorController Icon");
                return mAnimatorController;
            }
        }

        private static GUIContent mUnknownIcon;
        public static GUIContent UnknownIcon
        {
            get
            {
                if (mUnknownIcon == null)
                    mUnknownIcon = EditorGUIUtility.IconContent("d_HorizontalLayoutGroup Icon");
                return mUnknownIcon;
            }
        }

        private static GUIContent mShadersubgraph;
        public static GUIContent Shadersubgraph
        {
            get
            {
                if (mShadersubgraph == null)
                {
                    mShadersubgraph = new GUIContent();
                    mShadersubgraph.image = Resources.Load<Texture2D>("Icons/sg_subgraph_icon");

                }
                return mShadersubgraph;
            }
        }

        private static GUIContent mShadergraph;
        public static GUIContent Shadergraph
        {
            get
            {
                if (mShadergraph == null)
                {
                    mShadergraph = new GUIContent();
                    mShadergraph.image = Resources.Load<Texture2D>("Icons/sg_graph_icon");
                }
                return mShadergraph;
            }
        }

        private static GUIContent mINFoldoutAct;
        public static GUIContent INFoldoutAct
        {
            get
            {
                if (mINFoldoutAct == null)
                    mINFoldoutAct = EditorGUIUtility.IconContent("d_IN_foldout");
                return mINFoldoutAct;
            }
        }

        private static GUIContent mINFoldoutOn;
        public static GUIContent INFoldoutOn
        {
            get
            {
                if (mINFoldoutOn == null)
                    mINFoldoutOn = EditorGUIUtility.IconContent("d_IN_foldout_on");
                return mINFoldoutOn;
            }
        }

        private static GUIContent mTilemap;
        public static GUIContent Tilemap
        {
            get
            {
                if (mTilemap == null)
                    mTilemap = EditorGUIUtility.IconContent("d_Tilemap Icon");
                return mTilemap;
            }
        }

        private static GUIContent mSettings;
        public static GUIContent Settings
        {
            get
            {
                if (mSettings == null)
                    mSettings = EditorGUIUtility.IconContent("d_Settings Icon");
                return mSettings;
            }
        }

        private static GUIContent mMaskAssetBundle;
        public static GUIContent MaskAssetBundle
        {
            get
            {
                if (mMaskAssetBundle == null)
                    mMaskAssetBundle = EditorGUIUtility.IconContent("TestPassed");
                return mMaskAssetBundle;
            }
        }

        private static GUIContent mShurikenToggleNormal;
        public static GUIContent ShurikenToggleNormal
        {
            get
            {
                if (mShurikenToggleNormal == null)
                    mShurikenToggleNormal = EditorGUIUtility.IconContent("toggle mixed act@2x");
                return mShurikenToggleNormal;
            }
        }

        private static GUIContent mShurikenToggleMixed;
        public static GUIContent ShurikenToggleMixed
        {
            get
            {
                if (mShurikenToggleMixed == null)
                    mShurikenToggleMixed = EditorGUIUtility.IconContent("ShurikenToggleNormalMixed");
                return mShurikenToggleMixed;
            }
        }

        private static GUIContent mBox;
        public static GUIContent Box
        {
            get
            {
                if (mBox == null)
                    mBox = EditorGUIUtility.IconContent("OL box@2x");
                return mBox;
            }
        }

        private static GUIContent mAdd;
        public static GUIContent Add
        {
            get
            {
                if (mAdd == null)
                    mAdd = EditorGUIUtility.IconContent("d_Toolbar Plus");
                return mAdd;
            }
        }

        private static GUIContent mSub;
        public static GUIContent Sub
        {
            get
            {
                if (mSub == null)
                    mSub = EditorGUIUtility.IconContent("d_Toolbar Minus");
                return mSub;
            }
        }

        private static GUIContent mTestPassed;
        public static GUIContent TestPassed
        {
            get
            {
                if (mTestPassed == null)
                    mTestPassed = EditorGUIUtility.IconContent("TestPassed");
                return mTestPassed;
            }
        }

        private static GUIContent mConsoleError;
        public static GUIContent ConsoleError
        {
            get
            {
                if (mConsoleError == null)
                    mConsoleError = EditorGUIUtility.IconContent("console.erroricon");
                return mConsoleError;
            }
        }

        private static GUIStyle mIconStyle;
        public static GUIStyle IconStyle
        {
            get
            {
                if (mIconStyle == null) mIconStyle = new GUIStyle { normal = { }, alignment = TextAnchor.MiddleCenter };
                return mIconStyle;
            }
        }

        private static GUIStyle mIconButtonStyle;
        public static GUIStyle IconButtonStyle
        {
            get
            {
                if (mIconButtonStyle == null)
                {
                    mIconButtonStyle = new GUIStyle
                    {
                        normal = { },
                        active = { background = CreateTexture(new Color(0.35f, 0.35f, 0.35f, 1)) },

                        alignment = TextAnchor.MiddleCenter
                    };
                }
                return mIconButtonStyle;
            }
        }

        private static GUIStyle mTextStyle;
        public static GUIStyle TextStyle
        {
            get
            {
                if (mTextStyle == null) mTextStyle = new GUIStyle
                {
                    normal =
                    {
                        textColor = new Color(0.9f,0.9f,0.9f,1)
                    },
                    fontSize = 12,
                    padding = { left = 2, bottom = 3, top = 2 },
                    alignment = TextAnchor.MiddleLeft
                };
                return mTextStyle;
            }
        }

        private static GUIStyle mTextRightStyle;
        public static GUIStyle TextRightStyle
        {
            get
            {
                if (mTextRightStyle == null) mTextRightStyle = new GUIStyle
                {
                    normal =
                    {
                        textColor = Color.white
                    },
                    fontSize = 12,
                    padding = { left = 2, bottom = 3, top = 2 },
                    alignment = TextAnchor.MiddleRight
                };
                return mTextRightStyle;
            }
        }

        private static GUIStyle mRedTextStyle;
        public static GUIStyle RedTextStyle
        {
            get
            {
                if (mRedTextStyle == null) mRedTextStyle = new GUIStyle
                {
                    normal =
                    {
                        textColor = new Color(1,0.3254902f,0.2901961f)
                    },
                    fontSize = 12,
                    padding = { left = 2, bottom = 3, top = 2 },
                    alignment = TextAnchor.MiddleLeft
                };
                return mRedTextStyle;
            }
        }

        private static GUIStyle mGreenTextStyle;
        public static GUIStyle GreenTextStyle
        {
            get
            {
                if (mGreenTextStyle == null) mGreenTextStyle = new GUIStyle
                {
                    normal =
                    {
                        textColor = new Color(0,0.6132076f,0.1645184f)
                    },
                    fontSize = 12,
                    padding = { left = 2, bottom = 3, top = 2 },
                    alignment = TextAnchor.MiddleLeft
                };
                return mGreenTextStyle;
            }
        }


        private static GUIStyle mMinTextStyle;
        public static GUIStyle MinTextStyle
        {
            get
            {
                if (mMinTextStyle == null) mMinTextStyle = new GUIStyle { normal = { textColor = new Color(0.6f, 0.6f, 0.6f, 1) }, fontSize = 11, padding = { left = 2 }, alignment = TextAnchor.LowerLeft };
                return mMinTextStyle;
            }
        }

        private static GUIStyle mButtonToggle;
        public static GUIStyle ButtonToggle
        {
            get
            {
                if (mButtonToggle == null) mButtonToggle = new GUIStyle { normal = { background = (ShurikenToggleMixed.image as Texture2D) }, alignment = TextAnchor.MiddleCenter };
                return mButtonToggle;
            }
        }

        private static GUIStyle mSelectFile;
        public static GUIStyle SelectFile
        {
            get
            {
                if (mSelectFile == null)
                {
                    mSelectFile = new GUIStyle();
                    mSelectFile.alignment = TextAnchor.MiddleLeft;
                    Texture2D t2d = new Texture2D(1, 1);
                    t2d.SetPixel(0, 0, new Color(44f / 255, 93f / 255, 135f / 255, 1));
                    t2d.Apply();
                    mSelectFile.normal = new GUIStyleState { background = t2d };
                }
                return mSelectFile;
            }
        }

        private static GUIStyle mEmpty;
        public static GUIStyle Empty
        {
            get
            {
                if (mEmpty == null)
                {
                    mEmpty = GUIStyle.none;
                }
                return mEmpty;
            }
        }

        private static GUIStyle mImageButtonStyle;
        public static GUIStyle ImageButtonStyle
        {
            get
            {
                if (mImageButtonStyle == null)
                {
                    mImageButtonStyle = new GUIStyle
                    {
                        //hover =
                        //{
                        //    background = CreateTexture(new Color(0.3f, 0.3f, 0.3f, 1)),
                        //},
                        active =
                        {
                            background=CreateTexture(new Color(0.3f,0.3f,0.3f,1)),
                        }
                    };
                }
                return mImageButtonStyle;
            }
        }
        #endregion

        #region Custom Style
        private static GUIStyle mLine;
        public static GUIStyle Line
        {
            get
            {
                if (mLine == null || mLine.normal == null || !mLine.normal.background)
                {
                    mLine = new GUIStyle();
                    mLine.alignment = TextAnchor.MiddleLeft;
                    mLine.normal = new GUIStyleState { background = CreateTexture(new Color(0.12f, 0.12f, 0.12f, 1)) };
                }
                return mLine;
            }
        }

        private static GUIStyle mItem;
        public static GUIStyle Item
        {
            get
            {
                if (mItem == null || mItem.normal == null || !mItem.normal.background)
                {
                    mItem = new GUIStyle();
                    mItem.alignment = TextAnchor.MiddleLeft;
                    mItem.normal = new GUIStyleState { background = CreateTexture(new Color(0.25f, 0.25f, 0.25f, 1)) };
                }
                return mItem;
            }
        }

        private static GUIStyle mItem1;
        public static GUIStyle Item1
        {
            get
            {
                if (mItem1 == null || mItem1.normal == null || !mItem1.normal.background)
                {
                    mItem1 = new GUIStyle();
                    mItem1.alignment = TextAnchor.MiddleLeft;
                    mItem1.normal = new GUIStyleState { background = CreateTexture(new Color(0.2f, 0.2f, 0.2f, 1)) };
                }
                return mItem1;
            }
        }

        private static GUIStyle mItem2;
        public static GUIStyle Item2
        {
            get
            {
                if (mItem2 == null || mItem2.normal == null || !mItem2.normal.background)
                {
                    mItem2 = new GUIStyle();
                    mItem2.alignment = TextAnchor.MiddleLeft;
                    mItem2.normal = new GUIStyleState { background = CreateTexture(new Color(0.2012282f, 0.2649533f, 0.3584906f, 1)) };
                }
                return mItem2;
            }
        }

        private static GUIStyle mRedItem;
        public static GUIStyle RedItem
        {
            get
            {
                if (mRedItem == null || mRedItem.normal == null || !mRedItem.normal.background)
                {
                    mRedItem = new GUIStyle();
                    mRedItem.alignment = TextAnchor.MiddleLeft;
                    mRedItem.normal = new GUIStyleState { background = CreateTexture(new Color(0.6f, 0.3f, 0.3f, 1)) };
                }
                return mRedItem;
            }
        }

        private static GUIStyle mGreenItem;
        public static GUIStyle GreenItem
        {
            get
            {
                if (mGreenItem == null || mGreenItem.normal == null || !mGreenItem.normal.background)
                {
                    mGreenItem = new GUIStyle();
                    mGreenItem.alignment = TextAnchor.MiddleLeft;
                    mGreenItem.normal = new GUIStyleState { background = CreateTexture(new Color(0.05f, 0.5f, 0.05f, 1)) };
                }
                return mGreenItem;
            }
        }

        private static GUIStyle mYellowItem;
        public static GUIStyle YellowItem
        {
            get
            {
                var s = mYellowItem;
                if (s == null || s.normal == null || !s.normal.background)
                {
                    s = new GUIStyle();
                    s.alignment = TextAnchor.MiddleLeft;
                    s.normal = new GUIStyleState { background = CreateTexture(new Color(0.05f, 0.5f, 0, 1)) };
                }
                return s;
            }
        }

        private static GUIStyle mSelectItem;
        public static GUIStyle SelectItem
        {
            get
            {
                if (mSelectItem == null || mSelectItem.normal == null || !mSelectItem.normal.background)
                {
                    mSelectItem = new GUIStyle();
                    mSelectItem.alignment = TextAnchor.MiddleLeft;
                    mSelectItem.normal = new GUIStyleState { background = CreateTexture(new Color(0.2745098f, 0.3764706f, 0.4862745f, 1)) };
                }
                return mSelectItem;
            }
        }

        #endregion

        public static Texture2D CreateTexture(Color color)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            return tex;
        }

        public static bool MessageBox(string message, bool cancel = true)
        {
            return EditorUtility.DisplayDialog("提示", message, "确定", cancel ? "取消" : "");
        }

        public static void DrawHorLine(int h)
        {
            GUILayout.Label(string.Empty, EUIContent.Line, GUILayout.Height(h));
        }

        public static void DrawVerLine(int w)
        {
            GUILayout.Label(string.Empty, EUIContent.Line, GUILayout.Width(w));
        }

        public static Object FloderField(Object obj, params GUILayoutOption[] options)
        {
            Object newObj = EditorGUILayout.ObjectField("", obj, typeof(DefaultAsset), false, options);
            if (newObj != obj)
            {
                if (newObj)
                {
                    if (System.IO.Directory.Exists(AssetDatabase.GetAssetPath(newObj)))
                        return newObj;
                }
                else
                    obj = null;
            }

            return obj;
        }


    }
}