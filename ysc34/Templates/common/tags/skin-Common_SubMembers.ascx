<%@ Control Language="C#" %>
<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>

<%@ Import Namespace="Hidistro.Core" %>


<li>
    <div>
            <%# Eval("ShowUserName")%><br />
        <em></em>
    </div>
    <div>
        <%#((int)Eval("SubSumOrderTotal")).F2ToString("f0")%>
    </div>
    <div><%#((int)Eval("SubMemberAllSplittin")).F2ToString("f0")%></div>
</li>
