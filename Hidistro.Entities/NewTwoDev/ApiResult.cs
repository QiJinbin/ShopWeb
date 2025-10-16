namespace Hidistro.Entities.NewTwoDev
{
    using System;
    using System.Runtime.CompilerServices;

    public class ApiResult
    {
        public ApiResult()
        {
            this.success = false;
            this.refresh = false;
        }

        public ApiResult(bool _success, string _msg, object _data)
        {
            this.success = _success;
            this.msg = _msg;
            this.data = _data;
            this.refresh = false;
        }

        public bool success { get; set; }

        public string msg { get; set; }

        public object data { get; set; }

        public bool refresh { get; set; }
    }
}
