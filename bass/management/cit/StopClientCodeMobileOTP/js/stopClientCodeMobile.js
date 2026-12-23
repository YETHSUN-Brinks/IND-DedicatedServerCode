//---------------- 
var dailyrunids;
var delay;
var trendLimit;
var OTPVerifyStopID;
var OTPApproveRejectStopID;
var OTPDeleteStopID;
var activeAjaxConnections = 0;
var isFirstTimeLoad = true;
$(function () {
    setTimeout(CheckAjax, 100);
    setTimeout(DoNotCall, 100);
});
function DoNotCall() {
    isFirstTimeLoad: false;
}
function CheckAjax() {
    if (activeAjaxConnections === 0) {
        $(".StopLoaderGIF").hide();
    }
    else {
        $(".StopLoaderGIF").show();
    }
    setTimeout(CheckAjax, 150);
}

$(document).ready(function () {
    bindStopClientCodeData();
    $("#ddlBilling").change(function () {
        var billtocustomerid = $('#ddlBilling option:selected').val();
        $.ajax({
            type: "POST",
            url: 'StopClientCodeMobileOTP.aspx/GetServiceCustomer',
            data: '{billtocustomerid:"' + billtocustomerid + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.d === "-1") {
                    window.location.href = "logout.aspx";
                }
                else {
                    var BillingList = JSON.parse(response.d);
                    $("#ddlService").empty();
                    $("#ddlStop").empty();
                    if (BillingList.length !== 0) {
                        $("#ddlStop").empty();
                        var options0 = "<option value=''>Select Stop</option>";
                        $("#ddlStop").append(options0);
                        var options = "<option value=''>Select Service Customer</option>";
                        $("#ddlService").append(options);
                        for (var j = 0; j < BillingList.length; j++) {
                            var bil = "";
                            bil = '<option value=' + BillingList[j].customerid + '>' + BillingList[j].customername + '</option>';
                            $("#ddlService").append(bil);
                        }
                    }
                    else {
                        $("#ddlService").empty();
                        var options01 = "<option value=''>Select Service Customer</option>";
                        $("#ddlService").append(options01);
                        $("#ddlStop").empty();
                        var options02 = "<option value=''>Select Stop</option>";
                        $("#ddlStop").append(options02);
                    }
                }
                activeAjaxConnections--;
            },
            error: function (xhr) {
                activeAjaxConnections--;
                //alert("Contact to admin");
                //$.ajaxSetup({
                //    error: function (xhr, status, err) {
                if (xhr.status === 0) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 401) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 408) {
                    window.location.href = "logout.aspx";
                }
                //error: function(xhr, statusText, errorThrown) { alert(xhr.status); }
                //});
            },
            beforeSend: function (xhr) {
                activeAjaxConnections++;
            }
        });
    });


    $("#ddlBilling1").change(function () {
        var billtocustomerid = $('#ddlBilling1 option:selected').val();
        $.ajax({
            type: "POST",
            url: 'StopClientCodeMobileOTP.aspx/GetServiceCustomer',
            data: '{billtocustomerid:"' + billtocustomerid + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.d === "-1") {
                    window.location.href = "logout.aspx";
                }
                else {
                    var BillingList = JSON.parse(response.d);
                    $("#ddlService1").empty();
                    $("#txtStopName").val('');
                    if (BillingList.length !== 0) {
                        var options = "<option value=''>Select Service Customer</option>";
                        $("#ddlService1").append(options);
                        for (var j = 0; j < BillingList.length; j++) {
                            var bil = "";
                            bil = '<option value=' + BillingList[j].customerid + '>' + BillingList[j].customername + '</option>';
                            $("#ddlService1").append(bil);
                        }
                    }
                    else {
                        $("#ddlService1").empty();
                        var options01 = "<option value=''>Select Service Customer</option>";
                        $("#ddlService1").append(options01);
                    }
                }
                activeAjaxConnections--;
            },
            error: function (xhr) {
                activeAjaxConnections--;
                //alert("Contact to admin");
                if (xhr.status === 0) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 401) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 408) {
                    window.location.href = "logout.aspx";
                }
            },
            beforeSend: function (xhr) {
                activeAjaxConnections++;
            }
        });
    });


    $("#ddlBranch").change(function () {
        $("#ddlStop").empty();
        var options = "<option value=''>Select Stop</option>";
        $("#ddlStop").append(options);
        $('#ddlBilling').val('');
        $('#ddlService').val('');
        $('#ddlStop').val('');

    });


    $("#ddlBranch1").change(function () {
        $('#ddlBilling1').val('');
        $('#ddlService1').val('');
        $('#txtStopName').val('');

    });
    $("#ddlService").change(function () {
        var billtocustomerid = $('#ddlBilling option:selected').val();
        var branchid = $('#ddlBranch option:selected').val();
        var customerid = $('#ddlService option:selected').val();
        $.ajax({
            type: "POST",
            url: 'StopClientCodeMobileOTP.aspx/GetStopForClientCodeMobile',
            data: '{billtocustomerid:"' + billtocustomerid + '",branchid:"' + branchid + '",customerid:"' + customerid + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.d === "-1") {
                    window.location.href = "logout.aspx";
                }
                else {
                    var BillingList = JSON.parse(response.d);
                    if (BillingList.length !== 0) {
                        $("#ddlStop").empty();
                        var options = "<option value=''>Select Stop</option>";
                        $("#ddlStop").append(options);
                        for (var j = 0; j < BillingList.length; j++) {
                            var bil = "";
                            bil = '<option value=' + BillingList[j].stopid + '>' + BillingList[j].stopname + '</option>';
                            $("#ddlStop").append(bil);
                        }
                    }
                    else {
                        $("#ddlStop").empty();
                        var options1 = "<option value=''>Select Stop</option>";
                        $("#ddlStop").append(options1);
                    }
                }
                activeAjaxConnections--;
            },
            error: function (xhr) {
                activeAjaxConnections--;
                // alert("Contact to admin");
                if (xhr.status === 0) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 401) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 408) {
                    window.location.href = "logout.aspx";
                }
            },
            beforeSend: function (xhr) {
                activeAjaxConnections++;
            }
        });
    });

});

//$(window).load(function () {
//    alert("window load occurred!");
//E8D35D12-1FBD-4C7B-98D6-8C280497B33A
//});

function bindStopForHeader_OTP(stopHeader) {
    if (stopHeader.stopHeaderClass !== null) {
        var HeaderData = stopHeader.stopHeaderClass.StopForHeaderList;
        if (HeaderData.length !== 0) {
            var IsApproveAllowed1 = "";
            var IsDeleteAllowed1 = "";
            var IsAddAllowed1 = "";
            var IsEditAllowed1 = "";
            var IsDeleteAllowed = stopHeader.otp.IsDeleteAllowed;
            var IsApproveAllowed = stopHeader.otp.IsApproveAllowed;
            var IsAddAllowed = stopHeader.otp.IsAddAllowed;
            var IsEditAllowed = stopHeader.otp.IsEditAllowed;
            $("#tbodyStopForHeader").empty();
            if (IsApproveAllowed !== 1) {
                IsApproveAllowed1 = "IsApproveAllowed";
            }
            else {
                IsApproveAllowed1 = "";
            }
            if (IsApproveAllowed !== 1) {
                IsApproveAllowed1 = "IsApproveAllowed";
            }
            else {
                IsApproveAllowed1 = "";
            }
            if (IsAddAllowed !== 1) {
                IsAddAllowed1 = "IsAddAllowed";
            }
            else {
                IsAddAllowed1 = "";
            }
            if (IsEditAllowed !== 1) {
                IsEditAllowed1 = "IsEditAllowed";
            }
            else {
                IsEditAllowed1 = "";
            }
            if (IsDeleteAllowed !== 1) {
                IsDeleteAllowed1 = "IsDeleteAllowed";
            }
            else {
                IsDeleteAllowed1 = "";
            }
            for (var r = 0; r < HeaderData.length; r++) {
                var bind2 = "";
                var switchClass = "";
                var checkedStatus, approve = "";
                var approveCLS = "";
                var stopdesc = "";
                var isOTPVerified = HeaderData[r].isOTPVerified;
                var isApproved = HeaderData[r].isApproved;
                var stopdesc1 = HeaderData[r].stopdesc;
                if (isOTPVerified === 0) {
                    switchClass = "";
                    checkedStatus = "";
                }
                else {
                    switchClass = "disabledSwitch";
                    checkedStatus = "checked";
                }
                if (isApproved === 0) {
                    approve = "";
                }
                else {
                    approveCLS = "disabledSwitch1";
                    approve = "disabledSwitch";
                }
                if (stopdesc1.length > 40) {
                    stopdesc = stopdesc1.substring(0, 40) + "...";
                }
                else {
                    stopdesc = stopdesc1;
                }

                bind2 += '<tr><td class="hdndisplay1">' + HeaderData[r].stopid + '</td><td class="StopDataView""><a href="#" onclick="getStopCLientCodeMobileData(' + HeaderData[r].stopid + ')"><span class="badge badge-danger">' + HeaderData[r].stopname + '</span></a></td><td>' + HeaderData[r].billtocustomer + '</td><td>' + HeaderData[r].customername + '</td><td>' + HeaderData[r].branchname + '</td><td title="' + stopdesc1 + '">' + stopdesc + '</td>';
                bind2 += '<td class="thOTP"><div class="onoffswitch not-allowed ' + switchClass + ' ' + IsEditAllowed1 + '"><input type="checkbox" name="onoffswitch" class="onoffswitch-checkbox" id="onoffswitchHeader_' + r + '" onclick="cbChange(this, ' + HeaderData[r].stopid + ')" ' + checkedStatus + '><label class="onoffswitch-label" for="onoffswitchHeader_' + r + '"><span class="onoffswitch-inner"></span><span class="onoffswitch-switch"></span></label></div></td>';
                bind2 += '<td class="thOTP"><div class="StopHeaderOption"> <div class="btnDeleteData ' + approve + '"><a href="#" class="icoClose ' + approveCLS + ' ' + IsApproveAllowed1 + '" title="Approve" onclick="approveChange(' + HeaderData[r].stopid + ')"><i class="fa fa-thumbs-o-up"></i></a></div><div class="btnDeleteData"><a href="#" class="icoClose ' + IsDeleteAllowed1 + '" title="Delete/Replace" onclick="stopDeleteChange(' + HeaderData[r].stopid + ')"><i class="fa fa-close"></i></a></div></div></td></tr>';
                $("#tbodyStopForHeader").append(bind2);
            }
            $(".pageIndex").remove();
            StopForHeader_Pegination(stopHeader.stopHeaderClass.countAll);

        }
        else {
            $(".pageIndex").remove();
            $("#tbodyStopForHeader").empty();
            var emptyRoute = '<tr> <td colspan="7" valign="bottom" style="text-align: center">No Record Found</td></tr>';
            $("#tbodyStopForHeader").append(emptyRoute);
        }
    }
}

function StopForHeader_Pegination(countAll) {
    $('.pageIndex').remove();
    var NavA = '#OTPNavID a';
    var NavAfirst = '#OTPNavID a:first';
    //$("#topOTPList").after('<div class="pageIndex row"><div class="col-sm-7"><p><b>Total Record ' + countAll + '</b></p></div><div class="dataTables_peginate col-sm-5"><ul class="pegination pull-right" style="display: flex !important;" id="OTPNavID"></ul></div></div>');
    $("#topOTPList").after('<div class="pageIndex row"><div class="col-sm-2"><p><b>Total Record ' + countAll + '</b></p></div><div class="dataTables_peginate col-sm-10" style="overflow:auto"><ul class="list-inline" style="display: flex !important;" id="OTPNavID"></ul></div></div>');
    var rowsShown = $("#txtPagination").val().trim();
    var rowsTotal = countAll;
    var numPages = rowsTotal / rowsShown;
    for (i = 0; i < numPages; i++) {
        var pageNum = i + 1;
        $("#OTPNavID").append('<li class="paginate_button"><a class="page-link" href="#" rel="' + i + '">' + pageNum + '</a></li>');
    }
    $(NavAfirst).addClass('active');
    $(NavA).bind('click', function () {
        $(NavA).removeClass('active');
        $(this).addClass('active');
        // --------- Pagination
        var navID = '#navDiv';
        var PageNum = $(this).html();
        var PageSize = $("#txtPagination").val().trim();
        $(this).addClass('active');
        var currPage = $(this).attr('rel');
        var startItem = currPage * PageSize;
        var endItem = parseFloat(startItem) + parseFloat(PageSize);
        // --------- End Pagination
        var billtocustomerid = $('#ddlBilling1 option:selected').val();
        var branchid = $('#ddlBranch1 option:selected').val();
        var customerid = $('#ddlService option:selected').val();
        if (branchid === null || branchid === "") {
            branchid = 0;
        }
        //if (branchid !== "" && billtocustomerid === "") {
        //    branchid = 0;
        //}
        //else if (branchid === "" && billtocustomerid !== "") {
        //    billtocustomerid = 0;
        //}
        //else if (branchid !== "" && billtocustomerid !== "" && customerid === "") {
        //    customerid = 0;
        //    branchid = 0;
        //    billtocustomerid = 0;
        //}
        if (billtocustomerid === null || billtocustomerid === "") {
            billtocustomerid = 0;
        }
        if (customerid === "" || customerid === null) {
            customerid = 0;
        }
        var stopname = $('#txtStopName').val();

        $.ajax({
            type: "POST",
            url: 'StopClientCodeMobileOTP.aspx/searchStopForHeader_OTP',
            data: '{branchid:' + branchid + ',billtocustomerid:' + billtocustomerid + ',customerid:' + customerid + ',stopname:"' + stopname + '",PageNum:"' + PageNum + '",PageSize:"' + PageSize + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.d === "-1") {
                    window.location.href = "logout.aspx";
                }
                else {
                    var results = JSON.parse(response.d);
                    var HeaderData = results.stopHeaderClass.StopForHeaderList;
                    if (HeaderData.length !== 0) {
                        var IsApproveAllowed1 = "";
                        var IsDeleteAllowed1 = "";
                        var IsAddAllowed1 = "";
                        var IsEditAllowed1 = "";
                        var IsDeleteAllowed = results.otp.IsDeleteAllowed;
                        var IsApproveAllowed = results.otp.IsApproveAllowed;
                        var IsAddAllowed = results.otp.IsAddAllowed;
                        var IsEditAllowed = results.otp.IsEditAllowed;
                        $("#tbodyStopForHeader").empty();
                        if (IsApproveAllowed !== 1) {
                            IsApproveAllowed1 = "IsApproveAllowed";
                        }
                        else {
                            IsApproveAllowed1 = "";
                        }
                        if (IsApproveAllowed !== 1) {
                            IsApproveAllowed1 = "IsApproveAllowed";
                        }
                        else {
                            IsApproveAllowed1 = "";
                        }
                        if (IsAddAllowed !== 1) {
                            IsAddAllowed1 = "IsAddAllowed";
                        }
                        else {
                            IsAddAllowed1 = "";
                        }
                        if (IsEditAllowed !== 1) {
                            IsEditAllowed1 = "IsEditAllowed";
                        }
                        else {
                            IsEditAllowed1 = "";
                        }
                        if (IsDeleteAllowed !== 1) {
                            IsDeleteAllowed1 = "IsDeleteAllowed";
                        }
                        else {
                            IsDeleteAllowed1 = "";
                        }
                        for (var r = 0; r < HeaderData.length; r++) {
                            var bind2 = "";
                            var switchClass = "";
                            var checkedStatus, approve = "";
                            var approveCLS = "";
                            var isOTPVerified = HeaderData[r].isOTPVerified;
                            var isApproved = HeaderData[r].isApproved;
                            if (isOTPVerified === 0) {
                                switchClass = "";
                                checkedStatus = "";
                            }
                            else {
                                switchClass = "disabledSwitch";
                                checkedStatus = "checked";
                            }
                            if (isApproved === 0) {
                                approve = "";
                            }
                            else {
                                approveCLS = "disabledSwitch1";
                                approve = "disabledSwitch";
                            }

                            bind2 += '<tr><td class="hdndisplay1">' + HeaderData[r].stopid + '</td><td class="StopDataView""><a href="#" onclick="getStopCLientCodeMobileData(' + HeaderData[r].stopid + ')"><span class="badge badge-danger">' + HeaderData[r].stopname + '</span></a></td><td>' + HeaderData[r].billtocustomer + '</td><td>' + HeaderData[r].customername + '</td><td>' + HeaderData[r].branchname + '</td><td>' + HeaderData[r].stopdesc + '</td>';
                            bind2 += '<td class="thOTP"><div class="onoffswitch not-allowed ' + switchClass + ' ' + IsEditAllowed1 + '"><input type="checkbox" name="onoffswitch" class="onoffswitch-checkbox" id="onoffswitchHeader_' + r + '" onclick="cbChange(this, ' + HeaderData[r].stopid + ')" ' + checkedStatus + '><label class="onoffswitch-label" for="onoffswitchHeader_' + r + '"><span class="onoffswitch-inner"></span><span class="onoffswitch-switch"></span></label></div></td>';
                            bind2 += '<td class="thOTP"><div class="StopHeaderOption"> <div class="btnDeleteData ' + approve + '"><a href="#" class="icoClose ' + approveCLS + ' ' + IsApproveAllowed1 + '" title="Approve" onclick="approveChange(' + HeaderData[r].stopid + ')"><i class="fa fa-thumbs-o-up"></i></a></div><div class="btnDeleteData"><a href="#" class="icoClose ' + IsDeleteAllowed1 + '" title="Delete/Replace" onclick="stopDeleteChange(' + HeaderData[r].stopid + ')"><i class="fa fa-close"></i></a></div></div></td></tr>';
                            $("#tbodyStopForHeader").append(bind2);
                        }

                    }
                    else {
                        $("#tbodyStopForHeader").empty();
                        var emptyRoute = '<tr> <td colspan="7" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                        $("#tbodyStopForHeader").append(emptyRoute);
                    }
                    //var stopHeaderData = results.StopForHeaderList;
                    //bindStopForHeader_OTP(stopHeaderData);
                    //$("#panelSearch1").slideToggle("fast");
                }
                activeAjaxConnections--;
            },
            error: function (xhr) {
                activeAjaxConnections--;
                if (xhr.status === 0) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 401) {
                    window.location.href = "logout.aspx";
                }
                else if (xhr.status === 408) {
                    window.location.href = "logout.aspx";
                }
            },
            beforeSend: function (xhr) {
                activeAjaxConnections++;
            }
        });
    });
}

function getStopCLientCodeMobileData(stopid) {
    $("#ModelStopDataView").addClass("md-show");
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/getStopCLientCodeMobileData',
        data: '{stopid:"' + stopid + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var stopData = JSON.parse(response.d);
                var MobileData = stopData.MobileList;
                var EmailData = stopData.EmailList;
                if (MobileData.length !== 0) {
                    $("#tbodyStopCLientCodeMobileData").empty();
                    for (var r = 0; r < MobileData.length; r++) {
                        var bind2 = "";
                        bind2 += '<tr><td class="hdndisplay1">' + MobileData[r].StopClientCodeMobileHeaderId + '</td><td class="hdndisplay1">' + MobileData[r].stopid + '</td><td class="StopDataView"><span class="badge badge-danger">' + MobileData[r].stopname + '</td><td>' + MobileData[r].stopdesc + '</td><td>' + MobileData[r].clientcode + '</td>';
                        bind2 += '<td>' + MobileData[r].seq + '</td><td>' + MobileData[r].personname + '</td><td>' + MobileData[r].mobileno + '</td><td>' + MobileData[r].status + '</td><td><span class="badge badge-success">' + MobileData[r].isOTPVerified + '</span></td></tr>';
                        $("#tbodyStopCLientCodeMobileData").append(bind2);
                    }
                }
                else {
                    $("#tbodyStopCLientCodeMobileData").empty();
                    var emptyRoute = '<tr> <td colspan="10" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyStopCLientCodeMobileData").append(emptyRoute);
                }

                if (EmailData.length !== 0) {
                    $("#tbodyStopClientCodeEmailData").empty();
                    for (var i = 0; i < EmailData.length; i++) {
                        var bind1 = "";
                        bind1 += '<tr><td class="hdndisplay1">' + EmailData[i].StopClientCodeMobileHeaderId + '</td><td class="hdndisplay1">' + EmailData[i].stopid + '</td><td class="StopDataView"><span class="badge badge-danger">' + EmailData[i].stopname + '</td><td>' + EmailData[i].stopdesc + '</td><td>' + EmailData[i].clientcode + '</td>';
                        bind1 += '<td>' + EmailData[i].seq + '</td><td>' + EmailData[i].emailID + '</td><td>' + EmailData[i].status + '</td><td><span class="badge badge-success">' + EmailData[i].isOTPVerified + '</span></td></tr>';
                        $("#tbodyStopClientCodeEmailData").append(bind1);
                    }
                }
                else {
                    $("#tbodyStopClientCodeEmailData").empty();
                    var emptyRoute1 = '<tr> <td colspan="10" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyStopClientCodeEmailData").append(emptyRoute1);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });

}


function searchStopForHeader_OTP() {
    var PageNum = 1;
    var PageSize = $("#txtPagination").val();
    var billtocustomerid = $('#ddlBilling1 option:selected').val();
    if (billtocustomerid === null || billtocustomerid === "") {
        billtocustomerid = 0;
    }
    var branchid = $('#ddlBranch1 option:selected').val();
    if (branchid === "" || branchid === null) {
        alert("Please Select Branch");
        return false;
    }
    var customerid = $('#ddlService option:selected').val();
    if (customerid === "" || customerid === null) {
        customerid = 0;
    }
    var stopname = $('#txtStopName').val();

    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/searchStopForHeader_OTP',
        data: '{branchid:"' + branchid + '",billtocustomerid:"' + billtocustomerid + '",customerid:"' + customerid + '",stopname:"' + stopname + '",PageNum:"' + PageNum + '",PageSize:"' + PageSize + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var results = JSON.parse(response.d);
                var stopHeaderData = results;
                bindStopForHeader_OTP(stopHeaderData);
                $("#panelSearch1").slideToggle("fast");
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });

}



//Search Header Data
function searchStopForOTP_Header() {
    var PageNum = 1;
    var PageSize = $("#txtPagination").val();
    var billtocustomerid = $('#ddlBilling1 option:selected').val();
    if (billtocustomerid === null || billtocustomerid === "") {
        billtocustomerid = 0;
    }
    var branchid = $('#ddlBranch1 option:selected').val();
    if (branchid === "" || branchid === null) {
        branchid = 0;
        //alert("Please Select Branch");
        //return false;
    }
    var customerid = $('#ddlService option:selected').val();
    if (customerid === "" || customerid === null) {
        customerid = 0;
    }
    var stopname = $('#txtStopName').val();

    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/searchStopForHeader_OTP',
        data: '{branchid:"' + branchid + '",billtocustomerid:"' + billtocustomerid + '",customerid:"' + customerid + '",stopname:"' + stopname + '",PageNum:"' + PageNum + '",PageSize:"' + PageSize + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var results = JSON.parse(response.d);
                var stopHeaderData = results;
                bindStopForHeader_OTP(stopHeaderData);
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            // alert("Contact to admin");
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });

}

//- Approve
function approveChange(stopid) {
    $("#ModelApproveWindow").addClass("md-show");
    var mobile = "";
    GetNotApprovedOTPStop(stopid, mobile);
}

function GetNotApprovedOTPStop(stopid, mobile) {
    OTPApproveRejectStopID = stopid;
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/GetNotApprovedOTPStop',
        data: '{stopid:"' + stopid + '",mobile:"' + mobile + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var verify = JSON.parse(response.d);
                var nonOTPVerify = verify.otpMobileList;
                var EmailVerify = verify.otpEmailList;
                if (nonOTPVerify.length !== 0) {
                    $("#tbodyMobileApprove").empty();
                    for (var r = 0; r < nonOTPVerify.length; r++) {
                        var bind2 = "";
                        bind2 += '<tr><td><input type="checkbox" name="replacement" class="form-control replacement" id=""></td><td>' + nonOTPVerify[r].seq + '</td><td class="hdndisplay1">' + nonOTPVerify[r].StopClientCodeMobileHeaderId + '</td><td class="hdndisplay1">' + nonOTPVerify[r].stopid + '</td><td class="hdndisplay1">' + nonOTPVerify[r].stopClientCodeMobileOPTId + '</td><td>' + nonOTPVerify[r].stopname + '</td><td>' + nonOTPVerify[r].clientcode + '</td><td>' + nonOTPVerify[r].personname + '</td><td>' + nonOTPVerify[r].mobileno + '</td>';
                        bind2 += '<td class="thOTP"><div style="display: flex"><div class="btnDeleteData"><a href="#" class="icoApprove" title="Approve" onclick="ApproveClientCodeOTP(this,' + nonOTPVerify[r].stopid + ',1)"><i class="fa fa-thumbs-o-up"></i></a></div><div class="btnDeleteData"><a href="#" class="icoReject" title="Reject" onclick="RejectClientCodeOTP(this,' + nonOTPVerify[r].stopid + ',1)"><i class="fa fa-thumbs-o-down"></i></a></div></div></td>';
                        $("#tbodyMobileApprove").append(bind2);
                    }
                }
                else {
                    $("#tbodyMobileApprove").empty();
                    var emptyRoute = '<tr> <td colspan="10" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyMobileApprove").append(emptyRoute);
                }

                if (EmailVerify.length !== 0) {
                    $("#tbodyEmailApprove").empty();
                    for (var i = 0; i < EmailVerify.length; i++) {
                        var bind1 = "";
                        bind1 += '<tr><td><input type="checkbox" name="replacement" class="form-control replacement" id=""></td><td>' + EmailVerify[i].seq + '</td><td class="hdndisplay1">' + EmailVerify[i].StopClientCodeMobileHeaderId + '</td><td class="hdndisplay1">' + EmailVerify[i].stopid + '</td><td class="hdndisplay1">' + EmailVerify[i].stopClientCodeEmailOPTId + '</td><td>' + EmailVerify[i].stopname + '</td><td>' + EmailVerify[i].clientcode + '</td><td>' + EmailVerify[i].emailID + '</td>';
                        bind1 += '<td class="thOTP"><div style="display: flex"><div class="btnDeleteData"><a href="#" class="icoApprove" title="Approve" onclick="ApproveClientCodeEmailOTP(this,' + EmailVerify[i].stopid + ',2)"><i class="fa fa-thumbs-o-up"></i></a></div><div class="btnDeleteData"><a href="#" class="icoReject" title="Reject" onclick="RejectClientCodeOTPEmail(this,' + EmailVerify[i].stopid + ',2)"><i class="fa fa-thumbs-o-down"></i></a></div></div></td>';
                        $("#tbodyEmailApprove").append(bind1);
                    }
                }
                else {
                    $("#tbodyEmailApprove").empty();
                    var emptyRoute1 = '<tr> <td colspan="9" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyEmailApprove").append(emptyRoute1);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            //alert("Contact to admin");
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}
function searchApproveRejectData() {
    var mobile = $("#txtApproveReject").val();
    var stopID = OTPApproveRejectStopID;
    GetNotApprovedOTPStop(stopID, mobile);
}

function icoApproveAll() {
    var status = "Approve";
    var mobileCount = $('.tableApproveReject input:checkbox:checked').length;
    var emailCount = $('.tableApproveRejectEmail input:checkbox:checked').length;
    if (mobileCount > 0 && emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (mobileCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (emailCount === 0 && mobileCount === 0) {
        //SubmitApproveRejectClient(status
        alert("No any pending record are left for Approve");
    }
    else {
        alert("Please select checkbox for Approve");
    }
}

function icoRejectAll() {
    var status = "reject";
    var mobileCount = $('.tableApproveReject input:checkbox:checked').length;
    var emailCount = $('.tableApproveRejectEmail input:checkbox:checked').length;
    if (mobileCount > 0 && emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (mobileCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (emailCount === 0 && mobileCount === 0) {
        //SubmitApproveRejectClient(status
        alert("No any pending record are left for Reject");
    }
    else {
        alert("Please select checkbox for Reject");
    }
}

function ApproveClientCodeOTP(current, stopid, typeID) {
    debugger;
    var status = "Approve";
    var mobileCount = $('.tableApproveReject input:checkbox:checked').length;
    var emailCount = $('.tableApproveRejectEmail input:checkbox:checked').length;
    if (typeID === 1) {
        $('.tableApproveRejectEmail input:checkbox').prop('checked', false);
    }
    if (mobileCount > 0 && emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (mobileCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else {
        alert("Please select checkbox for Approve");
    }
}

function ApproveClientCodeEmailOTP(current, stopid, typeID) {
    debugger;
    var status = "Approve";
    var mobileCount = $('.tableApproveReject input:checkbox:checked').length;
    var emailCount = $('.tableApproveRejectEmail input:checkbox:checked').length;
    if (typeID === 2) {
        $('.tableApproveReject input:checkbox').prop('checked', false);
    }
    if (mobileCount > 0 && emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (mobileCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else {
        alert("Please select checkbox for Approve");
    }
}
function RejectClientCodeOTP(current, stopid, typeID) {
    var status = "reject";
    var mobileCount = $('.tableApproveReject input:checkbox:checked').length;
    var emailCount = $('.tableApproveRejectEmail input:checkbox:checked').length;
    if (typeID === 1) {
        $('.tableApproveRejectEmail input:checkbox').prop('checked', false);
    }
    if (mobileCount > 0 && emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (mobileCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else {
        alert("Please select checkbox for Reject");
    }
}

function RejectClientCodeOTPEmail(current, stopid, typeID) {
    var status = "reject";
    var mobileCount = $('.tableApproveReject input:checkbox:checked').length;
    var emailCount = $('.tableApproveRejectEmail input:checkbox:checked').length;
    if (typeID === 2) {
        $('.tableApproveReject input:checkbox').prop('checked', false);
    }
    if (mobileCount > 0 && emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (mobileCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (emailCount > 0) {
        SubmitApproveRejectClient(status);
    }
    else if (mobileCount === 0 && emailCount === 0) {
        alert("Please select checkbox for Reject");
    }
    else {
        alert("No Any Pending Approval");
    }
}



function SubmitApproveRejectClient(status) {
    var ApproveData = new Array();
    var stopid = "";
    //$(".tableApproveReject input[type=checkbox]:checked").each(function () {
    $(".tableApproveReject td:first-child input:checkbox:checked").each(function () {
        var row = $(this).closest("tr")[0];
        var Approve = {};
        Approve.StopClientCodeMobileHeaderId = row.cells[2].innerHTML;
        Approve.stopClientCodeMobileOPTId = row.cells[4].innerHTML;
        Approve.stopid = row.cells[3].innerHTML;
        stopid = row.cells[3].innerHTML;
        ApproveData.push(Approve);
    });
    var ApproveEmailData = new Array();
    // var stopid = "";
    $(".tableApproveRejectEmail td:first-child input:checkbox:checked").each(function () {
        var row = $(this).closest("tr")[0];
        var ApproveEmail = {};
        ApproveEmail.StopClientCodeMobileHeaderId = row.cells[2].innerHTML;
        ApproveEmail.stopClientCodeEmailOPTId = row.cells[4].innerHTML;
        ApproveEmail.stopid = row.cells[3].innerHTML;
        stopid = row.cells[3].innerHTML;
        ApproveEmailData.push(ApproveEmail);
    });
    var ApproveList = {};
    ApproveList.approve_reject = status;
    ApproveList.ApproveList = ApproveData;
    ApproveList.ApproveEmailList = ApproveEmailData;
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/SubmitApproveRejectClientCodeOTP',
        data: '{user: ' + JSON.stringify(ApproveList) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var approved = JSON.parse(response.d);
                var MobileStatus = "";
                var EmailStatus = "";
                if (approved.dtMobileStatus !== undefined) {
                    MobileStatus = approved.dtMobileStatus;
                }
                if (approved.dtEmailStatus !== undefined) {
                    EmailStatus = approved.dtEmailStatus;
                }
                debugger;
                if (MobileStatus.length !== 0) {
                    $("#tbodyApproveRejectStatus").empty();
                    for (var r = 0; r < MobileStatus.length; r++) {
                        var isProblematic = "";
                        var Problematic = MobileStatus[r].isProblematic;
                        if (Problematic === "0" || Problematic === 0) {
                            isProblematic = "";
                        }

                        var bind2 = "";
                        bind2 += '<tr><td>' + MobileStatus[r].stopname + '</td><td>' + MobileStatus[r].clientcode + '</td><td>' + MobileStatus[r].Problem + '</td></tr>';
                        $("#tbodyApproveRejectStatus").append(bind2);
                    }
                }
                else {
                    $("#tbodyApproveRejectStatus").empty();
                    var emptyRoute = '<tr> <td colspan="3" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyApproveRejectStatus").append(emptyRoute);
                }

                if (EmailStatus.length !== 0) {
                    $("#tbodyApproveRejectStatusEmail").empty();
                    for (var i = 0; i < EmailStatus.length; i++) {
                        var isProblematic1 = "";
                        var Problematic1 = EmailStatus[i].isProblematic;
                        if (Problematic1 === "0" || Problematic1 === 0) {
                            isProblematic = "";
                        }

                        var bind1 = "";
                        bind1 += '<tr><td>' + EmailStatus[i].stopname + '</td><td>' + EmailStatus[i].clientcode + '</td><td>' + EmailStatus[i].emailid + '</td><td>' + EmailStatus[i].Problem + '</td></tr>';
                        $("#tbodyApproveRejectStatusEmail").append(bind1);
                    }
                }
                else {
                    $("#tbodyApproveRejectStatusEmail").empty();
                    var emptyRoute1 = '<tr> <td colspan="4" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyApproveRejectStatusEmail").append(emptyRoute1);
                }
                $("#ApproveRejectDataView").addClass("md-show");
                GetNotApprovedOTPStop(stopid, "");
                searchStopForOTP_Header();
                $("#ModelApproveWindow").removeClass("md-show");
            }
            //---bindDataStopTW(results);
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            // alert("Contact to admin");
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });

}

//---- Delete Record

function stopDeleteChange(stopid) {
    $("#ModelDeleteWindow").addClass("md-show");
    var mobile = "";
    GetStopClientCodeMobileOTPForDelete(stopid, mobile);
}
function searchDeleteData() {
    var mobile = $("#txtDeleteReject").val();
    var stopID = OTPDeleteStopID;
    GetStopClientCodeMobileOTPForDelete(stopID, mobile);
}

function DeleteClientCodeOTP() {
    var status = "Delete";
    var checkCount = $('.tableDelete input:checkbox:checked').length;
    var type = "1";
    if (checkCount > 0) {
        SubmitDeleteStopClinetCodeMobileOTP(status, type);
    }
    else {
        alert("Please select checkbox for Delete");
    }
}

function DeleteClientCodeOTPEmail() {
    var status = "Delete";
    var checkCount = $('.tableDeleteEmail input:checkbox:checked').length;
    var type = "2";
    if (checkCount > 0) {
        SubmitDeleteStopClinetCodeMobileOTP(status, type);
    }
    else {
        alert("Please select checkbox for Delete");
    }
}

function icoDeleteAll() {
    var status = "Delete";
    var checkCount = $('.tableDelete input:checkbox:checked').length;
    var type = "3";
    if (checkCount > 0) {
        SubmitDeleteStopClinetCodeMobileOTP(status, type);
    }
    else {
        alert("Please select checkbox for Delete");
    }
}

function SubmitDeleteStopClinetCodeMobileOTP(status, type) {
    var deleteData = new Array();
    var deleteEmailData = new Array();
    var stopid = "";
    var requireField = "";
    var requireFieldEmail = "";
    var tableControl = document.getElementById('tbodyMobileDelete');
    var tableControl1 = document.getElementById('tbodyEmailDelete');
    if (type === "1") {
        //DeleteStopList.DeleteStopEmailList = deleteEmailData;
        $('input:checkbox', tableControl1).prop('checked', false);
    }
    else if (type === "2") {
       //DeleteStopList.DeleteStopList = deleteData;
        $('input:checkbox', tableControl).prop('checked', false);
    }
   // $('input:checkbox:checked:first', tableControl).each(function () {
    $('#tbodyMobileDelete td:first-child input:checkbox:checked').each(function () {
        var deleteStop = {};
        var currentRow = $(this).closest("tr");
        deleteStop.StopClientCodeMobileHeaderId = currentRow.find("td:eq(1)").text();
        deleteStop.stopClientCodeMobileOPTId = currentRow.find("td:eq(3)").text();
        deleteStop.seq = currentRow.find("td:eq(10)").text();
        deleteStop.stopid = currentRow.find("td:eq(2)").text();
        stopid = currentRow.find("td:eq(2)").text();
        deleteStop.stopclientcodeid = currentRow.find("td:eq(4)").text();
        deleteStop.clientcodeid = currentRow.find("td:eq(5)").text();
        deleteStop.clientcode = currentRow.find("td:eq(7)").text();
        var replace = currentRow.find("td:eq(11) input:checkbox:checked").is(':checked');
        if (replace === true) {
            deleteStop.isReplacement = 1;
        }
        else {
            deleteStop.isReplacement = 0;
        }
        var replace_mobileno = currentRow.find("td:eq(13) input").val();
        var mobileNo = currentRow.find("td:eq(9)").text();
        if (replace === true && replace_mobileno === "")
        {
            alert("Mobileno Require");
            requireField = false;
            return false;
        }

        if (mobileNo === replace_mobileno) {
            alert("Mobileno and replacement mobile can't be same");
            requireField = false;
            return false;
        }
        else {
            deleteStop.replace_mobileno = currentRow.find("td:eq(13) input").val();
            requireField = true;
        }
        deleteStop.replace_contactperson = currentRow.find("td:eq(12) input").val();
        deleteData.push(deleteStop);
    });

    //$('#input:checkbox:checked:first', tableControl1).each(function () {
    $('#tbodyEmailDelete td:first-child input:checkbox:checked').each(function () {
        var deleteEmailStop = {};
        var currentRow1 = $(this).closest("tr");
        deleteEmailStop.StopClientCodeMobileHeaderId = currentRow1.find("td:eq(1)").text();
        deleteEmailStop.stopClientCodeEmailOPTId = currentRow1.find("td:eq(3)").text();
        deleteEmailStop.seq = currentRow1.find("td:eq(8)").text();
        deleteEmailStop.stopid = currentRow1.find("td:eq(2)").text();
        stopid = currentRow1.find("td:eq(2)").text();
        deleteEmailStop.stopclientcodeid = currentRow1.find("td:eq(4)").text();
        deleteEmailStop.clientcodeid = currentRow1.find("td:eq(5)").text();
        deleteEmailStop.clientcode = currentRow1.find("td:eq(7)").text();
        var replace = currentRow1.find("td:eq(10) input:checkbox:checked").is(':checked');
        if (replace === true) {
            deleteEmailStop.isReplacement = 1;
        }
        else {
            deleteEmailStop.isReplacement = 0;
        }
        var replace_Email = currentRow1.find("td:eq(11) input").val();
        var EmailID = currentRow1.find("td:eq(9)").text();
        if (EmailID === replace_Email) {
            alert("Email and replacement Email can't be same");
            requireFieldEmail = false;
            return false;
        }
        else {
            deleteEmailStop.replace_Email = currentRow1.find("td:eq(11) input").val();
            requireFieldEmail = true;
        }
        deleteEmailData.push(deleteEmailStop);
    });

    if (requireField === false) {
        return false;
    }
    if (requireFieldEmail === false) {
        return false;
    }
    var DeleteStopList = {};
    DeleteStopList.approve_reject = 1;
    DeleteStopList.stopid = stopid;
    //if (type === "3") {
    DeleteStopList.DeleteStopList = deleteData;
    DeleteStopList.DeleteStopEmailList = deleteEmailData;
    //}
    //else if (type === "2") {
    //    DeleteStopList.DeleteStopEmailList = deleteEmailData;
    //}
    //else if (type === "1") {
    //    DeleteStopList.DeleteStopList = deleteData;
    //}
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/SubmitDeleteStopCLinetCodeMobileOTP',
        data: '{users: ' + JSON.stringify(DeleteStopList) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                //var dtStatus = JSON.parse(response.d);
                //var MobileStatus = dtStatus.Table;
                //var EmailStatus = dtStatus.Table1;
                var approved = JSON.parse(response.d);
                var MobileStatus = "";
                var EmailStatus = "";
                if (approved.dtMobileStatus !== undefined) {
                    MobileStatus = approved.dtMobileStatus;
                }
                if (approved.dtEmailStatus !== undefined) {
                    EmailStatus = approved.dtEmailStatus;
                }
                if (MobileStatus.length !== 0) {
                    $("#tbodydeletedStatus").empty();
                    for (var r = 0; r < MobileStatus.length; r++) {
                        var bind2 = "";
                        bind2 += '<tr><td>' + MobileStatus[r].stopname + '</td><td>' + MobileStatus[r].clientcode + '</td><td>' + MobileStatus[r].seq + '</td><td>' + MobileStatus[r].personname + '</td><td>' + MobileStatus[r].mobileno + '</td><td>' + MobileStatus[r].replace_contactperson + '</td><td>' + MobileStatus[r].replace_mobileno + '</td><td>' + MobileStatus[r].Problem + '</td></tr>';
                        $("#tbodydeletedStatus").append(bind2);
                    }
                }
                else {
                    $("#tbodydeletedStatus").empty();
                    var emptyRoute = '<tr> <td colspan="8" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodydeletedStatus").append(emptyRoute);
                }

                if (EmailStatus.length !== 0) {
                    $("#tbodydeletedStatusEmail").empty();
                    for (var i = 0; i < EmailStatus.length; i++) {

                        var bind1 = "";
                        bind1 += '<tr><td>' + EmailStatus[i].stopname + '</td><td>' + EmailStatus[i].clientcode + '</td><td>' + EmailStatus[i].seq + '</td><td>' + EmailStatus[i].emailID + '</td><td>' + EmailStatus[i].replace_Email + '</td><td>' + EmailStatus[i].Problem + '</td>';
                        $("#tbodydeletedStatusEmail").append(bind1);
                    }
                }
                else {
                    $("#tbodydeletedStatusEmail").empty();
                    var emptyRoute1 = '<tr> <td colspan="6" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodydeletedStatusEmail").append(emptyRoute1);
                }
                $("#deletedDataView").addClass("md-show");
                GetStopClientCodeMobileOTPForDelete(stopid, "");
                searchStopForOTP_Header();
                $("#ModelDeleteWindow").removeClass("md-show");
                alert("Delete/replacement Successfully registered");
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });

}

function GetStopClientCodeMobileOTPForDelete(stopid, mobile) {
    OTPDeleteStopID = stopid;
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/GetStopClientCodeMobileOTPForDelete',
        data: '{stopid:"' + stopid + '",mobile:"' + mobile + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var forDelete = JSON.parse(response.d);
                var forDeleteMobile = forDelete.deleteMobileList;
                var forDeleteEmail = forDelete.deleteEmailList;
                if (forDeleteMobile.length !== 0) {
                    $("#tbodyMobileDelete").empty();
                    for (var r = 0; r < forDeleteMobile.length; r++) {
                        var bind2 = "";
                        bind2 += '<tr><td><input type="checkbox" name="delete" class="form-control replacement" id=""></td><td class="hdndisplay1">' + forDeleteMobile[r].StopClientCodeMobileHeaderId + '</td><td class="hdndisplay1">' + forDeleteMobile[r].stopid + '</td><td class="hdndisplay1">' + forDeleteMobile[r].stopClientCodeMobileOPTId + '</td><td class="hdndisplay1">' + forDeleteMobile[r].stopclientcodeid + '</td><td class="hdndisplay1">' + forDeleteMobile[r].clientcodeid + '</td><td>' + forDeleteMobile[r].stopname + '</td><td>' + forDeleteMobile[r].clientcode + '</td><td>' + forDeleteMobile[r].personname + '</td><td>' + forDeleteMobile[r].mobileno + '</td><td>' + forDeleteMobile[r].seq + '</td>';
                        bind2 += '<td><input type="checkbox" name="replacement" class="form-control isReplacement" onclick="cbChangeISReplacement(this, ' + forDeleteMobile[r].stopid + ')" id=""></td><td><input type="text" class="form-control" placeholder="Person" onkeypress="return isValidText(event)" disabled="disabled"/></td><td><input type="text" class="form-control" disabled="disabled" placeholder="Mobile" onchange="isvalidMobile(this)" onkeypress="return isPhoneNumber(this,event)" /></td><td class="thOTP"><div class="btnDeleteData"><a href="#" class="icoReject" title="Delete" onclick="DeleteClientCodeOTP(this,' + forDeleteMobile[r].stopid + ')"><i class="fa fa-close"></i></a></div></td>';
                        $("#tbodyMobileDelete").append(bind2);
                    }
                }
                else {
                    $("#tbodyMobileDelete").empty();
                    var emptyRoute = '<tr> <td colspan="15" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyMobileDelete").append(emptyRoute);
                }

                if (forDeleteEmail.length !== 0) {
                    $("#tbodyEmailDelete").empty();
                    for (var i = 0; i < forDeleteEmail.length; i++) {
                        var bind1 = "";
                        bind1 += '<tr><td><input type="checkbox" name="delete" class="form-control replacement" id=""></td><td class="hdndisplay1">' + forDeleteEmail[i].StopClientCodeMobileHeaderId + '</td><td class="hdndisplay1">' + forDeleteEmail[i].stopid + '</td><td class="hdndisplay1">' + forDeleteEmail[i].stopClientCodeEmailOPTId + '</td><td class="hdndisplay1">' + forDeleteEmail[i].stopclientcodeid + '</td><td class="hdndisplay1">' + forDeleteEmail[i].clientcodeid + '</td><td>' + forDeleteEmail[i].stopname + '</td><td>' + forDeleteEmail[i].clientcode + '</td><td>' + forDeleteEmail[i].seq + '</td><td>' + forDeleteEmail[i].emailID + '</td>';
                        bind1 += '<td><input type="checkbox" name="replacement" class="form-control isReplacement" onclick="cbChangeISReplacementEmail(this, ' + forDeleteEmail[i].stopid + ')" id=""></td><td><input type="text" class="form-control" disabled="disabled" placeholder="Email" onchange="isvalidEmail(this)" /></td><td class="thOTP"><div class="btnDeleteData"><a href="#" class="icoReject" title="Delete" onclick="DeleteClientCodeOTPEmail(this,' + forDeleteEmail[i].stopid + ')"><i class="fa fa-close"></i></a></div></td>';
                        $("#tbodyEmailDelete").append(bind1);
                    }
                }
                else {
                    $("#tbodyEmailDelete").empty();
                    var emptyRoute1 = '<tr> <td colspan="13" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyEmailDelete").append(emptyRoute1);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function bindStopClientCodeData() {
    var dailyrunids = 1;
    var PageNum = 1;
    var PageSize = $("#txtPagination").val();
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/GetStopBranchBill',
        data: '{PageNum:"' + PageNum + '",PageSize:"' + PageSize + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var results = JSON.parse(response.d);
                var BranchList = results.StopBranchList;
                var BillingList = results.BilingCustomerList;
                var stopHeaderData = results; //results.StopForHeaderList;
                $("#ddlBranch").empty();
                $("#ddlBilling").empty();
                $("#ddlBranch1").empty();
                $("#ddlBilling1").empty();

                var IsAddAllowed = results.otp.IsAddAllowed;
                var IsApproveAllowed = results.otp.IsApproveAllowed;
                if (IsAddAllowed !== 1) {
                    $("#IsAddAllowed").addClass("IsAddAllowed");
                }
                else {
                    $("#IsAddAllowed").removeClass("IsAddAllowed");
                }
                if (IsApproveAllowed !== 1) {
                    $("#IsApproveAllowed").addClass("IsApproveAllowed");
                }
                else {
                    $("#IsApproveAllowed").removeClass("IsApproveAllowed");
                }

                if (BranchList.length !== 0) {
                    var options1 = "<option value=''>Select Branch</option>";
                    $("#ddlBranch").append(options1);
                    for (var i = 0; i < BranchList.length; i++) {
                        var bill1 = "";
                        bill1 = '<option value=' + BranchList[i].branchid + '>' + BranchList[i].branchname + '</option>';
                        $("#ddlBranch").append(bill1);
                    }

                    var options01 = "<option value=''>Select Branch</option>";
                    $("#ddlBranch1").append(options01);
                    for (var j = 0; j < BranchList.length; j++) {
                        var bill01 = "";
                        bill01 = '<option value=' + BranchList[j].branchid + '>' + BranchList[j].branchname + '</option>';
                        $("#ddlBranch1").append(bill01);
                    }

                }
                if (BillingList.length !== 0) {
                    var options2 = "<option value=''>Select Billing Customer</option>";
                    $("#ddlBilling").append(options2);
                    for (var k = 0; k < BillingList.length; k++) {
                        var bill2 = "";
                        bill2 = '<option value=' + BillingList[k].billtocustomerid + '>' + BillingList[k].billtocustomer + '</option>';
                        $("#ddlBilling").append(bill2);
                    }
                    var options02 = "<option value=''>Select Billing Customer</option>";
                    $("#ddlBilling1").append(options02);
                    for (var l = 0; l < BillingList.length; l++) {
                        var bill02 = "";
                        bill02 = '<option value=' + BillingList[l].billtocustomerid + '>' + BillingList[l].billtocustomer + '</option>';
                        $("#ddlBilling1").append(bill02);
                    }
                }

                //bindStopForHeader_OTP(stopHeaderData);
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function goBack() {
    window.history.back();
}

function searchStopOTPVerify() {
    //  OTPVerifyStopID = stopid;
    var mobileNo = $("#txtMobileOTPVerify").val();

    BindOTPVerifyMobile(OTPVerifyStopID, mobileNo);

}


function searchStopAssignMobile() {
    var billtocustomerid = $('#ddlBilling option:selected').val();
    var branchid = $('#ddlBranch option:selected').val();
    var customerid = $('#ddlService option:selected').val();
    var stopid = $('#ddlStop  option:selected').val();
    var assignStopName = $('#ddlStop  option:selected').text();
    $("#lblStopMobile").text(assignStopName);
    $("#lblStopEmail").text(assignStopName);
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/searchStopAssignMobile',
        data: '{billtocustomerid:"' + billtocustomerid + '",branchid:"' + branchid + '",stopid:"' + stopid + '",customerid:"' + customerid + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                debugger;
                var SearchList = JSON.parse(response.d);
                var assignMobileList = SearchList.MobileList;
                var assignEmailList = SearchList.EmailList;
                if (assignMobileList.length !== 0) {
                    $("#tbodyStopAssignMobile").empty();
                    for (var r = 0; r < assignMobileList.length; r++) {
                        //-- Mobile 1
                        var isMobile1Exists = assignMobileList[r].isMobile1Exists;
                        var mobile1 = assignMobileList[r].mobile1;
                        var person1 = assignMobileList[r].person1;
                        var disable1 = "";
                        if (isMobile1Exists === "1" || isMobile1Exists === 1) {
                            disable1 = "disabled";
                        }
                        else {
                            disable1 = "";
                        }
                        //-- Mobile 2
                        var isMobile2Exists = assignMobileList[r].isMobile2Exists;
                        var mobile2 = assignMobileList[r].mobile2;
                        var person2 = assignMobileList[r].person2;
                        var disable2 = "";
                        if (isMobile2Exists === "1" || isMobile2Exists === 1) {
                            disable2 = "disabled";
                        }
                        else {
                            disable2 = "";
                        }
                        //-- Mobile 3
                        var isMobile3Exists = assignMobileList[r].isMobile3Exists;
                        var mobile3 = assignMobileList[r].mobile3;
                        var person3 = assignMobileList[r].person3;
                        var disable3 = "";
                        if (isMobile3Exists === "1" || isMobile3Exists === 1) {
                            disable3 = "disabled";
                        }
                        else {
                            disable3 = "";
                        }
                        //-- Mobile 4
                        var isMobile4Exists = assignMobileList[r].isMobile4Exists;
                        var mobile4 = assignMobileList[r].mobile4;
                        var person4 = assignMobileList[r].person4;
                        var disable4 = "";
                        if (isMobile4Exists === "1" || isMobile4Exists === 1) {
                            disable4 = "disabled";
                        }
                        else {
                            disable4 = "";
                        }
                        //-----------
                        var bind2 = "";
                        bind2 += '<tr><td class="HeadCheckbox"><input name="checkBox" class="chcktbls chcktblsMobile" type="checkbox" /></td><td class="hdndisplay1">' + branchid + '</td> <td class="hdndisplay1">' + billtocustomerid + '</td><td class="hdndisplay1">' + customerid + '</td> <td class="hdndisplay1">' + stopid + '</td><td class="hdndisplay1">' + assignMobileList[r].StopClientCodeID + '</td>';

                        bind2 += '<td class="hdndisplay1">' + assignMobileList[r].ClientCodeID + '</td> <td>' + assignMobileList[r].ClientCode + '</td><td class="hdndisplay1">' + isMobile1Exists + '</td><td class="hdndisplay1">' + isMobile2Exists + '</td><td class="hdndisplay1">' + isMobile3Exists + '</td><td class="hdndisplay1">' + isMobile4Exists + '</td>';

                        bind2 += '<td><input type="text" class="person1 form-control" value="' + person1 + '" onkeypress="return isValidText(event)" placeholder="Person 1" ' + disable1 + '/></td> <td><input type="text" class="mobile1 form-control" value="' + mobile1 + '" onchange="isvalidMobile(this)" onkeypress="return isPhoneNumber(this,event)" placeholder="Mobile 1" ' + disable1 + '/></td>';

                        bind2 += '<td><input type="text" class="person2 form-control" value="' + person2 + '" onkeypress="return isValidText(event)" placeholder="Person 2" ' + disable2 + ' /></td> <td><input type="text" class="mobile2 form-control" value="' + mobile2 + '" onchange="isvalidMobile(this)" placeholder="Mobile 2" onkeypress="return isPhoneNumber(this,event)" ' + disable2 + ' /></td>';

                        bind2 += '<td><input type="text" class="person3 form-control" value="' + person3 + '" onkeypress="return isValidText(event)" placeholder="Person 3" ' + disable3 + '/></td> <td><input type="text" class="mobile3 form-control" value="' + mobile3 + '" onchange="isvalidMobile(this)" onkeypress="return isPhoneNumber(this,event)" placeholder="Mobile 3" ' + disable3 + ' /></td>';

                        bind2 += '<td><input type="text" class="person4 form-control" value="' + person4 + '" onkeypress="return isValidText(event)" placeholder="Person 4" ' + disable4 + '/></td> <td><input type="text" class="mobile4 form-control" value="' + mobile4 + '" onchange="isvalidMobile(this)" onkeypress="return isPhoneNumber(this,event)" placeholder="Mobile 4" ' + disable4 + '/></td></tr> ';
                        $("#tbodyStopAssignMobile").append(bind2);
                    }
                }
                else {
                    $("#tbodyStopAssignMobile").empty();
                    var emptyRoute = '<tr> <td colspan="14" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyStopAssignMobile").append(emptyRoute);
                }

                if (assignEmailList.length !== 0) {
                    $("#tbodyStopAssignEmail").empty();
                    for (var i = 0; i < assignEmailList.length; i++) {
                        //-- Mobile 1
                        var isEmail1Exists = assignEmailList[i].isEmail1Exists;
                        var email1 = assignEmailList[i].email1;
                        var disableEmail1 = "";
                        if (isEmail1Exists === "1" || isEmail1Exists === 1) {
                            disableEmail1 = "disabled";
                        }
                        else {
                            disableEmail1 = "";
                        }
                        //-- Mobile 2
                        var isEmail2Exists = assignEmailList[i].isEmail2Exists;
                        var email2 = assignEmailList[i].email2;
                        var disableEmail2 = "";
                        if (isEmail2Exists === "1" || isEmail2Exists === 1) {
                            disableEmail2 = "disabled";
                        }
                        else {
                            disableEmail2 = "";
                        }
                        //-- Mobile 3
                        var isEmail3Exists = assignEmailList[i].isEmail3Exists;
                        var email3 = assignEmailList[i].email3;
                        var disableEmail3 = "";
                        if (isEmail3Exists === "1" || isEmail3Exists === 1) {
                            disableEmail3 = "disabled";
                        }
                        else {
                            disableEmail3 = "";
                        }
                        //-- Mobile 4
                        var isEmail4Exists = assignEmailList[i].isEmail4Exists;
                        var email4 = assignEmailList[i].email4;
                        var disableEmail4 = "";
                        if (isEmail4Exists === "1" || isEmail4Exists === 1) {
                            disableEmail4 = "disabled";
                        }
                        else {
                            disableEmail4 = "";
                        }
                        //-----------
                        var bind1 = "";
                        bind1 += '<tr><td class="HeadCheckbox"><input name="checkBox" class="chcktbls chcktblsEmail" type="checkbox" /></td><td class="hdndisplay1">' + branchid + '</td> <td class="hdndisplay1">' + billtocustomerid + '</td><td class="hdndisplay1">' + customerid + '</td> <td class="hdndisplay1">' + stopid + '</td><td class="hdndisplay1">' + assignEmailList[i].StopClientCodeID + '</td>';
                        bind1 += '<td class="hdndisplay1">' + assignEmailList[i].ClientCodeID + '</td> <td>' + assignEmailList[i].ClientCode + '</td><td class="hdndisplay1">' + isEmail1Exists + '</td><td class="hdndisplay1">' + isEmail2Exists + '</td><td class="hdndisplay1">' + isEmail3Exists + '</td><td class="hdndisplay1">' + isEmail4Exists + '</td>';
                        bind1 += '<td><input type="text" class="email1 form-control" value="' + email1 + '" onchange="isvalidEmail(this)" placeholder="Email 1" ' + disableEmail1 + '/></td>';
                        bind1 += '<td><input type="text" class="email2 form-control" value="' + email2 + '" onchange="isvalidEmail(this)" placeholder="Email 2" ' + disableEmail2 + ' /></td>';
                        bind1 += '<td><input type="text" class="email3 form-control" value="' + email3 + '" onchange="isvalidEmail(this)" placeholder="Email 3" ' + disableEmail3 + ' /></td>';
                        bind1 += '<td><input type="text" class="email4 form-control" value="' + email4 + '" onchange="isvalidEmail(this)" placeholder="Email 4" ' + disableEmail4 + '/></td></tr> ';
                        $("#tbodyStopAssignEmail").append(bind1);
                    }
                }
                else {
                    $("#tbodyStopAssignEmail").empty();
                    var emptyRoute1 = '<tr> <td colspan="16" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyStopAssignEmail").append(emptyRoute1);
                }

            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            // alert("Contact to admin");
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });

}

function BindOTPVerifyMobile(stopid, mobile) {
    //alert(stopid);
    OTPVerifyStopID = stopid;
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/getOTPVerifyMobile',
        data: '{stopid:"' + stopid + '",mobile:"' + mobile + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var Verify = JSON.parse(response.d);
                var nonOTPVerify = Verify.otpMobileList;
                var emailVerify = Verify.otpEmailList;

                if (nonOTPVerify.length !== 0) {
                    $("#tbodyOTPVerifyMobile").empty();
                    for (var r = 0; r < nonOTPVerify.length; r++) {
                        var bind2 = "";
                        bind2 += '<tr><td>' + nonOTPVerify[r].seq + '</td><td class="hdndisplay1">' + nonOTPVerify[r].StopClientCodeMobileHeaderId + '</td><td class="hdndisplay1">' + nonOTPVerify[r].stopid + '</td><td class="hdndisplay1">' + nonOTPVerify[r].stopClientCodeMobileOPTId + '</td><td>' + nonOTPVerify[r].stopname + '</td><td class="StopDataView"><span class="badge badge-danger">' + nonOTPVerify[r].clientcode + '</td><td>' + nonOTPVerify[r].personname + '</td><td>' + nonOTPVerify[r].mobileno + '</td>';
                        bind2 += '<td id="tdInputOTP_' + r + '"><input type="text" class="form-control" onkeypress="return isNumber(event)" placeholder="OTP" /></td><td class="thOTP" id="tdSendOTP_' + r + '"><a href="#" class="btn btn-primary btn-sm" onclick="sendOTPforSTOP(this,' + nonOTPVerify[r].stopid + ')">Send</a></td><td class="thOTP" id="tdSwitchOTP_' + r + '"><div class="onoffswitch"><input type="checkbox" name="onoffswitch" class="onoffswitch-checkbox" id="onoffswitchOTP_' + r + '" onclick="cbChangeOTPVerifty(this, ' + nonOTPVerify[r].stopid + ')"><label class="onoffswitch-label" for="onoffswitchOTP_' + r + '"><span class="onoffswitch-inner"></span><span class="onoffswitch-switch"></span></label></div></td></tr>';
                        $("#tbodyOTPVerifyMobile").append(bind2);
                    }
                }
                else {
                    $("#tbodyOTPVerifyMobile").empty();
                    var emptyRoute = '<tr> <td colspan="10" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyOTPVerifyMobile").append(emptyRoute);
                }

                if (emailVerify.length !== 0) {
                    $("#tbodyOTPVerifyEmail").empty();
                    for (var i = 0; i < emailVerify.length; i++) {
                        var bind1 = "";
                        bind1 += '<tr><td>' + emailVerify[i].seq + '</td><td class="hdndisplay1">' + emailVerify[i].StopClientCodeMobileHeaderId + '</td><td class="hdndisplay1">' + emailVerify[i].stopid + '</td><td class="hdndisplay1">' + emailVerify[i].stopClientCodeEmailOPTId + '</td><td>' + emailVerify[i].stopname + '</td><td class="StopDataView"><span class="badge badge-danger">' + emailVerify[i].clientcode + '</td><td>' + emailVerify[i].emailID + '</td>';
                        bind1 += '<td id="EmailtdInputOTP_' + 1 + '"><input type="text" class="form-control" onkeypress="return isNumber(event)" placeholder="OTP" /></td><td class="thOTP" id="EmailtdSendOTP_' + r + '"><a href="#" class="btn btn-primary btn-sm" onclick="EmailsendOTPforSTOP(this,' + emailVerify[i].stopid + ')">Send</a></td><td class="thOTP" id="EmailtdSwitchOTP_' + i + '"><div class="onoffswitch"><input type="checkbox" name="onoffswitch" class="onoffswitch-checkbox" id="EmailonoffswitchOTP_' + i + '" onclick="cbChangeOTPVeriftyEmail(this, ' + emailVerify[i].stopid + ')"><label class="onoffswitch-label" for="EmailonoffswitchOTP_' + i + '"><span class="onoffswitch-inner"></span><span class="onoffswitch-switch"></span></label></div></td></tr>';
                        $("#tbodyOTPVerifyEmail").append(bind1);
                    }
                }
                else {
                    $("#tbodyOTPVerifyEmail").empty();
                    var emptyRoute1 = '<tr> <td colspan="9" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyOTPVerifyEmail").append(emptyRoute1);
                }
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}
function EmailsendOTPforSTOP(current, stopid) {
    var StopClientCodeMobileHeaderId = $(current).closest("tr").find('td:eq(1)').text();
    var EmailOPTId = $(current).closest("tr").find('td:eq(3)').text();
    var stopname = $(current).closest("tr").find('td:eq(4)').text();
    var clientcode = $(current).closest("tr").find('td:eq(5)').text();
    var toEmail = $(current).closest("tr").find('td:eq(6)').text();

    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/EmailsendOTPforSTOP',
        data: '{EmailHeaderId:"' + StopClientCodeMobileHeaderId + '",EmailOPTId:"' + EmailOPTId + '",stopid:"' + stopid + '",stopname:"' + stopname + '",clientcode:"' + clientcode + '",toEmail:"' + toEmail + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var OTPVerify = JSON.parse(response.d);

                alert("OTP Send Successfully");
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}
function sendOTPforSTOP(current, stopid) {
    //var stopids = stopid;

    var StopClientCodeMobileHeaderId = $(current).closest("tr").find('td:eq(1)').text();
    var MobileOPTId = $(current).closest("tr").find('td:eq(3)').text();
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/sendOTPforSTOP',
        data: '{MobileHeaderId:"' + StopClientCodeMobileHeaderId + '",MobileOPTId:"' + MobileOPTId + '",stopid:"' + stopid + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var OTPVerify = JSON.parse(response.d);

                alert("OTP Send Successfully");
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function cbChangeISReplacement(current, stopid) {

    var checkID = current.id;
    var stopname = $(current).closest("tr").find('td:eq(4)').text();
    if ($(current).prop("checked") === true) {
        $(current).closest("tr").find('td:eq(13)  input').prop('disabled', false);
        $(current).closest("tr").find('td:eq(12)  input').prop('disabled', false);
    }
    else {
        $(current).closest("tr").find('td:eq(13)  input').prop('disabled', true);
        $(current).closest("tr").find('td:eq(12)  input').prop('disabled', true);
    }
}

function cbChangeISReplacementEmail(current, stopid) {

    var checkID = current.id;
    var stopname = $(current).closest("tr").find('td:eq(4)').text();
    if ($(current).prop("checked") === true) {
        $(current).closest("tr").find('td:eq(11)  input').prop('disabled', false);
    }
    else {
        $(current).closest("tr").find('td:eq(11)  input').prop('disabled', true);
    }
}

function cbChangeOTPVeriftyEmail(thisValue, stopid) {
    var checkID = thisValue.id;
    var EmailHeaderId = "";
    var stopids = "";
    var EmailOPTId = "";
    //alert(stopid);
    var tableControl = document.getElementById('tbodyOTPVerifyEmail');
    $('input:checkbox:checked', tableControl).each(function () {
        var currentRow = $(this).closest("tr");
        EmailHeaderId = currentRow.find("td:eq(1)").text();
        stopids = currentRow.find("td:eq(2)").text();
        EmailOPTId = currentRow.find("td:eq(3)").text();
        otp = currentRow.find("td:eq(7) input").val();
    });

    $("#" + checkID + "").prop('checked', false);
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/VerifyClientCodeEmailOTP',
        data: '{EmailHeaderId:"' + EmailHeaderId + '",stopid:"' + stopids + '",EmailOPTId:"' + EmailOPTId + '",otp:"' + otp + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var OTPVerify = JSON.parse(response.d);
                if (OTPVerify === "0" || OTPVerify === 0) {
                    alert("Plese Enter a valid OTP for verify Email");
                }
                else if (OTPVerify === "1" || OTPVerify === 1) {
                    $("#" + checkID + "").prop('checked', true);
                    var tdVerifyChk = "#EmailtdSwitchOTP_" + checkID.replace("EmailonoffswitchOTP_", "");
                    $(tdVerifyChk).addClass("disabledSwitch");
                    var tdSendOTP = "#EmailtdSendOTP_" + checkID.replace("EmailonoffswitchOTP_", "");
                    $(tdSendOTP).addClass("disabledSwitch");
                    var tdInputOTP = "#EmailtdInputOTP_" + checkID.replace("EmailonoffswitchOTP_", "");
                    $(tdInputOTP).addClass("disabledSwitch");
                    //tdInputOTP_

                    alert("Email is Verified");
                }
                else {
                    alert("Email is Not Verified Please contact admin");
                }
                searchStopForOTP_Header();
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });


}

function cbChangeOTPVerifty(thisValue, stopid) {
    var checkID = thisValue.id;
    var MobileHeaderId = "";
    var stopids = "";
    var MobileOPTId = "";
    //alert(stopid);
    var tableControl = document.getElementById('tbodyOTPVerifyMobile');
    $('input:checkbox:checked', tableControl).each(function () {
        var currentRow = $(this).closest("tr");
        MobileHeaderId = currentRow.find("td:eq(1)").text();
        stopids = currentRow.find("td:eq(2)").text();
        MobileOPTId = currentRow.find("td:eq(3)").text();
        otp = currentRow.find("td:eq(8) input").val();
    });

    $("#" + checkID + "").prop('checked', false);
    $.ajax({
        type: "POST",
        url: 'StopClientCodeMobileOTP.aspx/VerifyClientCodeOTP',
        data: '{MobileHeaderId:"' + MobileHeaderId + '",stopid:"' + stopids + '",MobileOPTId:"' + MobileOPTId + '",otp:"' + otp + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var OTPVerify = JSON.parse(response.d);
                if (OTPVerify === "0" || OTPVerify === 0) {
                    alert("Plese Enter a valid OTP for verify mobile");
                }
                else if (OTPVerify === "1" || OTPVerify === 1) {
                    $("#" + checkID + "").prop('checked', true);
                    var tdVerifyChk = "#tdSwitchOTP_" + checkID.replace("onoffswitchOTP_", "");
                    $(tdVerifyChk).addClass("disabledSwitch");
                    var tdSendOTP = "#tdSendOTP_" + checkID.replace("onoffswitchOTP_", "");
                    $(tdSendOTP).addClass("disabledSwitch");
                    var tdInputOTP = "#tdInputOTP_" + checkID.replace("onoffswitchOTP_", "");
                    $(tdInputOTP).addClass("disabledSwitch");
                    //tdInputOTP_

                    alert("Mobile No. is Verified");
                }
                else {
                    alert("Mobile No. is Not Verified Please contact admin");
                }
                searchStopForOTP_Header();
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}



function submitStopAssignMobile() {
    var tableLength = $("#tbodyStopAssignMobile input[type=checkbox]:checked").length;
    var table1Length = $("#tbodyStopAssignEmail input[type=checkbox]:checked").length;
    var checkMobile = $("#chkMobileAssign").prop('checked');
    var checkEmail = $("#chkEmailAssign").prop('checked');

    var PageNum = 1;
    var PageSize = $("#txtPagination").val().trim();
    if (tableLength === 0 && table1Length === 0) {
        alert("Please select checkbox for assign stop");
        return;
    }
    var requireField = "";
    var stopid = "";
    var requireEmailField = "";
    var AssignMobile = new Array();
    var AssignEmail = new Array();
    if (tableLength > 0 && checkMobile === true) {
        var tableControl = document.getElementById('tableAssignMobile');
        $('input:checkbox:checked', tableControl).each(function () {
            var currentRow = $(this).closest("tr");
            var Mobile = {};
            Mobile.StopID = currentRow.find("td:eq(4)").text();
            Mobile.StopClientCodeID = currentRow.find("td:eq(5)").text();
            Mobile.ClientCodeID = currentRow.find("td:eq(6)").text();
            Mobile.ClientCode = currentRow.find("td:eq(7)").text();
            stopid = currentRow.find("td:eq(4)").text();
            var person1 = currentRow.find("td:eq(12) input").val();
            var mobile1 = currentRow.find("td:eq(13) input").val();
            if (person1 === "") {
                alert("Person 1 is require");
                requireField = false;
                return false;
            }
            else {
                Mobile.personname1 = person1;
                requireField = true;
            }
            if (mobile1 === "") {
                alert("Mobile 1 is require");
                requireField = false;
                return false;
            }
            else if (mobile1.length < 10 && mobile1 !== "") {
                alert("Please enter valid Mobile 1 No.");
                requireField = false;
                return false;
            }
            else {
                Mobile.mobileno1 = mobile1;
                requireField = true;
            }
            var person2 = currentRow.find("td:eq(14) input").val();
            var mobileno2 = currentRow.find("td:eq(15) input").val();
            if (person2 !== "" && mobileno2 === "") {
                alert("Mobileno 2 can't be blank");
                requireField = false;
                return false;
            }
            if (person2 === "" && mobileno2 !== "") {
                alert("Person 2 can't be blank");
                requireField = false;
                return false;
            }
            else {
                Mobile.personname2 = person2;
                requireField = true;
            }
            if (mobileno2 !== "" && person2 === "" && mobileno2.length > 9) {
                alert("Mobileno 2 Can't be blank");
                requireField = false;
                return false;
            }
            else if (mobileno2.length < 10 && mobileno2 !== "") {
                alert("Please enter valid Mobile 2 No.");
                requireField = false;
                return false;
            }
            else {
                Mobile.mobileno2 = mobileno2;
                requireField = true;
            }

            var person3 = currentRow.find("td:eq(16) input").val();
            var mobileno3 = currentRow.find("td:eq(17) input").val();
            if (person3 !== "" && mobileno3 === "") {
                alert("Mobileno 3 can't be blank");
                requireField = false;
                return false;
            }
            if (person3 === "" && mobileno3 !== "") {
                alert("Person 3 can't be blank");
                requireField = false;
                return false;
            }
            else {
                Mobile.personname3 = person3;
                requireField = true;
            }
            if (mobileno3 !== "" && person3 === "" && mobileno3.length > 9) {
                alert("Person 3 Can't be blank");
                requireField = false;
                return false;
            }
            else if (mobileno3.length < 10 && mobileno3 !== "") {
                alert("Please enter valid  Mobile 3 No.");
                requireField = false;
                return false;
            }
            else {
                Mobile.mobileno3 = mobileno3;
                requireField = true;
            }

            var person4 = currentRow.find("td:eq(18) input").val();
            var mobileno4 = currentRow.find("td:eq(19) input").val();
            if (person4 !== "" && mobileno4 === "") {
                alert("Mobileno 4 can't be blank");
                requireField = false;
                return false;
            }
            if (person4 === "" && mobileno4 !== "") {
                alert("Person 4 can't be blank");
                requireField = false;
                return false;
            }
            else {
                Mobile.personname4 = person4;
                requireField = true;
            }
            if (mobileno4 !== "" && person4 === "" && mobileno4.length > 9) {
                alert("Person 4 Can't be blank");
                requireField = false;
                return false;
            }
            else if (mobileno4.length < 10 && mobileno4 !== "") {
                alert("Please enter valid  Mobile 4 No.");
                requireField = false;
                return false;
            }
            else {
                Mobile.mobileno4 = mobileno4;
                requireField = true;
            }
            // Mobile 1
            if (mobile1 === mobileno2 && mobile1 !== "") {
                alert("Mobile 1 and 2 can't be same");
                requireField = false;
                return false;
            }
            else if (mobile1 === mobileno3 && mobile1 !== "") {
                alert("Mobile 1 and 3 can't be same");
                requireField = false;
                return false;
            }
            else if (mobile1 === mobileno4 && mobile1 !== "") {
                alert("Mobile 1 and 4 can't be same");
                requireField = false;
                return false;
            }

            // Mobile 2
            else if (mobileno2 === mobileno3 && mobileno2 !== "") {
                alert("Mobile 2 and 3 can't be same");
                requireField = false;
                return false;
            }
            else if (mobileno2 === mobileno4 && mobileno2 !== "") {
                alert("Mobile 2 and 4 can't be same");
                requireField = false;
                return false;
            }

            // Mobile 3
            else if (mobileno3 === mobileno4 && mobileno3 !== "") {
                alert("Mobile 3 and 4 can't be same");
                requireField = false;
                return false;
            }
            var isMobile1Exists = currentRow.find("td:eq(8)").text();
            var isMobile2Exists = currentRow.find("td:eq(9)").text();
            var isMobile3Exists = currentRow.find("td:eq(10)").text();
            var isMobile4Exists = currentRow.find("td:eq(11)").text();
            if (isMobile1Exists === null) {
                isMobile1Exists = "0";
                Mobile.isMobile1Exists = isMobile1Exists;
            }
            else {
                Mobile.isMobile1Exists = isMobile1Exists;
            }
            if (isMobile2Exists === null) {
                isMobile2Exists = "0";
                Mobile.isMobile2Exists = isMobile2Exists;
            }
            else {
                Mobile.isMobile2Exists = isMobile2Exists;
            }
            if (isMobile3Exists === null) {
                isMobile3Exists = "0";
                Mobile.isMobile3Exists = isMobile3Exists;
            }
            else {
                Mobile.isMobile3Exists = isMobile3Exists;
            }
            if (isMobile4Exists === null) {
                isMobile4Exists = "0";
                Mobile.isMobile4Exists = isMobile4Exists;
            }
            else {
                Mobile.isMobile4Exists = isMobile4Exists;
            }

            AssignMobile.push(Mobile);
        });
    }
    if (table1Length > 0 && checkEmail === true) {
        var tableControlEmail = document.getElementById('tableAssignEmail');
        $('input:checkbox:checked', tableControlEmail).each(function () {
            var currentRow = $(this).closest("tr");
            var Email = {};
            Email.StopID = currentRow.find("td:eq(4)").text();
            Email.StopClientCodeID = currentRow.find("td:eq(5)").text();
            Email.ClientCodeID = currentRow.find("td:eq(6)").text();
            Email.ClientCode = currentRow.find("td:eq(7)").text();
            stopid = currentRow.find("td:eq(4)").text();
            var email1 = currentRow.find("td:eq(12) input").val();
            if (email1 === "") {
                alert("Email 1 is require");
                requireEmailField = false;
                return false;
            }
            else {
                Email.email1 = email1;
                requireEmailField = true;
            }
            var email2 = currentRow.find("td:eq(13) input").val();

            Email.email2 = email2;
            requireEmailField = true;

            var email3 = currentRow.find("td:eq(14) input").val();
            Email.email3 = email3;
            requireEmailField = true;

            var email4 = currentRow.find("td:eq(15) input").val();
            Email.email4 = email4;
            requireEmailField = true;

            // Mobile 1
            if (email1 === email2 && email1 !== "") {
                alert("Email 1 and 2 can't be same");
                requireEmailField = false;
                return false;
            }
            else if (email1 === email3 && email1 !== "") {
                alert("Email 1 and 3 can't be same");
                requireEmailField = false;
                return false;
            }
            else if (email1 === email4 && email1 !== "") {
                alert("Email 1 and 4 can't be same");
                requireEmailField = false;
                return false;
            }

            // Email 2
            else if (email2 === email3 && email2 !== "") {
                alert("Email 2 and 3 can't be same");
                requireEmailField = false;
                return false;
            }
            else if (email2 === email4 && email2 !== "") {
                alert("Email 2 and 4 can't be same");
                requireEmailField = false;
                return false;
            }

            // Mobile 3
            else if (email3 === email4 && email3 !== "") {
                alert("Email 3 and 4 can't be same");
                requireEmailField = false;
                return false;
            }
            var isEmail1Exists = currentRow.find("td:eq(8)").text();
            var isEmail2Exists = currentRow.find("td:eq(9)").text();
            var isEmail3Exists = currentRow.find("td:eq(10)").text();
            var isEmail4Exists = currentRow.find("td:eq(11)").text();
            if (isEmail1Exists === null) {
                isEmail1Exists = "0";
                Email.isEmail1Exists = isEmail1Exists;
            }
            else {
                Email.isEmail1Exists = isEmail1Exists;
            }
            if (isEmail2Exists === null) {
                isEmail2Exists = "0";
                Email.isEmail2Exists = isEmail2Exists;
            }
            else {
                Email.isEmail2Exists = isEmail2Exists;
            }
            if (isEmail3Exists === null) {
                isEmail3Exists = "0";
                Email.isEmail3Exists = isEmail3Exists;
            }
            else {
                Email.isEmail3Exists = isEmail3Exists;
            }
            if (isEmail4Exists === null) {
                isEmail4Exists = "0";
                Email.isEmail4Exists = isEmail4Exists;
            }
            else {
                Email.isEmail4Exists = isEmail4Exists;
            }
            AssignEmail.push(Email);
        });
    }
    if (requireField === false) {
        return false;
    }

    if (requireEmailField === false) {
        return false;
    }
    var Assign = {};
    Assign.AssignMobileList = AssignMobile;
    Assign.AssignEmailList = AssignEmail;
    Assign.stopid = stopid;
    Assign.PageNum = PageNum;
    Assign.PageSize = PageSize;
    $.ajax({
        type: "POST",
        url: './StopClientCodeMobileOTP.aspx/submitStopAssignMobile',
        data: '{mobileOTP: ' + JSON.stringify(Assign) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var results = JSON.parse(response.d);
                // bindStopForHeader_OTP(results.stopHeaderClass);
                $("#ModelAssignMobile").removeClass("md-show");
                $("#ddlBranch").val('');
                $("#ddlBilling").val('');
                $("#ddlService").val('');
                $("#ddlStop").val('');
                $("#lblStopMobile").text('');
                $("#lblStopEmail").text('');
                alert('Stop Assign Successfully');
                $("#tbodyStopAssignMobile").empty();
                $("#tbodyStopAssignEmail").empty();
                $("#chkEmailAssign").prop('checked', false);
                $("#chkMobileAssign").prop('checked', false);
                var emptyRoute = '<tr> <td colspan="14" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                $("#tbodyStopAssignMobile").append(emptyRoute);
                var emptyRoute1 = '<tr> <td colspan="16" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                $("#tbodyStopAssignEmail").append(emptyRoute1);
                searchStopForOTP_Header();
            }
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 401) {
                window.location.href = "logout.aspx";
            }
            else if (xhr.status === 408) {
                window.location.href = "logout.aspx";
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
    return false;
}


function roundVal(num, n) {
    return parseFloat(Math.round(num * Math.pow(10, n)) / Math.pow(10, n)).toFixed(n);
}


function formatDate(userDate) {
    var fDate = new Date(userDate);
    var day = ("0" + fDate.getDate()).slice(-2);
    var monthIndex = ("0" + (fDate.getMonth() + 1)).slice(-2);
    var year = fDate.getFullYear();
    var dateFormat = day + "/" + monthIndex + "/" + year;
    return dateFormat;
}
//$.ajaxSetup({
//    statusCode: {
//        401: function () {
//            location.href = "./login.cfm";

//        }
//    }
//});