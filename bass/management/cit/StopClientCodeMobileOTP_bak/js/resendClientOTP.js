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
            url: 'ResendOTP.aspx/GetServiceCustomer',
            data: '{billtocustomerid:"' + billtocustomerid + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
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
    $("#ddlBranch").change(function () {
        //$("#ddlStop").empty();
        //var options = "<option value=''>Select Stop</option>";
        var branchid = $('#ddlBranch option:selected').val();
        $('#ddlBilling').val('');
        $('#ddlService').val('');
        $('#ddlStop').val('');
        $.ajax({
            type: "POST",
            url: 'ResendOTP.aspx/GetRouteForStopClient',
            data: '{branchid:"' + branchid + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                var RouteList = JSON.parse(response.d);
                if (RouteList.length !== 0) {
                    $("#ddlRoute").empty();
                    var options = "<option value=''>Select Route No</option>";
                    $("#ddlRoute").append(options);
                    for (var j = 0; j < RouteList.length; j++) {
                        var bil = "";
                        bil = '<option value=' + RouteList[j].routeid + '>' + RouteList[j].routeno + '</option>';
                        $("#ddlRoute").append(bil);
                    }
                }
                else {
                    $("#ddlRoute").empty();
                    var options01 = "<option value=''>Select Route No</option>";
                    $("#ddlRoute").append(options01);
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
    $("#ddlService").change(function () {
        var billtocustomerid = $('#ddlBilling option:selected').val();
        var branchid = $('#ddlBranch option:selected').val();
        var customerid = $('#ddlService option:selected').val();
        $.ajax({
            type: "POST",
            url: 'ResendOTP.aspx/GetStopForClientCodeMobile',
            data: '{billtocustomerid:"' + billtocustomerid + '",branchid:"' + branchid + '",customerid:"' + customerid + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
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

});
//$(window).load(function () {
//    alert("window load occurred!");
//E8D35D12-1FBD-4C7B-98D6-8C280497B33A
//});


//- Approve
function approveChange(stopid) {
    $("#ModelApproveWindow").addClass("md-show");
    var mobile = "";
    GetNotApprovedOTPStop(stopid, mobile);
}

function searchApproveRejectData() {
    var mobile = $("#txtApproveReject").val();
    var stopID = OTPApproveRejectStopID;
    GetNotApprovedOTPStop(stopID, mobile);
}


function goBack() {
    window.history.back();
}

function searchResendOTPData() {
    var PageNum = 1;
    var PageSize = $("#txtPagination").val();
    var billtocustomerid = $('#ddlBilling option:selected').val();
    if (billtocustomerid === null || billtocustomerid === "") {
        billtocustomerid = 0;
    }
    var branchid = $('#ddlBranch option:selected').val();
    if (branchid === "" || branchid === null) {
        alert("Please Select Branch");
        return false;
    }
    var routeid = $('#ddlRoute option:selected').val();
    if (routeid === "" || routeid === null) {
        routeid = 0;
    }
    var customerid = $('#ddlService option:selected').val();
    if (customerid === "" || customerid === null) {
        customerid = 0;
    }
    var stopid = $('#ddlStop  option:selected').val();
    if (stopid === "" || stopid === null) {
        stopid = 0;
    }
    $.ajax({
        type: "POST",
        url: 'ResendOTP.aspx/searchResendOTPData',
        data: '{stopid:"' + stopid + '",branchid:"' + branchid + '",billtocustomerid:"' + billtocustomerid + '",customerid:"' + customerid + '",routeid:"' + routeid + '",PageNum:"' + PageNum + '",PageSize:"' + PageSize + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var resendMobileList = JSON.parse(response.d);
            //$('#ddlBilling').val('');
            //$('#ddlBranch').val('');
            //$('#ddlRoute').val('');
            //$('#ddlService').val('');
            //$('#ddlStop').val('');

            if (resendMobileList.length !== 0) {
                $("#tbodyResndOTPHeader").empty();
                bindResendOTPHeader(resendMobileList);
            }
            else {
                $("#tbodyResndOTPHeader").empty();
                var emptyRoute = '<tr> <td colspan="14" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                $("#tbodyResndOTPHeader").append(emptyRoute);
            }
            $("#panelSearch1").slideToggle("fast");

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

function onChangePickuptype(current) {
    var values = $(current).val();
    if (values === "1") {
        $(current).closest("tr").find('td:eq(15)  input').prop('disabled', false);
        $(current).closest("tr").find('td:eq(16)  select').prop('disabled', true);
        $(current).closest("tr").find('td:eq(15)  input').val('');
        $(current).closest("tr").find('td:eq(16)  select').val('');
    }
    else if (values === "2") {
        $(current).closest("tr").find('td:eq(15)  input').prop('disabled', true);
        $(current).closest("tr").find('td:eq(16)  select').prop('disabled', true);
        $(current).closest("tr").find('td:eq(15)  input').val('');
        $(current).closest("tr").find('td:eq(16)  select').val('');
    }
    else if (values === "3") {
        $(current).closest("tr").find('td:eq(15)  input').prop('disabled', true);
        $(current).closest("tr").find('td:eq(16)  select').prop('disabled', false);
        $(current).closest("tr").find('td:eq(15)  input').val('');
        $(current).closest("tr").find('td:eq(16)  select').val('');
    }
}

function bindResendOTPHeader(results) {
    var resendMobileList = results.OTPDataforResendList;
    var NoPickupReason = results.NoPickupReasonList;
    var billtocustomerid = $('#ddlBilling option:selected').val();
    var branchid = $('#ddlBranch option:selected').val();
    var customerid = $('#ddlService option:selected').val();
    var stopid = $('#ddlStop  option:selected').val();
    var countAll = 0;
    var idIsOTPViewAllowed = $("#idIsOTPViewAllowed").val();
    if (resendMobileList.length !== 0) {
        $("#tbodyResndOTPHeader").empty();
        var switchClass = "";
        $("#tbodyResndOTPHeader").empty();
        if (idIsOTPViewAllowed === "1") {
            switchClass = "";
            $("#thOTPData1").removeClass('hdndisplay1');
        }
        else {
            switchClass = "hdndisplay1";
            $("#thOTPData1").addClass('hdndisplay1');
        }
        for (var r = 0; r < resendMobileList.length; r++) {
            var bind2 = "";
            var billtocustomer = "";
            var customername = "";
            var stopdesc = "";
            var genDate = resendMobileList[r].generatedon;
            countAll = resendMobileList[r].countAll;
            var billtocustomer1 = resendMobileList[r].billtocustomer;
            var customername1 = resendMobileList[r].customername;
            var stopdesc1 = resendMobileList[r].stopdesc;

            if (billtocustomer1.length > 20) {
                billtocustomer = billtocustomer1.substring(0, 20) + "...";
            }
            else {
                billtocustomer = billtocustomer1;
            }
            if (customername1.length > 25) {
                customername = customername1.substring(0, 22) + "...";
            }
            else {
                customername = customername1;
            }
            if (customername1.length > 25) {
                customername = customername1.substring(0, 22) + "...";
            }
            else {
                customername = customername1;
            }
            if (stopdesc1.length > 25) {
                stopdesc = stopdesc1.substring(0, 22) + "...";
            }
            else {
                stopdesc = stopdesc1;
            }
            // var IsViewOTPAllowed1 = "1";
            var stopClientCodeOTPids = resendMobileList[r].stopClientCodeOTPid;
            var generatedonDate = formatDate(genDate);
            var ddlreasonID = "#ddlReasonOTP_" + r;
            bind2 += '<tr><td class="thOTPData1 ' + switchClass + '"><div class="btnDeleteData"><a href="#" class="icoClose" title="View OTP" onclick="ViewClientCodeOTP(this,' + stopClientCodeOTPids + ')"><i class="fa fa-eye"></i></a></div></td><td class="hdndisplay1">' + branchid + '</td> <td class="hdndisplay1">' + billtocustomerid + '</td><td class="hdndisplay1">' + customerid + '</td> <td class="hdndisplay1">' + stopid + '</td><td>' + resendMobileList[r].branchname + '</td><td>' + resendMobileList[r].routeno + '</td><td title="' + billtocustomer1 + '">' + billtocustomer + '</td><td title="' + customername1 + '">' + customername + '</td><td>' + resendMobileList[r].stopname + '</td><td title="' + stopdesc1 + '">' + stopdesc + '</td><td>' + resendMobileList[r].ClientCode + '</td><td class="hdndisplay1">' + resendMobileList[r].stopClientCodeOTPid + '</td>';
            bind2 += '<td class="hdndisplay1">' + resendMobileList[r].otp + '</td> <td class="thOTPData"><select id="ddlPickupType" onchange="onChangePickuptype(this)" name="select" class="form-control"><option value="1">Pickup</option><option value="2">Nil Pickup</option><option value="3">No Pickup</option></select></td> <td><input type="text" class="person1 form-control" placeholder="Amount" onkeypress="return isNumber(this,event)" /></td> <td class="thOTPData"><select id="ddlReasonOTP_' + r + '" name="select" class="form-control" disabled="disabled"></select></td> <td>' + generatedonDate + '</td> <td><a class="btn btn-primary btn-sm btn-sm1" onClick="resendMobileOTPData(this, ' + resendMobileList[r].stopid + ')">Resend</a></td><td class="hdndisplay1">' + resendMobileList[r].dailyrunstopid + '</td></tr>';
            $("#tbodyResndOTPHeader").append(bind2);

            if (NoPickupReason.length !== 0) {
                $(ddlreasonID).empty();
                var options = "<option value=''>Select Reason</option>";
                $(ddlreasonID).append(options);
                for (var j = 0; j < NoPickupReason.length; j++) {
                    var bil = "";
                    bil = '<option value=' + NoPickupReason[j].rejectedreasonid + '>' + NoPickupReason[j].rejectedreason + '</option>';
                    $(ddlreasonID).append(bil);
                }
            }
            else {
                $(ddlreasonID).empty();
                var options1 = "<option value=''>Select Reason</option>";
                $(ddlreasonID).append(options1);
            }

            //bind2 += '<td class="thOTP"><div class="onoffswitch not-allowed"><input type="checkbox" name="onoffswitch" class="onoffswitch-checkbox" id="onoffswitchHeader_' + r + '" onclick="cbChangeResendOTP(this, ' + resendMobileList[r].stopid + ')"><label class="onoffswitch-label" for="onoffswitchHeader_' + r + '"><span class="onoffswitch-inner"></span><span class="onoffswitch-switch"></span></label></div></td><td class="hdndisplay1">' + resendMobileList[r].dailyrunstopid + '</td></tr>';

        }

        $(".pageIndex").remove();
        resendMobileList_Pegination(countAll);
    }
    else {
        $("#tbodyResndOTPHeader").empty();
        var emptyRoute = '<tr> <td colspan="14" valign="bottom" style="text-align: center">No Record Found</td></tr>';
        $("#tbodyResndOTPHeader").append(emptyRoute);
    }

}

function ViewClientCodeOTP(current, stopClientCodeOTPid) {
    $("input[type='radio'][name='groupAmountMatch']").prop("checked", false);
    $("#lblOTPData").text('');
    $("#txtOtpRemarks").val('');
    $('#ddlReasonOTP option:selected').val();
    var pagenum1 = 1;
    $.ajax({
        type: "POST",
        url: 'ResendOTP.aspx/ViewClientCodeOTPData',
        data: '{stopClientCodeOTPid:"' + stopClientCodeOTPid + '",pageNum:"' + pagenum1 + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response.d === "-1") {
                window.location.href = "logout.aspx";
            }
            else {
                var OTPData = JSON.parse(response.d);
                var clientOTP = OTPData.OTPList;
                var imageFile = OTPData.ImageList;
                if (clientOTP.length !== 0) {
                    var DepositeSlipOTP = "";
                    $("#tbodyOTPViewData").empty();
                    for (var r = 0; r < clientOTP.length; r++) {
                        var bind2 = "";
                        bind2 += '<tr><td>Branch</td><td>' + clientOTP[r].branchname + '</td></tr>';
                        bind2 += '<tr><td>Stop Name</td><td>' + clientOTP[r].stopname + '</td></tr>';
                        bind2 += '<tr><td>Stop Desc</td><td>' + clientOTP[r].stopdesc + '</td></tr>';
                        bind2 += '<tr><td>ClientCode</td><td>' + clientOTP[r].ClientCode + '</td></tr>';
                        bind2 += '<tr><td>Billing Customer</td><td>' + clientOTP[r].billtocustomer + '</td></tr>';
                        bind2 += '<tr><td>Service Customer</td><td>' + clientOTP[r].customername + '</td></tr>';
                        bind2 += '<tr><td>OTP</td><td>' + clientOTP[r].otp + '</td></tr>';
                        bind2 += '<tr><td>Generated On</td><td>' + clientOTP[r].generatedon + '</td></tr>';
                        bind2 += '<tr><td>GeneartedByName</td><td>' + clientOTP[r].geneartedByName + '</td></tr>';
                        $("#tbodyOTPViewData").append(bind2);
                        DepositeSlipOTP = clientOTP[r].otp;
                        //var bind2 = "";
                        //bind2 += '<tr><td>' + nonOTPVerify[r].seq + '</td><td class="hdndisplay1">' + nonOTPVerify[r].StopClientCodeMobileHeaderId + '</td><td class="hdndisplay1">' + nonOTPVerify[r].stopid + '</td><td class="hdndisplay1">' + nonOTPVerify[r].stopClientCodeMobileOPTId + '</td><td>' + nonOTPVerify[r].stopname + '</td><td class="StopDataView"><span class="badge badge-danger">' + nonOTPVerify[r].clientcode + '</td><td>' + nonOTPVerify[r].personname + '</td><td>' + nonOTPVerify[r].mobileno + '</td>';
                        //bind2 += '<td id="tdInputOTP_' + r + '"><input type="text" class="form-control" onkeypress="return isNumber(event)" placeholder="OTP" /></td><td class="thOTP" id="tdSendOTP_' + r + '"><a href="#" class="btn btn-primary btn-sm" onclick="sendOTPforSTOP(this,' + nonOTPVerify[r].stopid + ')">Send</a></td><td class="thOTP" id="tdSwitchOTP_' + r + '"><div class="onoffswitch"><input type="checkbox" name="onoffswitch" class="onoffswitch-checkbox" id="onoffswitchOTP_' + r + '" onclick="cbChangeOTPVerifty(this, ' + nonOTPVerify[r].stopid + ')"><label class="onoffswitch-label" for="onoffswitchOTP_' + r + '"><span class="onoffswitch-inner"></span><span class="onoffswitch-switch"></span></label></div></td></tr>';
                        //$("#tbodyOTPVerifyMobile").append(bind2);
                    }
                   // $("#hdnDepositeSlipOTP").val(DepositeSlipOTP);
                }
                else {
                    $("#tbodyOTPViewData").empty();
                    var emptyRoute = '<tr> <td colspan="2" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyOTPViewData").append(emptyRoute);
                }
                if (imageFile.length !== 0) {
                    $("#tbodyOTPDepositSlip").empty();
                    var totaldepslipamount = "";
                    for (var i = 0; i < imageFile.length; i++) {
                        totaldepslipamount = imageFile[i].totaldepslipamount;
                        var bind1 = "";
                       // var imgpath = "2323"; //imageFile[i].photopath_internet_url;
                        var srNo = i + 1;
                        bind1 += '<tr><td>' + srNo + '</td><td><b>Captured On</b> : ' + imageFile[i].capturedon + '<br />&nbsp; <b>Dep Slip Amt</b> : ' + imageFile[i].depslipamount + '</td><td style="padding: .51em"><img class="img-thumbnail" src="' + imageFile[i].photopath_internet_url + '" onclick="openDepositeSlip(this)"/></td>';
                        $("#tbodyOTPDepositSlip").append(bind1);
                    }
                    $("#otpSlipTotalAmount").text(totaldepslipamount);
                }
                else {
                    $("#tbodyOTPDepositSlip").empty();
                    //var emptyRoute1 = '<tr><td><img class="img-thumbnail zoom"  width="150" height="150" src="image/no-found.png"/></td></tr>';
                    //$("#tbodyOTPDepositSlip").append(emptyRoute1);
                }
                $("#OTPDataView").addClass("md-show");
                $("#hdnstopClientCodeOTPid").val(stopClientCodeOTPid);
                //$("#deletedDataView").addClass("md-show");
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
function openDepositeSlip(current) {
    var image = $(current).attr('src');
    var slipAmount = $(current).closest("tr").find('td:eq(1)').text();
    $("#imageSlipAmount").text(slipAmount);
    $("#depositeImage").empty();
    var images = "<img id='imgrotates' class='imgrotate1 imgthumbnail' src='" + image + "' />";
    $("#depositeImage").append(images);
    $("#OTPDataView").removeClass("md-show");
    $("#DepositeSlipView").addClass("md-show");
}
function resendMobileList_Pegination(countAll) {

    $('.pageIndex').remove();
    var NavA = '#OTPNavID a';
    var NavAfirst = '#OTPNavID a:first';
    //$("#topOTPList").after('<div class="pageIndex row"><div class="col-sm-7"><p><b>Total Record ' + countAll + '</b></p></div><div class="dataTables_peginate col-sm-5"><ul class="pegination pull-right peginationOTP" style="display: flex !important;" id="OTPNavID"></ul></div></div>');
    $("#topOTPList1").after('<div class="pageIndex row"><div class="col-sm-2"><p><b>Total Record ' + countAll + '</b></p></div><div class="dataTables_peginate col-sm-10" style="overflow:auto"><ul class="list-inline" style="display: flex !important;" id="OTPNavID"></ul></div></div>');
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
        var billtocustomerid = $('#ddlBilling option:selected').val();
        if (billtocustomerid === null || billtocustomerid === "") {
            billtocustomerid = 0;
        }
        var branchid = $('#ddlBranch option:selected').val();
        if (branchid === "" || branchid === null) {
            branchid = 0;
        }
        var routeid = $('#ddlRoute option:selected').val();
        if (routeid === "" || routeid === null) {
            routeid = 0;
        }
        var customerid = $('#ddlService option:selected').val();
        if (customerid === "" || customerid === null) {
            customerid = 0;
        }
        var stopid = $('#ddlStop  option:selected').val();
        if (stopid === "" || stopid === null) {
            stopid = 0;
        }
        $.ajax({
            type: "POST",
            url: 'ResendOTP.aspx/searchResendOTPData',
            data: '{stopid:"' + stopid + '",branchid:"' + branchid + '",billtocustomerid:"' + billtocustomerid + '",customerid:"' + customerid + '",routeid:"' + routeid + '",PageNum:"' + PageNum + '",PageSize:"' + PageSize + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                var results = JSON.parse(response.d);

                //     bindResendOTPHeader(resendMobileList);
                var resendMobileList = results.OTPDataforResendList;
                var NoPickupReason = results.NoPickupReasonList;
                var billtocustomerid = $('#ddlBilling option:selected').val();
                var branchid = $('#ddlBranch option:selected').val();
                var customerid = $('#ddlService option:selected').val();
                var stopid = $('#ddlStop  option:selected').val();
                var idIsOTPViewAllowed = $("#idIsOTPViewAllowed").val();
                if (resendMobileList.length !== 0) {
                    var switchClass = "";
                    $("#tbodyResndOTPHeader").empty();
                    if (idIsOTPViewAllowed === "1") {
                        switchClass = "";
                        $("#thOTPData1").removeClass('hdndisplay1');
                    }
                    else {
                        switchClass = "hdndisplay1";
                        $("#thOTPData1").addClass('hdndisplay1');
                    }
                    for (var r = 0; r < resendMobileList.length; r++) {
                        var bind2 = "";
                        var billtocustomer = "";
                        var customername = "";
                        var stopdesc = "";
                        var genDate = resendMobileList[r].generatedon;
                        var billtocustomer1 = resendMobileList[r].billtocustomer;
                        var customername1 = resendMobileList[r].customername;
                        var stopdesc1 = resendMobileList[r].stopdesc;

                        if (billtocustomer1.length > 20) {
                            billtocustomer = billtocustomer1.substring(0, 20) + "...";
                        }
                        else {
                            billtocustomer = billtocustomer1;
                        }
                        if (customername1.length > 25) {
                            customername = customername1.substring(0, 22) + "...";
                        }
                        else {
                            customername = customername1;
                        }
                        if (customername1.length > 25) {
                            customername = customername1.substring(0, 22) + "...";
                        }
                        else {
                            customername = customername1;
                        }
                        if (stopdesc1.length > 25) {
                            stopdesc = stopdesc1.substring(0, 22) + "...";
                        }
                        else {
                            stopdesc = stopdesc1;
                        }
                        var generatedonDate = formatDate(genDate);
                        var IsViewOTPAllowed1 = "1";
                        var stopClientCodeOTPids = resendMobileList[r].stopClientCodeOTPid;
                        var ddlreasonID = "#ddlReasonOTP_" + r;
                        //<td class=""><a href="#" onclick="ViewClientCodeOTP(this,' + stopClientCodeOTPids + ')"><i class="fa fa-eye"></i></a>
                        bind2 += '<tr><td class="thOTPData1 ' + switchClass + '"><div class="btnDeleteData"><a href="#" class="icoClose" title="View OTP" onclick="ViewClientCodeOTP(this,' + stopClientCodeOTPids + ')"><i class="fa fa-eye"></i></a></div></td><td class="hdndisplay1">' + branchid + '</td> <td class="hdndisplay1">' + billtocustomerid + '</td><td class="hdndisplay1">' + customerid + '</td> <td class="hdndisplay1">' + stopid + '</td><td>' + resendMobileList[r].branchname + '</td><td>' + resendMobileList[r].routeno + '</td><td title="' + billtocustomer1 + '">' + billtocustomer + '</td><td title="' + customername1 + '">' + customername + '</td><td>' + resendMobileList[r].stopname + '</td><td title="' + stopdesc1 + '">' + stopdesc + '</td><td>' + resendMobileList[r].ClientCode + '</td><td class="hdndisplay1">' + resendMobileList[r].stopClientCodeOTPid + '</td>';
                        bind2 += '<td class="hdndisplay1">' + resendMobileList[r].otp + '</td> <td class="thOTPData"><select id="ddlStop" onchange="onChangePickuptype(this)" name="select" class="form-control"><option value="1">Pickup</option><option value="2">Nill Pickup</option><option value="3">No Pickup</option></select></td> <td><input type="text" class="person1 form-control" placeholder="Amount" onkeypress="return isNumber(this,event)" /></td> <td class="thOTPData"><select id="ddlReasonOTP_' + r + '" name="select" class="form-control" disabled="disabled"></select></td> <td>' + generatedonDate + '</td> <td><a class="btn btn-primary btn-sm btn-sm1" onClick="resendMobileOTPData(this, ' + resendMobileList[r].stopid + ')">Resend</a></td><td class="hdndisplay1">' + resendMobileList[r].dailyrunstopid + '</td></tr>';
                        $("#tbodyResndOTPHeader").append(bind2);

                        if (NoPickupReason.length !== 0) {
                            $(ddlreasonID).empty();
                            var options = "<option value=''>Select Reason</option>";
                            $(ddlreasonID).append(options);
                            for (var j = 0; j < NoPickupReason.length; j++) {
                                var bil = "";
                                bil = '<option value=' + NoPickupReason[j].rejectedreasonid + '>' + NoPickupReason[j].rejectedreason + '</option>';
                                $(ddlreasonID).append(bil);
                            }
                        }
                        else {
                            $(ddlreasonID).empty();
                            var options1 = "<option value=''>Select Reason</option>";
                            $(ddlreasonID).append(options1);
                        }

                        //bind2 += '<td class="thOTP"><div class="onoffswitch not-allowed"><input type="checkbox" name="onoffswitch" class="onoffswitch-checkbox" id="onoffswitchHeader_' + r + '" onclick="cbChangeResendOTP(this, ' + resendMobileList[r].stopid + ')"><label class="onoffswitch-label" for="onoffswitchHeader_' + r + '"><span class="onoffswitch-inner"></span><span class="onoffswitch-switch"></span></label></div></td><td class="hdndisplay1">' + resendMobileList[r].dailyrunstopid + '</td></tr>';

                    }

                    //$(".pageIndex").remove();
                    // resendMobileList_Pegination(countAll);
                }
                else {
                    $("#tbodyResndOTPHeader").empty();
                    var emptyRoute = '<tr> <td colspan="14" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                    $("#tbodyResndOTPHeader").append(emptyRoute);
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

function resendOTPdata(dailyrunstopid, stopClientCodeOTPid, pickupAmount, pickupType, rejectedreasonid, rejectedreason) {
    var rtnValue = "";
    $.ajax({
        type: "POST",
        url: 'ResendOTP.aspx/resendOTPdata',
        data: '{dailyrunstopid:"' + dailyrunstopid + '",stopClientCodeOTPid:"' + stopClientCodeOTPid + '",pickupAmount:"' + pickupAmount + '",pickupType:"' + pickupType + '",rejectedreasonid:"' + rejectedreasonid + '",rejectedreason:"' + rejectedreason + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var rtnValue = JSON.parse(response.d);
            if (rtnValue === "1") {
                alert("OTP Resend Successfully");
            }
            else if (rtnValue === 1) {
                alert("OTP Resend Successfully");
            }
            else {
                alert("Contact to Admin");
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
    return rtnValue;
}

function GetDepositeOTP() {
    
    var tableLength = $("#tbodyOTPDepositSlip tr").length;
    var stopClientCodeOTPid = $("#hdnstopClientCodeOTPid").val();
    var remark = $("#txtOtpRemarks").val();
    var reason = $('#ddlReasonOTP option:selected').val();
    var isAmountMatch = $("input[type='radio'][name='groupAmountMatch']:checked").val();

    if (tableLength === 0) {
        alert("You can't get OTP because Deposite slip is not sync yet");
    }
    else if (reason === null || reason === "") {
        reason = 0;
    }
    else if (isAmountMatch === undefined) {
        alert("Please select IsAmount Match");
    }
    else if (isAmountMatch === "0" && reason === "0" && remark === "") {
        alert("Please select Reason and enter Remark");
    }
    else if (isAmountMatch === "0" && reason === "0") {
        alert("Please select Reason");
    }
    else if (isAmountMatch === "0" && remark === "") {
        alert("Please enter Remark");
    }
    else {
        $.ajax({
            type: "POST",
            url: 'ResendOTP.aspx/searchDepositeOTP',
            data: '{stopClientCodeOTPid:"' + stopClientCodeOTPid + '",reason:"' + reason + '",isAmountMatch:"' + isAmountMatch + '",remark:"' + remark + '"}',
            contentType: "application/json; charset=utf-8",
            success: function (response) {
                if (response.d === "-1") {
                    window.location.href = "logout.aspx";
                }
                else {
                    var OTPVerify = JSON.parse(response.d);
                    //var OTPSlip = $("#hdnDepositeSlipOTP").val();
                    $("#lblOTPData").text(OTPVerify);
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
}

function resendMobileOTPData(current, stopid) {
    var checkID = current.id;
    var rejectedreason = "";

    //var stopname = $(current).closest("tr").find('td:eq(4)').text();
    var stopClientCodeOTPid = $(current).closest("tr").find('td:eq(12)').text();
    var pickupTypeID = $(current).closest("tr").find('td:eq(14) select').val();
    var pickupType = $(current).closest("tr").find('td:eq(14) select option:selected').text();
    var pickupAmount = $(current).closest("tr").find('td:eq(15) input').val();
    var rejectedreasonid = $(current).closest("tr").find('td:eq(16) select').val();
    if (rejectedreasonid !== "") {
        rejectedreason = $(current).closest("tr").find('td:eq(16) select option:selected').text();
    }
    var dailyrunstopid = $(current).closest("tr").find('td:eq(19)').text();
    if (pickupTypeID === "1" && pickupAmount !== "") {
        var rtnValue = resendOTPdata(dailyrunstopid, stopClientCodeOTPid, pickupAmount, pickupType, rejectedreasonid, rejectedreason);
    }
    else if (pickupTypeID === "1" && pickupAmount === "") {
        alert("Plese Enter Pickup Amount");
    }
    else if (pickupTypeID === "2" && pickupAmount === "" && rejectedreasonid === "") {
        if (pickupAmount === "") {
            pickupAmount === "0.00";
        }
        var rtnValue3 = resendOTPdata(dailyrunstopid, stopClientCodeOTPid, pickupAmount, pickupType, rejectedreasonid, rejectedreason);
    }
    else if (pickupTypeID === "3" && rejectedreasonid !== "") {
        var rtnValue4 = resendOTPdata(dailyrunstopid, stopClientCodeOTPid, pickupAmount, pickupType, rejectedreasonid, rejectedreason);
    }
    else if (pickupTypeID === "3" && rejectedreasonid === "") {
        alert("Plese Select No Pickup reason");
    }
}

function bindStopClientCodeData() {
    var dailyrunids = 1;
    var PageNum = 1;
    var PageSize = $("#txtPagination").val();
    $.ajax({
        type: "POST",
        url: 'ResendOTP.aspx/GetResendOTPData',
        // data: '{param:"' + dailyrunids + '"}',
        data: '{PageNum:"' + PageNum + '",PageSize:"' + PageSize + '"}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var results = JSON.parse(response.d);
            //$("#tbodyResndOTPHeader").empty();
            var BranchList = results.StopBranchList;
            var BillingList = results.BilingCustomerList;
            var viewOTPAllow = results.IsCopyAllowed;
            $("#ddlBranch").val('');
            $("#idIsOTPViewAllowed").val(viewOTPAllow);
            $("#ddlBranch").empty();
            $("#ddlBilling").empty();
            if (BranchList.length !== 0) {
                var options1 = "<option value=''>Select Branch</option>";
                $("#ddlBranch").append(options1);
                for (var i = 0; i < BranchList.length; i++) {
                    var bill1 = "";
                    bill1 = '<option value=' + BranchList[i].branchid + '>' + BranchList[i].branchname + '</option>';
                    $("#ddlBranch").append(bill1);
                }
            }
            if (BillingList.length !== 0) {
                var options2 = "<option value=''>Select BIlling Customer</option>";
                $("#ddlBilling").append(options2);
                for (var j = 0; j < BillingList.length; j++) {
                    var bill2 = "";
                    bil = '<option value=' + BillingList[j].billtocustomerid + '>' + BillingList[j].billtocustomer + '</option>';
                    $("#ddlBilling").append(bil);
                }
            }
            // bindResendOTPHeader(results);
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


function roundVal(num, n) {
    return parseFloat(Math.round(num * Math.pow(10, n)) / Math.pow(10, n)).toFixed(n);
}

function formatDate(userDate) {
    var fDate = new Date(userDate);
    var day = ("0" + fDate.getDate()).slice(-2);
    var monthIndex = ("0" + (fDate.getMonth() + 1)).slice(-2);
    var year = fDate.getFullYear();
    var hour = fDate.getHours() + "";
    var minutes = fDate.getMinutes() + "";

    var dateFormat = day + "/" + monthIndex + "/" + year + " " + hour + ":" + minutes;
    return dateFormat;
}