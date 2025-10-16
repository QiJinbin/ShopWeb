namespace Hidistro.Entities.NewTwoDev
{
    using Hidistro.Entities;
    using System;
    using System.Runtime.CompilerServices;

    [Serializable, TableName("Rogs_MemberAccount_GetMoney")]
    public class Rogs_MemberAccount_GetMoney
    {
        [FieldType(FieldType.KeyField), FieldType(FieldType.IncrementField)]
        public int AutoID { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? Fuser { get; set; }

        [FieldType(FieldType.CommonField)]
        public decimal Fmoney { get; set; }

        [FieldType(FieldType.CommonField)]
        public decimal Fcharge { get; set; }

        [FieldType(FieldType.CommonField)]
        public int? Faudit { get; set; }

        [FieldType(FieldType.CommonField)]
        public DateTime Fdaytime { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Fmanageruserid { get; set; }

        public string Showaudit { get; set; }
    }
}
