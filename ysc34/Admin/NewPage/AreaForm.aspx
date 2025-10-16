<%@ Page Language="C#" MasterPageFile="~/Admin/Admin.Master"  AutoEventWireup="true" CodeBehind="AreaForm.aspx.cs" Inherits="ysc34.Admin.NewPage.AreaForm" %>

<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>



<%@ Import Namespace="Hidistro.Core" %>

<asp:Content ID="Content1" ContentPlaceHolderID="contentHolder" runat="Server">
    <div class="dataarea mainwidth databody">
        <div class="title">
            <ul class="title-nav">
                <li>
                    <a href="AreaList.aspx">管理</a></li>
                <li class="hover"><a href="javascript:void"><span id="spntitle">添加</span></a></li>
            </ul>
        </div>
    </div>
    <div class="areacolumn clearfix">
        <div class="columnright">

            <div class="formitem">
                <ul>
                    <li class="mb_0"><span class="formitemtitle"><em>*</em>区域名称：</span>
                        <asp:TextBox ID="txtFarea" CssClass="form_input_m form-control" runat="server" />
                    </li>
                    <li><span class="formitemtitle">是否显示：</span>
                        <Hi:DisplayRadioButtonList ID="display" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal"  CssClass="icheck" />
                    </li>
                </ul>

            </div>
            <div class="ml_198">
                <asp:Button ID="btnSubmitMemberRanks" OnClientClick="return PageIsValid();" Text="确 定" CssClass="btn btn-primary" runat="server" OnClick="btnSubmitMemberRanks_Click1" />
               <div id="divPage" style="display:none"><asp:TextBox ID="txtPageType" CssClass="form_input_m form-control" runat="server"  /></div>  
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="validateHolder" runat="Server">
    <script type="text/javascript" language="javascript">
        function LoadPageTitle() {
            if ($("#divPage").find("input").length > 0) {
                var txtPageType = $("#divPage").find("input").val();
                if (txtPageType == "add") {
                    $("#spntitle").html("添加")
                } else {
                     $("#spntitle").html("修改")
                }
            }
        }
        $(document).ready(function () { LoadPageTitle(); });
    </script>

</asp:Content>

