
var cdpSiteURL, delay;
var activeAjaxConnections = 0;
var isFirstTimeLoad = true;
$(function () {
    setTimeout(CheckAjax, 100);
    setTimeout(DoNotCall, 100);
    delay = 500;
});
function DoNotCall() {
    isFirstTimeLoad: false;
}
function CheckAjax() {
    if (activeAjaxConnections === 0) {
        $(".loaderGIF").delay(2000).hide();
    }
    else {
        $(".loaderGIF").delay(2000).show();
    }
    setTimeout(CheckAjax, 150);
}

var errorAjax = "Plese Contact Admin";
$(document).ready(function () {
    cdpSiteURL = $("#hdnCDPSiteURL").val();
    alert("cdpSiteURL", cdpSiteURL);
});

function getcdpServiceCustomer() {
    var billtocustomerid = $('#ddlcdpBillingCustomer option:selected').val();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getServiceCustomer',
        data: '{billtocustomerid:"' + billtocustomerid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var customerList = results;
            $("#ddlcdpCustomer").empty();
            if (customerList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlcdpCustomer").append(options1);
                for (var a = 0; a < customerList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + customerList[a].customerid + '>' + customerList[a].customername + '</option>';
                    $("#ddlcdpCustomer").append(bill1);
                }
            }
            else {
                $("#ddlcdpCustomer").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlcdpCustomer").append(options01);
            }
            activeAjaxConnections--;
        },
        failure: function (response) {
            activeAjaxConnections--;
            swal({
                title: failureAjax,
                type: "Error"
            });
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 200) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else {
                swal({
                    title: errorAjax,
                    type: "Error"
                });
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });
}

function SearchCDP() {
    var branchid = $('#ddlcdpBranch option:selected').val();
    var billtocustomerid = $("#ddlcdpBillingCustomer option:selected").val();
    var servicecustomerid = $("#ddlcdpCustomer option:selected").val();
    var stopid = $("#txtStopId").val();
    var custstopid = $("#txtCustStopId").val();
    var stopname = $("#txtStopName").val();
    var fromDate = $('#txtFromDate').val();
    var toDate = $('#txtToDate').val();
    var fromselectDate = $('#txtFromDate').val().split("-").reverse().join("/");
    var toselectDate = $('#txtToDate').val().split("-").reverse().join("/");
    var slipno = $("#txtSlipNo").val();
    var dealercode = $("#txtDealerCode").val();
    var sealno = $("#txtSealNo").val();
    var Status = $('#ddlStatus option:selected').val();
    var discrepancy = $('#ddlDiscrepancy option:selected').val();
    var stoptype = $('#ddlStopType option:selected').val();

    
    var CurrentDate = new Date();
    var fromSelectedDate = new Date(fromselectDate);
    var toSelectedDate = new Date(toselectDate);
    if (CurrentDate < fromSelectedDate) {
        swal("Error", "From Date is more than CurrentDate", "error");
        return false;
    }
    if (CurrentDate < toSelectedDate) {
        swal("Error", "To Date is more than CurrentDate", "error");
        return false;
    }
    if (fromSelectedDate > toSelectedDate) {
        swal("Error", "From Date is more than To Date", "error");
        return false;
    }
    if (branchid === "" || branchid === null) {
        swal("Empty Field", "Please Select Branch", "error");
        return false;
    }
    if (fromDate === "" || fromDate === null) {
        swal("Empty Field", "Please Select From date", "error");
        return false;
    }
    if (toDate === "" || toDate === null) {
        swal("Empty Field", "Please Select To date", "error");
        return false;
    }
    SearchCDPList_Data(branchid, billtocustomerid, servicecustomerid, stopid, custstopid, stopname, fromDate, toDate, slipno, dealercode, sealno, Status, discrepancy, stoptype);
}

function clearhdnData() {
    $("#hdnBranchID").val('');
    $("#hdnBillingCustomerid").val('');
    $("#hdnServicecustomerid").val('');
    $("#hdndataEntryStatus").val('');
    $("#hdnMBCRunDate").val('');
}

function SearchCDPList_Data(branchid, billtocustomerid, servicecustomerid, stopid, custstopid, stopname, fromDate, toDate, slipno, dealercode, sealno, Status, discrepancy, stoptype) {
    clearhdnData();
    var CdpStop = {};
    CdpStop.branchid = branchid;
    CdpStop.billtocustomerid = billtocustomerid;
    CdpStop.customerid = servicecustomerid;
    CdpStop.stopid = stopid;
    CdpStop.custstopid = custstopid;
    CdpStop.stopName = stopname;
    CdpStop.fromdate = fromDate;
    CdpStop.todate = toDate;
    CdpStop.depslipno = slipno;
    CdpStop.dealercode = dealercode;
    CdpStop.sealno = sealno;
    CdpStop.status = Status;
    CdpStop.discrepancyEntry = discrepancy;
    CdpStop.stoptype = stoptype;

    $("#hdnBranchID").val(branchid);
    $("#hdnBillingCustomerid").val(billtocustomerid);
    $("#hdnServicecustomerid").val(servicecustomerid);
    $//("#hdnMBCRunDate").val(rundate);
    //$("#hdndataEntryStatus").val(dataEntryStatus);

    $("#divPartial").html('');

    $.ajax({
        type: "POST",
        url: '' + cdpSiteURL + '/CDPStop/SearchCDP',
        data: '{cdp: ' + JSON.stringify(CdpStop) + '}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
           
            //var result = JSON.parse(response);
            //var finalizeList = result;  //.finalizeList;

            $("#divPartial").html(response);

            //if (finalizeList.length !== 0) {
            //    $("#tbodyFinalizeDetails").empty();
            //    for (var r = 0; r < finalizeList.length; r++) {
                   
            //        var bind12 = "";
            //        bind12 += '<tr>';

            //        //bind12 += '<td><a href="#" class="btnsm" title="Cancel" onclick="imageMBCFinalize(this)"><i class="fa fa-image"></i></a></td>';


            //        bind12 += '<td class="hdndisplayData">' + finalizeList[r].cdpid + '</td>';
            //        bind12 += '<td>' + finalizeList[r].branch + '</td><td>' + finalizeList[r].stopid
            //            + '</td><td>' + finalizeList[r].custstopid + '</td><td>' + finalizeList[r].depslipno
            //            + '</td><td>' + finalizeList[r].stopname + '</td><td>' + finalizeList[r].addedon
            //            + '</td><td>' + finalizeList[r].slipAmt + '</td><td>' + finalizeList[r].PhyAmt
            //            + '</td><td>' + finalizeList[r].disc + '</td><td>' + finalizeList[r].stoptype
            //            + '</td><td>' + finalizeList[r].entryfrom + '</td>';

            //        $("#tbodyFinalizeDetails").append(bind12);


            //    }
            //}
            //else {
            //    $("#tbodyFinalizeDetails").empty();
            //    var emptyRoute = '<tr> <td colspan="8" valign="bottom" style="text-align: center">No Record Found</td></tr>';
            //    $("#tbodyFinalizeDetails").append(emptyRoute);
            //}
            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                InvalidSession();
            }
            if (xhr.status === 200) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else if (xhr.status === 401) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else if (xhr.status === 408) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });

}




function imageMBCFinalize(current) {
    $("#tbodyFinalizeDetails tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");
    var Dailyrunmbcid = $(current).closest("tr").find('td:eq(7)').text();

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/MBC/getImagePathDetails',
        data: '{Dailyrunmbcid:"' + Dailyrunmbcid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var imageFile = JSON.parse(response);
            $("#tbodyMBCFinalizeImage").empty();
            if (imageFile.length !== 0) {
                $("#MBCFinalizeImage").removeClass("md-show");
                $("#MBCFinalizeImage").addClass("md-show");
                for (var s = 0; s < imageFile.length; s++) {
                    var srNo = s + 1;
                    var bind2 = "";
                    bind2 += '<tr><td>' + srNo + '</td><td class="hdndisplayData">' + imageFile[s].photoid + '</td><td class="hdndisplayData">' + imageFile[s].dailyrunmbcid + '</td><td>' + imageFile[s].capturedon + '</td>';
                    bind2 += '<td><img class="img-thumbnail" src="' + imageFile[s].photoURL + '" onclick="openDepositeSlip(this)"/></td> <td>' + imageFile[s].phototype + '</td></tr> ';
                    $("#tbodyMBCFinalizeImage").append(bind2);
                }
            }
            else {
                $("#tbodyMBCFinalizeImage").empty();
                var emptyRoute1 = '<tr><td colspan="4" align="center"><img style="padding: 0.25rem;background-color: #fff;border: 1px solid #dee2e6;" width="200" height="200" src="' + cdpSiteURL + '/Content/assest/images/no-found.png" /></td></tr>';
                $("#tbodyMBCFinalizeImage").append(emptyRoute1);
            }

            activeAjaxConnections--;
        },
        failure: function (response) {
            activeAjaxConnections--;
            swal({
                title: failureAjax,
                type: "Error"
            });
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 200) {
                swal({
                    title: "Session Expire!",
                    text: "",
                    type: "Error"
                }, function () {
                    location.reload();
                });
            }
            else {
                swal({
                    title: errorAjax,
                    type: "Error"
                });
            }
        },
        beforeSend: function (xhr) {
            activeAjaxConnections++;
        }
    });



}

//SELECT DATEDIFF(day, '2017/08/05', '2017/08/25') AS DateDiff;

///1 2 2 ddmmyy 2 9 
//$("#textbox1").attr("disabled", "disabled"); 
//$("#textbox1").removeAttr("disabled"); 