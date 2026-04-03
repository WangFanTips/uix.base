using UnityEngine;
using UnityEditor;

namespace GameEditor
{
    public class BaseEditorWindow : EditorWindow
    {
        private static Vector2 min = new Vector2(300, 200);
        private static Vector2 mid = new Vector2(500, 500);
        private static Vector2 max = new Vector2(800, 800);
        private static Vector2 maxVer = new Vector2(600, 800);

        protected static T Create<T>(Vector2 size, string title = "", bool modal = false) where T : BaseEditorWindow
        {
            BaseEditorWindow window;
            if (string.IsNullOrEmpty(title)) window = GetWindow<T>(true);
            else window = GetWindow<T>(title);
            window.minSize = size;
            window.maxSize = size + new Vector2(10, 0);
            if (!modal)
                window.Show();
            else
                window.ShowModal();
            window.Start();
            return window as T;
        }

        protected static T Show<T>(Vector2 size, string title = "", bool modal = false) where T : BaseEditorWindow
        {
            return Create<T>(size, title, modal);
        }

        protected static T ShowMin<T>(string title = "", bool modal = false) where T : BaseEditorWindow
        {
            return Create<T>(min, title, modal);
        }

        protected static T ShowMid<T>(string title = "", bool modal = false) where T : BaseEditorWindow
        {
            return Create<T>(mid, title, modal);
        }

        protected static T ShowBig<T>(string title = "", bool modal = false) where T : BaseEditorWindow
        {
            return Create<T>(max, title, modal);
        }

        protected static T ShowPortrait<T>(string title = "", bool modal = false) where T : BaseEditorWindow
        {
            return Create<T>(maxVer, title, modal);
        }

        protected virtual void Start() { }
    }
}
