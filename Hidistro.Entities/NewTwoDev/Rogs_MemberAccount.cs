namespace Hidistro.Entities.NewTwoDev
{
    using Hidistro.Entities;
    using System;
    using System.Runtime.CompilerServices;

    [Serializable, TableName("Rogs_MemberAccount")]
    public class Rogs_MemberAccount
    {
        [FieldType(FieldType.KeyField), FieldType(FieldType.IncrementField)]
        public int Fuser { get; set; }

        [FieldType(FieldType.CommonField)]
        public decimal Fmoney { get; set; }

        [FieldType(FieldType.CommonField)]
        public decimal Nmoney { get; set; }

        [FieldType(FieldType.CommonField)]
        public decimal Dmoney { get; set; }

        [FieldType(FieldType.CommonField)]
        public decimal Smoney { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Fcash { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Fdisplay { get; set; }

        [FieldType(FieldType.CommonField)]
        public int Medal { get; set; }
    }
}
