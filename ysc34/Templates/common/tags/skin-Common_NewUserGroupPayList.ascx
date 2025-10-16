<%@ Control Language="C#" %>
<%@ Import Namespace="Hidistro.Core" %>
<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>

<div class="address-box">
     <a  href="#" class="address_left" style="padding-right: 3.0rem;">
                 <span><%#Eval("Farea")%>,第【<%#Eval("Fperiod")%>】期</span>
        <div class="color_6">
            <div style="display:inline-block;width:40%"><%# Eval("Fdaytime") %></div>
            <div style="display:inline-block;width:50%">金额：<span style="color:red"><%# Eval("Thisamount") %></span></div>
        </div>
     </a>

 
</div>

