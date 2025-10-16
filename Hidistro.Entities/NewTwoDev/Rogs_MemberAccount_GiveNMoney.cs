namespace Hidistro.Entities.NewTwoDev
{
    using Hidistro.Entities;
    using System;
    using System.Runtime.CompilerServices;

    [Serializable, TableName("Rogs_MemberAccount_GetMoney")]
    public class Rogs_MemberAccount_GiveNMoney
    {
        [FieldType(FieldType.KeyField), FieldType(FieldType.IncrementField)]
        public int AutoID { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? Fusersend { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? Fuserrev { get; set; }

        [FieldType(FieldType.CommonField)]
        public decimal Nmoney { get; set; }

        [FieldType(FieldType.CommonField)]
        public DateTime Fdaytime { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? Finout { get; set; }

        public string sendRealName { get; set; }

        public string revRealName { get; set; }

        public string showRealName { get; set; }

        public string showType { get; set; }
    }
}
