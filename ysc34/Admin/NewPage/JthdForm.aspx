<%@ Page Language="C#" MasterPageFile="~/Admin/Admin.Master"  AutoEventWireup="true" CodeBehind="JthdForm.aspx.cs" Inherits="ysc34.Admin.NewPage.JthdForm" %>

<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>



<%@ Import Namespace="Hidistro.Core" %>

<asp:Content ID="Content1" ContentPlaceHolderID="contentHolder" runat="Server">
    <div class="dataarea mainwidth databody">
        <div class="title">
            <ul class="title-nav">
                  <li class="hover"><a href="javascript:void">每日处理</a></li>
            </ul>
        </div>
    </div>
    <div class="areacolumn clearfix">
        <div class="columnright">
            <div class="formitem">
                <ul>
                    <li class="mb_0" style="float:left"><span class="formitemtitle"><em>*</em>账期：</span>
                         <Hi:CalendarPanel runat="server" ID="txtFtime" OnTextChanged="txtFtime_TextChanged"></Hi:CalendarPanel>
                    </li>
                  </ul>
                    

            </div>
            <div class="ml_198">
                <asp:Button ID="btnSubmitMemberRanks" OnClientClick="return PageIsValid();" Text="执行存储过程" CssClass="btn btn-primary" runat="server" OnClick="btnSubmitMemberRanks_Click" />
            </div>
        </div>
    </div>
        <input type="hidden" name="dataurl" id="dataurl" value="/Admin/NewPage/ashx/RogsDough.ashx" />
            <input type="hidden" id="hidval" runat="server" />
        <script src="/Utility/artTemplate.js" type="text/javascript"></script>
        <script src="/Utility/QW.Repeater.js" type="text/javascript"></script>
        <script src="/Utility/artTemplate.Helper.Common.js" type="text/javascript"></script>
        <script src="/Utility/Hidistro.HiPaginator.js" type="text/javascript"></script>
        <script src="/Utility/Hidistro.List.Common.js" type="text/javascript"></script>
        <script src="/admin/NewPage/scripts/RogsDough.js" type="text/javascript"></script>
</asp:Content>

