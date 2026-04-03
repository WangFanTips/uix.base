namespace GameFramework
{
    public static class ES
    {
        //private static readonly GEvent<PreserveAttribute> Get = new();
        private static readonly GEventDynamic<PreserveAttribute> Get = new();

        public static void Register(object target)
        {
            Get.Register(target);
        }

        public static void Unregister(object target)
        {
            Get.Unregister(target);
        }

        public static bool IsRegister(object target)
        {
            return Get.IsRegister(target);
        }

        public static void Publish(int id)
        {
            Get.Publish(id);
        }

        public static void Publish(int id, params object[] args)
        {
            Get.Publish(id, args);
        }

        public static void Publish(int id, object param)
        {
            Get.Publish(id, param);
        }

        public static void Publish(int id, object param1, object param2)
        {
            Get.Publish(id, param1, param2);
        }

        public static void Publish(int id, object param1, object param2, object param3)
        {
            Get.Publish(id, param1, param2, param3);
        }

        public static void Publish(int id, object param1, object param2, object param3, object param4)
        {
            Get.Publish(id, param1, param2, param3, param4);
        }

        public static void Publish(int id, object param1, object param2, object param3, object param4, object param5)
        {
            Get.Publish(id, param1, param2, param3, param4, param5);
        }

        public static void Publish<P1>(int id, P1 p1)
        {
            Get.Publish(id, p1);
        }

        public static void Publish<P1, P2>(int id, P1 p1, P2 p2)
        {
            Get.Publish(id, p1, p2);
        }

        public static void Publish<P1, P2, P3>(int id, P1 p1, P2 p2, P3 p3)
        {
            Get.Publish(id, p1, p2, p3);
        }

        public static void Publish<P1, P2, P3, P4>(int id, P1 p1, P2 p2, P3 p3, P4 p4)
        {
            Get.Publish(id, p1, p2, p3, p4);
        }

        public static void Publish<P1, P2, P3, P4, P5>(int id, P1 p1, P2 p2, P3 p3, P4 p4, P5 p5)
        {
            Get.Publish(id, p1, p2, p3, p4, p5);
        }

    }

}