<%@ Page Language="C#" MasterPageFile="~/Admin/Admin.Master"  AutoEventWireup="true" CodeBehind="Rogs_Smoney_CountList.aspx.cs" Inherits="ysc34.Admin.NewPage.Rogs_Smoney_CountList" %>
<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>
<asp:Content ID="Content1" ContentPlaceHolderID="contentHolder" runat="Server">
    <div class="dataarea mainwidth databody">
        <div class="title">
            <ul class="title-nav">
                <li class="hover"><a href="javascript:void">静态发放</a></li>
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
                        <th style="width: 10%;">推荐人编号</th>
                        <th style="width: 10%;">直推人数</th>
                        <th style="width: 15%;">散下增量(能量部分)</th>
                        <th style="width: 10%;">会员等级</th>
                        <th style="width: 10%;">静态收入</th>
                        <th style="width: 15%;">日期</th>
                        <th style="width: 10%;">状态</th>
                    </tr>
                </thead>
                <tbody id="datashow">
                </tbody>
            </table>
            <!--S Data Template-->
            <script id="datatmpl" type="text/html">
                {{each rows as item index}}
                 
                <tr>
                    <td>{{item.FuserName}}</td>
                    <td>{{item.Freffer}}</td>
                    <td>{{item.FreferrNum}}</td>
                    <td>{{item.FDownNmoney}}</td>
                    <td>{{item.FLevelName}}</td>
                    <td>{{item.Smoney}}</td>
                    <td>{{item.Fday | artex_formatdate:"yyyy-MM-dd HH:mm:ss"}}</td>
                    <td>{{item.FstateName}}</td>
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
        <script src="/admin/NewPage/scripts/Rogs_Smoney_Count.js" type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="validateHolder" runat="Server">
    <style>
        .dataarea .datalist .table-striped th { padding: 15px 0px !important; }
        div .a {float:left;}
    </style>
</asp:Content>
