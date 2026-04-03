using System;
using System.Collections.Generic;

namespace GameFramework
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class PreserveAttribute : GEEventAttribute
    {
        /// <summary>
        /// 通用事件绑定
        /// </summary>
        public PreserveAttribute(int id, Type p1 = null, Type p2 = null, Type p3 = null, Type p4 = null, Type p5 = null)
        {
            this.id = id;
            List<Type> paramList = null;
            if (p1 != null) paramList = new() { p1 };
            if (p2 != null) paramList.Add(p2);
            if (p3 != null) paramList.Add(p3);
            if (p4 != null) paramList.Add(p4);
            if (p5 != null) paramList.Add(p5);
            if (paramList != null) paramArr = paramList.ToArray();
        }

    }

}
