<%@ Control Language="C#" %>
<%@ Import Namespace="Hidistro.Core" %>
<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>
<div class="address-box">
     <a href="#" class="address_left" style="padding-right: 3.0rem;">
                 <span><%# Eval("Fdaytime")%></span>
        <div class="color_6">
            <div style="display:inline-block;width:15%"><%# Eval("showType")%></div>
            <div style="display:inline-block;width:30%"><%# Eval("showRealName")%></div>
            <div style="display:inline-block;width:45%">发生额：<span style="color:red"><%# Eval("Nmoney")%></span></div>
        </div>
     </a>

 
</div>

