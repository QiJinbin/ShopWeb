using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 会员
/// </summary>
namespace Hidistro.Entities.NewPage
{
    [Serializable]
    [TableName("aspnet_Members")]
    public class aspnet_Members
    {
        public int AutoID
        {
            get;
            set;
        }

        [FieldType(FieldType.CommonField)]
        public string UserId
        {
            get;
            set;
        }
        
        [FieldType(FieldType.CommonField)]
        public string UserName
        {
            get;
            set;
        }
        [FieldType(FieldType.CommonField)]
        public string RealName
        {
            get;
            set;
        }
        

        [FieldType(FieldType.CommonField)]
        public string CellPhone
        {
            get;
            set;
        }
        public string ischeck
        {
            get;
            set;
        }
    }
}
