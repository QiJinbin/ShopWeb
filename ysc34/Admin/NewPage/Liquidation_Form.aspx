<%@ Page Language="C#"  MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Liquidation_Form.aspx.cs" Inherits="ysc34.Admin.NewPage.Liquidation_Form" %>

<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>



<%@ Import Namespace="Hidistro.Core" %>

<asp:Content ID="Content1" ContentPlaceHolderID="contentHolder" runat="Server">
    <div class="dataarea mainwidth databody">
        <div class="title">
            <ul class="title-nav">
                <li>
                    <a href="RogsDoughClearList.aspx">奖金核定</a></li>
            </ul>
        </div>
    </div>
    <div class="areacolumn clearfix">
        <div class="columnright">

            <div class="formitem">
                <ul>
                    <li><span class="formitemtitle">计划：</span>
                        <span class="icheck_group">
                            <Hi:PlanDropDownList runat="server" ID="drpArea" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="icheck" />
                            
                        </span>
                    </li>
      
                </ul>
            </div>
            <div class="ml_198">
                <asp:Button ID="btnSubmitMemberRanks" Text="确 定" CssClass="btn btn-primary" runat="server" OnClick="btnSubmitMemberRanks_Click1"  />
               <div id="divPage" style="display:none">
                   <asp:TextBox ID="txtAutoID" CssClass="form_input_m form-control" runat="server"  />
                   <asp:TextBox ID="txtPeriod" CssClass="form_input_m form-control" runat="server"  />
               </div>  
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="validateHolder" runat="Server">
    <script type="text/javascript" language="javascript">
        function LoadPageTitle() {
            $("#spntitle").html("清算");
        }
        $(document).ready(function () { LoadPageTitle(); });
    </script>

</asp:Content>
