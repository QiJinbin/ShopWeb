<%@ Page Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="MemberGrades.aspx.cs" Inherits="Hidistro.UI.Web.Admin.MemberGrades" %>
<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>
<asp:Content ID="Content1" ContentPlaceHolderID="contentHolder" runat="Server">
    <div class="dataarea mainwidth databody">
        <div class="title">
            <ul class="title-nav">
                <li class="hover"><a href="javascript:void">管理</a></li>
            </ul>
        </div>

        <!-- 添加按钮-->
                <div class="functionHandleArea clearfix">
            <div class="batchHandleArea">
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
                        <th style="width: 5%;">编号</th>
                        <th style="width: 8%;">账期</th>

                        <th style="width: 9%;">总金额</th>
                        <th style="width: 9%;">订单数量</th>
                        <th style="width: 9%;">订单类型</th>
                        <th style="width: 15%;">创建时间</th>
                        <th style="width: 8%;">状态</th>
                        <th style="width: 15%;">清算时间</th>
                        <th >操作</th>
                    </tr>
                </thead>
                <tbody id="datashow">
                </tbody>
            </table>
            <!--S Data Template-->
            <script id="datatmpl" type="text/html">
                {{each rows as item index}}
                 
                <tr>
                    <td>{{item.AutoId}}</td>
                    <td>{{item.Period}}</td>
                    <td>{{item.FAmount}}</td>
                    <td>{{item.OrderSum}}</td>
                    <td>{{item.FType}}</td>
                    <td>{{item.CreateDate}}</td>
                    <td>{{item.FinishState}}</td>
                    <td>{{item.ProcessDate}}</td>


                    <td>
                        <div class="operation">
                            <a href="Liquidation_Form.aspx?AutoID={{item.AutoId}}&Period={{item.Period}}&ClearName={{item.FType}}">核定</a>
                        </div>
                    </td>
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
        <input type="hidden" name="dataurl" id="dataurl" value="/Admin/NewPage/ashx/RogsDough.ashx" />
        <script src="/Utility/artTemplate.js" type="text/javascript"></script>
        <script src="/Utility/QW.Repeater.js" type="text/javascript"></script>
        <script src="/Utility/artTemplate.Helper.Common.js" type="text/javascript"></script>
        <script src="/Utility/Hidistro.HiPaginator.js" type="text/javascript"></script>
        <script src="/Utility/Hidistro.List.Common.js" type="text/javascript"></script>
        <script src="/admin/NewPage/scripts/RogsDoughClear.js" type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="validateHolder" runat="Server">
    <style>
        .dataarea .datalist .table-striped th { padding: 15px 0px !important; }
        div .a {float:left;}
    </style>
</asp:Content>
