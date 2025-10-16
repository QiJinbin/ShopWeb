<%@ Page Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="AddMemberGrade.aspx.cs" Inherits="Hidistro.UI.Web.Admin.NewPage.RogsDoughEdit" %>

<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>



<%@ Import Namespace="Hidistro.Core" %>

<asp:Content ID="Content1" ContentPlaceHolderID="contentHolder" runat="Server">
    <div class="dataarea mainwidth databody">
        <div class="title">
            <ul class="title-nav">
                <li>
                    <a href="RogsDoughList.aspx">管理</a></li>
                <li class="hover"><a href="javascript:void"><span id="spntitle">添加</span></a></li>
            </ul>
        </div>
    </div>
    <div class="areacolumn clearfix">
        <div class="columnright">

            <div class="formitem">
                <ul>
                    <li><span class="formitemtitle">所在区域：</span>
                        <span class="icheck_group">
                            <Hi:AreaDropDownList runat="server" ID="drpArea" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="icheck" />
                        </span>
                    </li>
                    <li class="mb_0" style="float:left"><span class="formitemtitle"><em>*</em>开团时间：</span>
                         <Hi:CalendarPanel runat="server" ID="txtFtime"></Hi:CalendarPanel>
                    </li>
                  
                    <li class="mb_0"><span class="formitemtitle"><em>*</em>金额：</span>
                        <asp:TextBox ID="txtFamount" CssClass="form_input_m form-control" runat="server" />
                    </li>
                    <li class="mb_0"><span class="formitemtitle"><em>*</em>入金上限：</span>
                        <asp:TextBox ID="txtFupamount" CssClass="form_input_m form-control" runat="server" />
                    </li>
                     <li style="display:none" class="mb_0"><span class="formitemtitle"><em>*</em>期数：</span>
                        <asp:TextBox ID="txtFperiod" CssClass="form_input_m form-control" runat="server" />
                    </li>
                    <li class="mb_0"><span class="formitemtitle">状态：</span>
                        <Hi:StateRadioButtonList ID="state" runat="server" RepeatLayout="Flow"  RepeatDirection="Horizontal"  CssClass="icheck" />
                    </li>
                    <li class="mb_0"><span class="formitemtitle">是否显示：</span>
                        <Hi:DisplayRadioButtonList ID="display" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal"  CssClass="icheck" />
                    </li>
                    <li class="mb_0"><span class="formitemtitle"><em>*</em>交易时间段一：</span>
                        <asp:TextBox ID="txtpaytime1" CssClass="form_input_m form-control" runat="server" placeholder ="24小时制格式(时:分)" />
                    </li>
                     <li class="mb_0"><span class="formitemtitle"><em>*</em>交易时间段二：</span>
                        <span class="formitemtitle"><asp:TextBox ID="txtpaytime2" CssClass="form_input_m form-control" runat="server" placeholder ="24小时制格式(时:分)" /></span>
                    </li>
                     <li class="mb_0"><span class="formitemtitle"><em>*</em>交易时间段三：</span>
                        <span class="formitemtitle"><asp:TextBox ID="txtpaytime3" CssClass="form_input_m form-control" runat="server" placeholder ="24小时制格式(时:分)" /></span>
                    </li>
                </ul>

            </div>
            <div class="ml_198">
                <asp:Button ID="btnSubmitMemberRanks" OnClientClick="return PageIsValid();" Text="确 定" CssClass="btn btn-primary" runat="server" />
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
    <style type="text/css">
        ul li{
            list-style-type:none;
        }
    </style>
</asp:Content>
