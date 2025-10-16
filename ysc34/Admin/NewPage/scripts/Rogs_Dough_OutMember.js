var databox, dataurl;
$(function () {
    databox = $("#datashow");
    dataurl = $("#dataurl").val();
    var vid = GetQueryString("AutoID");
    databox.QWRepeater({
        tmplId: "#datatmpl",
        url: dataurl,
        urlParameter: { AutoID: vid,action: "getmemberlist" },
        event_beforedraw: function (t) {
            var opts = t.options;
            if (opts.data.rows) {
                if (opts.data.rows.length < 1) {
                    opts.data = null;
                }
            } else {
                opts.data = null;
            }
            //    t.container.append("<tr><td colspan=\"4\">界面绘制之前</td></tr>");
        },
        event_drawed: function (t) {
 
            for (var i = 0; i < t.options.data.rows.length; i++) {
                var ischeck = t.options.data.rows[i].ischeck;
                var userid = t.options.data.rows[i].UserId;
                if (ischeck == "是") {
                    $("input[name='CheckBoxGroup'][id='" + userid +"']").iCheck('check');
                }
            }

        }
    });

});
function GetQueryString(name) {
    var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
    var r = window.location.search.substr(1).match(reg);
    if (r != null) return unescape(r[2]); return null;
}
//保存
function Post_submitdata() {
    var membersIds = GeMembersId();
    //if (membersIds.length == 0)
    //    return;
    var candel = false;
    var vmainid = GetQueryString("AutoID");
    candel = confirm("确定要设置黑名单？");
    if (candel) {
        var pdata = {
            MainID: vmainid, UserIDS: membersIds, action: "setoutmembers"
        }
        var loading;
        try {
            loading = showCommonLoading();
        } catch (e) { }
        $.ajax({
            type: "post",
            url: dataurl,
            data: pdata,
            dataType: "json",
            success: function (data) {
                try {
                    loading.close();
                } catch (e) { }
                if (data.success) {
                    ShowMsg(data.message, true);
                    databox.QWRepeater("reload");

                } else {
                    ShowMsg(data.message, false);
                }
            },
            error: function () {
                try {
                    loading.close();
                } catch (e) { }
            }
        });
    }
}
//获取选中的会员ID
function GeMembersId() {
    var v_str = "";

    $("input[type='checkbox'][name='CheckBoxGroup']:checked").each(function (rowIndex, rowItem) {
        v_str += $(rowItem).attr("value") + ",";
    });

    if (v_str.length == 0) {
        //alert("请选择会员");
        return "";
    }
    return v_str.substring(0, v_str.length - 1);
}

 

//关闭并刷新页面数据
function CloseDialogAndReloadData(id) {
    if (id) {
        art.dialog({ id: id }).close();
    } else {
        CloseDialogFrame("", false);
    }
    databox.QWRepeater("reload");
}

//是否显示
function IsDefault(GradeId) {
    var pdata = {
        GradeId: GradeId, action: "isdefault"
    }
    var loading;
    try {
        loading = showCommonLoading();
    } catch (e) { }
    $.ajax({
        type: "post",
        url: dataurl,
        data: pdata,
        dataType: "json",
        success: function (data) {
            try {
                loading.close();
            } catch (e) { }
            if (data.success) {
              databox.QWRepeater("reload");
                } else {
                ShowMsg(data.message, false);
            }
        },
        error: function () {
            try {
                loading.close();
            } catch (e) { }
        }
    });
}