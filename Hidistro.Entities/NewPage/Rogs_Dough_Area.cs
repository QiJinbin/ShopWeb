using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 区域
/// </summary>
namespace Hidistro.Entities.NewPage
{
    [Serializable]
    [TableName("Rogs_Dough_Area")]
    public class Rogs_Dough_Area
    {
        public int AutoID
        {
            get;
            set;
        }

        [FieldType(FieldType.CommonField)]
        public string Farea
        {
            get;
            set;
        }
        
        [FieldType(FieldType.CommonField)]
        public string Ftime
        {
            get;
            set;
        }

        

        [FieldType(FieldType.CommonField)]
        public int Fdisplay
        {
            get;
            set;
        }

        
        public string FareaName
        {
            get;
            set;
        }
        
        public string FdisplayName
        {
            get;
            set;
        }
    }
}
