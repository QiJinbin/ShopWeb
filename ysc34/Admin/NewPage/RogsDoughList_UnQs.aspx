<%@ Page Language="C#"  MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="RogsDoughList_UnQs.aspx.cs" Inherits="ysc34.Admin.NewPage.RogsDoughList_UnQs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="contentHolder" runat="Server">
    <div class="dataarea mainwidth databody">
        <div class="title">
            <ul class="title-nav">
                <li class="hover"><a href="javascript:void">管理</a></li>
                <li><a href="RogsDoughEdit.aspx">添加</a></li>
            </ul>
        </div>

        <!-- 添加按钮-->

        <!--结束-->
        <!--数据列表区域-->
        <div class="datalist clearfix">
            <table class="table table-striped">
                <thead>
                    <tr>
                        <th style="width: 5%;">所在区</th>
                        <th style="width: 15%;">开始时间</th>
                        <th style="width: 15%;">结束时间</th>
                        <th style="width: 8%;">开团时间</th>
                        <th style="width: 8%;">金额</th>
                        <th style="width: 8%;">完成金额</th>
                        <th style="width: 8%;">入金上限</th>
                        <th style="width: 5%;">期数</th>
                        <th style="width: 8%;">是否清算</th>
                        <th style="width: 6%;">状态</th>
                        <th style="width: 8%;">是否显示</th>
                    </tr>
                </thead>
                <tbody id="datashow">
                </tbody>
            </table>
            <!--S Data Template-->
            <script id="datatmpl" type="text/html">
                {{each rows as item index}}
                 
                <tr>
                    <td>{{item.FareaName}}</td>
                    <td>{{item.FstartTimeStr}}</td>
                    <td>{{item.FendTimeStr}}</td>
                    <td>{{item.Ftime}}</td>
                    <td>{{item.Famount}}</td>
                    <td>{{item.Finishamount}}</td>
                    <td>{{item.Fupamount}}</td>
                    <td>{{item.Fperiod}}</td>
                    <td>{{item.FclearName}}</td>
                    <td>{{item.FstateName}}</td>
                    <td>{{item.FdisplayName}}</td>

                    <td>
                        <div class="operation">
                            <span><a href="RogsDoughEdit.aspx?AutoID={{item.AutoID}}">编辑</a></span>
                            <span>
                                <a href="javascript:Post_Deletes({{item.AutoID}})">删除</a>
                            </span>
                        </div>
                    </td>
                </tr>
                {{/each}}
            </script>
            <!--E Data Template-->
        </div>
        <input type="hidden" name="dataurl" id="dataurl" value="/Admin/NewPage/ashx/RogsDough.ashx" />
        <script src="/Utility/artTemplate.js" type="text/javascript"></script>
        <script src="/Utility/QW.Repeater.js" type="text/javascript"></script>
        <script src="/Utility/artTemplate.Helper.Common.js" type="text/javascript"></script>
        <script src="/admin/NewPage/scripts/RogsDough.js" type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="validateHolder" runat="Server">
    <style>
        .dataarea .datalist .table-striped th { padding: 15px 0px !important; }
    </style>
</asp:Content>
