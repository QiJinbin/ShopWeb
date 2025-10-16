namespace Hidistro.Entities.NewTwoDev
{
    using Hidistro.Entities;
    using System;
    using System.Runtime.CompilerServices;

    [Serializable, TableName("Rogs_HubeiMember")]
    public class Rogs_HubeiMember
    {
        [FieldType(FieldType.KeyField), FieldType(FieldType.IncrementField)]
        public int UserId { get; set; }

        [FieldType(FieldType.CommonField)]
        public int ReferralUserId { get; set; }

        [FieldType(FieldType.CommonField)]
        public int GradeId { get; set; }

        [FieldType(FieldType.CommonField)]
        public string Username { get; set; }


    }
}
