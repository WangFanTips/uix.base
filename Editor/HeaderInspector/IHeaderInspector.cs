
using UnityEngine;

namespace GameEditor
{
    internal interface IHeaderInspector
    {
        void OnStart(Object target);
        void OnHeaderGUI();
    }
}
