<%@ Page Language="C#" MasterPageFile="~/Admin/Admin.Master"  AutoEventWireup="true" CodeBehind="Rogs_Dmoney_CountList.aspx.cs" Inherits="ysc34.Admin.NewPage.Rogs_Dmoney_CountList" %>
<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>
<asp:Content ID="Content1" ContentPlaceHolderID="contentHolder" runat="Server">
    <div class="dataarea mainwidth databody">
        <div class="title">
            <ul class="title-nav">
                <li class="hover"><a href="javascript:void">奖金发放</a></li>
            </ul>
        </div>

        <!-- 添加按钮-->

        <div class="functionHandleArea clearfix">
            <div class="batchHandleArea">
            <a href="javascript:Post_ffdata();" class="btn btn-primary">奖金发放</a>
            <div class="paginalNum">
                <span>每页显示数量：</span>
                <Hi:PageSizeDropDownList ID="PageSizeDropDownList" runat="server"></Hi:PageSizeDropDownList>
            </div>
          </div>
        </div>
        <!--结束-->
        <!--数据列表区域-->
        <div class="datalist clearfix">
            <table class="table table-striped">
                <thead>
                    <tr>
                        <th style="width: 10%;">会员名称</th>
                        <th style="width: 15%;">等级</th>
                        <th style="width: 15%;">提成</th>
                        <th style="width: 15%;">分红</th>
                       <%-- <th style="width: 15%;">完成推广</th>--%>
                        <th style="width: 15%;">状态</th>
                        <th style="width: 15%;">时间</th>
                    </tr>
                </thead>
                <tbody id="datashow">
                </tbody>
            </table>
            <!--S Data Template-->
            <script id="datatmpl" type="text/html">
                {{each rows as item index}}
                 
                <tr>
                    <td>{{item.Fuser}}</td>
                    <td>{{item.Fplan}}</td>
                    <td>{{item.Dmoney}}</td>
                    <td>{{item.Nmoney}}</td>
                <%--    <td>{{item.Fmoney}}</td>--%>
                    <td>{{item.FstateName}}</td>
                    <td>{{item.Fdaytime | artex_formatdate:"yyyy-MM-dd HH:mm:ss"}}</td>
                </tr>
                {{/each}}
            </script>
            <!--E Data Template-->
            <div class="page">
                <div class="bottomPageNumber clearfix">
                    <div class="pageNumber">
                        <div class="pagination" id="showpager"></div>
                    </div>
                </div>
            </div>
        </div>
        </div>
        <input type="hidden" name="dataurl" id="dataurl" value="/Admin/NewPage/ashx/RogsDough.ashx" />
        <script src="/Utility/artTemplate.js" type="text/javascript"></script>
        <script src="/Utility/QW.Repeater.js" type="text/javascript"></script>
        <script src="/Utility/artTemplate.Helper.Common.js" type="text/javascript"></script>
        <script src="/Utility/Hidistro.HiPaginator.js" type="text/javascript"></script>
        <script src="/Utility/Hidistro.List.Common.js" type="text/javascript"></script>
        <script src="/admin/NewPage/scripts/Rogs_Dmoney_Count.js" type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="validateHolder" runat="Server">
    <style>
        .dataarea .datalist .table-striped th { padding: 15px 0px !important; }
        div .a {float:left;}
    </style>
</asp:Content>
