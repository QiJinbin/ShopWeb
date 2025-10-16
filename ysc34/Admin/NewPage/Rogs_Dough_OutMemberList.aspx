<%@ Page Language="C#" MasterPageFile="~/Admin/Admin.Master"  AutoEventWireup="true" CodeBehind="Rogs_Dough_OutMemberList.aspx.cs" Inherits="ysc34.Admin.NewPage.Rogs_Dough_OutMemberList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="contentHolder" runat="Server">
    <div class="dataarea mainwidth databody">
        <div class="title">
            <ul class="title-nav">
                <li class="hover"><a href="javascript:void">黑名单管理</a></li>
            </ul>
        </div>

        <!-- 添加按钮-->
        <div class="functionHandleArea clearfix">
            <div class="batchHandleArea">
                <ul>
                <li class="batchHandleButton">
                <div class="checkall">
                    <input name="CheckBoxGroupTitle" type="checkbox" class="icheck" id="checkall" />
                </div>
                </li>
                </ul>
          </div>
        </div>
        <!--结束-->
        <!--数据列表区域-->
        <div class="datalist clearfix">
            <table class="table table-striped">
                <thead>
                    <tr>
                        <th style="width: 10%;"></th>
                        <th style="width: 30%;">手机号</th>
                        <th style="width: 30%;">会员实名</th>
                        <th style="width: 30%">是否黑名单</th>
                    </tr>
                </thead>
                <tbody id="datashow">
                </tbody>
            </table>
            <!--S Data Template-->
            <script id="datatmpl" type="text/html">
                {{each rows as item index}}
                 
                <tr>
                    <td>
                        <span class="icheck">
                            <input name="CheckBoxGroup" id='{{item.UserId}}' type="checkbox" value='{{item.UserId}}' />
                        </span>
                    </td>
                    <td>{{item.UserName}}</td>
                    <td>{{item.RealName}}</td>
                    <td>{{item.ischeck}}</td>
                </tr>
                {{/each}}
            </script>
            <!--E Data Template-->
        </div>
             <div class="batchHandleArea mb_20">
                <a href="javascript:Post_submitdata();" class="btn btn-primary">确定</a>
            </div>
        <input type="hidden" name="dataurl" id="dataurl" value="/Admin/NewPage/ashx/RogsDough.ashx" />
        <input runat="server" type="hidden" name="hidid" id="hidid" />
        <script src="/Utility/artTemplate.js" type="text/javascript"></script>
        <script src="/Utility/QW.Repeater.js" type="text/javascript"></script>
        <script src="/Utility/artTemplate.Helper.Common.js" type="text/javascript"></script>
        <script src="/admin/NewPage/scripts/Rogs_Dough_OutMember.js" type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="validateHolder" runat="Server">
    <style>
        .dataarea .datalist .table-striped th { padding: 15px 0px !important; }
        div .a {float:left;}
    </style>
</asp:Content>
