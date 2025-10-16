<%@ Control Language="C#" %>
<%@ Import Namespace="Hidistro.Core" %>
<%@ Register TagPrefix="Hi" Namespace="Hidistro.UI.Common.Controls" Assembly="Hidistro.UI.Common.Controls" %>

<div class="panel panel-default order-list" id="<%# Eval("autoid")%>">

    <div class="panel-body">
        <div class="product_list">
			<div class="product_cont">
				<div class="photo">
					<a href="#" id="test1" class="detailLink">
                        <img src="/Templates/common/images/newtwodev/GroupBuyLeft.jpeg" style="border-width: 0px;">
                    </a>
				</div>
				<div class="cont">
                    <p class="tit"><%# Eval("fareaname")%>【第<%# Eval("Fperiod")%>期】</p>
					<p class="tit"><%# Eval("describe")%></p>
				</div>
			</div>
			<p class="img">
                <img id="rightimg<%# Eval("autoid")%>" src="<%# Eval("statusimg")%>" style="border-width: 0px;">
			</p>
		</div>
    </div>
</div>

