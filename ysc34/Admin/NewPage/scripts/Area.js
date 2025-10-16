var curpagesize = 10, curpageindex = 1, total = 0;
var databox, dataurl;
var showbox, showpager, datanullbox, datanulldom;
$(function () {
    

    ///////////////////////////////

    showbox = $("#datashow");
    showpager = $("#showpager");
    dataurl = $("#dataurl").val();
    datanullbox = showbox;


    curpagesize = parseInt($("#pagesize_dropdown").val());
    //初始数据显示
    ShowListData(showbox, curpageindex, curpagesize, true);
    //每页显示数量
    $("#pagesize_dropdown").on("change", function () {
        var _t = $(this);
        curpagesize = parseInt(_t.val());
        ShowListData(showbox, curpageindex, curpagesize, false);
        if (showpager.HiPaginator("isExist")) {
            showpager.HiPaginator("option", { pageSize: curpagesize });
            showpager.HiPaginator("redraw");
        }
    });
    ///////////////////////////////    
    //databox = $("#datashow");
    //dataurl = $("#dataurl").val();
    //databox.QWRepeater({
    //    tmplId: "#datatmpl",
    //    url: dataurl,
    //    urlParameter: { action: "getarealist" },
    //    event_beforedraw: function (t) {
    //        var opts = t.options;
    //        if (opts.data.rows) {
    //            if (opts.data.rows.length < 1) {
    //                opts.data = null;
    //            }
    //        } else {
    //            opts.data = null;
    //        }
    //        //    t.container.append("<tr><td colspan=\"4\">界面绘制之前</td></tr>");
    //    },
    //    event_drawed: function (t) {
    //        //    t.container.append("<tr><td colspan=\"4\">界面绘制之后</td></tr>");
    //        DataRedraw(databox);
    //    }
    //});

});

function ReloadPageData(pageindex) {/*复位*/    try { var chkall = $("#checkall"); if (chkall) { if (chkall.iCheck) { chkall.iCheck('uncheck'); } chkall.prop("checked", false); } } catch (e) { }
    if (showpager.HiPaginator("isExist")) {
        var _page = showpager;
        var opts = _page.HiPaginator("getOption");
        curpagesize = opts.pageSize;
        curpageindex = pageindex || opts.currentPage;
    }
    ShowListData(showbox, curpageindex, curpagesize, true);
}
function ShowListData(target, page, pagesize, initpagination) {
    page = page || 1;
    pagesize = pagesize || 10;
    if (typeof (initpagination) == "undefined") { initpagination = true; }
    var urldata = {
        page: page, rows: pagesize, action: "getarealist"
    }

    var loadingobj = showLoading(showbox);
    target.empty();
    DataNullHelper.hide(datanullbox);
    $.ajax({
        type: "GET",
        url: dataurl,
        data: urldata,
        dataType: "json",
        success: function (data) {
            var isnodata = true;
            var isshowpage = true;
            var databox = $(target);
            loadingobj.close();
            databox.empty(); DataNullHelper.hide(datanullbox);
            if (data) {
                total = data.total;
                if (total == 0) {
                    isshowpage = false;
                }
                if (data.rows.length > 0) {
                    isnodata = false;
                    databox.html(template('datatmpl', data));
                    DataRedraw(databox);
                }
            }
            if (isnodata) {
                //total = 0;
                DataNullHelper.show(datanullbox);
            }
            curpageindex = page;
            if (initpagination) {
                //初始分页组件
                if (isshowpage) {
                    showpager.HiPaginator({
                        totalCounts: total,
                        pageSize: curpagesize,
                        currentPage: curpageindex,
                        first: '',
                        prev: '<a href="javascript:;" class="page-prev">上一页</a>',
                        next: '<a href="javascript:;" class="page-next">下一页</a>',
                        page: '<a href="javascript:;">{{page}}</a>',
                        last: '',
                        visiblePages: 10,
                        disableClass: 'hide',
                        activeClass: 'page-cur',
                        onPageChange: function (pageindex, type) {
                            //分页回调
                            curpagesize = $("#showpager").HiPaginator("getPagesize");
                            if (type != "init") {
                                ShowListData(showbox, pageindex, curpagesize, false);
                            }
                        }
                    });
                } else {
                    if (showpager.HiPaginator("isExist")) {
                        showpager.HiPaginator("destroy");
                    }
                }
            }
        },
        error: function () {
            loadingobj.close();
            ShowMsg("系统内部异常", false);
        }
    });
}
function DataRedraw(databox) {
    

}

 
//删除
function Post_Deletes(ids) {
    
    var candel = false;
    candel = confirm("确定要执行该删除操作吗？删除后将不可以恢复！");
    if (candel) {
        var pdata = {
            AutoID: ids, action: "DeleteArea"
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
                    ShowListData(showbox, curpageindex, curpagesize, true);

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

 

//关闭并刷新页面数据
function CloseDialogAndReloadData(id) {
    if (id) {
        art.dialog({ id: id }).close();
    } else {
        CloseDialogFrame("", false);
    }
    ShowListData(showbox, curpageindex, curpagesize, true);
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
                ShowListData(showbox, curpageindex, curpagesize, true);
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