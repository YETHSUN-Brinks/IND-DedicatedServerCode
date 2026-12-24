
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
    //var element = $(".clearable-picker");//convert string to JQuery element
    //$(".clearable-picker").find('span').remove();

    $('#chkDenom').prop('checked', true);

    $("input[name='chkDemoDeposit']").click(function () {
        if ($("#chkDenom").is(":checked")) {
            $("#btnDenominationSlip").removeClass("disabledBtn");
            $("#txtTotalAmt1").removeAttr("disabled");
            $("#txtTotalAmt1").attr("disabled", "disabled");

            $("#TotalAmt1").removeClass("hdndisplayData");
            $("#TotalAmt1").addClass("hdndisplayData");
        } else {
            $(".tdNote").text('0');
            $(".tdCoin").text('0');
            $(".clsNote").val('');
            $(".clsCoin").val('');
            $("#txtTotalAmt1").removeAttr("disabled");
            $("#TotalAmt1").removeClass("hdndisplayData");

            Denomination('remove');
            $("#txtSealNo1").val('');

            $("#btnDenominationSlip").removeClass("disabledBtn");
            $("#btnDenominationSlip").addClass("disabledBtn");
        }
    });
});

function getDailyRunRoute() {
    var branchid = $('#ddlBranch option:selected').val();
    var pickupDate = $("#txtDateOfPickups").val();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getDailyRunRoute',
        data: '{branchid:"' + branchid + '",pickupDate:"' + pickupDate + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {

            var results = JSON.parse(response);
            var routeList = results;
            $("#ddlRouteNo").empty();

            if (routeList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlRouteNo").append(options1);
                for (var a = 0; a < routeList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + routeList[a].dailyrunid + '>' + routeList[a].routeno + '</option>';
                    $("#ddlRouteNo").append(bill1);
                }
            }
            else {
                $("#ddlRouteNo").empty();
                var options01 = "<option value='0'>--Select--</option>";
                $("#ddlRouteNo").append(options01);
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
                    type: "error"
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
/*SanthoshV - For ATM - Service Type 18/06/2023 START */
function DenomCalculationNotes() {
    var w2000Notes = $("#ATM2000Notes").val();
    var w500Notes = $("#ATM500Notes").val();
    var w200Notes = $("#ATM200Notes").val();
    var w100Notes = $("#ATM100Notes").val();
    var w50Notes = $("#ATM50Notes").val();
    var w2000NotesAct = $("#ATM2000NotesAct").val();
    var w500NotesAct = $("#ATM500NotesAct").val();
    var w200NotesAct = $("#ATM200NotesAct").val();
    var w100NotesAct = $("#ATM100NotesAct").val();
    var w50NotesAct = $("#ATM50NotesAct").val();
    var totalAmt = 0;
    var totalNotes = 0;

    if ((w2000Notes != undefined && w2000Notes != "" && parseInt(w2000Notes) >= 0) && (w2000NotesAct != undefined && w2000NotesAct != "" && parseInt(w2000NotesAct) >= 0)) {
        $("#ATM2000Diff").html(parseInt(w2000NotesAct) - parseInt(w2000Notes));
    }
    else {
        $("#ATM2000Diff").html(0);
    }
    if ((w500Notes != undefined && w500Notes != "" && parseInt(w500Notes) >= 0) && (w500NotesAct != undefined && w500NotesAct != "" && parseInt(w500NotesAct) >= 0)) {
        $("#ATM500Diff").html(parseInt(w500NotesAct) - parseInt(w500Notes));
    }
    else {
        $("#ATM500Diff").html(0);
    }
    if ((w200Notes != undefined && w200Notes != "" && parseInt(w200Notes) >= 0) && (w200NotesAct != undefined && w200NotesAct != "" && parseInt(w200NotesAct) >= 0)) {
        $("#ATM200Diff").html(parseInt(w200NotesAct) - parseInt(w200Notes));
    }
    else {
        $("#ATM200Diff").html(0);
    }
    if ((w100Notes != undefined && w100Notes != "" && parseInt(w100Notes) >= 0) && (w100NotesAct != undefined && w100NotesAct != "" && parseInt(w100NotesAct) >= 0)) {
        $("#ATM100Diff").html(parseInt(w100NotesAct) - parseInt(w100Notes));
    }
    else {
        $("#ATM100Diff").html(0);
    }
    if ((w50Notes != undefined && w50Notes != "" && parseInt(w50Notes) >= 0) && (w50NotesAct != undefined && w50NotesAct != "" && parseInt(w50NotesAct) >= 0)) {
        $("#ATM50Diff").html(parseInt(w50NotesAct) - parseInt(w50Notes));
    }
    else {
        $("#ATM50Diff").html(0);
    }
    if (w2000NotesAct != undefined && w2000NotesAct != "" && parseInt(w2000NotesAct) >= 0) {
        totalNotes += parseInt(w2000NotesAct);

        totalAmt += parseInt(w2000NotesAct) * 2000;
    }
    if (w500NotesAct != undefined && w500NotesAct != "" && parseInt(w500NotesAct) >= 0) {
        totalNotes += parseInt(w500NotesAct);
        totalAmt += parseInt(w500NotesAct) * 500;
    }
    if (w200NotesAct != undefined && w200NotesAct != "" && parseInt(w200NotesAct) >= 0) {
        totalNotes += parseInt(w200NotesAct);
        totalAmt += parseInt(w200NotesAct) * 200;
    }
    if (w100NotesAct != undefined && w100NotesAct != "" && parseInt(w100NotesAct) >= 0) {
        totalNotes += parseInt(w100NotesAct);
        totalAmt += parseInt(w100NotesAct) * 100;
    }
    if (w50NotesAct != undefined && w50NotesAct != "" && parseInt(w50NotesAct) >= 0) {
        totalNotes += parseInt(w50NotesAct);
        totalAmt += parseInt(w50NotesAct) * 50;
    }
    $("#lblTotalNotesATM").html(totalNotes);
    $("#lblTotalAmountATM").html(totalAmt);
}
//function DenomCalculationATM() {
//    var w2000Notes = $("#ATM2000Notes").val();
//    var w500Notes = $("#ATM500Notes").val();
//    var w200Notes = $("#ATM200Notes").val();
//    var w100Notes = $("#ATM100Notes").val();
//    var w50Notes = $("#ATM50Notes").val();
//    var totalAmt = 0;
//    var totalNotes = 0;
//    if (w2000Notes != undefined && w2000Notes != "" && parseInt(w2000Notes) > 0) {
//        $('#ATM2000NotesAct').val($('#ATM2000Notes').val());
//        var amt = parseInt(w2000Notes) * 2000;
//        totalAmt += amt;
//        totalNotes += parseInt(w2000Notes);
//        $("#ATM2000Amt").html(amt);
//    }
//    else {
//        if (w2000Notes != undefined && w2000Notes == "") {
//            $("#ATM2000Amt").html(0);
//        }
//    }
//    if (w500Notes != undefined && w500Notes != "" && parseInt(w500Notes) > 0) {
//        $('#ATM500NotesAct').val($('#ATM500Notes').val());
//        var amt = parseInt(w500Notes) * 500;
//        totalAmt += amt;
//        totalNotes += parseInt(w500Notes);
//        $("#ATM500Amt").html(amt);
//    }
//    else {
//        if (w500Notes != undefined && w500Notes == "") {
//            $("#ATM500Amt").html(0);
//        }
//    }
//    if (w200Notes != undefined && w200Notes != "" && parseInt(w200Notes) > 0) {
//        $('#ATM200NotesAct').val($('#ATM200Notes').val());
//        var amt = parseInt(w200Notes) * 200;
//        totalAmt += amt;
//        totalNotes += parseInt(w200Notes);
//        $("#ATM200Amt").html(amt);
//    }
//    else {
//        if (w200Notes != undefined && w200Notes == "") {
//            $("#ATM200Amt").html(0);
//        }
//    }
//    if (w100Notes != undefined && w100Notes != "" && parseInt(w100Notes) > 0) {
//        $('#ATM100NotesAct').val($('#ATM100Notes').val());
//        var amt = parseInt(w100Notes) * 100;
//        totalAmt += amt;
//        totalNotes += parseInt(w100Notes);
//        $("#ATM100Amt").html(amt);
//    }
//    else {
//        if (w100Notes != undefined && w100Notes == "") {
//            $("#ATM100Amt").html(0);
//        }
//    }
//    if (w50Notes != undefined && w50Notes != "" && parseInt(w50Notes) > 0) {
//        $('#ATM50NotesAct').val($('#ATM50Notes').val());
//        var amt = parseInt(w50Notes) * 50;
//        totalAmt += amt;
//        totalNotes += parseInt(w50Notes);
//        $("#ATM50Amt").html(amt);
//    }
//    else {
//        if (w50Notes != undefined && w50Notes == "") {
//            $("#ATM50Amt").html(0);
//        }
//    }
//    //$("#totalNotesAmtATMPickup").val(totalNotes);
//    //$("#totalNotesAmtATMact").val(totalNotes);
//    //$("#lblTotalNotesATM").html(totalNotes);
//    //$("#lblTotalAmountATM").html(totalAmt);
//    //$("#lblATMTotalAmountACT").html(totalAmt);
//    DenomCalculationNotes();
//}

/// changes for denomination mismatch by kumaran (25-8-2023)

var totalAmt = 0;
var totalNotes = 0;
function DenomCalculation2000ATM() {
    var w2000Notes = $("#ATM2000Notes").val();
    if (w2000Notes != undefined && w2000Notes != "" && parseInt(w2000Notes) >= 0) {
        $('#ATM2000NotesAct').val($('#ATM2000Notes').val());
        var amt = parseInt(w2000Notes) * 2000;
        $("#ATM2000Amt").html(amt);
        totalAmt += amt;
        totalNotes += parseInt(w2000Notes);
    }
    else {
        if (w2000Notes != undefined && w2000Notes == "") {
            $("#ATM2000Amt").html(0);
        }
    }
    DenomCalculationNotes();
}
function DenomCalculation500ATM() {
    var w500Notes = $("#ATM500Notes").val();
    if (w500Notes != undefined && w500Notes != "" && parseInt(w500Notes) >= 0) {
        $('#ATM500NotesAct').val($('#ATM500Notes').val());
        var amt = parseInt(w500Notes) * 500;
        $("#ATM500Amt").html(amt);
        totalAmt += amt;
        totalNotes += parseInt(w500Notes);
    }
    else {
        if (w500Notes != undefined && w500Notes == "") {
            $("#ATM500Amt").html(0);
        }
    }
    DenomCalculationNotes();
}
function DenomCalculation200ATM() {
    var w200Notes = $("#ATM200Notes").val();
    if (w200Notes != undefined && w200Notes != "" && parseInt(w200Notes) >= 0) {
        $('#ATM200NotesAct').val($('#ATM200Notes').val());
        var amt = parseInt(w200Notes) * 200;
        $("#ATM200Amt").html(amt);
        totalAmt += amt;
        totalNotes += parseInt(w200Notes);
    }
    else {
        if (w200Notes != undefined && w200Notes == "") {
            $("#ATM200Amt").html(0);
        }
    }
    DenomCalculationNotes();
}
function DenomCalculation100ATM() {
    var w100Notes = $("#ATM100Notes").val();
    if (w100Notes != undefined && w100Notes != "" && parseInt(w100Notes) >= 0) {
        $('#ATM100NotesAct').val($('#ATM100Notes').val());
        var amt = parseInt(w100Notes) * 100;
        $("#ATM100Amt").html(amt);
        totalAmt += amt;
        totalNotes += parseInt(w100Notes);
    }
    else {
        if (w100Notes != undefined && w100Notes == "") {
            $("#ATM100Amt").html(0);
        }
    }
    DenomCalculationNotes();

}
function DenomCalculation50ATM() {
    var w50Notes = $("#ATM50Notes").val();
    if (w50Notes != undefined && w50Notes != "" && parseInt(w50Notes) >= 0) {
        $('#ATM50NotesAct').val($('#ATM50Notes').val());
        var amt = parseInt(w50Notes) * 50;
        $("#ATM50Amt").html(amt);
        totalAmt += amt;
        totalNotes += parseInt(w50Notes);
    }
    else {
        if (w50Notes != undefined && w50Notes == "") {
            $("#ATM50Amt").html(0);
        }
    }
    DenomCalculationNotes();
}

function loadDataByATM() {
    $("#ATM2000Notes").val(0);
    $("#ATM500Notes").val(0);
    $("#ATM200Notes").val(0);
    $("#ATM100Notes").val(0);
    $("#ATM50Notes").val(0);
    $("#ATM2000NotesAct").val(0);
    $("#ATM500NotesAct").val(0);
    $("#ATM200NotesAct").val(0);
    $("#ATM100NotesAct").val(0);
    $("#ATM50NotesAct").val(0);
    $("#ATM2000Amt").html(0);
    $("#ATM500Amt").html(0);
    $("#ATM200Amt").html(0);
    $("#ATM100Amt").html(0);
    $("#ATM50Amt").html(0);

    $("#totalNotesAmtATMPickup").val(0);
    $("#totalNotesAmtATMact").val(0);
    $("#lblTotalNotesATM").html(0);
    $("#lblTotalAmountATM").html(0);
    $("#ddlBillToCustomer").empty();
    $("#ddlCustomerATM").empty();
    $("#ddlFeederBranch").empty();
    $("#txtSealNo3ATM").val('');
    $("#w3review").empty();
    var options5 = "<option value='0'>--Select--</option>";
    $("#ddlBillToCustomer").append(options5);
    $("#ddlCustomerATM").append(options5);
    $("#ddlFeederBranch").append(options5);
    $("#tbodyDepositFinalizeATM").empty();
    $("#tbodyCompletedFinalizeATM").empty();
    $("#ddlCustomerATM").prop("disabled", false);


    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getServiceTypeListATM',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var serviceList = results;
            $("#ddlServiceTypeATM").empty();

            if (serviceList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlServiceTypeATM").append(options1);
                for (var a = 0; a < serviceList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + serviceList[a].servicetypeid + '>' + serviceList[a].servicetype + '</option>';
                    $("#ddlServiceTypeATM").append(bill1);
                }
                var serviceTypeVal = $("#hdnServiceType").val();
                $("#ddlServiceTypeATM").val(serviceTypeVal);
            }
            else {
                $("#ddlServiceTypeATM").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlServiceTypeATM").append(options01);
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
    getBilltoCustomerlistATM();
}

function getBilltoCustomerlistATM() {
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getBillToCustomerATM',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var billingcustomersList = results;
            $("#ddlBillToCustomer").empty();
            if (billingcustomersList.length > 0) {
                $("#ddlBillToCustomer").empty();
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlBillToCustomer").append(options1);
                for (var s1 = 0; s1 < billingcustomersList.length; s1++) {
                    var bill1 = "";
                    bill1 = '<option value=' + billingcustomersList[s1].billtocustomerid + '>' + billingcustomersList[s1].billtocustomer + '</option>';
                    $("#ddlBillToCustomer").append(bill1);
                }
            }
            else {
                $("#ddlBillToCustomer").empty();
                var options01 = "<option value='0'>--Select--</option>";
                $("#ddlBillToCustomer").append(options01);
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

function loadDataBychequePickup() {
    $("#tbodyCompletedFinalizeCheque").empty();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getServiceTypeListCheque',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var serviceList = results;
            $("#ddlServiceTypeCheque").empty();
            $("#ddlServiceTypeCheque2").empty();
            if (serviceList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlServiceTypeCheque").append(options1);
                $("#ddlServiceTypeCheque2").append(options1);
                for (var a = 0; a < serviceList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + serviceList[a].servicetypeid + '>' + serviceList[a].servicetype + '</option>';
                    $("#ddlServiceTypeCheque").append(bill1);
                    $("#ddlServiceTypeCheque2").append(bill1);
                }
                var serviceTypeVal = $("#hdnServiceType").val();
                $("#ddlServiceTypeCheque").val(serviceTypeVal);
                $("#ddlServiceTypeCheque2").val(serviceTypeVal);
            }
            else {
                $("#ddlServiceTypeCheque").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlServiceTypeCheque").append(options01);
                $("#ddlServiceTypeCheque2").append(options01);
            }
            // Santhosh G - 09-08-23

            $("#ddlServiceTypeCheque3").empty();
            if (serviceList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlServiceTypeCheque3").append(options1);
                for (var a = 0; a < serviceList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + serviceList[a].servicetypeid + '>' + serviceList[a].servicetype + '</option>';
                    $("#ddlServiceTypeCheque3").append(bill1);
                }
                var serviceTypeVal = $("#hdnDrservicetypeidCheque3").val();
                $("#ddlServiceTypeCheque3").val(serviceTypeVal);
            }
            else {
                $("#ddlServiceTypeCheque3").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlServiceTypeCheque3").append(options01);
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

//added by priyanka 08012024
//function loaddataforcilentcode(stopID) {

//    $.ajax({
//        type: "POST",
//        async: false,
//        url: '' + cdpSiteURL + '/CDPStop/getCDPStopEntryByStopDataCilentCode',
//        data: '{stopID:"' + stopID + '"}',
//        contentType: "application/json; charset=utf-8",
//        dataType: "json",
//        success: function (response) {

//            var ClientCode = response;

//            $("#ddlClientCodeCQ").empty();
//            viewBycitClicked = true;

//            if (ClientCode.clientCodeList && ClientCode.clientCodeList.length > 0) {
//                var options1 = "<option value=''>--Select--</option>";
//                $("#ddlClientCodeCQ").append(options1);

//                for (var a = 0; a < ClientCode.clientCodeList.length; a++) {
//                    var bill1 = '<option value=' + ClientCode.clientCodeList[a].StopClientCodeID + '>' + ClientCode.clientCodeList[a].ClientCode + '</option>';
//                    $("#ddlClientCodeCQ").append(bill1);
                    
//                }
//            }

//            activeAjaxConnections--;
//        },

//        failure: function (response) {
//            activeAjaxConnections--;
//            swal({
//                title: failureAjax,
//                type: "Error"
//            });
//        },
//        error: function (xhr) {
//            activeAjaxConnections--;
//            if (xhr.status === 200) {
//                swal({
//                    title: "Session Expire!",
//                    text: "",
//                    type: "Error"
//                }, function () {
//                    location.reload();
//                });
//            }
//            else {
//                swal({
//                    title: errorAjax,
//                    type: "Error"
//                });
//            }
//        },
//        beforeSend: function (xhr) {
//            activeAjaxConnections++;
//        }
//    });
//}

function loadDataByATMAfterSave() {
    $("#ATM2000Notes").val(0);
    $("#ATM500Notes").val(0);
    $("#ATM200Notes").val(0);
    $("#ATM100Notes").val(0);
    $("#ATM50Notes").val(0);
    $("#ATM2000NotesAct").val(0);
    $("#ATM500NotesAct").val(0);
    $("#ATM200NotesAct").val(0);
    $("#ATM100NotesAct").val(0);
    $("#ATM50NotesAct").val(0);
    $("#ATM2000Amt").html(0);
    $("#ATM500Amt").html(0);
    $("#ATM200Amt").html(0);
    $("#ATM100Amt").html(0);
    $("#ATM50Amt").html(0);
    $("#ATM2000Diff").html(0);
    $("#ATM500Diff").html(0);
    $("#ATM200Diff").html(0);
    $("#ATM100Diff").html(0);
    $("#ATM50Diff").html(0);
    $("#totalNotesAmtATMPickup").val(0);
    $("#totalNotesAmtATMact").val(0);
    $("#lblTotalNotesATM").html(0);
    $("#lblTotalAmountATM").html(0);
    $("#txtSealNo3ATM").val('');
    $("#w3review").val('');

    /*    $("#ddlCustomerATM").prop("disabled", false);*/

}
function loadDataByChequeAfterSave() {

    $("#txtReqNo").val('');
    $("#txtChequeTotAmt").val('');
    $("#txtQuantity").val('');
    $("#txtCustomerName").val('');
    $("#txtaddress").val('');
    $("#ddlClientCodeCQ").val("0");
    $("#txtchequesealno").val('');
}



function getFeederBranchList() {
    var billtocustomerid = $('#ddlBillToCustomer option:selected').val();
    var customerid = $('#ddlCustomerATM option:selected').val();
    var branchid = $('#ddlBranch option:selected').val();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getFeederBranchATM',
        data: '{ customerid:"' + customerid + '", branchId:"' + branchid + '", billtocustomerId:"' + billtocustomerid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var feederBranchList = results;
            $("#ddlFeederBranch").empty();
            //if (routeList !== null) { }
            if (feederBranchList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlFeederBranch").append(options1);
                for (var a = 0; a < feederBranchList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + feederBranchList[a].FeederBranchId + '>' + feederBranchList[a].FeederBranchName + '</option>';
                    $("#ddlFeederBranch").append(bill1);
                }
            }
            //else if (results === "expire") {
            //    InvalidSession();
            //    activeAjaxConnections--;
            //}
            else {
                $("#ddlFeederBranch").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlFeederBranch").append(options01);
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

var Customer = 0;
function getCustomerListAddOtherBillCustomer() {
    var customerid = $('#ddlCustomerATM option:selected').val();
    var billtocustomerid = $('#ddlBillToCustomer option:selected').val();
    var branchid = $('#ddlBranch option:selected').val();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getServiceCustomerATM',
        data: '{ branchId:"' + branchid + '", billtocustomerId:"' + billtocustomerid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var customerList = results;
            if (customerid < 1) {
                $("#ddlCustomerATM").empty();
            }
            if (customerList.length > 0) {
                if (customerid < 1) {
                    var options1 = "<option value=''>--Select--</option>";
                    $("#ddlCustomerATM").append(options1);
                    for (var a = 0; a < customerList.length; a++) {
                        var bill1 = "";
                        bill1 = '<option value=' + customerList[a].customerid + '>' + customerList[a].customername + '</option>';
                        $("#ddlCustomerATM").append(bill1);
                    }
                }
            }
            else {
                $("#ddlCustomerATM").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlCustomerATM").append(options01);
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

$(document).ready(function () {
    $("a#btnATMAddOtherBillCustomer").click(function () {
        Customer = 1;
    });
});
function getCustomerList() {
    var customerid = $('#ddlCustomerATM option:selected').val();
    var billtocustomerid = $('#ddlBillToCustomer option:selected').val();
    var branchid = $('#ddlBranch option:selected').val();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getServiceCustomerATM',
        data: '{ branchId:"' + branchid + '", billtocustomerId:"' + billtocustomerid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var customerList = results;
            if (Customer == 0) {
                $("#ddlCustomerATM").empty();
                if (customerList.length > 0) {
                    var options1 = "<option value=''>--Select--</option>";
                    $("#ddlCustomerATM").append(options1);
                    for (var a = 0; a < customerList.length; a++) {
                        var bill1 = "";
                        bill1 = '<option value=' + customerList[a].customerid + '>' + customerList[a].customername + '</option>';
                        $("#ddlCustomerATM").append(bill1);
                    }
                }
                else {
                    $("#ddlCustomerATM").empty();
                    var options01 = "<option value=''>--Select--</option>";
                    $("#ddlCustomerATM").append(options01);
                }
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

/*SanthoshV - For ATM - Service Type 20/06/2023 END */
function getServiceCustomer() {

    var billtocustomerid = $('#ddlBillingCustomer option:selected').val();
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
            $("#ddlCustomer").empty();
            //if (routeList !== null) { }
            if (customerList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlCustomer").append(options1);
                for (var a = 0; a < customerList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + customerList[a].customerid + '>' + customerList[a].customername + '</option>';
                    $("#ddlCustomer").append(bill1);
                }
            }
            //else if (results === "expire") {
            //    InvalidSession();
            //    activeAjaxConnections--;
            //}
            else {
                $("#ddlCustomer").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlCustomer").append(options01);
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


//Search BGSJob Data
function SearchCDPStopEntry_Data() {
    $("#stopWithCIT").removeClass("rowdisabled");
    $("#stopWithCIT").addClass("rowdisabled");

    $("#stopWithATM").removeClass("searchblk");
    $("#stopWithATM").addClass("searchblk");

    $("#stopWithCheque").removeClass("searchblk");
    $("#stopWithCheque").addClass("searchblk");

    $("#tbodyCitHeader").empty();
    var bindCit = "";
    bindCit += '<tr><th title=""><span id="spanBranch"></span></th><th><span id="spanDateOfPickup"><i></i></span></th><th><span id="spanStopName"></span></th> <th><span id="spanBilling"></span></th>';
    bindCit += '<th><span id="spancustomer"></span></th> <th><span id="spanStopDesc"></span></th></tr>';

    $("#tbodyCitHeader").append(bindCit);

    var branchName = $('#ddlBranch option:selected').text();
    var pickupDate = $("#txtDateOfPickups").val();
    $("#spanBranch").text(branchName);
    $("#spanDateOfPickup").text(pickupDate);
    var branchid = $('#ddlBranch option:selected').val();
    var billtocustomerid = $('#ddlBillingCustomer option:selected').val();
    var customerid = $('#ddlCustomer option:selected').val();
    var pickupdate = $('#txtDateOfPickups').val();
    var dailyrunid = $('#ddlRouteNo option:selected').val();
    var stopName = $('#txtStopName').val();
    var depslipno = $('#txtDepositeSlipNo').val();
    var scratchcardno = $('#txtScratchCardNo').val();
    var pickupAmount = $('#txtPickupAmount').val();
    var flag = "ADD";
    if (branchid === "" || branchid === null) {
        //alert("Please Select Branch");
        swal("Empty Field", "Please Select Branch", "error");
        return false;
    }
    if (pickupdate === "" || pickupdate === null) {
        swal("Empty Field", "Please Select Pickup date", "error");
        return false;
    }
    //if (dailyrunid === "" || dailyrunid === null) {
    //    swal("Empty Field", "Please Select Route No", "error");
    //    return false;
    //}
    // added by kumaran for binddeposite if cdpid exist(23-9-2023)
    $("#hdntxtbranchidATM").val(branchid);
    $("#hdnPickUpDateATM").val(pickupdate);
    $("#hdnbranchidChq").val(branchid);
    $("#hdnPickUpDateChq").val(pickupdate);

    $("#TotalAmt1").removeClass("hdndisplayData");
    $("#TotalAmt1").addClass("hdndisplayData");
    $("#divDenomNamt").removeClass("disabledBtn");
    $("#divDenomNamt").addClass("disabledBtn");
    $('#chkDenom').prop('checked', true);

    $("#ServiceTypeChequePickUp").css("display", "none");
    $("#ServiceTypeATM").css("display", "none");
    $("#ServiceTypeCIT").css("display", "block");

    var CdpStop = {};
    CdpStop.branchid = branchid;
    CdpStop.billtocustomerid = billtocustomerid;
    CdpStop.customerid = customerid;
    CdpStop.pickupdate = pickupdate;
    CdpStop.dailyrunid = dailyrunid;
    CdpStop.stopName = stopName;
    CdpStop.depslipno = depslipno;
    CdpStop.scratchcardno = scratchcardno;
    CdpStop.pickupamount = pickupAmount;
    CdpStop.flag = flag;
    CdpStop.cdpid = null;
    $("#hdnCDPId").val(null);
    //$("#divPartial").html('');

    $.ajax({
        type: "POST",
        url: '' + cdpSiteURL + '/CDPStop/SearchCDPStopEntry',
        data: '{cdp: ' + JSON.stringify(CdpStop) + '}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var result = JSON.parse(response);
            //$("#divPartial").html(response);
            var stopList = result.stopList;
            $(".tdNote").text('0');
            $(".tdCoin").text('0');
            $(".clsNote").val('');
            $(".clsCoin").val('');
            // Kumaran(after search value will be reset) 13-7-2023
            $(".inptField").val('');
            $(".textArea").val('');
            $(".ddlField").val('0');
            $("#ATM2000Notes").val(0);
            $("#ATM500Notes").val(0);
            $("#ATM200Notes").val(0);
            $("#ATM100Notes").val(0);
            $("#ATM50Notes").val(0);
            $("#ATM2000NotesAct").val(0);
            $("#ATM500NotesAct").val(0);
            $("#ATM200NotesAct").val(0);
            $("#ATM100NotesAct").val(0);
            $("#ATM50NotesAct").val(0);
            $("#ATM2000Amt").html(0);
            $("#ATM500Amt").html(0);
            $("#ATM200Amt").html(0);
            $("#ATM100Amt").html(0);
            $("#ATM50Amt").html(0);
            $("#ATM2000Diff").html(0);
            $("#ATM500Diff").html(0);
            $("#ATM200Diff").html(0);
            $("#ATM100Diff").html(0);
            $("#ATM50Diff").html(0);
            $("#totalNotesAmtATMPickup").val(0);
            $("#totalNotesAmtATMact").val(0);
            $("#lblTotalNotesATM").html(0);
            $("#lblTotalAmountATM").html(0);
            $("#ddlBillToCustomer").empty();
            $("#ddlCustomerATM").empty();
            $("#ddlFeederBranch").empty();
            $("#txtSealNo3ATM").val('');
            $("#w3review").empty();
            var options5 = "<option value='0'>--Select--</option>";
            $("#ddlBillToCustomer").append(options5);
            $("#ddlCustomerATM").append(options5);
            $("#ddlFeederBranch").append(options5);
            $("#ddlCustomerATM").prop("disabled", false);

            if (stopList.length !== 0) {
                $("#tbodyDepSlipDetails").empty();
                $("#tbodyDepositeSlipsUnderStop").empty();
                $("#tbodyCompletedStopRoute").empty();
                $("#tbodyDepositFinalizeATM").empty();
                $("#tbodyCompletedFinalizeCheque").empty();
                $("#tbodyCompletedFinalizeATM").empty();
                for (var r = 0; r < stopList.length; r++) {
                    var bind12 = "";
                    var clickViewData = "";
                    var activity = stopList[r].activity;
                    var serviceType = stopList[r].servicetype;
                    var stopType = stopList[r].stoptype;

                    //if (activity === "CIT") {
                    //    clickViewData = "ViewbyCIT(this)";
                    //    if (serviceType === "Cheque Pickup" || serviceType === "Cheque Deposit" || serviceType === "Cheque Deposit Service Failure") {
                    //        clickViewData = "ViewbyChequePickup(this)";
                    //    }
                    //    else if (serviceType === "ATM Cash Withdrawal") {
                    //        clickViewData = "ViewbyATM(this)";
                    //    }
                    //}
                    //else if (activity === "ATM") {
                    //    clickViewData = "ViewbyATM(this)";
                    //}


                    if (stopType === "Atm Withdrawal") {
                        clickViewData = "ViewbyATM(this)";
                    }
                    else if (stopType === "Cheque Pickup") {
                        clickViewData = "ViewbyChequePickup(this)";
                    }
                    else {
                        clickViewData = "ViewbyCIT(this)";
                    }
                    var activeClass = "";

                    var viewClickbtn = "";
                    var addedit = stopList[r].addedit;
                    if (addedit === "Add") {

                        viewClickbtn = '<a href="#" class="btnsm btnedit" title="Add" onclick="' + clickViewData + '"><i class="fa fa-plus"></i></a>';
                    }
                    else {
                        viewClickbtn = '<a href="#" class="btnsm btnedit" title="Edit" onclick="' + clickViewData + '"><i class="fa fa-eye"></i></a>';
                        activeClass = 'class="activeTrView"';
                    }
                    var serviceType = "";
                    var pickupamount = "";
                    var vpickupamount = "";
                    pickupamount = stopList[r].pickupamount;
                    vpickupamount = roundVal(pickupamount, 2);
                    if (stopList[r].servicetype.length > 10) {
                        serviceType = stopList[r].servicetype.substring(0, 40);
                    }
                    else {
                        serviceType = stopList[r].servicetype;
                    }
                    bind12 += '<tr ' + activeClass + '><td class="hdndisplayData">' + stopList[r].stopid + '</td><td>' + viewClickbtn + '</td><td>' + stopList[r].stopname + '</td><td>' + vpickupamount + '</td><td title="' + stopList[r].servicetype + '">' + serviceType + '</td><td>' + stopList[r].routeno + '</td>';
                    bind12 += '<td>' + stopList[r].pickuptypenew + '</td><td class="hdndisplayData">' + stopList[r].customer + '</td><td class="hdndisplayData">' + stopList[r].dailyrunstopid + '</td><td class="hdndisplayData">' + stopList[r].dailyrunid + '</td><td class="hdndisplayData">' + stopList[r].billingcustomer + '</td><td class="hdndisplayData">' + stopList[r].stopdesc + '</td><td class="hdndisplayData">' + stopList[r].arrival_date + '</td><td class="hdndisplayData">' + stopList[r].arrival_time + '</td><td class="hdndisplayData">' + stopList[r].departure_date + '</td>';
                    bind12 += '<td class="hdndisplayData">' + stopList[r].departure_time + '</td> <td class="hdndisplayData">' + stopList[r].km + '</td> <td class="hdndisplayData">' + stopList[r].libamount + '</td> <td class="hdndisplayData">' + stopList[r].vehicletypeid + '</td> <td class="hdndisplayData">' + stopList[r].addedit + '</td> <td class="hdndisplayData">' + stopList[r].rundate + '</td> <td class="hdndisplayData">' + stopList[r].activity1 + '</td> <td class="hdndisplayData">' + stopList[r].drservicetypeid + '</td> <td class="hdndisplayData">' + stopList[r].nil_servicetypeid + '</td>';
                    bind12 += '<td class="hdndisplayData">' + stopList[r].no_servicetypeid + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].depslip_isalphanumeric + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].depslip_minimum_legth + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].depslip_maximum_legth + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].scratchcard_isalphanumeric + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].scratchcard_minimum_legth + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].scratchcard_maximum_legth + '</td>' +
                        '<td>' + stopList[r].entryFrom + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].stoptype + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].pickupamount + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].stopclientcodeid + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].Reason + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].IsDfsVisible + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].IsCancelIconVisible + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].isBurialCustomerVCBCompleted + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].ExtratColumn1_displayText + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].ExtratColumn1_minlength + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].ExtratColumn1_maxlength + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].ExtratColumn1_isalphanumeric + '</td>' +
                        '<td class="hdndisplayData">' + stopList[r].isExtraField1mandatory + '</td>' +
                        '</tr>';
                    $("#tbodyDepSlipDetails").append(bind12);
                    
                }
            }
            else {
                $("#tbodyDepSlipDetails").empty();
                //var emptyRoute = '<tr> <td colspan="7" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                //$("#tbodyDepSlipDetails").append(emptyRoute);
            }


            activeAjaxConnections--;
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                location.reload();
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

//SanthoshV viewBycitClicked 04-05-2023
var viewBycitClicked = false;


$(document).on('click', '.disabledBtn', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    return false;
});


//wasim khan 08-08-2025
var isBurialCustomerVCBCompleted = "";


function ViewbyCIT(current) {
    
    setTimeout(function () {
        activeAjaxConnections++;
    }, 10);
    $("#stopWithCIT").removeClass("hdndisplayData");
    $("#stopWithCIT").removeClass("rowdisabled");
    $("#stopWithCheque").addClass("hdndisplayData");
    $("#stopWithATM").removeClass("hdndisplayData");
    $("#stopWithATM").addClass("hdndisplayData");

    $(".tdNote").text('0');
    $(".tdCoin").text('0');
    $(".clsNote").val('');
    $(".clsCoin").val('');

    $(".inptField").val('');
    $(".ddlField").val('0');

    Denomination('remove');

    $("#txtDepSlip1").removeAttr("disabled");
    $("#txtScratchCard1").removeAttr("disabled");
    $("#txtChallanNo1").removeAttr("disabled");
    $("#txtUniqueCode1").removeAttr("disabled");
    $("#txtSealNo1").removeAttr("disabled");
    $("#ddlClientCode1").removeAttr("disabled");


    $("#tbodyDepSlipDetails tr").removeClass("activeTr");
    $("#tbodyDepSlipDetails tr").closest("tr.view").addClass("activeTrView");
    if ($(current).closest("tr").hasClass('activeTrView')) {
        $(current).closest("tr").removeClass("activeTrView");
        $(current).closest("tr").addClass("view");
    }
    $(current).closest("tr").addClass("activeTr");
    var stopID = $(current).closest("tr").find('td:eq(0)').text();
    var StopName = $(current).closest("tr").find('td:eq(2)').text();
    var pickuptypenew = $(current).closest("tr").find('td:eq(4)').text();
    var PickupAmount = $(current).closest("tr").find('td:eq(33)').text();
    var RouteNum = $(current).closest("tr").find('td:eq(5)').text();
    var customer = $(current).closest("tr").find('td:eq(7)').text();
    var dailyrunstopid = $(current).closest("tr").find('td:eq(8)').text();
    var dailyrunid = $(current).closest("tr").find('td:eq(9)').text();
    var billingcustomer = $(current).closest("tr").find('td:eq(10)').text();
    var stopdesc = $(current).closest("tr").find('td:eq(11)').text();
    var arrivalDate = $(current).closest("tr").find('td:eq(12)').text();
    var arrivalTime = $(current).closest("tr").find('td:eq(13)').text();
    var departureDate = $(current).closest("tr").find('td:eq(14)').text();
    var departureTime = $(current).closest("tr").find('td:eq(15)').text();
    var km = $(current).closest("tr").find('td:eq(16)').text();
    var libamount = $(current).closest("tr").find('td:eq(17)').text();
    var vehicletypeid = $(current).closest("tr").find('td:eq(18)').text();
    var varAddEdit = $(current).closest("tr").find('td:eq(19)').text();
    var rundate = $(current).closest("tr").find('td:eq(20)').text();
    var activity1 = $(current).closest("tr").find('td:eq(21)').text();
    var Drservicetypeid1 = $(current).closest("tr").find('td:eq(22)').text();
    var Drservicetypeid2 = $(current).closest("tr").find('td:eq(23)').text();
    var Drservicetypeid3 = $(current).closest("tr").find('td:eq(24)').text();

    var depslip_isalphanumeric = $(current).closest("tr").find('td:eq(25)').text();
    var depslip_minimum_legth = $(current).closest("tr").find('td:eq(26)').text();
    var depslip_maximum_legth = $(current).closest("tr").find('td:eq(27)').text();
    var scratchcard_isalphanumeric = $(current).closest("tr").find('td:eq(28)').text();
    var scratchcard_minimum_legth = $(current).closest("tr").find('td:eq(29)').text();
    var scratchcard_maximum_legth = $(current).closest("tr").find('td:eq(30)').text();
    var txtServiceType = $(current).closest("tr").find('td:eq(32)').text();
    var IsDfsVisible = $(current).closest("tr").find('td:eq(36)').text();
    var IsCancelIconVisible = $(current).closest("tr").find('td:eq(37)').text();
    isBurialCustomerVCBCompleted = $(current).closest("tr").find('td:eq(38)').text();
    var ExtraField1_displayText = $(current).closest("tr").find("td:eq(39)").text();
    var ExtraField1_minlength = $(current).closest("tr").find("td:eq(40)").text();
    var ExtraField1_maxlength = $(current).closest("tr").find("td:eq(41)").text();
    var ExtraField1_isAlphaNumeric = $(current).closest("tr").find("td:eq(42)").text();
    var isExtraField1mandatory = $(current).closest("tr").find("td:eq(43)").text();

    $("#hdndepslip_isalphanumeric").val(depslip_isalphanumeric);
    $("#hdndepslip_minimum_legth").val(depslip_minimum_legth);
    $("#hdndepslip_maximum_legth").val(depslip_maximum_legth);
    $("#hdnscratchcard_isalphanumeric").val(scratchcard_isalphanumeric);
    $("#hdnscratchcard_minimum_legth").val(scratchcard_minimum_legth);
    $("#hdnscratchcard_maximum_legth").val(scratchcard_maximum_legth);
    $("#hdnExtraField1_displayText").val(ExtraField1_displayText);
    $("#hdnExtraField1_minlength").val(ExtraField1_minlength);
    $("#hdnExtraField1_maxlength").val(ExtraField1_maxlength);
    $("#hdnExtraField1_isAlphaNumeric").val(ExtraField1_isAlphaNumeric);
    $("#hdnisExtraField1mandatory").val(isExtraField1mandatory);
    $("#hdnIsDfsVisible").val(IsDfsVisible);
    $("#IsCancelIconVisible").val(IsCancelIconVisible);
    var branchid = $('#ddlBranch option:selected').val();
    var branchName = $('#ddlBranch option:selected').text();
    var DateOfPickups = $("#txtDateOfPickups").val();

    if (isExtraField1mandatory === "1") {
        $("#lblExtraField1").html(ExtraField1_displayText + ' <span class="required" style="color:red;">*</span>');
        document.getElementById("txtChallanNo1").setAttribute("placeholder", ExtraField1_displayText);

        $("#txtChallanNo1")
            .attr("minlength", ExtraField1_minlength)
            .attr("maxlength", ExtraField1_maxlength)
            .attr("required", "required");

        $("#txtChallanNo1").off("keypress").on("keypress", function (e) {
            var ch = String.fromCharCode(e.which);

            if (ExtraField1_isAlphaNumeric === "1") {
                return /^[a-zA-Z0-9]$/.test(ch);
            }
            else {
                return /^[0-9]$/.test(ch);
            }
        });
    }
    else {

        $("#lblExtraField1").text(ExtraField1_displayText);
        document.getElementById("txtChallanNo1").setAttribute("placeholder", ExtraField1_displayText);

        $("#txtChallanNo1")
            .removeAttr("required")
            .removeAttr("minlength")
            .removeAttr("maxlength")
            .off("keypress");
    }

    $("#tbodyCitHeader").empty();
    var spanBranch = "";
    var spanStopName = "";
    var spanBilling = "";
    var spancustomer = "";
    var spanStopDesc = "";
    if (branchName > 21) {
        spanBranch = branchName.substring(0, 20) + "..";
    }
    else {
        spanBranch = branchName;
    }
    if (StopName > 21) {
        spanStopName = StopName.substring(0, 20) + "..";
    }
    else {
        spanStopName = StopName;
    }
    if (billingcustomer > 21) {
        spanBilling = billingcustomer.substring(0, 20) + "..";
    }
    else {
        spanBilling = billingcustomer;
    }
    if (customer > 21) {
        spancustomer = customer.substring(0, 20) + "..";
    }
    else {
        spancustomer = customer;
    }
    //if (customer > 21) {
    //    spanStopDesc = customer.substring(0, 20) + "..";
    //}
    //else {
    //    spanStopDesc = customer;
    //}
    spanStopDesc = stopdesc;
    var bindCit = "";
    bindCit += '<tr><th title="' + branchName + '"><span id="spanBranch">' + spanBranch + '</span></th><th><span id="spanDateOfPickup"><i>' + DateOfPickups + '</i></span></th>';
    bindCit += '<th title="' + StopName + '"><span id="spanStopName">' + spanStopName + '</span></th> <th title="' + billingcustomer + '"><span id="spanBilling">' + spanBilling + '</span></th>';
    bindCit += '<th title="' + customer + '"><span id="spancustomer">' + spancustomer + '</span></th> <th title="' + stopdesc + '"><span id="spanStopDesc">' + spanStopDesc + '</span></th></tr>';

    $("#tbodyCitHeader").append(bindCit);

    $("#hdnDrservicetypeid1").val(Drservicetypeid1);
    $("#hdnDrservicetypeid2").val(Drservicetypeid2);
    $("#hdnDrservicetypeid3").val(Drservicetypeid3);
    $("#hdntxtStopID").val(stopID);
    $("#txtStopID1").val(stopID);
    $("#txtRouteNum1").val(RouteNum);
    $("#txtRouteNum2").val(RouteNum);
    $("#txtRouteNum3").val(RouteNum);
    $("#txtRouteNum4").val(RouteNum);
    $("#txtrundate1").val(rundate);
    $("#txtrundate2").val(rundate);
    $("#txtrundate3").val(rundate);
    $("#txtrundate4").val(rundate);
    $("#txtBranchName1").val(branchName);
    $("#txtBranchName2").val(branchName);
    $("#txtBranchName3").val(branchName);
    $("#txtBranchName4").val(branchName);
    $("#hdntxtbranchid").val(branchid);
    $("#hdnPickUpDate").val(DateOfPickups);

    $("#txtdailyrunatmid").val(dailyrunstopid);
    $("#hdntxtDailyrunStopId").val(dailyrunstopid);
    $("#txtdailyrunid").val(dailyrunid);
    $("#txtvehicletypeid").val(vehicletypeid);

    //added by priyanka 31012024
    if (IsDfsVisible == 1) {
        $("#shiftno1").show();
        $("#posno1").show();
        $("#cashierno1").show();
    }
    else if (IsDfsVisible == 0) {
        $("#shiftno1").hide();
        $("#posno1").hide();
        $("#cashierno1").hide();
    }
    else {
        $("#shiftno1").hide();
        $("#posno1").hide();
        $("#cashierno1").hide();
    }

    $("#hdnStopType").val(txtServiceType);
    if (txtServiceType == "Cheque Pickup") {
        $("#ServiceTypeChequePickUp").css("display", "block");
        $("#ServiceTypeATM").css("display", "none");
        $("#ServiceTypeCIT").css("display", "none");
        $("#bottonDepositeSlipsUnderStop").css("display", "none");
        $("#CompStopRoute").css("display", "block");
    }
    else {
        $("#ServiceTypeChequePickUp").css("display", "none");
        $("#ServiceTypeATM").css("display", "none");
        $("#ServiceTypeCIT").css("display", "block");
        $("#bottonDepositeSlipsUnderStop").css("display", "block");
        $("#CompStopRoute").css("display", "block");
    }
    if (txtServiceType == "Atm Withdrawal") {
        $("#stopWithATM").removeClass("hdndisplayData");
        $("#stopWithCIT").addClass("hdndisplayData");
        $("#stopWithCheque").addClass("hdndisplayData");
        //$("#txtArrivalDateATM").val(arrivalDate);
        //$("#txtArrivalTimeATM").val(arrivalTime);
        //$("#txtDepartureDateATM").val(departureDate);
        //$("#txtDepartureTimeATM").val(departureTime);
        //$("#txtStopKMATM").val(km);
        //$("#txtLiabilityAmtATM").val(libamount);
    }
    else {
        $("#stopWithATM").addClass("hdndisplayData");
        $("#stopWithCIT").removeClass("hdndisplayData");
        $("#stopWithCheque").addClass("hdndisplayData");
    }

    $("#TotalAmt1").removeClass("hdndisplayData");
    $("#TotalAmt1").addClass("hdndisplayData");
    $("#txtTotalAmt1").removeAttr("disabled");
    $("#txtTotalAmt1").attr("disabled", "disabled");
    if (varAddEdit === "Add") {
        $("#hdnisFirstTime").val("Yes");
        $("#hdnPickupSaveType").val("Insert");
        $(".headerField").removeAttr("disabled");
        $('#chkDenom').prop('checked', true);
        $("#btnDenominationSlip").removeClass("disabledBtn");
        $("#btnAddNewSealPickup").removeClass("disabledBtn");
        $("#btnAddNewDepSlipPickup").removeClass("disabledBtn");
        $("#btnAddNewSealPickup").addClass("disabledBtn");
        $("#btnAddNewDepSlipPickup").addClass("disabledBtn");
       
        if (IsCancelIconVisible == 1) {
            $("#btnSaveCancelPickupData").removeClass("disabledBtn");
            $("#CancelAlerttext").hide();
        }
        else if (IsCancelIconVisible == 0) {
            $("#btnSaveCancelPickupData").addClass("disabledBtn");
            $("#CancelAlerttext").show();
        }      


    }
    else if (varAddEdit === "Edit") {
        $("#hdnisFirstTime").val("No");
        $("#hdnPickupSaveType").val("UpdateGrid");
        $(".headerField").removeAttr("disabled");
        $(".headerField").attr("disabled", "disabled");
        $("#btnDenominationSlip").removeClass("disabledBtn");
        

        $("#divDenomNamt").removeClass("disabledBtn");
        $("#divDenomNamt").addClass("disabledBtn");

        $("#btnAddNewSealPickup").removeClass("disabledBtn");
        $("#btnAddNewDepSlipPickup").removeClass("disabledBtn");
    }

   


    if (IsDfsVisible === "1") {
        $("#shiftno1").show();
        $("#posno1").show();
        $("#cashierno1").show();
    }
	 else {
        $("#shiftno1").hide();
        $("#posno1").hide();
        $("#cashierno1").hide();
    }

    

    if (activity1 === "DELIVERY" && varAddEdit === "Add") {
        $("#divDenomNamt").removeClass("hdndisplayData");
        $("#divDenomNamt").removeClass("disabledBtn");
        $('#chkDenom').prop('checked', true);
        $("#citPickupAmountID").text('');
        $("#citPickupAmountID").text('DELIVERY Amt.');
        //------------------------------------------------
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUp").removeClass("disabledField");
        $("#nav_NillPickUp").removeClass("disabledField");
        $("#nav_NoPickUp").removeClass("disabledField");
        $("#nav_CancelPickup").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");

        $("#nav_PickUp").addClass("active");
        $("#nav_One").addClass("active show");
        $("#txtTotalAmt1").removeAttr("disabled", "disabled");
        $("#TotalAmt1").removeClass("hdndisplayData");
    }
    else if (activity1 === "DEPOSIT" && varAddEdit === "Add") {
        $("#divDenomNamt").removeClass("hdndisplayData");
        $("#divDenomNamt").removeClass("disabledBtn");
        $('#chkDenom').prop('checked', true);
        $("#citPickupAmountID").text('');
        $("#citPickupAmountID").text('DEPOSIT Amt.');
        //------------------------------------------------
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUp").removeClass("disabledField");
        $("#nav_NillPickUp").removeClass("disabledField");
        $("#nav_NoPickUp").removeClass("disabledField");
        $("#nav_CancelPickup").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");

        $("#nav_PickUp").addClass("active");
        $("#nav_One").addClass("active show");
        $("#TotalAmt1").removeClass("hdndisplayData");
    }
    else if (activity1 === "DELIVERY" && varAddEdit === "Edit") {
        $("#divDenomNamt").removeClass("hdndisplayData");
        //$('#chkDenom').prop('checked', true);

        $("#divDenomNamt").removeClass("disabledBtn");
        $("#divDenomNamt").addClass("disabledBtn");
        $('#chkDenom').prop('checked', true);
        $("#citPickupAmountID").text('');
        $("#citPickupAmountID").text('DELIVERY Amt.');
        //------------------------------------------------
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUp").removeClass("disabledField");
        $("#nav_NillPickUp").removeClass("disabledField");
        $("#nav_NoPickUp").removeClass("disabledField");
        $("#nav_CancelPickup").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");

        $("#nav_PickUp").addClass("active");
        $("#nav_One").addClass("active show");
        $("#nav_NillPickUp").addClass("disabledField");
        $("#nav_NoPickUp").addClass("disabledField");
        $("#nav_CancelPickup").addClass("disabledField");
        $("#TotalAmt1").removeClass("hdndisplayData");
        // $("#TotalAmt1").addClass("hdndisplayData");
    }
    else if (activity1 === "DEPOSIT" && varAddEdit === "Edit") {
        $("#divDenomNamt").removeClass("hdndisplayData");
        //$('#chkDenom').prop('checked', true);

        $("#divDenomNamt").removeClass("disabledBtn");
        $("#divDenomNamt").addClass("disabledBtn");
        $('#chkDenom').prop('checked', true);
        $("#citPickupAmountID").text('');
        $("#citPickupAmountID").text('DEPOSIT Amt.');
        //------------------------------------------------
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUp").removeClass("disabledField");
        $("#nav_NillPickUp").removeClass("disabledField");
        $("#nav_NoPickUp").removeClass("disabledField");
        $("#nav_CancelPickup").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");

        $("#nav_PickUp").addClass("active");
        $("#nav_One").addClass("active show");
        $("#nav_NillPickUp").addClass("disabledField");
        $("#nav_NoPickUp").addClass("disabledField");
        $("#nav_CancelPickup").addClass("disabledField");
        $("#TotalAmt1").removeClass("hdndisplayData");
    }
    else if (activity1 === "PICKUP" && varAddEdit === "Edit") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUp").removeClass("disabledField");
        $("#nav_NillPickUp").removeClass("disabledField");
        $("#nav_NoPickUp").removeClass("disabledField");
        $("#nav_CancelPickup").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");

        $("#nav_PickUp").addClass("active");
        $("#nav_One").addClass("active show");
        $("#nav_NillPickUp").addClass("disabledField");
        $("#nav_NoPickUp").addClass("disabledField");
        $("#nav_CancelPickup").addClass("disabledField");
        $("#divDenomNamt").removeClass("hdndisplayData");
        $("#divDenomNamt").addClass("hdndisplayData");

    }
    else if (activity1 === "PICKUP" && varAddEdit === "Add") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUp").removeClass("disabledField");
        $("#nav_NillPickUp").removeClass("disabledField");
        $("#nav_NoPickUp").removeClass("disabledField");
        $("#nav_CancelPickup").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");

        $("#nav_PickUp").addClass("active");
        $("#nav_One").addClass("active show");
        $("#divDenomNamt").removeClass("hdndisplayData");
        $("#divDenomNamt").addClass("hdndisplayData");

    }
    else if (activity1 === "NIL PICKUP" && varAddEdit === "Edit") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUp").removeClass("disabledField");
        $("#nav_NillPickUp").removeClass("disabledField");
        $("#nav_NoPickUp").removeClass("disabledField");
        $("#nav_CancelPickup").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");
        $("#bottonDepositeSlipsUnderStop").addClass("hdndisplay");

        $("#nav_PickUp").addClass("disabledField");
        $("#nav_NillPickUp").addClass("active");
        $("#nav_Two").addClass("active show");
        $("#nav_NoPickUp").addClass("disabledField");
        $("#nav_CancelPickup").addClass("disabledField");
    }
    else if (activity1 === "NO PICKUP" && varAddEdit === "Edit") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUp").removeClass("disabledField");
        $("#nav_NillPickUp").removeClass("disabledField");
        $("#nav_NoPickUp").removeClass("disabledField");
        $("#nav_CancelPickup").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");
        $("#bottonDepositeSlipsUnderStop").addClass("hdndisplay");

        $("#nav_PickUp").addClass("disabledField");
        $("#nav_NillPickUp").addClass("disabledField");
        $("#nav_NoPickUp").addClass("active");
        $("#nav_Three").addClass("active show");
        $("#nav_CancelPickup").addClass("disabledField");
    }
    else if (activity1 === "CANCEL PICKUP" && varAddEdit === "Edit") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUp").removeClass("disabledField");
        $("#nav_NillPickUp").removeClass("disabledField");
        $("#nav_NoPickUp").removeClass("disabledField");
        $("#nav_CancelPickup").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");
        $("#bottonDepositeSlipsUnderStop").addClass("hdndisplay");


        $("#nav_NoPickUp").addClass("disabledField");
        $("#nav_NillPickUp").addClass("disabledField");
        $("#nav_PickUp").addClass("disabledField");
        $("#nav_CancelPickup").addClass("active");
        $("#nav_Four").addClass("active show");
    }
   

    $("#hdnAddEdit").val(varAddEdit);
    $("#txtArrivalDate1").val(arrivalDate);
    $("#txtArrivalDate2").val(arrivalDate);
    $("#txtArrivalDate3").val(arrivalDate);
    $("#txtArrivalTime1").val(arrivalTime);
    $("#txtArrivalTime2").val(arrivalTime);
    $("#txtArrivalTime3").val(arrivalTime);
    $("#txtDepartureDate1").val(departureDate);
    $("#txtDepartureDate2").val(departureDate);
    $("#txtDepartureDate3").val(departureDate);
    $("#txtDepartureTime1").val(departureTime);
    $("#txtDepartureTime2").val(departureTime);
    $("#txtDepartureTime3").val(departureTime);
    $("#txtStopKM1").val(km);
    $("#txtStopKM2").val(km);
    $("#txtStopKM3").val(km);
    $("#txtLiabilityAmt").val(libamount);

    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getCDPStopEntryByStopData',
        data: '{stopID:"' + stopID + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            viewBycitClicked = true;
            var results = JSON.parse(response);
            bindPikupTabData(results);
            bindDepositeDataAfterSubmit();
            var servicetype1 = $("#hdnDrservicetypeid1").val();
            var servicetype2 = $("#hdnDrservicetypeid2").val();
            var servicetype3 = $("#hdnDrservicetypeid3").val();
            $("#ddlServiceType1").val(servicetype1);
            $("#ddlServiceType2").val(servicetype2);
            $("#ddlServiceType3").val(servicetype3);
            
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
    setTimeout(function () {
        activeAjaxConnections--;
    }, 100);

    

    setTimeout(function () {
        function disableButton(id) {
            $("#" + id).addClass("disabledBtn");
        }

        function enableButton(id) {
            $("#" + id).removeClass("disabledBtn");
        }

        if (isBurialCustomerVCBCompleted == 1) {
            disableButton("btnDenominationSlip");
            disableButton("btnAddNewSealPickup");
            disableButton("btnSavePickupData");
            disableButton("btnAddNewDepSlipPickup");
            disableButton("btnSaveNoPickupData");
            disableButton("btnSaveNilPickupData");
            disableButton("btnSaveCancelPickupData");


            $(".vault-alert")
                .text("Modification not allowed — VCB for this entry is closed. ")
                .show();
        }
        else if (isBurialCustomerVCBCompleted == 0) {
            enableButton("btnDenominationSlip");
            enableButton("btnAddNewSealPickup");
            enableButton("btnSavePickupData");
            enableButton("btnAddNewDepSlipPickup");
            enableButton("btnSaveNoPickupData");
            enableButton("btnSaveNilPickupData");
            enableButton("btnSaveCancelPickupData");
           
            $(".vault-alert").hide();
        }

    }, 1000);
    

}

function bindPikupTabData(results) {
    var servicePickList = results.clsService.PickList;
    var serviceNilPickList = results.clsService.nilPickList;
    var serviceNoPickList = results.clsService.failPickList;
    var currencyList = results.currencyList;
    var clientCodeList = results.clientCodeList;
    var billingcustomersList = results.billingcustomerList;
    var hdnServiceTypeData = $("#hdnStopType").val();
    if (hdnServiceTypeData == "Atm Withdrawal") {
        getServiceTypeATM();
    }

    else {
        if (servicePickList.length > 0) {
            $("#ddlServiceType1").empty();
            for (var s1 = 0; s1 < servicePickList.length; s1++) {
                var bill1 = "";
                bill1 = '<option value=' + servicePickList[s1].servicetypeid + '>' + servicePickList[s1].servicetype + '</option>';
                $("#ddlServiceType1").append(bill1);
            }
        }
        else {
            $("#ddlServiceType1").empty();
            var options01 = "<option value='0'>--Select--</option>";
            $("#ddlServiceType1").append(options01);
        }
    }
    if (serviceNilPickList.length > 0) {
        $("#ddlServiceType2").empty();
        for (var s2 = 0; s2 < serviceNilPickList.length; s2++) {
            var bill2 = "";
            bill2 = '<option value=' + serviceNilPickList[s2].servicetypeid + '>' + serviceNilPickList[s2].servicetype + '</option>';
            $("#ddlServiceType2").append(bill2);
        }
    }
    else {
        $("#ddlServiceType2").empty();
        var options02 = "<option value='0'>--Select--</option>";
        $("#ddlServiceType2").append(options02);
    }
    if (serviceNoPickList.length > 0) {
        $("#ddlServiceType3").empty();
        for (var s3 = 0; s3 < serviceNoPickList.length; s3++) {
            var bill3 = "";
            bill3 = '<option value=' + serviceNoPickList[s3].servicetypeid + '>' + serviceNoPickList[s3].servicetype + '</option>';
            $("#ddlServiceType3").append(bill3);
        }
    }
    else {
        $("#ddlServiceType3").empty();
        var options03 = "<option value='0'>--Select--</option>";
        $("#ddlServiceType3").append(options03);
    }


    if (clientCodeList.length > 0) {
        $("#ddlClientCode1").empty();
        $("#ddlClientCode2").empty();
        $("#ddlClientCode3").empty();
        var options5 = "<option value='0'>--Select--</option>";
        $("#ddlClientCode1").append(options5);
        $("#ddlClientCode2").append(options5);
        $("#ddlClientCode3").append(options5);
        for (var cl = 0; cl < clientCodeList.length; cl++) {
            var bill5 = "";
            bill5 = '<option value=' + clientCodeList[cl].StopClientCodeID + '>' + clientCodeList[cl].ClientCode + '</option>';
            $("#ddlClientCode2").append(bill5);
            $("#ddlClientCode3").append(bill5);
            $("#ddlClientCode1").append(bill5);
        }
    }
    else {
        $("#ddlClientCode1").empty();
        $("#ddlClientCode2").empty();
        $("#ddlClientCode3").empty();
        var options05 = "<option value='0'>--Select--</option>";
        $("#ddlClientCode1").append(options05);
        $("#ddlClientCode2").append(options05);
        $("#ddlClientCode3").append(options05);
    }

    $("#ddlClientCodeCQ").empty();
    if (clientCodeList.length > 0) {
        var options1 = "<option value=''>--Select--</option>";
        $("#ddlClientCodeCQ").append(options1);
        for (var a = 0; a < clientCodeList.length; a++) {
            var bill1 = "";
            bill1 = '<option value=' + clientCodeList[a].StopClientCodeID + '>' + clientCodeList[a].ClientCode + '</option>';
            $("#ddlClientCodeCQ").append(bill1);
        }       
        var CilentcodeVal = $("#hdnDrcilentcodeidCheque").val();
        $("#ddlClientCodeCQ").val(CilentcodeVal);
    }
    else {
        $("#ddlClientCodeCQ").empty();
        var options01 = "<option value=''>--Select--</option>";
        $("#ddlClientCodeCQ").append(options01);
    }



    var reasonNillPickList = results.clsReason.nillPickList;
    var reasonNoPickList = results.clsReason.noPickList;
    var reasonCancelPickList = results.clsReason.cancelPickList;

    if (reasonNillPickList.length > 0) {
        $("#ddlReason1").empty();
        $("#ddlReasonCheque3").empty();
        var options6 = "<option value='0'>--Select--</option>";
        $("#ddlReason1").append(options6);
        $("#ddlReasonCheque3").append(options6);
        for (var r1 = 0; r1 < reasonNillPickList.length; r1++) {
            var bill6 = "";
            bill6 = '<option value=' + reasonNillPickList[r1].rejectedreasonid + '>' + reasonNillPickList[r1].rejectedreason + '</option>';
            $("#ddlReason1").append(bill6);
            $("#ddlReasonCheque3").append(bill6);
            
        }
    }
    else {
        $("#ddlReasonCheque3").empty();
        var options06 = "<option value='0'>--Select--</option>";
        $("#ddlReasonCheque3").append(options06);
    }

    if (reasonNoPickList.length > 0) {
        $("#ddlReason2").empty();
        var options7 = "<option value='0'>--Select--</option>";
        $("#ddlReason2").append(options7);
        for (var r2 = 0; r2 < reasonNoPickList.length; r2++) {
            var bill7 = "";
            bill7 = '<option value=' + reasonNoPickList[r2].rejectedreasonid + '>' + reasonNoPickList[r2].rejectedreason + '</option>';
            $("#ddlReason2").append(bill7);
        }
    }
    else {
        $("#ddlReason2").empty();
        var options07 = "<option value='0'>--Select--</option>";
        $("#ddlReason2").append(options07);
    }

    if (reasonCancelPickList.length > 0) {
        $("#ddlReason3").empty();
        var options8 = "<option value='0'>--Select--</option>";
        $("#ddlReason3").append(options8);
        for (var r3 = 0; r3 < reasonCancelPickList.length; r3++) {
            var bill8 = "";
            bill8 = '<option value=' + reasonCancelPickList[r3].rejectedreasonid + '>' + reasonCancelPickList[r3].rejectedreason + '</option>';
            $("#ddlReason3").append(bill8);
        }
    }
    else {
        $("#ddlReason3").empty();
        var options08 = "<option value='0'>--Select--</option>";
        $("#ddlReason3").append(options08);
    }
   

}

var viewByATMClicked = false;

function ViewbyATM(current) {

    $("#stopWithCIT").addClass("hdndisplayData");
    $("#stopWithCheque").addClass("hdndisplayData");
    $("#stopWithATM").removeClass("hdndisplayData");
    $("#stopWithATM").removeClass("searchblk");

    /// for checking cheque pickup page kumaran 18-7-2023
    //$("#stopWithATM").addClass("hdndisplayData");
    //$("#stopWithCheque").removeClass("hdndisplayData");

    $("#tbodyDepSlipDetails tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");
    var stopID = $(current).closest("tr").find('td:eq(0)').text();
    var StopName = $(current).closest("tr").find('td:eq(2)').text();
    var customer = $(current).closest("tr").find('td:eq(8)').text();
    var billingcustomer = $(current).closest("tr").find('td:eq(9)').text();
    var stopdesc = $(current).closest("tr").find('td:eq(10)').text();
    var arrivalDate = $(current).closest("tr").find('td:eq(12)').text();
    var arrivalTime = $(current).closest("tr").find('td:eq(13)').text();
    var departureDate = $(current).closest("tr").find('td:eq(14)').text();
    var departureTime = $(current).closest("tr").find('td:eq(15)').text();
    var km = $(current).closest("tr").find('td:eq(16)').text();
    var libamount = $(current).closest("tr").find('td:eq(17)').text();
    var Drservicetypeid1 = $(current).closest("tr").find('td:eq(22)').text();
    var txtServiceType = $(current).closest("tr").find('td:eq(32)').text();
    var RouteNum = $(current).closest("tr").find('td:eq(5)').text();
    var rundate = $(current).closest("tr").find('td:eq(20)').text();
    var branchName = $('#ddlBranch option:selected').text();

    $("#hdnStopType").val(txtServiceType);
    $("#txtArrivalDateATM").val(arrivalDate);
    $("#txtArrivalTimeATM").val(arrivalTime);
    $("#txtDepartureDateATM").val(departureDate);
    $("#txtDepartureTimeATM").val(departureTime);
    $("#txtStopKMATM").val(km);
    $("#txtLiabilityAmtATM").val(libamount);
    $("#hdnServiceType").val(Drservicetypeid1);
    $("#txtRouteNum1ATM").val(RouteNum);
    $("#txtBranchName1ATM").val(branchName);
    $("#txtrundate1ATM").val(rundate);

    $("#tbodyDepSlipDetails tr").removeClass("activeTr");
    $("#tbodyDepSlipDetails tr").closest("tr.view").addClass("activeTrView");
    if ($(current).closest("tr").hasClass('activeTrView')) {
        $(current).closest("tr").removeClass("activeTrView");
        $(current).closest("tr").addClass("view");
    }

    $(current).closest("tr").addClass("activeTr");
    /*loadDataByATM();*/
    var stopID = $(current).closest("tr").find('td:eq(0)').text();
    var StopName = $(current).closest("tr").find('td:eq(2)').text();
    var pickuptypenew = $(current).closest("tr").find('td:eq(4)').text();
    var PickupAmount = $(current).closest("tr").find('td:eq(33)').text();
    var RouteNum = $(current).closest("tr").find('td:eq(5)').text();
    var customer = $(current).closest("tr").find('td:eq(7)').text();
    var dailyrunstopid = $(current).closest("tr").find('td:eq(8)').text();
    var dailyrunid = $(current).closest("tr").find('td:eq(9)').text();
    var billingcustomer = $(current).closest("tr").find('td:eq(10)').text();
    var stopdesc = $(current).closest("tr").find('td:eq(11)').text();
    var arrivalDate = $(current).closest("tr").find('td:eq(12)').text();
    var arrivalTime = $(current).closest("tr").find('td:eq(13)').text();
    var departureDate = $(current).closest("tr").find('td:eq(14)').text();
    var departureTime = $(current).closest("tr").find('td:eq(15)').text();
    var km = $(current).closest("tr").find('td:eq(16)').text();
    var libamount = $(current).closest("tr").find('td:eq(17)').text();
    var vehicletypeid = $(current).closest("tr").find('td:eq(18)').text();
    var varAddEdit = $(current).closest("tr").find('td:eq(19)').text();
    var rundate = $(current).closest("tr").find('td:eq(20)').text();
    var activity1 = $(current).closest("tr").find('td:eq(21)').text();
    var Drservicetypeid1 = $(current).closest("tr").find('td:eq(22)').text();
    var Drservicetypeid2 = $(current).closest("tr").find('td:eq(23)').text();
    var Drservicetypeid3 = $(current).closest("tr").find('td:eq(24)').text();
    var Sealnumber = $(current).closest("tr").find('td:eq()').text();

    var depslip_isalphanumeric = $(current).closest("tr").find('td:eq(25)').text();
    var depslip_minimum_legth = $(current).closest("tr").find('td:eq(26)').text();
    var depslip_maximum_legth = $(current).closest("tr").find('td:eq(27)').text();
    var scratchcard_isalphanumeric = $(current).closest("tr").find('td:eq(28)').text();
    var scratchcard_minimum_legth = $(current).closest("tr").find('td:eq(29)').text();
    var scratchcard_maximum_legth = $(current).closest("tr").find('td:eq(30)').text();
    var txtServiceType = $(current).closest("tr").find('td:eq(32)').text();

    $("#hdntxtdailyrunidATM").val(dailyrunid);
    //$("#hdnAddEditATM").val(varAddEdit);
    $("#hdntxtDailyrunStopIdATM").val(dailyrunstopid);
    $("#hdndepslip_isalphanumeric").val(depslip_isalphanumeric);
    $("#hdndepslip_minimum_legth").val(depslip_minimum_legth);
    $("#hdndepslip_maximum_legth").val(depslip_maximum_legth);
    $("#hdnscratchcard_isalphanumeric").val(scratchcard_isalphanumeric);
    $("#hdnscratchcard_minimum_legth").val(scratchcard_minimum_legth);
    $("#hdnscratchcard_maximum_legth").val(scratchcard_maximum_legth);
    var branchid = $('#ddlBranch option:selected').val();
    var branchName = $('#ddlBranch option:selected').text();
    var DateOfPickups = $("#txtDateOfPickups").val();
    //commented SanthoshV 18-04-2023 to get current daily run Id
    //var dailyrunid = $('#ddlRouteNo option:selected').val();
    // alert(dailyrunid);

    if (varAddEdit == "Add") {
        $("#btnSaveAtmPickupData").removeClass("disabledBtn");
        $("#btnATMAddOtherBillCustomer").addClass("disabledBtn");
        $("#btnAddMoreSeal").addClass("disabledBtn");
        $("#ddlCustomerATM").prop("disabled", false);
        $("#txtArrivalDateATM").removeAttr("disabled");
        $("#txtArrivalTimeATM").removeAttr("disabled");
        $("#txtDepartureDateATM").removeAttr("disabled");
        $("#txtDepartureTimeATM").removeAttr("disabled");
        $("#txtStopKMATM").removeAttr("disabled");
        $("#txtLiabilityAmtATM").removeAttr("disabled");
    }
    else if (varAddEdit === "Edit") {
        $("#btnSaveAtmPickupData").addClass("disabledBtn");
        $("#btnATMAddOtherBillCustomer").removeClass("disabledBtn");
        $("#btnAddMoreSeal").removeClass("disabledBtn");
        $("#txtArrivalDateATM").attr("disabled", "disabled");
        $("#txtArrivalTimeATM").attr("disabled", "disabled");
        $("#txtDepartureDateATM").attr("disabled", "disabled");
        $("#txtDepartureTimeATM").attr("disabled", "disabled");
        $("#txtStopKMATM").attr("disabled", "disabled");
        $("#txtLiabilityAmtATM").attr("disabled", "disabled");
    }

    $("#tbodyCitHeader").empty();
    var spanBranch = "";
    var spanStopName = "";
    var spanBilling = "";
    var spancustomer = "";
    var spanStopDesc = "";
    if (branchName > 21) {
        spanBranch = branchName.substring(0, 20) + "..";
    }
    else {
        spanBranch = branchName;
    }
    if (StopName > 21) {
        spanStopName = StopName.substring(0, 20) + "..";
    }
    else {
        spanStopName = StopName;
    }
    if (billingcustomer > 21) {
        spanBilling = billingcustomer.substring(0, 20) + "..";
    }
    else {
        spanBilling = billingcustomer;
    }
    if (customer > 21) {
        spancustomer = customer.substring(0, 20) + "..";
    }
    else {
        spancustomer = customer;
    }
    //if (customer > 21) {
    //    spanStopDesc = customer.substring(0, 20) + "..";
    //}
    //else {
    //    spanStopDesc = customer;
    //}
    spanStopDesc = stopdesc;
    var bindCit = "";
    bindCit += '<tr><th title="' + branchName + '"><span id="spanBranch">' + spanBranch + '</span></th><th><span id="spanDateOfPickup"><i>' + DateOfPickups + '</i></span></th>';
    bindCit += '<th title="' + StopName + '"><span id="spanStopName">' + spanStopName + '</span></th> <th title="' + billingcustomer + '"><span id="spanBilling">' + spanBilling + '</span></th>';
    bindCit += '<th title="' + customer + '"><span id="spancustomer">' + spancustomer + '</span></th> <th title="' + stopdesc + '"><span id="spanStopDesc">' + spanStopDesc + '</span></th></tr>';

    $("#tbodyCitHeader").append(bindCit);

    $("#hdnDrservicetypeid1").val(Drservicetypeid1);
    $("#hdnDrservicetypeid2").val(Drservicetypeid2);
    $("#hdnDrservicetypeid3").val(Drservicetypeid3);
    $("#hdntxtStopID").val(stopID);
    $("#txtStopID1").val(stopID);
    $("#txtRouteNum1").val(RouteNum);
    $("#txtRouteNum2").val(RouteNum);
    $("#txtRouteNum3").val(RouteNum);
    $("#txtRouteNum4").val(RouteNum);
    $("#txtrundate1").val(rundate);
    $("#txtrundate2").val(rundate);
    $("#txtrundate3").val(rundate);
    $("#txtrundate4").val(rundate);
    $("#txtBranchName1").val(branchName);
    $("#txtBranchName2").val(branchName);
    $("#txtBranchName3").val(branchName);
    $("#txtBranchName4").val(branchName);
    $("#hdntxtbranchidATM").val(branchid);
    $("#hdnPickUpDateATM").val(DateOfPickups);
    $("#txtdailyrunatmid").val(dailyrunstopid);
    $("#hdntxtDailyrunStopIdATM").val(dailyrunstopid);
    $("#hdntxtdailyrunidATM").val(dailyrunid);
    $("#txtvehicletypeid").val(vehicletypeid);

    $("#TotalAmt1").removeClass("hdndisplayData");
    $("#TotalAmt1").addClass("hdndisplayData");
    $("#txtTotalAmt1").removeAttr("disabled");
    $("#txtTotalAmt1").attr("disabled", "disabled");

    loadDataByATM();
    /*bindDepositeDataAfterSubmitATM();*/
    /// uncommented to check for depslip grid load when view by eye icon 14-7-2023
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getCDPStopEntryByStopData',
        data: '{stopID:"' + stopID + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            viewByATMClicked = true;
            var results = JSON.parse(response);
            btnATMAddOtherBillCustomerClicked = true;
            bindDepositeDataAfterSubmitATM();
            var customerList = results;
            $("#ddlCustomerATM").empty();
            Customer = 0;
            if (customerList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlCustomerATM").append(options1);
                for (var a = 0; a < customerList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + customerList[a].customerid + '>' + customerList[a].customername + '</option>';
                    $("#ddlCustomerATM").append(bill1);
                }
            }
            else {
                $("#ddlCustomerATM").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlCustomerATM").append(options01);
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
function viewDepositeSlipsUnderStopsATM(current) {

    $("#hdnAddEditATM").val('Edit');
    $("#btnSaveAtmPickupData").removeClass("disabledBtn");
    $("#ddlCustomerATM").prop("disabled", true);
    $("#tbodyDepositFinalizeATM tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");

    var cdpid = $(current).closest("tr").find('td:eq(1)').text();

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/GetDepositeBindingDataATM',
        data: '{cdpid:"' + cdpid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            if (results.length !== 0) {
                for (var s = 0; s < results.length; s++) {
                    var cdpid_Ret = results[s].Cdpid;
                    var billtocustomerid = results[s].BillToCustomerid;
                    var Customerid = results[s].CustomerId;
                    var feederbranchid = results[s].FeederBranchid;
                    var sealno = results[s].Sealno;
                    var dsn2000_pcs = results[s].W2000;
                    var dsn2000_amt = results[s].W2000_Amt;
                    var dsn500_pcs = results[s].W500;
                    var dsn500_amt = results[s].W500_Amt;
                    var dsn200_pcs = results[s].W200;
                    var dsn200_amt = results[s].W200_Amt;
                    var dsn100_pcs = results[s].W100;
                    var dsn100_amt = results[s].W100_Amt;
                    var dsn50_pcs = results[s].W50;
                    var dsn50_amt = results[s].W50_Amt;
                    var actual_2000 = results[s].W2000_Actual;
                    var actual_500 = results[s].W500_Actual;
                    var actual_200 = results[s].W200_Actual;
                    var actual_100 = results[s].W100_Actual;
                    var actual_50 = results[s].W50_Actual;
                    var diff_2000 = results[s].W2000_Diff;
                    var diff_500 = results[s].W500_Diff;
                    var diff_200 = results[s].W200_Diff;
                    var diff_100 = results[s].W100_Diff;
                    var diff_50 = results[s].W50_Diff;
                }
            }
            $.ajax({
                type: "POST",
                async: false,
                url: '' + cdpSiteURL + '/CDPStop/getBillToCustomerATM',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var results = JSON.parse(response);
                    var billingcustomersList = results;
                    $("#ddlBillToCustomer").empty();
                    if (billingcustomersList.length > 0) {
                        $("#ddlBillToCustomer").empty();
                        var options1 = "<option value=''>--Select--</option>";
                        $("#ddlBillToCustomer").append(options1);
                        for (var s1 = 0; s1 < billingcustomersList.length; s1++) {
                            var bill1 = "";
                            bill1 = '<option value=' + billingcustomersList[s1].billtocustomerid + '>' + billingcustomersList[s1].billtocustomer + '</option>';
                            $("#ddlBillToCustomer").append(bill1);
                        }
                        $("#ddlBillToCustomer").val(billtocustomerid);
                    }
                    else {
                        $("#ddlBillToCustomer").empty();
                        var options01 = "<option value='0'>--Select--</option>";
                        $("#ddlBillToCustomer").append(options01);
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

            GetCustomerListForATM(Customerid);
            GetFeederBranchForATM(feederbranchid);

            $("#hdntxtcdpidATM").val(cdpid_Ret);
            //$("#ddlBillToCustomer").val(billtocustomerid);
            //$("#ddlCustomerATM").val(customerid);
            //$("#ddlFeederBranch").val(feederbranchid);
            $("#txtSealNo3ATM").val(sealno);
            $("#ATM2000Notes").val(dsn2000_pcs);
            $("#ATM2000Amt").text(dsn2000_amt);
            $("#ATM500Notes").val(dsn500_pcs);
            $("#ATM500Amt").text(dsn500_amt);
            $("#ATM200Notes").val(dsn200_pcs);
            $("#ATM200Amt").text(dsn200_amt);
            $("#ATM100Notes").val(dsn100_pcs);
            $("#ATM100Amt").text(dsn100_amt);
            $("#ATM50Notes").val(dsn50_pcs);
            $("#ATM50Amt").text(dsn50_amt);
            $("#ATM2000NotesAct").val(actual_2000);
            $("#ATM500NotesAct").val(actual_500);
            $("#ATM200NotesAct").val(actual_200);
            $("#ATM100NotesAct").val(actual_100);
            $("#ATM50NotesAct").val(actual_50);
            $("#ATM2000Diff").text(diff_2000);
            $("#ATM500Diff").text(diff_500);
            $("#ATM200Diff").text(diff_200);
            $("#ATM100Diff").text(diff_100);
            $("#ATM50Diff").text(diff_50);

            var w2000Notes = $("#ATM2000Notes").val();
            var w500Notes = $("#ATM500Notes").val();
            var w200Notes = $("#ATM200Notes").val();
            var w100Notes = $("#ATM100Notes").val();
            var w50Notes = $("#ATM50Notes").val();
            var w2000NotesAct = $("#ATM2000NotesAct").val();
            var w500NotesAct = $("#ATM500NotesAct").val();
            var w200NotesAct = $("#ATM200NotesAct").val();
            var w100NotesAct = $("#ATM100NotesAct").val();
            var w50NotesAct = $("#ATM50NotesAct").val();
            var totalAmt = 0;
            var totalNotes = 0;


            if (w2000NotesAct != undefined && w2000NotesAct != "" && parseInt(w2000NotesAct) > 0) {
                totalNotes += parseInt(w2000NotesAct);

                totalAmt += parseInt(w2000NotesAct) * 2000;
            }
            if (w500NotesAct != undefined && w500NotesAct != "" && parseInt(w500NotesAct) > 0) {
                totalNotes += parseInt(w500NotesAct);
                totalAmt += parseInt(w500NotesAct) * 500;
            }
            if (w200NotesAct != undefined && w200NotesAct != "" && parseInt(w200NotesAct) > 0) {
                totalNotes += parseInt(w200NotesAct);
                totalAmt += parseInt(w200NotesAct) * 200;
            }
            if (w100NotesAct != undefined && w100NotesAct != "" && parseInt(w100NotesAct) > 0) {
                totalNotes += parseInt(w100NotesAct);
                totalAmt += parseInt(w100NotesAct) * 100;
            }
            if (w50NotesAct != undefined && w50NotesAct != "" && parseInt(w50NotesAct) > 0) {
                totalNotes += parseInt(w50NotesAct);
                totalAmt += parseInt(w50NotesAct) * 50;
            }
            $("#lblTotalNotesATM").html(totalNotes);
            $("#lblTotalAmountATM").html(totalAmt);

        }
    });
}
var viewByChequeClicked = false;

//priyanka 10012024
function viewDepositeSlipsUnderStopsCheque(current) {

    $("#hdnAddEditCheque").val('Edit');
    $("#hdnChequeSaveType").val("Update");
    $("#tbodyCompletedFinalizeChequedetails tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");
    var cdpid = $(current).closest("tr").find('td:eq(1)').text();
    var Stopcilentid = $(current).closest("tr").find('td:eq(5)').text();
   

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/GetDepositeBindingDataCheque',
        data: '{cdpid:"' + cdpid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            if (results.length !== 0) {
                for (var s = 0; s < results.length; s++) {
                    var cdpid_Ret = results[s].cdpid;
                    var requestno = results[s].requestno;
                    var StopClientCodeId = results[s].StopClientCodeId;
                    var DetailPickupAmount = results[s].DetailPickupAmount;
                    var quantitycheque = results[s].quantitycheque;
                    var chequecustname = results[s].chequecustname;
                    var chequeaddress = results[s].chequeaddress;
                    var chequeseal = results[s].sealno;

                }
            }
            $("#hdntxtcdpidchq").val(cdpid_Ret);
            $("#txtReqNo").val(requestno);
            $("#txtChequeTotAmt").val(DetailPickupAmount);
            $("#txtQuantity").val(quantitycheque);
            $("#txtCustomerName").val(chequecustname);
            $("#ddlClientCodeCQ").val(StopClientCodeId);
            $("#txtaddress").val(chequeaddress);
            $("#txtchequesealno").val(chequeseal);
        }
    });
}
var viewByChequeClicked = false;

//added by priyanka 12012024

//function bindPikupTabDatacheque(results) {
//    var clientCodeList = results.clientCodeList;
//    alert(clientCodeList.length);
//    debugger;
//    if (clientCodeList.length > 0) {
//        $("#ddlClientCodeCQ").empty();
//        var options5 = "<option value='0'>--Select--</option>";
//        $("#ddlClientCodeCQ").append(options5);

//        for (var cl = 0; cl < clientCodeList.length; cl++) {
//            var bill5 = "";
//            bill5 = '<option value=' + clientCodeList[cl].StopClientCodeID + '>' + clientCodeList[cl].ClientCode + '</option>';
//            $("#ddlClientCodeCQ").append(bill5);
//        }
//    }
//    else {
//        $("#ddlClientCodeCQ").empty();

//        var options05 = "<option value='0'>--Select--</option>";
//        $("#ddlClientCodeCQ").append(options05);

//    }
//}

function ViewbyChequePickup(current) {
   
    $("#stopWithCIT").addClass("hdndisplayData");
    $("#stopWithATM").addClass("hdndisplayData");
    $("#stopWithCheque").removeClass("hdndisplayData");
    $("#stopWithCheque").removeClass("searchblk");
    $("#ddlClientCodeCQ").removeAttr("disabled");

    $(".inptField").val('');
    $(".textArea").val('');
    $("#tbodyDepSlipDetails tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");
    var stopID = $(current).closest("tr").find('td:eq(0)').text();
    //var cdpid = $(current).closest("tr").find('td:eq(6)').text();
    var StopName = $(current).closest("tr").find('td:eq(2)').text();
    var customer = $(current).closest("tr").find('td:eq(8)').text();
    var billingcustomer = $(current).closest("tr").find('td:eq(9)').text();
    var stopdesc = $(current).closest("tr").find('td:eq(10)').text();
    var arrivalDate = $(current).closest("tr").find('td:eq(12)').text();
    var arrivalTime = $(current).closest("tr").find('td:eq(13)').text();
    var departureDate = $(current).closest("tr").find('td:eq(14)').text();
    var departureTime = $(current).closest("tr").find('td:eq(15)').text();
    var km = $(current).closest("tr").find('td:eq(16)').text();
    var libamount = $(current).closest("tr").find('td:eq(17)').text();
    var Drservicetypeid1 = $(current).closest("tr").find('td:eq(22)').text();
    var Drservicetypeid2 = $(current).closest("tr").find('td:eq(23)').text();
    var Drservicetypeid3 = $(current).closest("tr").find('td:eq(24)').text();

    var txtServiceType = $(current).closest("tr").find('td:eq(4)').text();
    var RouteNum = $(current).closest("tr").find('td:eq(5)').text();
    var rundate = $(current).closest("tr").find('td:eq(20)').text();
    var branchName = $('#ddlBranch option:selected').text();
    var branchId = $('#ddlBranch option:selected').val();
    var PickupAmount = $(current).closest("tr").find('td:eq(33)').text();
    var PickupRound = roundVal(PickupAmount, 2);
    var pickuptypenew = $(current).closest("tr").find('td:eq(4)').text();
    var RouteNum = $(current).closest("tr").find('td:eq(5)').text();
    var customer = $(current).closest("tr").find('td:eq(7)').text();
    var dailyrunstopid = $(current).closest("tr").find('td:eq(8)').text();
    var dailyrunid = $(current).closest("tr").find('td:eq(9)').text();
    var billingcustomer = $(current).closest("tr").find('td:eq(10)').text();
    var stopdesc = $(current).closest("tr").find('td:eq(11)').text();
    var vehicletypeid = $(current).closest("tr").find('td:eq(18)').text();
    var varAddEdit = $(current).closest("tr").find('td:eq(19)').text();
    var rundate = $(current).closest("tr").find('td:eq(20)').text();
    var activity1 = $(current).closest("tr").find('td:eq(21)').text();
    var txtStopType = $(current).closest("tr").find('td:eq(32)').text();
    var NopickupServiceType = 244;
    var cilentcode = $(current).closest("tr").find('td:eq(34)').text();   //added by priyanka
    var Reason = $(current).closest("tr").find('td:eq(35)').text();
   
    $("#hdnStopId").val(stopID);
    $("#hdnStopType").val(txtStopType);
    $("#hdndailyrunid").val(dailyrunid);
    $("#hdndailyrunstopid").val(dailyrunstopid);
    $("#hdnvehicletypeid").val(vehicletypeid);
    $("#hdnrundate").val(rundate);
    $("#hdnbranchidChq").val(branchId);
    $("#hdnAddEditCheque").val(varAddEdit);
    $("#hdnDrservicetypeidCheque3").val(NopickupServiceType);
    $("#hdnDrcilentcodeidCheque").val(cilentcode);
    $("#hdnreasonidCheque").val(Reason);

    $("#txtArrivalDateCheque").val(arrivalDate);
    $("#txtArrivalTimeCheque").val(arrivalTime);
    $("#txtDepartureDateCheque").val(departureDate);
    $("#txtDepartureTimeCheque").val(departureTime);
    $("#txtStopKMCheque").val(km);
    $("#txtLiabilityAmtCheque").val(libamount);
    $("#txtTotalAmtCheque").val(PickupRound);
    $("#hdnServiceType").val(Drservicetypeid1);

    var DateOfPickups = $("#txtDateOfPickups").val();

    $("#tbodyCitHeader").empty();
    var spanBranch = "";
    var spanStopName = "";
    var spanBilling = "";
    var spancustomer = "";
    var spanStopDesc = "";
    if (branchName > 21) {
        spanBranch = branchName.substring(0, 20) + "..";
    }
    else {
        spanBranch = branchName;
    }
    if (StopName > 21) {
        spanStopName = StopName.substring(0, 20) + "..";
    }
    else {
        spanStopName = StopName;
    }
    if (billingcustomer > 21) {
        spanBilling = billingcustomer.substring(0, 20) + "..";
    }
    else {
        spanBilling = billingcustomer;
    }
    if (customer > 21) {
        spancustomer = customer.substring(0, 20) + "..";
    }
    else {
        spancustomer = customer;
    }
    //if (customer > 21) {
    //    spanStopDesc = customer.substring(0, 20) + "..";
    //}
    //else {
    //    spanStopDesc = customer;
    //}
    spanStopDesc = stopdesc;
    var bindCit = "";
    bindCit += '<tr><th title="' + branchName + '"><span id="spanBranch">' + spanBranch + '</span></th><th><span id="spanDateOfPickup"><i>' + DateOfPickups + '</i></span></th>';
    bindCit += '<th title="' + StopName + '"><span id="spanStopName">' + spanStopName + '</span></th> <th title="' + billingcustomer + '"><span id="spanBilling">' + spanBilling + '</span></th>';
    bindCit += '<th title="' + customer + '"><span id="spancustomer">' + spancustomer + '</span></th> <th title="' + stopdesc + '"><span id="spanStopDesc">' + spanStopDesc + '</span></th></tr>';

    $("#tbodyCitHeader").append(bindCit);

    if (varAddEdit === "Add") {
        $("#hdnisFirstTime").val("Yes");
        $("#hdnChequeSaveType").val("Insert");
        $(".headerField").removeAttr("disabled");
    }
    else if (varAddEdit === "Edit") {
        $("#hdnisFirstTime").val("No");
        $("#hdnChequeSaveType").val("Update");
        $(".headerField").removeAttr("disabled");
        $(".headerField").attr("disabled", "disabled");
    }
    if (activity1 === "PICKUP" && varAddEdit === "Edit") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUpCheque").removeClass("disabledField");
        $("#nav_NillPickUpCheque").removeClass("disabledField");
        $("#nav_NoPickUpCheque").removeClass("disabledField");
        $("#nav_CancelPickupCheque").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");
        $("#bottonDepositeSlipsUnderStop").addClass("hdndisplay");

        $("#nav_NoPickUpCheque").addClass("disabledField");
        $("#nav_NillPickUpCheque").addClass("disabledField");
        $("#nav_PickUpCheque").addClass("active");
        $("#nav_OneCheque").addClass("active show");
        $("#nav_ThreeCheque").removeClass("active show");
        $("#nav_CancelPickupCheque").addClass("disabledField");
        $("#tblcheque").show();
        $("#txtDepartureTimeCheque").attr("disabled", true);
        $("#txtStopKMCheque").attr("disabled", true);
        $("#txtLiabilityAmtCheque").attr("disabled", true);
        $("#txtTotalAmtCheque").attr("disabled", true);
        $("#txtArrivalDateCheque").attr("disabled", true);
        $("#txtArrivalTimeCheque").attr("disabled", true);
        $("#txtDepartureDateCheque").attr("disabled", true);
    }

    else if (activity1 === "NO DEPOSIT" && varAddEdit === "Edit") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUpCheque").removeClass("disabledField");
        $("#nav_NillPickUpCheque").removeClass("disabledField");
        $("#nav_NoPickUpCheque").removeClass("disabledField");
        $("#nav_CancelPickupCheque").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");
        $("#bottonDepositeSlipsUnderStop").addClass("hdndisplay");

        $("#nav_PickUpCheque").addClass("disabledField");
        $("#nav_NillPickUpCheque").addClass("disabledField");
        $("#nav_NoPickUpCheque").addClass("active");
        $("#nav_ThreeCheque").addClass("active show");
        $("#nav_OneCheque").removeClass("active show");
        $("#nav_CancelPickupCheque").addClass("disabledField");
        $("#tblcheque").hide();
    }


    else if (activity1 === "PICKUP" && varAddEdit === "Add") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUpCheque").removeClass("disabledField");
        $("#nav_NillPickUpCheque").removeClass("disabledField");
        $("#nav_NoPickUpCheque").removeClass("disabledField");
        $("#nav_CancelPickupCheque").removeClass("disabledField");
       

        $("#nav_PickUpCheque").addClass("active");
        $("#nav_OneCheque").addClass("active show");
        $("#nav_FourCheque").removeClass("active show");
        $("#nav_ThreeCheque").removeClass("active show");
        $("#tblcheque").show();
        $("#txtDepartureTimeCheque").attr("disabled", false);
        $("#txtStopKMCheque").attr("disabled", false);
        $("#txtLiabilityAmtCheque").attr("disabled", false);
        $("#txtTotalAmtCheque").attr("disabled", false);
        $("#txtArrivalDateCheque").attr("disabled", false);
        $("#txtArrivalTimeCheque").attr("disabled", false);
        $("#txtDepartureDateCheque").attr("disabled", false);
       
    }
    else if (activity1 === "Cheque Dep.." && varAddEdit === "Edit") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUpCheque").removeClass("disabledField");
        $("#nav_NillPickUpCheque").removeClass("disabledField");
        $("#nav_NoPickUpCheque").removeClass("disabledField");
        $("#nav_CancelPickupCheque").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");
        $("#bottonDepositeSlipsUnderStop").addClass("hdndisplay");

        $("#nav_PickUpCheque").addClass("disabledField");
        $("#nav_NillPickUpCheque").addClass("disabledField");
        $("#nav_NoPickUpCheque").addClass("active");
        $("#nav_ThreeCheque").addClass("active show");
        $("#nav_OneCheque").removeClass("active show");
        $("#nav_CancelPickupCheque").addClass("disabledField");
    }
    else if (activity1 === "Cheque Dep.." && varAddEdit === "Add") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUpCheque").removeClass("disabledField");
        $("#nav_NillPickUpCheque").removeClass("disabledField");
        $("#nav_NoPickUpCheque").removeClass("disabledField");
        $("#nav_CancelPickupCheque").removeClass("disabledField");

        $("#nav_NoPickUpCheque").addClass("active");
        $("#nav_ThreeCheque").addClass("active show");
        $("#nav_FourCheque").removeClass("active show");
        $("#nav_FourCheque").removeClass("active show");

    }
    else if (activity1 === "CANCEL PICKUP" && varAddEdit === "Edit") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUp").removeClass("disabledField");
        $("#nav_NillPickUp").removeClass("disabledField");
        $("#nav_NoPickUp").removeClass("disabledField");
        $("#nav_CancelPickup").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");
        $("#bottonDepositeSlipsUnderStop").addClass("hdndisplay");


        $("#nav_NoPickUp").addClass("disabledField");
        $("#nav_NillPickUp").addClass("disabledField");
        $("#nav_PickUp").addClass("disabledField");
        $("#nav_CancelPickup").addClass("active");
        $("#nav_Four").addClass("active show");
    }
    else if (activity1 === "NO DEPOSIT" && varAddEdit === "Edit") {
        $(".nav-item").removeClass("active");
        $(".tabBody").removeClass("active show");
        $("#nav_PickUpCheque").removeClass("disabledField");
        $("#nav_NillPickUpCheque").removeClass("disabledField");
        $("#nav_NoPickUpCheque").removeClass("disabledField");
        $("#nav_CancelPickupCheque").removeClass("disabledField");

        $("#bottonDepositeSlipsUnderStop").removeClass("hdndisplay");
        $("#bottonDepositeSlipsUnderStop").addClass("hdndisplay");

        $("#nav_PickUpCheque").addClass("disabledField");
        $("#nav_NillPickUpCheque").addClass("disabledField");
        $("#nav_NoPickUpCheque").addClass("active");
        $("#nav_ThreeCheque").addClass("active show");
        $("#nav_OneCheque").removeClass("active show");
        $("#nav_CancelPickupCheque").addClass("disabledField");
        $("#tblcheque").hide();
    }
   
    $("#hdnAddEdit").val(varAddEdit);

    $("#hdnStopType").val(txtServiceType);
    $("#txtArrivalDateCheque2").val(arrivalDate);
    $("#txtArrivalTimeCheque2").val(arrivalTime);
    $("#txtDepartureDateCheque2").val(departureDate);
    $("#txtDepartureTimeCheque2").val(departureTime);
    $("#txtStopKMCheque2").val(km);
    $("#txtLiabilityAmtCheque2").val(libamount);
    $("#txtTotalAmtCheque2").val(PickupAmount);

    $("#txtArrivalDateCheque3").val(arrivalDate);
    $("#txtArrivalTimeCheque3").val(arrivalTime);
    $("#txtDepartureDateCheque3").val(departureDate);
    $("#txtDepartureTimeCheque3").val(departureTime);
    $("#txtStopKMCheque3").val(km);
    $("#txtLiabilityAmtCheque3").val(libamount);
    $("#txtTotalAmtCheque3").val(PickupAmount);

    $("#txtStopIDCheque").val(StopName);
    $("#txtRouteNumCheque").val(RouteNum);
    $("#txtrundateCheque").val(rundate);
    $("#txtBranchNameCheque").val(branchName);

    loadDataBychequePickup();
    viewByChequeClicked = true;
    bindDepositeDataAfterSubmitCheque();
    //loaddataforcilentcode(stopID);
    bindChequeDataAfterSubmit();
    $("#tbodyCompletedFinalizeChequedetails").empty();


    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getCDPStopEntryByStopData',
        data: '{stopID:"' + stopID + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            viewBycitClicked = true;
            var results = JSON.parse(response);
            bindPikupTabData(results);
            bindDepositeDataAfterSubmit();
            //var servicetype1 = $("#hdnDrservicetypeid1").val();
            //var servicetype2 = $("#hdnDrservicetypeid2").val();
            //var servicetype3 = $("#hdnDrservicetypeid3").val();
            //$("#ddlServiceType1").val(servicetype1);
            //$("#ddlServiceType2").val(servicetype2);
            //$("#ddlServiceType3").val(servicetype3);
            //activeAjaxConnections--;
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
    setTimeout(function () {
        activeAjaxConnections--;
    }, 100);

    //$.ajax({
    //    type: "POST",
    //    async: false,
    //    url: '' + cdpSiteURL + '/CDPStop/getCDPStopEntryByStopDataCilentCode',
    //    data: '{stopID:"' + stopID + '"}',
    //    contentType: "application/json; charset=utf-8",
    //    dataType: "json",
    //    success: function (response) {

    //        var ClientCode = response;

    //        $("#ddlClientCodeCQ").empty();
    //        viewBycitClicked = true;

    //        if (ClientCode.clientCodeList && ClientCode.clientCodeList.length > 0) {
    //            $("#ddlClientCodeCQ").empty();
    //            var options1 = "<option value='0'>--Select--</option>";
    //            $("#ddlClientCodeCQ").append(options1);

    //            for (var a = 0; a < ClientCode.clientCodeList.length; a++) {
    //                var bill1 = '<option value=' + ClientCode.clientCodeList[a].StopClientCodeID + '>' + ClientCode.clientCodeList[a].ClientCode + '</option>';
    //                $("#ddlClientCodeCQ").append(bill1);
    //            }
    //        }
    //        //activeAjaxConnections--;
    //    },
    //    failure: function (response) {
    //        activeAjaxConnections--;
    //        swal({
    //            title: failureAjax,
    //            type: "Error"
    //        });
    //    },
    //    error: function (xhr) {
    //        activeAjaxConnections--;
    //        if (xhr.status === 200) {
    //            swal({
    //                title: "Session Expire!",
    //                text: "",
    //                type: "Error"
    //            }, function () {
    //                location.reload();
    //            });
    //        }
    //        else {
    //            swal({
    //                title: errorAjax,
    //                type: "Error"
    //            });
    //        }
    //    },
    //    beforeSend: function (xhr) {
    //        activeAjaxConnections++;
    //    }
    //});
    //setTimeout(function () {
    //    activeAjaxConnections--;
    //}, 100);

}

$(document).ready(function () {
    $("#shiftno1").hide();
    $("#posno1").hide();
    $("#cashierno1").hide();
    let previousdSlip01 = 0;
    $('#tableNotes').on('change', 'input', function () {
        var row = $(this).closest("tr");
        var note1 = parseFloat(row.find(".note1").text());
        var dSlip1 = parseFloat(row.find(".dSlip1").val());
        var dSlip01 = isNaN(dSlip1) ? 0 : dSlip1;
        var total1 = note1 * dSlip01;
        row.find(".slipAmt1").empty();
        row.find(".slipAmt1").text(isNaN(total1) ? "0" : total1);

        var phyCount1 = row.find("td:eq(3) input").val();
        if (phyCount1 === "" && dSlip01 !== 0 && !isNaN(dSlip01)) {
            row.find("td:eq(3) input").val(dSlip01);
        }

        var pCount1 = parseFloat(row.find(".pCount1").val());
        var pCount01 = isNaN(pCount1) ? 0 : pCount1;
        if (dSlip01 !== 0 && pCount01 === 0) {
            previousdSlip01 = dSlip01;
            row.find("td:eq(3) input").val(dSlip01);
        }

        //var pDiff1 = pCount01 - dSlip01;
        var pDiff1 = dSlip01 - pCount01;
        row.find(".pDiff1").empty();
        row.find(".pDiff1").text(isNaN(pDiff1) ? "0" : pDiff1);

        //---- Two
        var note2 = parseFloat(row.find(".note2").text());
        var dSlip2 = parseFloat(row.find(".dSlip2").val());
        var dSlip02 = isNaN(dSlip2) ? 0 : dSlip2;
        var total2 = note2 * dSlip02;
        row.find(".slipAmt2").text('');
        row.find(".slipAmt2").text(isNaN(total2) ? "0" : total2);

        //if (dSlip02 !== 0) {
        //    row.find("td:eq(8) input").val(dSlip02);
        //}

        var phyCount2 = row.find("td:eq(8) input").val();
        if (phyCount2 === "" && dSlip02 !== 0 && !isNaN(dSlip02)) {
            row.find("td:eq(8) input").val(dSlip02);
        }

        var pCount2 = parseFloat(row.find(".pCount2").val());
        var pCount02 = isNaN(pCount2) ? 0 : pCount2;
        if (dSlip02 !== 0 && pCount02 === 0) {
            row.find("td:eq(8) input").val(dSlip02);
        }
        var pDiff2 = dSlip02 - pCount02;
        row.find(".pDiff2").text('');
        row.find(".pDiff2").text(isNaN(pDiff2) ? "0" : pDiff2);

        calc_total1();
        calc_total2();
        var a = $("#txtTotalNotes1").text();
        var b = $("#txtTotalNotes2").text();
        var final = parseInt(a) + parseInt(b);
        $("#txtTotalNotesAmt").text(final);
        var coinAmt = $("#txtTotalCoinAmt").text();
        var NoteCoinSum = parseFloat(final) + parseFloat(coinAmt);
        $("#txtTotalDenoAmt").text(NoteCoinSum);
    });
    //----- Coin Calculation
    $('#tableCoin').on('change', 'input', function () {

        var row = $(this).closest("tr");
        var note1 = parseFloat(row.find(".note01").text());
        var dSlip1 = parseFloat(row.find(".dSlip01").val());
        var dSlip01 = isNaN(dSlip1) ? 0 : dSlip1;
        var total1 = note1 * dSlip01;
        var total1AMT = "";
        if (note1 === "0.01") {
            total1AMT = roundVal(total1, 2);
        }
        else {
            total1AMT = total1;
        }
        row.find(".slipAmt01").empty();
        row.find(".slipAmt01").text(isNaN(total1AMT) ? "0" : total1AMT);

        var phyCount1 = row.find("td:eq(3) input").val();
        if (phyCount1 === "" && dSlip01 !== 0 && !isNaN(dSlip01)) {
            row.find("td:eq(3) input").val(dSlip01);
        }

        var pCount1 = parseFloat(row.find(".pCount01").val());
        var pCount01 = isNaN(pCount1) ? 0 : pCount1;
        if (dSlip01 !== 0 && pCount01 === 0) {
            row.find("td:eq(3) input").val(dSlip01);
        }
        //var pDiff1 = pCount01 - dSlip01;
        var pDiff1 = dSlip01 - pCount01;
        row.find(".pDiff01").empty();
        row.find(".pDiff01").text(isNaN(pDiff1) ? "0" : pDiff1);

        //---- Two
        var note2 = parseFloat(row.find(".note02").text());
        var dSlip2 = parseFloat(row.find(".dSlip02").val());
        var dSlip02 = isNaN(dSlip2) ? 0 : dSlip2;
        var total2 = note2 * dSlip02;
        row.find(".slipAmt02").text('');
        row.find(".slipAmt02").text(isNaN(total2) ? "0" : total2);

        var phyCount2 = row.find("td:eq(8) input").val();
        if (phyCount2 === "" && dSlip02 !== 0 && !isNaN(dSlip02)) {
            row.find("td:eq(8) input").val(dSlip02);
        }

        var pCount2 = parseFloat(row.find(".pCount02").val());
        var pCount02 = isNaN(pCount2) ? 0 : pCount2;
        if (dSlip02 !== 0 && pCount02 === 0) {
            row.find("td:eq(8) input").val(dSlip02);
        }
        var pDiff2 = dSlip02 - pCount02;
        //row.find(".pDiff02").text('');
        row.find(".pDiff02").empty();
        row.find(".pDiff02").text(isNaN(pDiff2) ? "0" : pDiff2);

        calc_total01();
        calc_total02();
        var a = $("#txtTotalCoin1").text();
        var b = $("#txtTotalCoin2").text();

        //var final = parseFloat(a) + parseFloat(b);
        var final = roundVal(parseFloat(a) + parseFloat(b), 2); // parseFloat(a) + parseFloat(b);
        $("#txtTotalCoinAmt").text(final);

        var noteAmt = $("#txtTotalNotesAmt").text();
        var NoteCoinSum = parseFloat(final) + parseFloat(noteAmt);
        $("#txtTotalDenoAmt").text(NoteCoinSum);
    });

    //5-4-2022

    if ($("#hdnCDPId").val() != "" && $("#hdnCDPId").val() != null) {
        //alert($("#hdnCDPId").val());
        SearchCDPStopEntry_DataById();
    }


});

function calc_total1() {
    var sum = 0;
    $(".slipAmt1").each(function () {
        var value = parseInt($(this).text());
        if (!isNaN(value)) {
            sum += value;
        }
    });
    $("#txtTotalNotes1").text(sum);
}
function calc_total2() {
    var sum = 0;
    $(".slipAmt2").each(function () {
        var value = parseInt($(this).text());
        if (!isNaN(value)) {
            sum += value;
        }
    });
    $("#txtTotalNotes2").text(sum);
}
function calc_total01() {
    var sum = 0;
    $(".slipAmt01").each(function () {
        var value = parseFloat($(this).text());
        if (!isNaN(value)) {
            sum += value;
        }
    });
    $("#txtTotalCoin1").text(sum);
}
function calc_total02() {
    var sum = 0;
    $(".slipAmt02").each(function () {
        var value = parseFloat($(this).text());
        if (!isNaN(value)) {
            sum += value;
        }
    });
    $("#txtTotalCoin2").text(sum);
}

function DenoSlipRS1(current) {
    var row = $(current).closest("tr");
    row.find("td:eq(3) input").val('');
}
function DenoSlipRS2(current) {
    debugger;
    var row = $(current).closest("tr");
    row.find("td:eq(8) input").val('');
}
function Denomination(current) {
    var denomData = new Array();
    var totalAmount = "";
    var denomCoinData = new Array();
    var validDenom1 = "";
    var validDenom2 = "";
    $('#tblDenomination tr').each(function () {
        var noteArray = {};
        var currentRow = $(this).closest("tr");
        //var final = isNaN(a) ? 0 : a
        noteArray.note1 = currentRow.find("td:eq(0)").text().trim();
        noteArray.depSlip1 = currentRow.find("td:eq(1) input").val();
        noteArray.slipAmt1 = currentRow.find("td:eq(2)").text().trim();
        noteArray.pCount1 = currentRow.find("td:eq(3) input").val();
        noteArray.pDiff1 = currentRow.find("td:eq(4)").text().trim();
        if (noteArray.depSlip1 === "" && noteArray.pCount1 !== "") {
            swal("Empty Field", "Please Enter proper Denomination", "error");
            validDenom1 = "Failed";
            return false;
        }
        else if (noteArray.depSlip1 !== "" && noteArray.pCount1 === "") {
            swal("Empty Field", "Please Enter proper Denomination", "error");
            validDenom1 = "Failed";
            return false;
        }
        else {
            validDenom1 = "pass";
        }
        //-----
        noteArray.note2 = currentRow.find("td:eq(5)").text().trim();
        noteArray.depSlip2 = currentRow.find("td:eq(6) input").val();
        noteArray.slipAmt2 = currentRow.find("td:eq(7)").text().trim();
        noteArray.pCount2 = currentRow.find("td:eq(8) input").val();
        noteArray.pDiff2 = currentRow.find("td:eq(9)").text().trim();
        if (noteArray.depSlip2 === "" && noteArray.pCount2 !== "") {
            swal("Empty Field", "Please Enter proper Denomination", "error");
            validDenom1 = "Failed";
            return false;
        }
        else if (noteArray.depSlip2 !== "" && noteArray.pCount2 === "") {
            swal("Empty Field", "Please Enter proper Denomination", "error");
            validDenom1 = "Failed";
            return false;
        }
        else {
            validDenom1 = "pass";
        }
        denomData.push(noteArray);
    });
    if (denomData.length !== 0) {
        $('#tableDenomView tbody').empty();
        totalAmount = $("#txtTotalNotesAmt").text();
        for (var r = 0; r < denomData.length; r++) {
            var bind1 = "";
            var depSlip01 = denomData[r].depSlip1;
            var slipAmt01 = denomData[r].slipAmt1;
            var pCount01 = denomData[r].pCount1;
            var pDiff01 = denomData[r].pDiff1;
            var depSlip1, slipAmt1, pCount1, pDiff1 = "";
            if (depSlip01 === "") {
                depSlip1 = "0";
            }
            else {
                depSlip1 = depSlip01;
            }
            if (slipAmt01 === "") {
                slipAmt1 = "0";
            }
            else {
                slipAmt1 = slipAmt01;
            }
            if (pCount01 === "") {
                pCount1 = "0";
            }
            else {
                pCount1 = pCount01;
            }
            if (pDiff01 === "") {
                pDiff1 = "0";
            }
            else {
                pDiff1 = pDiff01;
            }
            //var depSlip01 = 

            bind1 += '<tr><td><span class="badge badge-danger">' + denomData[r].note1 + ' <i class="fa fa-inr"></i></span></td><td><b>' + depSlip1 + '</b></td><td>' + slipAmt1 + ' <i class="fa fa-inr"></i></td><td>' + pCount1 + '</td><td>' + pDiff1 + '</td>';
            if (denomData[r].depSlip2 !== undefined) {
                var depSlip02 = denomData[r].depSlip2;
                var slipAmt02 = denomData[r].slipAmt2;
                var pCount02 = denomData[r].pCount2;
                var pDiff02 = denomData[r].pDiff2;
                var depSlip2, slipAmt2, pCount2, pDiff2 = "";
                if (depSlip02 === "") {
                    depSlip2 = "0";
                }
                else {
                    depSlip2 = depSlip02;
                }
                if (slipAmt02 === "") {
                    slipAmt2 = "0";
                }
                else {
                    slipAmt2 = slipAmt02;
                }
                if (pCount02 === "") {
                    pCount2 = "0";
                }
                else {
                    pCount2 = pCount02;
                }
                if (pDiff02 === "") {
                    pDiff2 = "0";
                }
                else {
                    pDiff2 = pDiff02;
                }
                bind1 += '<td><span class="badge badge-danger">' + denomData[r].note2 + ' <i class="fa fa-inr"></i></span></td><td><b>' + depSlip2 + '</b></td><td>' + slipAmt2 + ' <i class="fa fa-inr"></i></td><td>' + pCount2 + '</td><td>' + pDiff2 + '</td></tr>';
            }
            else {
                bind1 += '</tr>';
            }
            $("#tbodyDenom").append(bind1);
        }
    }
    var totalCoinAmount = "";

    if (validDenom1 === "pass") {
        $('#tblDenominationCoin tr').each(function () {
            var CoinArray = {};
            var currentRow = $(this).closest("tr");
            CoinArray.note1 = currentRow.find("td:eq(0)").text().trim();
            CoinArray.depSlip1 = currentRow.find("td:eq(1) input").val();
            CoinArray.slipAmt1 = currentRow.find("td:eq(2)").text().trim();
            CoinArray.pCount1 = currentRow.find("td:eq(3) input").val();
            CoinArray.pDiff1 = currentRow.find("td:eq(4)").text().trim();
            if (CoinArray.depSlip1 === "" && CoinArray.pCount1 !== "") {
                swal("Empty Field", "Please Enter proper Denomination", "error");
                validDenom2 = "Failed";
                validDenom2 = "Failed";
                return false;
            }
            else if (CoinArray.depSlip1 !== "" && CoinArray.pCount1 === "") {
                swal("Empty Field", "Please Enter proper Denomination", "error");
                validDenom2 = "Failed";
                return false;
            }
            else {
                validDenom2 = "pass";
            }
            //-----
            CoinArray.note2 = currentRow.find("td:eq(5)").text().trim();
            CoinArray.depSlip2 = currentRow.find("td:eq(6) input").val();
            CoinArray.slipAmt2 = currentRow.find("td:eq(7)").text().trim();
            CoinArray.pCount2 = currentRow.find("td:eq(8) input").val();
            CoinArray.pDiff2 = currentRow.find("td:eq(9)").text().trim();
            if (CoinArray.depSlip2 === "" && CoinArray.pCount2 !== "") {
                swal("Empty Field", "Please Enter proper Denomination", "error");
                validDenom2 = "Failed";
                return false;
            }
            else if (CoinArray.depSlip2 !== "" && CoinArray.pCount2 === "") {
                swal("Empty Field", "Please Enter proper Denomination", "error");
                validDenom2 = "Failed";
                return false;
            }
            else {
                validDenom2 = "pass";
            }
            denomCoinData.push(CoinArray);
        });
        if (denomCoinData.length !== 0) {
            $('#tableDenomCoinView tbody').empty();
            totalCoinAmount = $("#txtTotalCoinAmt").text();
            for (var r0 = 0; r0 < denomCoinData.length; r0++) {
                var bind01 = "";
                var CdepSlip01 = denomCoinData[r0].depSlip1;
                var CslipAmt01 = denomCoinData[r0].slipAmt1;
                var CpCount01 = denomCoinData[r0].pCount1;
                var CpDiff01 = denomCoinData[r0].pDiff1;
                var CdepSlip1, CslipAmt1, CpCount1, CpDiff1 = "";
                if (CdepSlip01 === "") {
                    CdepSlip1 = "0";
                }
                else {
                    CdepSlip1 = CdepSlip01;
                }
                if (CslipAmt01 === "") {
                    CslipAmt1 = "0";
                }
                else {
                    CslipAmt1 = CslipAmt01;
                }
                if (CpCount01 === "") {
                    CpCount1 = "0";
                }
                else {
                    CpCount1 = CpCount01;
                }
                if (CpDiff01 === "") {
                    CpDiff1 = "0";
                }
                else {
                    CpDiff1 = CpDiff01;
                }
                bind01 += '<tr><td><span class="badge badge-danger">' + denomCoinData[r0].note1 + ' <i class="fa fa-inr"></i></span></td><td><b>' + CdepSlip1 + '</b></td><td>' + CslipAmt1 + ' <i class="fa fa-inr"></i></td><td>' + CpCount1 + '</td><td>' + CpDiff1 + '</td>';
                if (denomCoinData[r0].depSlip2 !== undefined) {
                    var CdepSlip02 = denomCoinData[r0].depSlip2;
                    var CslipAmt02 = denomCoinData[r0].slipAmt2;
                    var CpCount02 = denomCoinData[r0].pCount2;
                    var CpDiff02 = denomCoinData[r0].pDiff2;
                    //var depSlip01,slipAmt01,pCount01,pDiff01 = "";
                    var CdepSlip2, CslipAmt2, CpCount2, CpDiff2 = "";
                    if (CdepSlip02 === "") {
                        CdepSlip2 = "0";
                    }
                    else {
                        CdepSlip2 = CdepSlip02;
                    }
                    if (CslipAmt02 === "") {
                        CslipAmt2 = "0";
                    }
                    else {
                        CslipAmt2 = CslipAmt02;
                    }
                    if (CpCount02 === "") {
                        CpCount2 = "0";
                    }
                    else {
                        CpCount2 = CpCount02;
                    }
                    if (CpDiff02 === "") {
                        CpDiff2 = "0";
                    }
                    else {
                        CpDiff2 = CpDiff02;
                    }
                    bind01 += '<td><span class="badge badge-danger">' + denomCoinData[r0].note2 + ' <i class="fa fa-inr"></i></span></td><td><b>' + CdepSlip2 + '</b></td><td>' + CslipAmt2 + ' <i class="fa fa-inr"></i></td><td>' + CpCount2 + '</td><td>' + CpDiff2 + '</td></tr>';
                }
                else {
                    bind1 += '</tr>';
                }
                $("#tbodyDenomCoin").append(bind01);
            }
        }
        else {
            validDenom2 = "pass";
        }
    }
    else {
        swal("Invalid", "Invalid Denomination", "error");
    }
    if (validDenom1 === "pass" && validDenom2 === "pass") {
        $("#ModelDenomination").removeClass("md-show");
    }
    var NoteCoinSum = parseFloat(totalAmount) + parseFloat(totalCoinAmount);
    $("#txtTotalAmt1").val(totalAmount);
    $("#tfootPickupTotalAmount").text(totalAmount);
    $("#tfootPickupTotalCoinAmount").text(totalCoinAmount);
    $("#txtNoteCoinSum").text(NoteCoinSum);
}

function SavePickupData() {
    var data = $("#hdnPickupSaveType").val();
    if (data === "Seal") {
        SubmitPickupData();
    }
    else if (data === "Deposite") {
        SubmitPickupData();
    }
    else if (data === "Insert") {
        SubmitPickupData();
    }
    else if (data === "UpdateGrid") {
        updateSubmitPickupData();
    }
}


function SubmitATMpickupData() {
    var branchid = $("#hdntxtbranchid").val();
    var cdpid = $("#hdntxtcdpidATM").val();
    var stopId = $("#hdntxtStopID").val();
    var dailyrunstopid = $("#txtdailyrunatmid").val();
    var arrivalTime = $("#txtArrivalTimeATM").val();
    var arrivalDate = $("#txtArrivalDateATM").val();
    var pickupdate = $("#txtDepartureDateATM").val();
    var pickuptime = $("#txtDepartureTimeATM").val();
    var stopKM = $("#txtStopKMATM").val();
    var servicetypeid = $('#ddlServiceTypeATM option:selected').val();
    var liabilityamt = $("#txtLiabilityAmt1").val();
    //var liabilityamt = $("#txtLiabilityAmt1").val();
    var totalamount = $("#lblTotalAmountATM").text();
    var billtocutomerid = $('#ddlBillToCustomer option:selected').val();
    var customerid = $('#ddlCustomerATM option:selected').val();
    var feederbranchid = $('#ddlFeederBranch option:selected').val();
    var sealnumber = $("#txtSealNo3ATM").val();
    var remarks = $("#w3review").val();
    var W2000 = $("#ATM2000Notes").val();
    var W1000 = $("#ATM1000Notes").val();
    var W500 = $("#ATM500Notes").val();
    var W200 = $("#ATM200Notes").val();
    var W100 = $("#ATM100Notes").val();
    var W50 = $("#ATM50Notes").val();
    var W2000_Act = $("#ATM2000NotesAct").val();
    var W1000_Act = $("#ATM1000NotesAct").val();
    var W500_Act = $("#ATM500NotesAct").val();
    var W200_Act = $("#ATM200NotesAct").val();
    var W100_Act = $("#ATM100NotesAct").val();
    var W50_Act = $("#ATM50NotesAct").val();
    var flagValue = $("#hdnAddEditATM").val();
    var regex = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;
    var dtRegex = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;

    if (billtocutomerid === "" || billtocutomerid === null || billtocutomerid === undefined) {
        swal("Empty Field", "Please select Billing Customer", "error");
        return false;
    }
    if (customerid === "" || customerid === null || customerid === undefined) {
        swal("Empty Field", "Please select Customer", "error");
        return false;
    }
    if (feederbranchid === "" || feederbranchid === null || feederbranchid === undefined) {
        swal("Empty Field", "Please select Feeder Branch", "error");
        return false;
    }
    if (arrivalDate === "" || arrivalDate === null || arrivalDate === undefined) {
        swal("Empty Field", "Please enter Arrival date", "error");
        return false;
    }
    if (arrivalTime === "" || arrivalTime === null || arrivalTime === undefined) {
        swal("Empty Field", "Please enter Arrival time", "error");
        return false;
    }
    if (pickupdate === "" || pickupdate === null || pickupdate === undefined) {
        swal("Empty Field", "Please enter Departure date", "error");
        return false;
    }
    if (pickuptime === "" || pickuptime === null || pickuptime === undefined) {
        swal("Empty Field", "Please enter Departure time", "error");
        return false;
    }
    if (arrivalDate !== "" || arrivalDate !== null || arrivalDate !== undefined) {
        if (!dtRegex.test(arrivalDate)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (pickupdate !== "" || pickupdate !== null || pickupdate !== undefined) {
        if (!dtRegex.test(pickupdate)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (arrivalTime !== "" || arrivalTime !== null || arrivalTime !== undefined) {
        if (!regex.test(arrivalTime)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (pickuptime !== "" || pickuptime !== null || pickuptime !== undefined) {
        if (!regex.test(pickuptime)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (stopKM === "" || stopKM === null || stopKM === undefined) {
        swal("Empty Field", "Please enter Pickup KM", "error");
        return false;
    }
    if (totalamount === "" || totalamount === "0" || totalamount === null || totalamount === undefined) {
        swal("Empty Field", "Please enter Denomination for submit", "error");
        return false;
    }
    if (sealnumber === "" || sealnumber === null || sealnumber === undefined) {
        swal("Empty Field", "Please enter Seal No.", "error");
        return false;
    }

    var pickUpData = {};
    pickUpData.Cdpid = cdpid;
    pickUpData.StopId = stopId;
    pickUpData.DailyRunStopId = dailyrunstopid;
    pickUpData.TparrTime = arrivalTime;
    pickUpData.ArrDate = arrivalDate;
    pickUpData.PickupDate = pickupdate;
    pickUpData.PickupTime = pickuptime;
    pickUpData.KM = stopKM;
    pickUpData.AddedBy = "";
    pickUpData.ServiceTypeId = servicetypeid;
    pickUpData.LiabilityAmt = liabilityamt;
    pickUpData.TotalAmount = totalamount;
    pickUpData.BillToCutomerId = billtocutomerid;
    pickUpData.CustomerId = customerid;
    pickUpData.FeederBranchId = feederbranchid;
    pickUpData.SealNumber = sealnumber;
    pickUpData.Remarks = remarks;
    pickUpData.W2000 = W2000;
    pickUpData.W1000 = W1000;
    pickUpData.W500 = W500;
    pickUpData.W200 = W200;
    pickUpData.W100 = W100;
    pickUpData.W50 = W50;
    pickUpData.W2000_Actual = W2000_Act;
    pickUpData.W1000_Actual = W1000_Act;
    pickUpData.W500_Actual = W500_Act;
    pickUpData.W200_Actual = W200_Act;
    pickUpData.W100_Actual = W100_Act;
    pickUpData.W50_Actual = W50_Act;
    pickUpData.BranchId = branchid;
    pickUpData.Flag = flagValue;
    pickUpData.CdpId_ret = "";
    pickUpData.RetStatus = "";
    pickUpData.RetMessage = "";

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/SubmitPickUpDataATM',
        data: '{pickupDataAtm: ' + JSON.stringify(pickUpData) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.RetMessage;
            var cdpid_Ret = results.CdpId_ret;
            var cdpid = results.cdpid;

            if (results.RetStatus === "Failed") {
                swal("Error", retMessage, "error");
            }
            else if (results.RetStatus === "Failed") {
                swal("Error", retMessage, "error");
            }
            else if (results.RetStatus === "Success" || results.RetStatus === "") {
                if (retMessage == "") {
                    retMessage = results.RetMessage;
                }
                $("#hdntxtcdpidATM").val(cdpid_Ret);

                $("#txtArrivalTime1").attr("disabled", "disabled");
                $("#txtArrivalDate1").attr("disabled", "disabled");
                $("#txtDepartureDate1").attr("disabled", "disabled");
                $("#txtDepartureTime1").attr("disabled", "disabled");
                $("#txtStopKM1").attr("disabled", "disabled");
                $("#txtLiabilityAmt1").attr("disabled", "disabled");

                $("#btnSaveAtmPickupData").addClass("disabledBtn");
                $("#btnATMAddOtherBillCustomer").removeClass("disabledBtn");
                $("#btnAddMoreSeal").removeClass("disabledBtn");

                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    bindDepositeDataAfterSubmitATM();
                    bindStopList();
                    //    loadDataByATMAfterSave();
                    //commented based on chethan requirement
                });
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
var btnATMAddOtherBillCustomerChange = false;

var btnATMAddOtherBillCustomerClicked = false;

function SubmitATMAddOtherBillCustomer() {
    btnATMAddOtherBillCustomerChange = true;
    loadDataByATMAfterSave();
    getBilltoCustomerlistATM();
    getFeederBranchList();
    $("#txtArrivalDateATM").attr("disabled", "disabled");
    $("#txtArrivalTimeATM").attr("disabled", "disabled");
    $("#txtDepartureDateATM").attr("disabled", "disabled");
    $("#txtDepartureTimeATM").attr("disabled", "disabled");
    $("#txtStopKMATM").attr("disabled", "disabled");
    $("#txtLiabilityAmtATM").attr("disabled", "disabled");
    $("#btnSaveAtmPickupData").removeClass("disabledBtn");
    $("#btnATMAddOtherBillCustomer").addClass("disabledBtn");
    $("#btnAddMoreSeal").addClass("disabledBtn");
    $("#ddlCustomerATM").prop("disabled", true);

    bindDepositeDataAfterSubmitATM();
    bindStopList();
}

function SubmitPickupData() {

    var ArrivalDate1 = $("#txtArrivalDate1").val();
    var ArrivalTime1 = $("#txtArrivalTime1").val();
    var DepartureDate1 = $("#txtDepartureDate1").val();
    var DepartureTime1 = $("#txtDepartureTime1").val();
    var StopKM1 = $("#txtStopKM1").val();
    var DepSlip1 = $("#txtDepSlip1").val();
    var ScratchCard1 = $("#txtScratchCard1").val();
    var ChallanNo1 = $("#txtChallanNo1").val();
    var UniqueCode1 = $("#txtUniqueCode1").val();
    var SealNo1 = $("#txtSealNo1").val();
    var PickupRemark = $("#txtPickupRemark").val();
    var dailyrunid = $("#txtdailyrunid").val();
    var dailyrunstopid = $("#txtdailyrunatmid").val();
    var vehicletypeid = $("#txtvehicletypeid").val();
    var rundate = $("#txtrundate1").val();
    var CDPFlagID = $("#hdntxtCDPFlag").val();
    var stopid = $("#hdntxtStopID").val();
    var branchid = $("#hdntxtbranchid").val();
    var cdpid = $("#hdntxtcdpid").val();
    var AddEdit = $("#hdnAddEdit").val();
    var isFirstTime = $("#hdnisFirstTime").val();
    var ServiceType1 = $('#ddlServiceType1 option:selected').val();

    var CurrencyPickup = $('#ddlCurrencyPickup option:selected').val();
    var ClientCode1 = $('#ddlClientCode1 option:selected').val();
    var netTotalAmt = $("#txtNoteCoinSum").text();
    var pickupAmount = $("#txtTotalAmt1").val();
    var ByDenoAmt = $("input[type='radio'][name='chkDemoDeposit']:checked").val();
    var scratchcard_minimum_legth = $("#hdnscratchcard_minimum_legth").val();
    var posno = $("#txtposno").val();
    var casherno = $("#txtcashierno").val();
    var shiftno = $("#txtshiftno").val()
    var charLength = ScratchCard1.length;
    var final = ScratchCard1 / 1;
    var regex = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;
    var dtRegex = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;

    var IsDfsVisible = $("#hdnIsDfsVisible").val();

    if (!ValidateExtraField1()) {
        return false;
    }
    if (IsDfsVisible == 1) {
        if (posno === "" || posno === null || posno === undefined) {
            swal("Empty Field", "Please enter POS No.", "error");
            return false;
        }
        if (casherno === "" || casherno === null || casherno === undefined) {
            swal("Empty Field", "Please enter Cashier No.", "error");
            return false;
        }
        if (shiftno === "" || shiftno === null || shiftno === undefined) {
            swal("Empty Field", "Please enter Shift No.", "error");
            return false;
        }
    }

    if (final === 0) {
        swal("Error", "Enter a valid Scratch Card No.", "error");
        $("#txtScratchCard1").val('');
        return false;
    }
    if (charLength < scratchcard_minimum_legth) {
        swal("Error", 'Scratch Card Length is not valid, minimum ' + scratchcard_minimum_legth + ' allowed.', "error");
        $("#txtScratchCard1").val(ScratchCard1.substring(0, scratchcard_minimum_legth));
        return false;
    }
   
    var depslip_min_length = parseInt($("#hdndepslip_minimum_legth").val());
    var depslip_max_length = parseInt($("#hdndepslip_maximum_legth").val());
    var isAlphanumeric = $("#hdndepslip_isalphanumeric").val();

    var depSlipVal = $("#txtDepSlip1").val();
    var charLength = depSlipVal.length;

    if (charLength < depslip_min_length) {
        swal("Error", 'Dep-Slip No. is too short. Minimum ' + depslip_min_length + ' characters required.', "error");
        return false;
    }


    if (charLength > depslip_max_length) {
        swal("Error", 'Dep-Slip No. is too long. Maximum ' + depslip_max_length + ' characters allowed.', "error");
        $("#txtDepSlip1").val(depSlipVal.substring(0, depslip_max_length));
        return false;
    }

    if (/^0+$/.test(depSlipVal)) {
        swal("Error", 'Dep-Slip No. cannot contain only zeros.', "error");
        return false;
    }

    //var alphaNumRegex = /^[a-zA-Z0-9]+$/;

    //if (isAlphanumeric === "1") {

    //    if (!alphaNumRegex.test(depSlipVal)) {
    //        swal("Error", 'Dep-Slip No. must contain only letters and numbers (alphanumeric characters).', "error");
    //        return false;
    //    }
    //} else if (isAlphanumeric === "0") {

    //    if (/[a-zA-Z0-9]/.test(depSlipVal)) {
    //        swal("Error", 'Dep-Slip No. must NOT contain letters.', "error");
    //        return false;
    //    }
    //}


    if (ArrivalDate1 === "" || ArrivalDate1 === null || ArrivalDate1 === undefined) {
        swal("Empty Field", "Please enter Arrival date", "error");
        return false;
    }
    if (SealNo1 === "" || SealNo1 === null || SealNo1 === undefined) {
        swal("Empty Field", "Please enter Seal No", "error");
        return false;
    }
    if (ArrivalTime1 === "" || ArrivalTime1 === null || ArrivalTime1 === undefined) {
        swal("Empty Field", "Please enter Arrival time", "error");
        return false;
    }
    if (DepartureDate1 === "" || DepartureDate1 === null || DepartureDate1 === undefined) {
        swal("Empty Field", "Please enter Departure date", "error");
        return false;
    }
    if (DepartureTime1 === "" || DepartureTime1 === null || DepartureTime1 === undefined) {
        swal("Empty Field", "Please enter Departure time", "error");
        return false;
    }
    if (ArrivalDate1 !== "" || ArrivalDate1 !== null || ArrivalDate1 !== undefined) {
        if (!dtRegex.test(ArrivalDate1)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (DepartureDate1 !== "" || DepartureDate1 !== null || DepartureDate1 !== undefined) {
        if (!dtRegex.test(DepartureDate1)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (ArrivalTime1 !== "" || ArrivalTime1 !== null || ArrivalTime1 !== undefined) {
        if (!regex.test(ArrivalTime1)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (DepartureTime1 !== "" || DepartureTime1 !== null || DepartureTime1 !== undefined) {
        if (!regex.test(DepartureTime1)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (StopKM1 === "" || StopKM1 === null || StopKM1 === undefined) {
        swal("Empty Field", "Please enter Pickup KM", "error");
        return false;
    }
    if (DepSlip1 === "" || DepSlip1 === null || DepSlip1 === undefined) {
        swal("Empty Field", "Please enter Deposite Slip No.", "error");
        return false;
    }
    if (CurrencyPickup === "" || CurrencyPickup === null || CurrencyPickup === undefined) {
        swal("Empty Field", "Please Select Currency", "error");
        return false;
    }
    if (ClientCode1 === "" || ClientCode1 === "0" || ClientCode1 === null || ClientCode1 === undefined) {
        swal("Empty Field", "Please Select Client Code", "error");
        return false;
    }
    if (ByDenoAmt === "Amt" && pickupAmount === "") {
        swal("Empty Field", "Please Enter Amount", "error");
        return false;
    }
    if (ByDenoAmt === "Deno") {
        if (netTotalAmt === "" || netTotalAmt === "0" || netTotalAmt === null || SealNo1 === undefined) {
            swal("Empty Field", "Please enter Denomination for submit", "error");
            return false;
        }
        if (SealNo1 === "" || SealNo1 === null || SealNo1 === undefined) {
            swal("Empty Field", "Please enter Seal No.", "error");
            return false;
        }
    }
    var denomDataList = new Array();
    $('#tbodyDenom tr').each(function () {
        var noteArray = {};
        var currentRow = $(this).closest("tr");
        noteArray.denomination = currentRow.find("td:eq(0)").text().trim();
        noteArray.Note_Coin = "Note";
        noteArray.DepSlip = currentRow.find("td:eq(1)").text().trim();
        noteArray.Phy = currentRow.find("td:eq(3)").text().trim();
        denomDataList.push(noteArray);
        //-----
        var denomination = currentRow.find("td:eq(5)").text().trim();
        if (denomination !== "") {
            var noteArray1 = {};
            noteArray1.denomination = currentRow.find("td:eq(5)").text().trim();
            noteArray1.Note_Coin = "Note";
            noteArray1.DepSlip = currentRow.find("td:eq(6)").text().trim();
            noteArray1.Phy = currentRow.find("td:eq(8)").text().trim();
            denomDataList.push(noteArray1);
        }
    });
    $('#tbodyDenomCoin tr').each(function () {
        var noteArray = {};
        var currentRow = $(this).closest("tr");
        //var final = isNaN(a) ? 0 : a
        noteArray.denomination = currentRow.find("td:eq(0)").text().trim();
        noteArray.Note_Coin = "Coin";
        noteArray.DepSlip = currentRow.find("td:eq(1)").text().trim();
        noteArray.Phy = currentRow.find("td:eq(3)").text().trim();
        denomDataList.push(noteArray);
        //-----
        var denomination = currentRow.find("td:eq(5)").text().trim();
        if (denomination !== "") {
            var noteArray1 = {};
            noteArray1.denomination = currentRow.find("td:eq(5)").text().trim();
            noteArray1.Note_Coin = "Coin";
            noteArray1.DepSlip = currentRow.find("td:eq(6)").text().trim();
            noteArray1.Phy = currentRow.find("td:eq(8)").text().trim();
            denomDataList.push(noteArray1);
        }
    });
    var PickUp = {};
    PickUp.dailyrunid = dailyrunid;
    PickUp.dailyrunstopid = dailyrunstopid;
    PickUp.km = StopKM1;
    PickUp.vehicletypeid = vehicletypeid;
    PickUp.departure_date = DepartureDate1;
    PickUp.departure_time = DepartureTime1;
    PickUp.arrival_date = ArrivalDate1;
    PickUp.arrival_time = ArrivalTime1;
    PickUp.stopid = stopid;
    PickUp.rundate = rundate;
    PickUp.depslipno = DepSlip1;
    PickUp.scratchcardno = ScratchCard1;
    PickUp.branchid = branchid;
    PickUp.sealno = SealNo1;
    PickUp.cdpid = cdpid;
    PickUp.remarks = PickupRemark;
    PickUp.flag = AddEdit;
    PickUp.isFirstTime = isFirstTime;
    PickUp.currencyid = CurrencyPickup;
    PickUp.challanano = ChallanNo1;
    PickUp.servicetypeid = ServiceType1;
    PickUp.uniquecode = UniqueCode1;
    PickUp.stopclientcodeid = ClientCode1;
    PickUp.pickupAmount = pickupAmount;
    PickUp.ByDenoAmt = ByDenoAmt;
    PickUp.shiftno = shiftno;
    PickUp.posno = posno;
    PickUp.casherno = casherno;
    //------  dailyrunid
    PickUp.DenominationList = denomDataList;
    //alert(denomDataList);
    //$('.loaderGIF').show();
    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/SubmitPickupData',
        data: '{PickupData: ' + JSON.stringify(PickUp) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.retMessage;
            if (results.retVal === "FAILURE") {
                swal("Error", retMessage, "error");
            }

            else if (results.retVal === "SUCCESS") {
                $("#hdntxtCdpsealid").val(results.ret_cdpsealid);

                $(".nav-item").removeClass("active");
                $(".tabBody").removeClass("active show");
                $("#nav_PickUp").removeClass("disabledField");
                $("#nav_NillPickUp").removeClass("disabledField");
                $("#nav_NoPickUp").removeClass("disabledField");
                $("#nav_CancelPickup").removeClass("disabledField");

                $("#nav_PickUp").addClass("active");
                $("#nav_One").addClass("active show");
                $("#nav_NillPickUp").addClass("disabledField");
                $("#nav_NoPickUp").addClass("disabledField");
                $("#nav_CancelPickup").addClass("disabledField");
                $("#btnAddNewSealPickup").removeClass("disabledBtn");
                $("#btnAddNewDepSlipPickup").removeClass("disabledBtn");
                $("#divDenomNamt").removeClass("disabledBtn");
                $("#divDenomNamt").addClass("disabledBtn");
                //bindDepositeDataAfterSubmit();
                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    bindDepositeDataAfterSubmit();
                    bindStopList();
                });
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

function updateSubmitPickupData() {
    var ArrivalDate1 = $("#txtArrivalDate1").val();
    var ArrivalTime1 = $("#txtArrivalTime1").val();
    var DepartureDate1 = $("#txtDepartureDate1").val();
    var DepartureTime1 = $("#txtDepartureTime1").val();
    var StopKM1 = $("#txtStopKM1").val();
    var DepSlip1 = $("#txtDepSlip1").val();
    var ScratchCard1 = $("#txtScratchCard1").val();
    var ChallanNo1 = $("#txtChallanNo1").val();
    var UniqueCode1 = $("#txtUniqueCode1").val();
    var SealNo1 = $("#txtSealNo1").val();
    var PickupRemark = $("#txtPickupRemark").val();
    var dailyrunid = $("#txtdailyrunid").val();
    var dailyrunstopid = $("#txtdailyrunatmid").val();
    var vehicletypeid = $("#txtvehicletypeid").val();
    var rundate = $("#txtrundate1").val();
    var CDPFlagID = $("#hdntxtCDPFlag").val();
    var stopid = $("#hdntxtStopID").val();
    var branchid = $("#hdntxtbranchid").val();
    var cdpid = $("#hdntxtcdpid").val();
    var cdpsealid = $("#hdntxtCdpsealid").val();
    var AddEdit = $("#hdnAddEdit").val();
    var isFirstTime = $("#hdnisFirstTime").val();
    var ServiceType1 = $('#ddlServiceType1 option:selected').val();
    var CurrencyPickup = $('#ddlCurrencyPickup option:selected').val();
    var ClientCode1 = $('#ddlClientCode1 option:selected').val();
    var netTotalAmt = $("#txtNoteCoinSum").text();
    var pickupAmount = $("#txtTotalAmt1").val();
    //added by priyanka 
    var shiftno = $("#txtshiftno").val();
    var cashierno = $("#txtcashierno").val();
    var posno = $("#txtposno").val();
    var ByDenoAmt = $("input[type='radio'][name='chkDemoDeposit']:checked").val();
    var scratchcard_minimum_legth = $("#hdnscratchcard_minimum_legth").val();
    var regex = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;
    var dtRegex = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;
    var charLength = ScratchCard1.length;
    var final = ScratchCard1 / 1;

    var depslip_min_length = parseInt($("#hdndepslip_minimum_legth").val());
    var depslip_max_length = parseInt($("#hdndepslip_maximum_legth").val());
    var isAlphanumeric = $("#hdndepslip_isalphanumeric").val();

    var depSlipVal = $("#txtDepSlip1").val();
    var charLength = depSlipVal.length;

    if (charLength < depslip_min_length) {
        swal("Error", 'Dep-Slip No. is too short. Minimum ' + depslip_min_length + ' characters required.', "error");
        return false;
    }


    if (charLength > depslip_max_length) {
        swal("Error", 'Dep-Slip No. is too long. Maximum ' + depslip_max_length + ' characters allowed.', "error");
        $("#txtDepSlip1").val(depSlipVal.substring(0, depslip_max_length));
        return false;
    }

    if (/^0+$/.test(depSlipVal)) {
        swal("Error", 'Dep-Slip No. cannot contain only zeros.', "error");
        return false;
    }

    //var alphaNumRegex = /^[a-zA-Z0-9]+$/;

    //if (isAlphanumeric === "1") {

    //    if (!alphaNumRegex.test(depSlipVal)) {
    //        swal("Error", 'Dep-Slip No. must contain only letters and numbers (alphanumeric characters).', "error");
    //        return false;
    //    }
    //} else if (isAlphanumeric === "0") {

    //    if (/[a-zA-Z0-9]/.test(depSlipVal)) {
    //        swal("Error", 'Dep-Slip No. must NOT contain letters.', "error");
    //        return false;
    //    }
    //}

    var IsDfsVisible = $("#hdnIsDfsVisible").val();

    if (!ValidateExtraField1()) {
        return false;
    }

    if (IsDfsVisible == 1) {
        if (posno === "" || posno === null || posno === undefined) {
            swal("Empty Field", "Please enter POS No.", "error");
            return false;
        }
        if (cashierno === "" || cashierno === null || cashierno === undefined) {
            swal("Empty Field", "Please enter Cashier No.", "error");
            return false;
        }
        if (shiftno === "" || shiftno === null || shiftno === undefined) {
            swal("Empty Field", "Please enter Shift No.", "error");
            return false;
        }
    }
    if (final === 0) {
        swal("Error", "Enter a valid Scratch Card No.", "error");
        $("#txtScratchCard1").val('');
        return false;
    }
    if (charLength < scratchcard_minimum_legth) {
        swal("Error", 'Scratch Card Length is not valid, minimum ' + scratchcard_minimum_legth + ' allowed.', "error");
        $("#txtScratchCard1").val(ScratchCard1.substring(0, scratchcard_minimum_legth));
        return false;
    }
   

    if (ArrivalDate1 === "" || ArrivalDate1 === null || ArrivalDate1 === undefined) {
        swal("Empty Field", "Please enter Arrival date", "error");
        return false;
    }
    if (ArrivalTime1 === "" || ArrivalTime1 === null || ArrivalTime1 === undefined) {
        swal("Empty Field", "Please enter Arrival time", "error");
        return false;
    }
    if (DepartureDate1 === "" || DepartureDate1 === null || DepartureDate1 === undefined) {
        swal("Empty Field", "Please enter Departure date", "error");
        return false;
    }
    if (DepartureTime1 === "" || DepartureTime1 === null || DepartureTime1 === undefined) {
        swal("Empty Field", "Please enter Departure time", "error");
        return false;
    }
    if (ArrivalDate1 !== "" || ArrivalDate1 !== null || ArrivalDate1 !== undefined) {
        if (!dtRegex.test(ArrivalDate1)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (DepartureDate1 !== "" || DepartureDate1 !== null || DepartureDate1 !== undefined) {
        if (!dtRegex.test(DepartureDate1)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }

    if (ArrivalTime1 !== "" || ArrivalTime1 !== null || ArrivalTime1 !== undefined) {
        if (!regex.test(ArrivalTime1)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (DepartureTime1 !== "" || DepartureTime1 !== null || DepartureTime1 !== undefined) {
        if (!regex.test(DepartureTime1)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (StopKM1 === "" || StopKM1 === null || StopKM1 === undefined) {
        swal("Empty Field", "Please enter Pickup KM", "error");
        return false;
    }
    if (DepSlip1 === "" || DepSlip1 === null || DepSlip1 === undefined) {
        swal("Empty Field", "Please enter Deposite Slip No.", "error");
        return false;
    }
    //if (SealNo1 === "" || SealNo1 === null || SealNo1 === undefined) {
    //    swal("Empty Field", "Please enter Seal No.", "error");
    //    return false;
    //}
    if (CurrencyPickup === "" || CurrencyPickup === null || CurrencyPickup === undefined) {
        swal("Empty Field", "Please Select Currency", "error");
        return false;
    }
    if (ClientCode1 === "" || ClientCode1 === "0" || ClientCode1 === null || ClientCode1 === undefined) {
        swal("Empty Field", "Please Select Client Code", "error");
        return false;
    }
    if (ByDenoAmt === "Amt" && pickupAmount === "") {
        swal("Empty Field", "Please Enter Amount", "error");
        return false;
    }
    if (ByDenoAmt === "Deno") {
        if (netTotalAmt === "" || netTotalAmt === "0" || netTotalAmt === null || SealNo1 === undefined) {
            swal("Empty Field", "Please enter Denomination for submit", "error");
            return false;
        }
        if (SealNo1 === "" || SealNo1 === null || SealNo1 === undefined) {
            swal("Empty Field", "Please enter Seal No.", "error");
            return false;
        }
    }
    var denomDataList = new Array();
    $('#tbodyDenom tr').each(function () {
        var noteArray = {};
        var currentRow = $(this).closest("tr");
        noteArray.denomination = currentRow.find("td:eq(0)").text().trim();
        noteArray.Note_Coin = "Note";
        noteArray.DepSlip = currentRow.find("td:eq(1)").text().trim();
        noteArray.Phy = currentRow.find("td:eq(3)").text().trim();
        denomDataList.push(noteArray);
        //-----
        var denomination = currentRow.find("td:eq(5)").text().trim();
        if (denomination !== "") {
            var noteArray1 = {};
            noteArray1.denomination = currentRow.find("td:eq(5)").text().trim();
            noteArray1.Note_Coin = "Note";
            noteArray1.DepSlip = currentRow.find("td:eq(6)").text().trim();
            noteArray1.Phy = currentRow.find("td:eq(8)").text().trim();
            denomDataList.push(noteArray1);
        }
    });
    $('#tbodyDenomCoin tr').each(function () {
        var noteArray = {};
        var currentRow = $(this).closest("tr");
        //var final = isNaN(a) ? 0 : a
        noteArray.denomination = currentRow.find("td:eq(0)").text().trim();
        noteArray.Note_Coin = "Coin";
        noteArray.DepSlip = currentRow.find("td:eq(1)").text().trim();
        noteArray.Phy = currentRow.find("td:eq(3)").text().trim();
        denomDataList.push(noteArray);
        //-----
        var denomination = currentRow.find("td:eq(5)").text().trim();
        if (denomination !== "") {
            var noteArray1 = {};
            noteArray1.denomination = currentRow.find("td:eq(5)").text().trim();
            noteArray1.Note_Coin = "Coin";
            noteArray1.DepSlip = currentRow.find("td:eq(6)").text().trim();
            noteArray1.Phy = currentRow.find("td:eq(8)").text().trim();
            denomDataList.push(noteArray1);
        }
    });
    var PickUp = {};
    PickUp.dailyrunid = dailyrunid;
    PickUp.dailyrunstopid = dailyrunstopid;
    PickUp.km = StopKM1;
    PickUp.vehicletypeid = vehicletypeid;
    PickUp.departure_date = DepartureDate1;
    PickUp.departure_time = DepartureTime1;
    PickUp.arrival_date = ArrivalDate1;
    PickUp.arrival_time = ArrivalTime1;
    PickUp.stopid = stopid;
    PickUp.rundate = rundate;
    PickUp.depslipno = DepSlip1;
    PickUp.scratchcardno = ScratchCard1;
    PickUp.branchid = branchid;
    PickUp.sealno = SealNo1;
    PickUp.cdpid = cdpid;
    PickUp.cdpsealid = cdpsealid;
    PickUp.remarks = PickupRemark;
    PickUp.flag = AddEdit;
    PickUp.isFirstTime = isFirstTime;
    PickUp.currencyid = CurrencyPickup;
    PickUp.challanano = ChallanNo1;
    PickUp.servicetypeid = ServiceType1;
    PickUp.uniquecode = UniqueCode1;
    PickUp.stopclientcodeid = ClientCode1;
    PickUp.pickupAmount = pickupAmount;
    PickUp.ByDenoAmt = ByDenoAmt;
    PickUp.shiftno = shiftno;
    PickUp.casherno = cashierno;
    PickUp.posno = posno;
    //------  dailyrunid
    PickUp.DenominationList = denomDataList;


    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/updateSubmitPickupData',
        data: '{PickupData: ' + JSON.stringify(PickUp) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.retMessage;
            if (results.retVal === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            else if (results.retVal === "SUCCESS") {
                $(".nav-item").removeClass("active");
                $(".tabBody").removeClass("active show");
                $("#nav_PickUp").removeClass("disabledField");
                $("#nav_NillPickUp").removeClass("disabledField");
                $("#nav_NoPickUp").removeClass("disabledField");
                $("#nav_CancelPickup").removeClass("disabledField");

                $("#nav_PickUp").addClass("active");
                $("#nav_One").addClass("active show");
                $("#nav_NillPickUp").addClass("disabledField");
                $("#nav_NoPickUp").addClass("disabledField");
                $("#nav_CancelPickup").addClass("disabledField");
                $("#hdntxtCdpsealid").val(results.ret_cdpsealid);
                $("#btnAddNewSealPickup").removeClass("disabledBtn");
                $("#btnAddNewDepSlipPickup").removeClass("disabledBtn");
                //swal("Success", retMessage, "success");
                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    bindDepositeDataAfterSubmit();
                    bindStopList();
                });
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

function addNewPickupData(data) {
    $(".tdNote").text('0');
    $(".tdCoin").text('0');
    $(".clsNote").val('');
    $(".clsCoin").val('');
    Denomination('remove');
    debugger;
    if (data === "Seal") {
        //$("#hdnPickupSaveType").val("Insert");
        //$("#hdnisFirstTime").val("No");
        $("#hdnAddEdit").val("Edit");
        $("#hdnisFirstTime").val("No");
        $("#hdnPickupSaveType").val("Seal");
        $("#headerPickup").removeClass("rowdisabled");
        $("#headerPickup").addClass("rowdisabled");

        $("#txtDepSlip1").removeAttr("disabled");
        $("#txtScratchCard1").removeAttr("disabled");
        $("#txtChallanNo1").removeAttr("disabled");
        $("#txtUniqueCode1").removeAttr("disabled");
        //$("#txtSealNo1").removeAttr("disabled");
        $("#ddlClientCode1").removeAttr("disabled");
        //---- Add Class

        $("#txtDepSlip1").attr("disabled", "disabled");
        $("#txtScratchCard1").attr("disabled", "disabled");
        $("#txtChallanNo1").attr("disabled", "disabled");
        $("#txtUniqueCode1").attr("disabled", "disabled");
        $("#ddlClientCode1").attr("disabled", "disabled");

        $("#txtSealNo1").val('');
        $("#txtTotalAmt1").val('');
        $("#txtPickupRemark").val('');

        $("#btnSavePickupData").removeClass("disabledBtn");
        $("#btnAddNewDepSlipPickup").removeClass("disabledBtn");
        $("#btnAddNewDepSlipPickup").removeClass("disabledBtn");
        $("#btnAddNewSealPickup").addClass("disabledBtn");
        $("#btnAddNewDepSlipPickup").addClass("disabledBtn");
    }
    else if (data === "Deposite") {
        $("#hdnPickupSaveType").val("Deposite");
        $("#hdnAddEdit").val("Add");
        $("#hdnisFirstTime").val("No");
        $("#headerPickup").removeClass("rowdisabled");
        $("#headerPickup").addClass("rowdisabled");

        //$("#txtDepSlip1").removeClass("disabledField");
        $("#txtDepSlip1").removeAttr("disabled");
        $("#txtScratchCard1").removeAttr("disabled");
        $("#txtChallanNo1").removeAttr("disabled");
        $("#txtUniqueCode1").removeAttr("disabled");
        // $("#txtSealNo1").removeAttr("disabled");
        $("#ddlClientCode1").removeAttr("disabled");

        //---- Add Class
        $("#btnSavePickupData").removeClass("disabledBtn");
        $("#btnAddNewDepSlipPickup").removeClass("disabledBtn");
        $("#btnAddNewDepSlipPickup").removeClass("disabledBtn");
        $("#btnAddNewSealPickup").addClass("disabledBtn");
        $("#btnAddNewDepSlipPickup").addClass("disabledBtn");

        $("#txtDepSlip1").val('');
        $("#txtTotalAmt1").val('');
        $("#txtChallanNo1").val('');
        $("#txtUniqueCode1").val('');
        $("#txtSealNo1").val('');
        $("#ddlClientCode1").val('0');
        $("#txtPickupRemark").val('');
    }
}

function SubmitNilPickupData() {
    var ArrivalDate2 = $("#txtArrivalDate2").val();
    var ArrivalTime2 = $("#txtArrivalTime2").val();
    var DepartureDate2 = $("#txtDepartureDate2").val();
    var DepartureTime2 = $("#txtDepartureTime2").val();
    var StopKM2 = $("#txtStopKM2").val();
    var DepSlip2 = $("#txtDepSlip2").val();
    var ScratchCard2 = $("#txtScratchCard2").val();
    var ChallanNo2 = $("#txtChallanNo2").val();
    var UniqueCode2 = $("#txtUniqueCode2").val();
    var nilPickupRemark = $("#txtNilRemarks2").val();
    var dailyrunid = $("#txtdailyrunid").val();
    var dailyrunstopid = $("#txtdailyrunatmid").val();
    var vehicletypeid = $("#txtvehicletypeid").val();
    var rundate = $("#txtrundate2").val();
    var stopid = $("#hdntxtStopID").val();
    var branchid = $("#hdntxtbranchid").val();
    var cdpid = $("#hdntxtcdpid").val();
    var AddEdit = $("#hdnAddEdit").val();
    var isFirstTime = $("#hdnisFirstTime").val();
    var shiftno = $("#txtNilPickupShift").val();
    var posno = $("#txtNilPickupPOS").val();
    var casherno = $("#txtNilPickupCashier").val();
    var sealno = $("#txtSealNo2").val();
    var Reason = $("#ddlReason1").val();
    var ServiceType2 = $('#ddlServiceType2 option:selected').val();
    var ClientCode2 = $('#ddlClientCode2 option:selected').val();
    var scratchcard_minimum_legth = $("#hdnscratchcard_minimum_legth").val();
    var regex = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;
    var dtRegex = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;
    var charLength = ScratchCard2.length;
    var final = ScratchCard2 / 1;
    if (final === 0) {
        swal("Error", "Enter a valid Scratch Card No.", "error");
        $("#txtScratchCard2").val('');
        return false;
    }
    if (charLength < scratchcard_minimum_legth) {
        swal("Error", 'Scratch Card Length is not valid, minimum ' + scratchcard_minimum_legth + ' allowed.', "error");
        $("#txtScratchCard2").val(ScratchCard2.substring(0, scratchcard_minimum_legth));
        return false;
    }
    var depslip_minimum_legth = $("#hdndepslip_minimum_legth").val();
    //var value = $(currentID).val();
    var charLength1 = DepSlip2.length;
    if (charLength1 < depslip_minimum_legth) {
        swal("Error", 'Dep-Slip No. Length is not valid, minimum ' + depslip_minimum_legth + ' allowed.', "error");
        $("#txtDepSlip2").val(DepSlip2.substring(0, depslip_minimum_legth));
        return false;
    }
    if (ArrivalDate2 === "" || ArrivalDate2 === null || ArrivalDate2 === undefined) {
        swal("Empty Field", "Please enter Arrival date", "error");
        return false;
    }
    if (ArrivalTime2 === "" || ArrivalTime2 === null || ArrivalTime2 === undefined) {
        swal("Empty Field", "Please enter Arrival time", "error");
        return false;
    }
    if (DepartureDate2 === "" || DepartureDate2 === null || DepartureDate2 === undefined) {
        swal("Empty Field", "Please enter Departure date", "error");
        return false;
    }
    if (DepartureTime2 === "" || DepartureTime2 === null || DepartureTime2 === undefined) {
        swal("Empty Field", "Please enter Departure time", "error");
        return false;
    }
    if (ArrivalDate2 !== "" || ArrivalDate2 !== null || ArrivalDate2 !== undefined) {
        if (!dtRegex.test(ArrivalDate2)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (DepartureDate2 !== "" || DepartureDate2 !== null || DepartureDate2 !== undefined) {
        if (!dtRegex.test(DepartureDate2)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }

    if (ArrivalTime2 !== "" || ArrivalTime2 !== null || ArrivalTime2 !== undefined) {
        if (!regex.test(ArrivalTime2)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (DepartureTime2 !== "" || DepartureTime2 !== null || DepartureTime2 !== undefined) {
        if (!regex.test(DepartureTime2)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (StopKM2 === "" || StopKM2 === null || StopKM2 === undefined) {
        swal("Empty Field", "Please enter Pickup KM", "error");
        return false;
    }
    if (DepSlip2 === "" || DepSlip2 === null || DepSlip2 === undefined) {
        swal("Empty Field", "Please enter Deposite Slip No.", "error");
        return false;
    }
    if (ScratchCard2 === "" || ScratchCard2 === null || ScratchCard2 === undefined) {
        swal("Empty Field", "Please Enter Scratch Card no", "error");
        return false;
    }
    if (Reason === "" || Reason === "0" || Reason === null || Reason === undefined) {
        swal("Empty Field", "Please Select Reason", "error");
        return false;
    }
    if (ClientCode2 === "" || ClientCode2 === "0" || ClientCode2 === null || ClientCode2 === undefined) {
        swal("Empty Field", "Please Select Client Code", "error");
        return false;
    }
    var PickUp = {};
    PickUp.dailyrunid = dailyrunid;
    PickUp.dailyrunstopid = dailyrunstopid;
    PickUp.km = StopKM2;
    PickUp.vehicletypeid = vehicletypeid;
    PickUp.departure_date = DepartureDate2;
    PickUp.departure_time = DepartureTime2;
    PickUp.arrival_date = ArrivalDate2;
    PickUp.arrival_time = ArrivalTime2;
    PickUp.stopid = stopid;
    PickUp.rundate = rundate;
    PickUp.depslipno = DepSlip2;
    PickUp.scratchcardno = ScratchCard2;
    PickUp.branchid = branchid;
    PickUp.sealno = sealno;
    PickUp.cdpid = cdpid;
    PickUp.remarks = nilPickupRemark;
    PickUp.flag = AddEdit;
    PickUp.isFirstTime = isFirstTime;
    PickUp.challanano = ChallanNo2;
    PickUp.servicetypeid = ServiceType2;
    PickUp.uniquecode = UniqueCode2;
    PickUp.stopclientcodeid = ClientCode2;
    PickUp.posno = posno;
    PickUp.shiftno = shiftno;
    PickUp.casherno = casherno;
    PickUp.Reason = Reason;
    //------  dailyrunid

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/SubmitNilPickupData',
        data: '{NilPickupData: ' + JSON.stringify(PickUp) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.retMessage;
            if (results.retVal === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            else if (results.retVal === "SUCCESS") {
                $("#hdntxtCdpsealid").val(results.ret_cdpsealid);
                $(".nav-item").removeClass("active");
                $(".tabBody").removeClass("active show");
                $("#nav_PickUp").removeClass("disabledField");
                $("#nav_NillPickUp").removeClass("disabledField");
                $("#nav_NoPickUp").removeClass("disabledField");
                $("#nav_CancelPickup").removeClass("disabledField");

                $("#nav_PickUp").addClass("disabledField");
                $("#nav_NillPickUp").addClass("active");
                $("#nav_Two").addClass("active show");
                $("#nav_NoPickUp").addClass("disabledField");
                $("#nav_CancelPickup").addClass("disabledField");
                //swal("Success", retMessage, "success");
                //bindDepositeDataAfterSubmit();

                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    bindDepositeDataAfterSubmit();
                    bindStopList();
                });
            }
            else {
                swal("Error", results.retErrorData, "error");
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

function SubmitNoPickupData() {
    var ArrivalDate3 = $("#txtArrivalDate3").val();
    var ArrivalTime3 = $("#txtArrivalTime3").val();
    var DepartureDate3 = $("#txtDepartureDate3").val();
    var DepartureTime3 = $("#txtDepartureTime3").val();
    var StopKM3 = $("#txtStopKM3").val();
    var NoPickupRemark = $("#txtNoPickupRemark").val();
    var dailyrunid = $("#txtdailyrunid").val();
    var dailyrunstopid = $("#txtdailyrunatmid").val();
    var vehicletypeid = $("#txtvehicletypeid").val();
    var rundate = $("#txtrundate3").val();
    var stopid = $("#hdntxtStopID").val();
    var branchid = $("#hdntxtbranchid").val();
    var cdpid = $("#hdntxtcdpid").val();
    var AddEdit = $("#hdnAddEdit").val();
    var isFirstTime = $("#hdnisFirstTime").val();
    var Reason = $("#ddlReason2").val();
    var ServiceType3 = $('#ddlServiceType3 option:selected').val();
    var ClientCode3 = $('#ddlClientCode3 option:selected').val();
    var regex = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;
    var dtRegex = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;
    if (ArrivalDate3 === "" || ArrivalDate3 === null || ArrivalDate3 === undefined) {
        swal("Empty Field", "Please enter Arrival date", "error");
        return false;
    }
    if (ArrivalTime3 === "" || ArrivalTime3 === null || ArrivalTime3 === undefined) {
        swal("Empty Field", "Please enter Arrival time", "error");
        return false;
    }
    if (DepartureDate3 === "" || DepartureDate3 === null || DepartureDate3 === undefined) {
        swal("Empty Field", "Please enter Departure date", "error");
        return false;
    }
    if (DepartureTime3 === "" || DepartureTime3 === null || DepartureTime3 === undefined) {
        swal("Empty Field", "Please enter Departure time", "error");
        return false;
    }
    if (ArrivalDate3 !== "" || ArrivalDate3 !== null || ArrivalDate3 !== undefined) {
        if (!dtRegex.test(ArrivalDate3)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (DepartureDate3 !== "" || DepartureDate3 !== null || DepartureDate3 !== undefined) {
        if (!dtRegex.test(DepartureDate3)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }

    if (ArrivalTime3 !== "" || ArrivalTime3 !== null || ArrivalTime3 !== undefined) {
        if (!regex.test(ArrivalTime3)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (DepartureTime3 !== "" || DepartureTime3 !== null || DepartureTime3 !== undefined) {
        if (!regex.test(DepartureTime3)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (StopKM3 === "" || StopKM3 === null || StopKM3 === undefined) {
        swal("Empty Field", "Please enter Pickup KM", "error");
        return false;
    }
    if (Reason === "" || Reason === "0" || Reason === null || Reason === undefined) {
        swal("Empty Field", "Please Select Reason", "error");
        return false;
    }
    if (ClientCode3 === "" || ClientCode3 === "0" || ClientCode3 === null || ClientCode3 === undefined) {
        swal("Empty Field", "Please Select Client Code", "error");
        return false;
    }
    var PickUp = {};
    PickUp.dailyrunid = dailyrunid;
    PickUp.dailyrunstopid = dailyrunstopid;
    PickUp.km = StopKM3;
    PickUp.vehicletypeid = vehicletypeid;
    PickUp.departure_date = DepartureDate3;
    PickUp.departure_time = DepartureTime3;
    PickUp.arrival_date = ArrivalDate3;
    PickUp.arrival_time = ArrivalTime3;
    PickUp.stopid = stopid;
    PickUp.rundate = rundate;
    PickUp.branchid = branchid;
    PickUp.cdpid = cdpid;
    PickUp.remarks = NoPickupRemark;
    PickUp.flag = AddEdit;
    PickUp.isFirstTime = isFirstTime;
    PickUp.servicetypeid = ServiceType3;
    PickUp.stopclientcodeid = ClientCode3;
    PickUp.Reason = Reason;
    //------  dailyrunid
    //PickUp.DenominationList = denomDataList;

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/SubmitNoPickupData',
        data: '{NoPickupData: ' + JSON.stringify(PickUp) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.retMessage;
            if (results.retVal === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            else if (results.retVal === "SUCCESS") {
                $("#hdntxtCdpsealid").val(results.ret_cdpsealid);

                $(".nav-item").removeClass("active");
                $(".tabBody").removeClass("active show");
                $("#nav_PickUp").removeClass("disabledField");
                $("#nav_NillPickUp").removeClass("disabledField");
                $("#nav_NoPickUp").removeClass("disabledField");
                $("#nav_CancelPickup").removeClass("disabledField");

                $("#nav_PickUp").addClass("disabledField");
                $("#nav_NillPickUp").addClass("disabledField");
                $("#nav_NoPickUp").addClass("active");
                $("#nav_Three").addClass("active show");
                $("#nav_CancelPickup").addClass("disabledField");
                //swal("Success", retMessage, "success");
                //bindDepositeDataAfterSubmit();

                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    bindDepositeDataAfterSubmit();
                    bindStopList();
                });
            }
            else {
                swal("Error", results.retErrorData, "error");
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

function SubmitCancelPickupData() {
    var NoPickupRemark = $("#txtCancelPickupRemark").val();
    var dailyrunid = $("#txtdailyrunid").val();
    var dailyrunstopid = $("#txtdailyrunatmid").val();
    var Reason = $("#ddlReason3").val();

    if (Reason === "" || Reason === "0" || Reason === null || Reason === undefined) {
        swal("Empty Field", "Please Select Reason", "error");
        return false;
    }

    var PickUp = {};
    PickUp.dailyrunstopid = dailyrunstopid;
    PickUp.remarks = NoPickupRemark;
    PickUp.Reason = Reason;
    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/SubmitCancelPickupData',
        data: '{cancelPickupData: ' + JSON.stringify(PickUp) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.retMessage;
            if (results.retStatus === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            else if (results.retStatus === "SUCCESS") {

                $(".nav-item").removeClass("active");
                $(".tabBody").removeClass("active show");
                $("#nav_PickUp").removeClass("disabledField");
                $("#nav_NillPickUp").removeClass("disabledField");
                $("#nav_NoPickUp").removeClass("disabledField");
                $("#nav_CancelPickup").removeClass("disabledField");

                $("#nav_PickUp").addClass("disabledField");
                $("#nav_NillPickUp").addClass("disabledField");
                $("#nav_NoPickUp").addClass("disabledField");
                $("#nav_CancelPickup").addClass("active");
                $("#nav_Four").addClass("active show");

                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    bindDepositeDataAfterSubmit();
                    bindStopList();
                });
            }
            else {
                swal("Error", results.retErrorData, "error");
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

// kumaran for saving cancel cheque pickup
function SubmitCancelPickupDataCheque() {
    var Remark = $("#w3remarkCheque").val();
    var dailyrunstopid = $("#hdndailyrunstopid").val();
    var Reason = $("#ddlReasonCheque").val();

    if (Reason === "" || Reason === "0" || Reason === null || Reason === undefined) {
        swal("Empty Field", "Please Select Reason", "error");
        return false;
    }
    if (Remark === "" || Remark === null || Remark === undefined) {
        swal("Empty Field", "Please Enter Remarks", "error");
        return false;
    }
    var PickUp = {};
    PickUp.dailyrunstopid = dailyrunstopid;
    PickUp.remarks = Remark;
    PickUp.Reason = Reason;
    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/SubmitCancelPickupDataCheque',
        data: '{cancelPickupData: ' + JSON.stringify(PickUp) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.retMessage;
            if (results.retStatus === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            else if (results.retStatus === "SUCCESS") {

                $(".nav-item").removeClass("active");
                $(".tabBody").removeClass("active show");
                $("#nav_PickUpCheque").removeClass("disabledField");
                $("#nav_NillPickUpCheque").removeClass("disabledField");
                $("#nav_NoPickUpCheque").removeClass("disabledField");
                $("#nav_CancelPickupCheque").removeClass("disabledField");

                $("#nav_PickUpCheque").addClass("disabledField");
                $("#nav_NillPickUpCheque").addClass("disabledField");
                $("#nav_NoPickUpCheque").addClass("disabledField");
                $("#nav_CancelPickupCheque").addClass("active");
                $("#nav_Four").addClass("active show");
                $("#tblcheque").hide();

                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    bindDepositeDataAfterSubmitCheque();
                    bindStopList();
                });
            }
            else {
                swal("Error", results.retErrorData, "error");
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

function bindDepositeDataAfterSubmit() {
    var branchid = $('#ddlBranch option:selected').val();
    var billtocustomerid = $('#ddlBillingCustomer option:selected').val();
    var customerid = $('#ddlCustomer option:selected').val();
    var pickupdate = $('#txtDateOfPickups').val();
    var dailyrunstopid = $("#txtdailyrunatmid").val();
    var dailyrunid = $('#txtdailyrunid').val();
    var stopName = $('#txtStopName').val();
    var depslipno = $('#txtDepositeSlipNo').val();
    var scratchcardno = $('#txtScratchCardNo').val();
    //var dailyrunid = $('#ddlRouteNo option:selected').val();
    var flag = "ADD";
    var CdpStop = {};
    CdpStop.branchid = branchid;
    CdpStop.billtocustomerid = billtocustomerid;
    CdpStop.customerid = customerid;
    CdpStop.pickupdate = pickupdate;
    CdpStop.dailyrunid = dailyrunid;
    CdpStop.dailyrunstopid = dailyrunstopid;
    CdpStop.stopName = stopName;
    CdpStop.depslipno = depslipno;
    CdpStop.scratchcardno = scratchcardno;
    CdpStop.flag = flag;
    CdpStop.cdpid = null;
    if ($("#hdntxtcdpid").val() != "" && $("#hdntxtcdpid").val() != null) {
        CdpStop.cdpid = $("#hdntxtcdpid").val();  //commented to show full stoplist (9-11-23)
        //CdpStop.cdpid = null;
        CdpStop.branchid = $("#hdntxtbranchid").val();
        CdpStop.billtocustomerid = 0;
        CdpStop.customerid = 0;
        CdpStop.pickupdate = $("#hdnPickUpDate").val();
    }

    $.ajax({
        type: "POST",
        cache: false,
        dataType: "json",
        url: '' + cdpSiteURL + '/CDPStop/getDepositeSlipDetails',
        data: '{cdp: ' + JSON.stringify(CdpStop) + '}',
        contentType: "application/json; charset=utf-8",

        success: function (response) {

            var result = JSON.parse(response);
            //var stopList = result.stopList;
            //$("#divPartial").html(response.PartialView);
            BindDepositeSlipsStop(result);
            activeAjaxConnections--;
        },
        error: function (xhr) {
            alert('error');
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
            if (xhr.status === 0) {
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
    //---added another call for populating grid
}


// kumaran 06-07-2023
function bindDepositeDataAfterSubmitATM() {
    var branchid = $('#ddlBranch option:selected').val();
    var billtocustomerid = $('#ddlBillingCustomer option:selected').val();
    var customerid = $('#ddlCustomer option:selected').val();
    var pickupdate = $('#txtDateOfPickups').val();
    var dailyrunstopid = $("#hdntxtDailyrunStopIdATM").val();
    var dailyrunid = $('#hdntxtdailyrunidATM').val();
    var stopName = $('#txtStopName').val();
    var depslipno = $('#txtDepositeSlipNo').val();
    var scratchcardno = $('#txtScratchCardNo').val();
    //commented SanthoshV 18-04-2023 to get current daily run Id
    //var dailyrunid = $('#ddlRouteNo option:selected').val();
    var flag = "ADD";
    var CdpStop = {};
    CdpStop.branchid = branchid;
    CdpStop.billtocustomerid = billtocustomerid;
    CdpStop.customerid = customerid;
    CdpStop.pickupdate = pickupdate;
    CdpStop.dailyrunid = dailyrunid;
    CdpStop.dailyrunstopid = dailyrunstopid;
    CdpStop.stopName = stopName;
    CdpStop.depslipno = depslipno;
    CdpStop.scratchcardno = scratchcardno;
    CdpStop.flag = flag;
    CdpStop.cdpid = null;

    if ($("#hdntxtcdpidATM").val() != "" && $("#hdntxtcdpidATM").val() != null) {
        CdpStop.cdpid = $("#hdntxtcdpidATM").val();
        //CdpStop.cdpid = null;
        CdpStop.branchid = $("#hdntxtbranchidATM").val();
        CdpStop.billtocustomerid = 0;
        CdpStop.customerid = 0;
        CdpStop.pickupdate = $("#hdnPickUpDateATM").val();
    }
    // kumaran 06-07-2023

    $.ajax({
        type: "POST",
        cache: false,
        dataType: "json",
        url: '' + cdpSiteURL + '/CDPStop/getDepositeSlipDetailsATM',
        data: '{cdp: ' + JSON.stringify(CdpStop) + '}',
        contentType: "application/json; charset=utf-8",

        success: function (response) {
            var resultATM = JSON.parse(response);
            BindDepositeSlipsStopATM(resultATM);
            //bindStopList();
            activeAjaxConnections--;
        },
        error: function (xhr) {
            alert('error');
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
            if (xhr.status === 0) {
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

//priyanka 09012024
function bindChequeDataAfterSubmit() {
    var branchid = $('#ddlBranch option:selected').val();
    var billtocustomerid = $('#ddlBillingCustomer option:selected').val();
    var customerid = $('#ddlCustomer option:selected').val();
    var pickupdate = $('#txtDateOfPickups').val();
    var dailyrunstopid = $("#hdndailyrunstopid").val();
    var dailyrunid = $('#hdntxtdailyrunidATM').val();
    var stopName = $('#txtStopName').val();
    var requestno = $('#txtReqNo').val();
    var ChequeAmt = $('#txtChequeTotAmt').val();
    var Quantity = $('#txtQuantity').val();
    var cilentcode = $('#ddlClientCodeCQ').val();
    var sealno = $('#txtchequesealno').val();

    var flag = "ADD";
    var CdpStop = {};
    CdpStop.branchid = branchid;
    CdpStop.billtocustomerid = billtocustomerid;
    CdpStop.customerid = customerid;
    CdpStop.pickupdate = pickupdate;
    CdpStop.dailyrunid = dailyrunid;
    CdpStop.dailyrunstopid = dailyrunstopid;
    CdpStop.stopName = stopName;
    CdpStop.requestno = requestno;
    CdpStop.ChequeAmt = ChequeAmt;
    CdpStop.Quantity = Quantity;
    CdpStop.cilentcode = cilentcode;
    CdpStop.sealno = sealno;
    CdpStop.flag = flag;
    CdpStop.cdpid = null;

    if ($("#hdntxtcdpidchq").val() != "" && $("#hdntxtcdpidchq").val() != null) {
        CdpStop.cdpid = null;//$("#hdntxtcdpidchq").val();
        CdpStop.branchid = $("#hdnbranchidChq").val();
        CdpStop.billtocustomerid = 0;
        CdpStop.customerid = 0;
        CdpStop.pickupdate = $("#hdnPickUpDateChq").val();
    }

    $.ajax({
        type: "POST",
        cache: false,
        dataType: "json",
        url: '' + cdpSiteURL + '/CDPStop/getChequeDetails',
        data: '{cdp: ' + JSON.stringify(CdpStop) + '}',
        contentType: "application/json; charset=utf-8",

        success: function (response) {
            var resultcheque = JSON.parse(response);
            BindDepositeSlipsStopbycheque(resultcheque);
            activeAjaxConnections--;
        },
        error: function (xhr) {
            alert('error');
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
            if (xhr.status === 0) {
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

function BindDepositeSlipsStopATM(resultATM) {
    var dSlipListATM = resultATM.DepositeSlipListATM;
    var stopListATM = resultATM.stopList;
    var cStopList = resultATM.CompletedStopList;
    var bToCustomerList = resultATM.billingCustomerList;
    //var sCustomerlist = resultATM.CustomerList;
    //var fBranchList = resultATM.FeederBranchList;
    var customerName =
        console.log('stopListATM', stopListATM);
    console.log('dSlipListATM', dSlipListATM);

    if (dSlipListATM.length !== 0) {
        $("#tbodyDepositFinalizeATM").empty();
        //$(current).closest("tr").addClass("activeTr");
        for (var r = 0; r < dSlipListATM.length; r++) {
            var activeTr = "";
            var sealno = "";
            if (dSlipListATM[r].sealno.length > 0) {
                sealno = dSlipListATM[r].sealno;
            }
            else {
                sealno = "";
            }
            var bind1ATM = "";
            bind1ATM += '<tr class="' + activeTr + '"><td><a href="#" class="btnsm" title="Edit" onclick="viewDepositeSlipsUnderStopsATM(this)"><i class="fa fa-edit"></i></a></td><td class="hdndisplayData">' + dSlipListATM[r].cdpid + '</td>';
            bind1ATM += '<td>' + dSlipListATM[r].sealno + ' </td><td>' + dSlipListATM[r].DetailPickupAmount + ' </td><td>' + dSlipListATM[r].billtocustomer + '</td><td>' + dSlipListATM[r].customername + '</td><td>' + dSlipListATM[r].FeederBranchName + '</td></tr > ';

            $("#tbodyDepositFinalizeATM").append(bind1ATM);

            if (btnATMAddOtherBillCustomerClicked == false) {
                for (var s = 0; s < bToCustomerList.length; s++) {
                    if (dSlipListATM[r].billtocustomer == bToCustomerList[s].billtocustomer) {
                        var billtocustomerId = bToCustomerList[s].billtocustomerid;
                        var branchid = $('#ddlBranch option:selected').val();
                        var customerid = $('#ddlCustomerATM option:selected').val();
                        $.ajax({
                            type: "POST",
                            async: false,
                            url: '' + cdpSiteURL + '/CDPStop/getServiceCustomerATM',
                            data: '{ branchId:"' + branchid + '", billtocustomerId:"' + billtocustomerId + '"}',
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (response) {
                                var results = JSON.parse(response);
                                var customerList = results;
                                if (customerid <= 1) {
                                    $("#ddlCustomerATM").empty();
                                }
                                if (customerList.length > 0) {
                                    for (var a = 0; a < customerList.length; a++) {
                                        if (dSlipListATM[r].customername == customerList[a].customername) {
                                            bill1 = '<option value=' + customerList[a].customerid + '>' + customerList[a].customername + '</option>';
                                            $("#ddlCustomerATM").append(bill1);
                                        }
                                    }
                                }
                                else {
                                    $("#ddlCustomerATM").empty();
                                    var options01 = "<option value=''>--Select--</option>";
                                    $("#ddlCustomerATM").append(options01);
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
                }
            }
        }
        btnATMAddOtherBillCustomerClicked = false;
    }
    else {
        $("#tbodyDepositFinalizeATM").empty();
        var options02 = ' <tr> <td colspan="4" valign="bottom" style="text-align: center">No Record Found</td></tr>';
        $("#tbodyDepositFinalizeATM").append(options02);
    }

    if (cStopList.length !== 0) {
        $("#tbodyCompletedFinalizeATM").empty();
        for (var s = 0; s < cStopList.length; s++) {
            var atmnumbers = "";
            if (cStopList[s].atmnumber.length > 22) {
                atmnumbers = cStopList[s].atmnumber.substring(0, 20) + ".";
            }
            else {
                atmnumbers = cStopList[s].atmnumber;
            }
            var bind2 = "";
            bind2 += '';
            bind2 += '<tr><td title="' + cStopList[s].atmnumber + '">' + atmnumbers + '</td><td>' + cStopList[s].arrivaltime + ' </td><td>' + cStopList[s].departuretime + '</td><td>' + cStopList[s].km + '</td><td class="hdndisplayData">' + cStopList[s].dailyrunatmid + '</td><td class="hdndisplayData">' + cStopList[s].billtocustomer + '</td><td class="hdndisplayData">' + cStopList[s].closeseal + '</td><td class="hdndisplayData">' + cStopList[s].auditcount + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopList[s].atmid + ' </td><td class="hdndisplayData">' + cStopList[s].statusid + '</td><td class="hdndisplayData">' + cStopList[s].rundate + '</td><td class="hdndisplayData">' + cStopList[s].dailyrunid + '</td><td class="hdndisplayData">' + cStopList[s].upperlockid + '</td><td class="hdndisplayData">' + cStopList[s].lowerlockid + '</td><td class="hdndisplayData">' + cStopList[s].statusname + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopList[s].atmofficer1name + ' </td><td class="hdndisplayData">' + cStopList[s].rsp1 + '</td><td class="hdndisplayData">' + cStopList[s].rsp2 + '</td><td class="hdndisplayData">' + cStopList[s].comodity + '</td><td class="hdndisplayData">' + cStopList[s].parcelvalue + '</td><td class="hdndisplayData">' + cStopList[s].comodityid + '</td><td class="hdndisplayData">' + cStopList[s].servicetype + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopList[s].servicetypeid + ' </td><td class="hdndisplayData">' + cStopList[s].quantity + '</td><td class="hdndisplayData">' + cStopList[s].servicegroupid + '</td><td class="hdndisplayData">' + cStopList[s].iscounted + '</td><td class="hdndisplayData">' + cStopList[s].stoptypeid + '</td><td class="hdndisplayData">' + cStopList[s].swapamount + '</td><td class="hdndisplayData">' + cStopList[s].repleamount + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopList[s].atmamount + ' </td><td class="hdndisplayData">' + cStopList[s].operators + '</td><td class="hdndisplayData">' + cStopList[s].atmofficer1id + '</td><td class="hdndisplayData">' + cStopList[s].vehicleid + '</td><td class="hdndisplayData">' + cStopList[s].isamtrequired + '</td><td class="hdndisplayData">' + cStopList[s].isotccloserequired + '</td><td class="hdndisplayData">' + cStopList[s].atmofficer2id + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopList[s].atmsite + ' </td><td class="hdndisplayData">' + cStopList[s].atmstatusid + '</td><td class="hdndisplayData">' + cStopList[s].shipmenttypeid + '</td><td class="hdndisplayData">' + cStopList[s].runtypeid + '</td><td class="hdndisplayData">' + cStopList[s].flmcallid + '</td><td class="hdndisplayData">' + cStopList[s].DBCheque + '</td><td class="hdndisplayData">' + cStopList[s].StopAtm + '</td><td class="hdndisplayData">' + cStopList[s].vehicletypeid + '</td></tr> ';
            $("#tbodyCompletedFinalizeATM").append(bind2);
        }
    }
    else {
        $("#tbodyCompletedFinalizeATM").empty();
        var options02 = '<tr> <td colspan="5" valign="bottom" style="text - align: center">No Record Found</td></tr>';
        $("#tbodyCompletedFinalizeATM").append(options02);
    }

    //if (stopListATM.length !== 0) {
    //    if (viewByATMClicked == false) {
    //        //$("#tbodyDepSlipDetails").empty();
    //        var DailyrunStopId = $("#hdntxtDailyrunStopIdATM").val();
    //        for (var t = 0; t < stopListATM.length; t++) {
    //            var bind12 = "";
    //            var clickViewData = "";
    //            var activity = stopListATM[t].activity;
    //            if (activity === "CIT") {
    //                clickViewData = "ViewbyCIT(this)";
    //            }
    //            else if (activity === "ATM") {
    //                clickViewData = "ViewbyATM(this)";
    //            }

    //            var viewClickbtn = "";
    //            var activeClass = "";

    //            var addedit = stopListATM[t].addedit;
    //            if (addedit === "Add") {
    //                viewClickbtn = '<a href="#" class="btnsm" title="Add" onclick="' + clickViewData + '"><i class="fa fa-plus"></i></a>';
    //            }
    //            else {
    //                viewClickbtn = '<a href="#" class="btnsm" title="Edit" onclick="' + clickViewData + '"><i class="fa fa-eye"></i></a>';
    //                activeClass = 'class="activeTrView"';
    //            }
    //            var serviceType = "";
    //            if (stopListATM[t].servicetype.length > 10) {
    //                serviceType = stopListATM[t].servicetype.substring(0, 40);
    //            }
    //            else {
    //                serviceType = stopListATM[t].servicetype;
    //            }
    //            var pickupamount = "";
    //            var vpickupamount = "";
    //            pickupamount = stopListATM[t].pickupamount;
    //            vpickupamount = roundVal(pickupamount, 2);

    //            var Listdailyrunstopid = stopListATM[t].dailyrunstopid;
    //            if (DailyrunStopId === Listdailyrunstopid) {
    //                activeClass = 'class="activeTr"';
    //            }

    //            bind12 += '<tr ' + activeClass + '><td class="hdndisplayData">' + stopListATM[t].stopid + '</td><td>' + viewClickbtn + '</td><td>' + stopListATM[t].stopname + '</td><td>' + vpickupamount + '</td><td title="' + stopListATM[t].servicetype + '">' + serviceType + '</td><td>' + stopListATM[t].routeno + '</td>';
    //            bind12 += '<td>' + stopListATM[t].pickuptypenew + '</td><td class="hdndisplayData">' + stopListATM[t].customer + '</td><td class="hdndisplayData">' + stopListATM[t].dailyrunstopid + '</td><td class="hdndisplayData">' + stopListATM[t].dailyrunid + '</td><td class="hdndisplayData">' + stopListATM[t].billingcustomer + '</td><td class="hdndisplayData">' + stopListATM[t].stopdesc + '</td><td class="hdndisplayData">' + stopListATM[t].arrival_date + '</td> <td class="hdndisplayData">' + stopListATM[t].arrival_time + '</td> ';
    //            bind12 += '<td class="hdndisplayData">' + stopListATM[t].departure_date + '</td> <td class="hdndisplayData">' + stopListATM[t].departure_time + '</td> <td class="hdndisplayData">' + stopListATM[t].km + '</td> <td class="hdndisplayData">' + stopListATM[t].libamount + '</td> <td class="hdndisplayData">' + stopListATM[t].vehicletypeid + '</td> <td class="hdndisplayData">' + stopListATM[t].addedit + '</td> <td class="hdndisplayData">' + stopListATM[t].rundate + '</td> <td class="hdndisplayData">' + stopListATM[t].activity1 + '</td>';
    //            bind12 += '<td class="hdndisplayData">' + stopListATM[t].drservicetypeid + '</td> <td class="hdndisplayData">' + stopListATM[t].nil_servicetypeid + '</td> <td class="hdndisplayData">' + stopListATM[t].no_servicetypeid + '</td> <td class="hdndisplayData">' + stopListATM[t].depslip_isalphanumeric + '</td> <td class="hdndisplayData">' + stopListATM[t].depslip_minimum_legth + '</td> <td class="hdndisplayData">' + stopListATM[t].depslip_maximum_legth + '</td> <td class="hdndisplayData">' + stopListATM[t].scratchcard_isalphanumeric + '</td><td class="hdndisplayData">' + stopListATM[t].scratchcard_minimum_legth + '</td> <td class="hdndisplayData">' + stopListATM[t].scratchcard_maximum_legth + '</td><td>' + stopListATM[t].entryFrom + '</td></tr> ';
    //            $("#tbodyDepSlipDetails").append(bind12);

    //        }
    //    }
    //    viewByATMClicked = false;
    //}
    //else {
    //    $("#tbodyDepSlipDetails").empty();

    //}
    var firstRowATM = $.grep(dSlipListATM, function (v) {
        return dSlipListATM[0];
    });

    if (firstRowATM.length > 0) {
        SelectFirstRowATM(firstRowATM);
    }
}

//priyanka 09012024
function BindDepositeSlipsStopbycheque(resultcheque) {
    var dSlipListATM = resultcheque.DepositeSlipListATM;

    if (dSlipListATM.length !== 0) {
        $("#tbodyCompletedFinalizeChequedetails").empty();
        for (var r = 0; r < dSlipListATM.length; r++) {
            var activeTr = "";
            var sealno = "";
            if (dSlipListATM[r].sealno.length > 0) {
                sealno = dSlipListATM[r].sealno;
            }
            else {
                sealno = "";
            }
            var bind1C = "";
            bind1C += '<tr class="' + activeTr + '"><td><a href="#" class="btnsm" title="Edit" onclick="viewDepositeSlipsUnderStopsCheque(this)"><i class="fa fa-edit"></i></a></td><td class="hdndisplayData">' + dSlipListATM[r].cdpid + '</td>';
            bind1C += '<td>' + dSlipListATM[r].requestno + ' </td><td>' + dSlipListATM[r].pickupAmt + ' </td><td>' + dSlipListATM[r].pickupQty + '</td><td>' + dSlipListATM[r].cilentcode + '</td><td>' + dSlipListATM[r].sealno + '</td></tr > ';

            $("#tbodyCompletedFinalizeChequedetails").append(bind1C);

        }
    }
}
function SelectFirstRowATM(firstRow) {
    var CustomerName = firstRow[0].customername;
    $("#hdnCustomernameATM").val(CustomerName);
    var CustomerId = firstRow[0].customerId;
    $("#hdnCustomerIdATM").val(CustomerId);
}

function bindDepositeDataAfterSubmitCheque() {
    var branchid = $('#ddlBranch option:selected').val();
    var billtocustomerid = $('#ddlBillingCustomer option:selected').val();
    var customerid = $('#ddlCustomer option:selected').val();
    var pickupdate = $('#txtDateOfPickups').val();
    var dailyrunstopid = $("#hdndailyrunstopid").val();
    var dailyrunid = $('#hdndailyrunid').val();
    var stopName = $('#txtStopName').val();
    var depslipno = $('#txtDepositeSlipNo').val();
    var scratchcardno = $('#txtScratchCardNo').val();

    var flag = "ADD";
    var CdpStop = {};
    CdpStop.branchid = branchid;
    CdpStop.billtocustomerid = billtocustomerid;
    CdpStop.customerid = customerid;
    CdpStop.pickupdate = pickupdate;
    CdpStop.dailyrunid = dailyrunid;
    CdpStop.dailyrunstopid = dailyrunstopid;
    CdpStop.stopName = stopName;
    CdpStop.depslipno = depslipno;
    CdpStop.scratchcardno = scratchcardno;
    CdpStop.flag = flag;
    CdpStop.cdpid = null;

    if ($("#hdntxtcdpidchq").val() != "" && $("#hdntxtcdpidchq").val() != null) {
       // CdpStop.cdpid = $("#hdntxtcdpidchq").val();
        CdpStop.branchid = $("#hdnbranchidChq").val();
        CdpStop.billtocustomerid = 0;
        CdpStop.customerid = 0;
        CdpStop.pickupdate = $("#hdnPickUpDateChq").val();
    }

    $.ajax({
        type: "POST",
        cache: false,
        dataType: "json",
        url: '' + cdpSiteURL + '/CDPStop/getDepositeSlipDetailsCheque',
        data: '{cdp: ' + JSON.stringify(CdpStop) + '}',
        contentType: "application/json; charset=utf-8",

        success: function (response) {

            var resultCheque = JSON.parse(response);
            bindReasonforCheque(resultCheque);
            BindDepositeSlipsStopCheque(resultCheque);
            activeAjaxConnections--;
        },
        error: function (xhr) {
            alert('error');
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
            if (xhr.status === 0) {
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

function bindReasonforCheque(resultCheque) {
    var reasonCancelPickList = resultCheque.cancelPickListCheque.cancelPickList;
    var reasonNoPickList = resultCheque.cancelPickListCheque.noPickList;

    if (reasonCancelPickList.length > 0) {
        $("#ddlReasonCheque").empty();
        var options8 = "<option value='0'>--Select--</option>";
        $("#ddlReasonCheque").append(options8);
        for (var r3 = 0; r3 < reasonCancelPickList.length; r3++) {
            var bill8 = "";
            bill8 = '<option value=' + reasonCancelPickList[r3].rejectedreasonid + '>' + reasonCancelPickList[r3].rejectedreason + '</option>';
            $("#ddlReasonCheque").append(bill8);
        }
    }
    else {
        $("#ddlReasonCheque").empty();
        var options08 = "<option value='0'>--Select--</option>";
        $("#ddlReasonCheque").append(options08);
    }

    if (reasonNoPickList.length > 0) {
        $("#ddlReasonCheque3").empty();
        var options7 = "<option value='0'>--Select--</option>";
        $("#ddlReasonCheque3").append(options7);
        for (var r2 = 0; r2 < reasonNoPickList.length; r2++) {
            var bill7 = "";
            bill7 = '<option value=' + reasonNoPickList[r2].rejectedreasonid + '>' + reasonNoPickList[r2].rejectedreason + '</option>';
            $("#ddlReasonCheque3").append(bill7);
        }
        var reason = $("#hdnreasonidCheque").val();
        $("#ddlReasonCheque3").val(reason);
    }
    else {
        $("#ddlReasonCheque3").empty();
        var options07 = "<option value='0'>--Select--</option>";
        $("#ddlReasonCheque3").append(options07);
    }
}

function BindDepositeSlipsStopCheque(resultCheque) {
    //var stopListCheque = resultCheque.stopList;
    var cStopListCheque = resultCheque.CompletedStopList;
    var dSlipListCheque = resultCheque.DepositeSlipListCheque;
    if (cStopListCheque.length !== 0) {
        $("#tbodyCompletedFinalizeCheque").empty();
        for (var s = 0; s < cStopListCheque.length; s++) {
            var atmnumbers = "";
            if (cStopListCheque[s].atmnumber.length > 22) {
                atmnumbers = cStopListCheque[s].atmnumber.substring(0, 20) + ".";
            }
            else {
                atmnumbers = cStopListCheque[s].atmnumber;
            }
            var bind2 = "";
            bind2 += '';
            bind2 += '<tr><td title="' + cStopListCheque[s].atmnumber + '">' + atmnumbers + '</td><td>' + cStopListCheque[s].arrivaltime + ' </td><td>' + cStopListCheque[s].departuretime + '</td><td>' + cStopListCheque[s].km + '</td><td class="hdndisplayData">' + cStopListCheque[s].dailyrunatmid + '</td><td class="hdndisplayData">' + cStopListCheque[s].billtocustomer + '</td><td class="hdndisplayData">' + cStopListCheque[s].closeseal + '</td><td class="hdndisplayData">' + cStopListCheque[s].auditcount + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopListCheque[s].atmid + ' </td><td class="hdndisplayData">' + cStopListCheque[s].statusid + '</td><td class="hdndisplayData">' + cStopListCheque[s].rundate + '</td><td class="hdndisplayData">' + cStopListCheque[s].dailyrunid + '</td><td class="hdndisplayData">' + cStopListCheque[s].upperlockid + '</td><td class="hdndisplayData">' + cStopListCheque[s].lowerlockid + '</td><td class="hdndisplayData">' + cStopListCheque[s].statusname + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopListCheque[s].atmofficer1name + ' </td><td class="hdndisplayData">' + cStopListCheque[s].rsp1 + '</td><td class="hdndisplayData">' + cStopListCheque[s].rsp2 + '</td><td class="hdndisplayData">' + cStopListCheque[s].comodity + '</td><td class="hdndisplayData">' + cStopListCheque[s].parcelvalue + '</td><td class="hdndisplayData">' + cStopListCheque[s].comodityid + '</td><td class="hdndisplayData">' + cStopListCheque[s].servicetype + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopListCheque[s].servicetypeid + ' </td><td class="hdndisplayData">' + cStopListCheque[s].quantity + '</td><td class="hdndisplayData">' + cStopListCheque[s].servicegroupid + '</td><td class="hdndisplayData">' + cStopListCheque[s].iscounted + '</td><td class="hdndisplayData">' + cStopListCheque[s].stoptypeid + '</td><td class="hdndisplayData">' + cStopListCheque[s].swapamount + '</td><td class="hdndisplayData">' + cStopListCheque[s].repleamount + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopListCheque[s].atmamount + ' </td><td class="hdndisplayData">' + cStopListCheque[s].operators + '</td><td class="hdndisplayData">' + cStopListCheque[s].atmofficer1id + '</td><td class="hdndisplayData">' + cStopListCheque[s].vehicleid + '</td><td class="hdndisplayData">' + cStopListCheque[s].isamtrequired + '</td><td class="hdndisplayData">' + cStopListCheque[s].isotccloserequired + '</td><td class="hdndisplayData">' + cStopListCheque[s].atmofficer2id + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopListCheque[s].atmsite + ' </td><td class="hdndisplayData">' + cStopListCheque[s].atmstatusid + '</td><td class="hdndisplayData">' + cStopListCheque[s].shipmenttypeid + '</td><td class="hdndisplayData">' + cStopListCheque[s].runtypeid + '</td><td class="hdndisplayData">' + cStopListCheque[s].flmcallid + '</td><td class="hdndisplayData">' + cStopListCheque[s].DBCheque + '</td><td class="hdndisplayData">' + cStopListCheque[s].StopAtm + '</td><td class="hdndisplayData">' + cStopListCheque[s].vehicletypeid + '</td></tr> ';
            $("#tbodyCompletedFinalizeCheque").append(bind2);
        }
    }
    else {
        $("#tbodyCompletedFinalizeCheque").empty();
        var options02 = '<tr> <td colspan="5" valign="bottom" style="text - align: center">No Record Found</td></tr>';
        $("#tbodyCompletedFinalizeCheque").append(options02);
    }

    //if (stopListCheque.length !== 0) {
    //    if (viewByChequeClicked == false) {
    //        $("#tbodyDepSlipDetails").empty();
    //        var DailyrunStopId = $("#hdntxtDailyrunStopId").val();
    //        for (var t = 0; t < stopListCheque.length; t++) {
    //            var bind12 = "";
    //            var clickViewData = "";

    //            var serviceType = stopListCheque[t].servicetype;

    //            if (serviceType === "ATM Cash Withdrawal") {
    //                clickViewData = "ViewbyATM(this)";
    //            }
    //            else if (serviceType === "Cheque Pickup") {
    //                clickViewData = "ViewbyChequePickup(this)";
    //            }
    //            else {
    //                clickViewData = "ViewbyCIT(this)";
    //            }
    //            var viewClickbtn = "";
    //            var activeClass = "";

    //            var addedit = stopListCheque[t].addedit;
    //            if (addedit === "Add") {
    //                viewClickbtn = '<a href="#" class="btnsm" title="Add" onclick="' + clickViewData + '"><i class="fa fa-plus"></i></a>';
    //            }
    //            else {
    //                viewClickbtn = '<a href="#" class="btnsm" title="Edit" onclick="' + clickViewData + '"><i class="fa fa-eye"></i></a>';
    //                activeClass = 'class="activeTrView"';
    //            }

    //            var pickupamount = "";
    //            var vpickupamount = "";
    //            pickupamount = stopListCheque[t].pickupamount;
    //            vpickupamount = roundVal(pickupamount, 2);

    //            var Listdailyrunstopid = stopListCheque[t].dailyrunstopid;
    //            if (DailyrunStopId === Listdailyrunstopid) {
    //                activeClass = 'class="activeTr"';
    //            }

    //            bind12 += '<tr ' + activeClass + '><td class="hdndisplayData">' + stopListCheque[t].stopid + '</td><td>' + viewClickbtn + '</td><td>' + stopListCheque[t].stopname + '</td><td>' + vpickupamount + '</td><td title="' + stopListCheque[t].servicetype + '">' + serviceType + '</td><td>' + stopListCheque[t].routeno + '</td>';
    //            bind12 += '<td>' + stopListCheque[t].pickuptypenew + '</td><td class="hdndisplayData">' + stopListCheque[t].customer + '</td><td class="hdndisplayData">' + stopListCheque[t].dailyrunstopid + '</td><td class="hdndisplayData">' + stopListCheque[t].dailyrunid + '</td><td class="hdndisplayData">' + stopListCheque[t].billingcustomer + '</td><td class="hdndisplayData">' + stopListCheque[t].stopdesc + '</td><td class="hdndisplayData">' + stopListCheque[t].arrival_date + '</td> <td class="hdndisplayData">' + stopListCheque[t].arrival_time + '</td> ';
    //            bind12 += '<td class="hdndisplayData">' + stopListCheque[t].departure_date + '</td> <td class="hdndisplayData">' + stopListCheque[t].departure_time + '</td> <td class="hdndisplayData">' + stopListCheque[t].km + '</td> <td class="hdndisplayData">' + stopListCheque[t].libamount + '</td> <td class="hdndisplayData">' + stopListCheque[t].vehicletypeid + '</td> <td class="hdndisplayData">' + stopListCheque[t].addedit + '</td> <td class="hdndisplayData">' + stopListCheque[t].rundate + '</td> <td class="hdndisplayData">' + stopListCheque[t].activity1 + '</td>';
    //            bind12 += '<td class="hdndisplayData">' + stopListCheque[t].drservicetypeid + '</td> <td class="hdndisplayData">' + stopListCheque[t].nil_servicetypeid + '</td> <td class="hdndisplayData">' + stopListCheque[t].no_servicetypeid + '</td> <td class="hdndisplayData">' + stopListCheque[t].depslip_isalphanumeric + '</td> <td class="hdndisplayData">' + stopListCheque[t].depslip_minimum_legth + '</td> <td class="hdndisplayData">' + stopListCheque[t].depslip_maximum_legth + '</td> <td class="hdndisplayData">' + stopListCheque[t].scratchcard_isalphanumeric + '</td><td class="hdndisplayData">' + stopListCheque[t].scratchcard_minimum_legth + '</td> <td class="hdndisplayData">' + stopListCheque[t].scratchcard_maximum_legth + '</td><td>' + stopListCheque[t].entryFrom + '</td></tr> ';
    //            $("#tbodyDepSlipDetails").append(bind12);

    //        }
    //    }
    //    viewByChequeClicked = false;
    //}
    //else {
    //    $("#tbodyDepSlipDetails").empty();

    //}
    var firstRowCheque = $.grep(dSlipListCheque, function (v) {
        return dSlipListCheque[0];
    });

    if (firstRowCheque.length > 0) {
        SelectFirstRowCheque(firstRowCheque);
    }
}

function SelectFirstRowCheque(firstRow) {
    var RequestNo = firstRow[0].RequestNo;
    var PickupAmount = firstRow[0].PickupAmount;
    var PickupRound = roundVal(PickupAmount, 2)
    var quantitycheque = firstRow[0].quantitycheque;
    var ChequeCustName = firstRow[0].ChequeCustName;
    var ChequeAddress = firstRow[0].ChequeAddress;
    var chequeseal = firstRow[0].sealno;
    var CdpId = firstRow[0].CdpId;

    $("#txtReqNo").val(RequestNo);
    $("#txtChequeTotAmt").val(PickupRound);
    $("#txtQuantity").val(quantitycheque);
    $("#txtCustomerName").val(ChequeCustName);
    $("#txtaddress").val(ChequeAddress);
    $("#hdntxtcdpidchq").val(CdpId);
    $("#txtchequesealno").val(chequeseal);
}


//---8-4-2022 modified
function BindDepositeSlipsStop(result) {
    var dSlipList = result.DepositeSlipList;
    var cStopList = result.CompletedStopList;
    //var stopList = result.stopList;
    if (dSlipList.length !== 0) {
        $("#tbodyDepositeSlipsUnderStop").empty();
        //$(current).closest("tr").addClass("activeTr");
        for (var r = 0; r < dSlipList.length; r++) {
            var activeTr = "activeTr";
            var RowNumber = dSlipList[r].RowNumber;
            if (RowNumber === "1") {
                activeTr = "activeTr";
            }
            else {
                activeTr = "";
            }
            var NOTE_AMT_TOTAL = "";
            var vNOTE_AMT_TOTAL = "";
            NOTE_AMT_TOTAL = dSlipList[r].NOTE_AMT_TOTAL;
            vNOTE_AMT_TOTAL = roundVal(NOTE_AMT_TOTAL, 2);
            var FINAL_AMT_TOTAL = "";
            var vFINAL_AMT_TOTAL = "";
            FINAL_AMT_TOTAL = dSlipList[r].FINAL_AMT_TOTAL;
            vFINAL_AMT_TOTAL = roundVal(FINAL_AMT_TOTAL, 2);
            var bind1 = "";
            //bind1 += '<tr class="' + activeTr + '"><td><a href="#" class="icoBtn" title="Edit" onclick="viewDepositeSlipsUnderStops(this)"><span class="badge badge_danger"><i class="fa fa-edit"></i></span></a></td><td class="hdndisplayData">' + dSlipList[r].RowNumber + '</td>';
            bind1 += '<tr class="' + activeTr + '"><td><a href="#" class="btnsm" title="Edit" onclick="viewDepositeSlipsUnderStops(this)"><i class="fa fa-edit"></i></a></td><td class="hdndisplayData">' + dSlipList[r].RowNumber + '</td>';
            bind1 += '<td>' + dSlipList[r].depslipno + ' </td><td>' + dSlipList[r].scratchcardno + '</td><td>' + dSlipList[r].sealno + '</td><td class="hdndisplayData">' + dSlipList[r].DetailPickupAmount + '</td><td class="hdndisplayData">' + dSlipList[r].cdpid + '</td><td class="hdndisplayData">' + dSlipList[r].dailyrunstopid + '</td><td class="hdndisplayData">' + dSlipList[r].stopid + '</td><td class="hdndisplayData">' + dSlipList[r].cdpsealid + '</td><td class="hdndisplayData">' + dSlipList[r].Reason + '</td><td class="hdndisplayData">' + dSlipList[r].header_sealno + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_2000 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_2000 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_2000 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_2000 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_2000 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_500 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_500 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_500 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_500 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_500 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_200 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_200 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_200 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_200 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_200 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_100 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_100 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_100 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_100 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_100 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_OLD_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_OLD_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_OLD_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_OLD_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_OLD_50 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_NEW_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_NEW_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_NEW_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_NEW_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_NEW_50 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_20 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_20 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_20 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_20 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_20 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_10 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_10 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_10 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_10 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_10 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_5 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_5 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_5 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_5 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_5 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_2 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_2 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_2 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_2 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_2 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].NOTE_DS_PCS_1 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DS_AMT_1 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_PCS_1 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_PHY_AMT_1 + '</td> <td class="hdndisplayData">' + dSlipList[r].NOTE_DIFF_PCS_1 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].COIN_DS_PCS_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DS_AMT_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_PCS_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_AMT_50 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DIFF_PCS_50 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].COIN_DS_PCS_20 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DS_AMT_20 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_PCS_20 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_AMT_20 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DIFF_PCS_20 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].COIN_DS_PCS_10 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DS_AMT_10 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_PCS_10 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_AMT_10 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DIFF_PCS_10 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].COIN_DS_PCS_5 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DS_AMT_5 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_PCS_5 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_AMT_5 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DIFF_PCS_5 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].COIN_DS_PCS_2 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DS_AMT_2 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_PCS_2 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_AMT_2 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DIFF_PCS_2 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].COIN_DS_PCS_1 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DS_AMT_1 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_PCS_1 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_AMT_1 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DIFF_PCS_1 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].COIN_DS_PCS_001 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DS_AMT_001 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_PCS_001 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_PHY_AMT_001 + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_DIFF_PCS_001 + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].reasonid + '</td> <td class="hdndisplayData">' + dSlipList[r].remarks + '</td> <td class="hdndisplayData">' + dSlipList[r].challannumber + '</td> <td class="hdndisplayData">' + dSlipList[r].uniquecode + '</td> <td class="hdndisplayData">' + dSlipList[r].requestno + '</td> <td class="hdndisplayData">' + dSlipList[r].quantitycheque + '</td> <td class="hdndisplayData">' + dSlipList[r].chequeaddress + '</td>';
            bind1 += ' <td class="hdndisplayData">' + dSlipList[r].chequecustname + '</td><td class="hdndisplayData">' + dSlipList[r].StopClientCodeId + '</td> <td class="hdndisplayData">' + dSlipList[r].IsSaveButtonVisible + '</td> <td class="hdndisplayData">' + dSlipList[r].IsDfsVisible + '</td> <td class="hdndisplayData">' + dSlipList[r].posno + '</td> <td class="hdndisplayData">' + dSlipList[r].casherno + '</td> <td class="hdndisplayData">' + dSlipList[r].shiftno + '</td>';
            bind1 += ' <td class="hdndisplayData">' + dSlipList[r].activity + '</td><td class="hdndisplayData">' + dSlipList[r].NOTE_AMT_TOTAL + '</td> <td class="hdndisplayData">' + dSlipList[r].COIN_AMT_TOTAL + '</td> <td>' + vFINAL_AMT_TOTAL + '</td> <td class="hdndisplayData">' + dSlipList[r].ByDenoAmt + '</td><td>' + dSlipList[r].entryFrom + '</td>';
            bind1 += '<td class="hdndisplayData">' + dSlipList[r].ExtratColumn1_displayText + '</td>' +
                '<td class="hdndisplayData">' + dSlipList[r].ExtratColumn1_minlength + '</td>' +
                '<td class="hdndisplayData">' + dSlipList[r].ExtratColumn1_maxlength + '</td>' +
                '<td class="hdndisplayData">' + dSlipList[r].ExtratColumn1_isalphanumeric + '</td>' +
                '<td class="hdndisplayData">' + dSlipList[r].isExtraField1mandatory + '</td></tr>';
            $("#tbodyDepositeSlipsUnderStop").append(bind1);
        }
    }
    else {
        $("#tbodyDepositeSlipsUnderStop").empty();
        var options01 = '<tr> <td colspan="4" valign="bottom" style="text - align: center">No Record Found</td></tr>';
        $("#tbodyDepositeSlipsUnderStop").append(options01);
    }

    if (cStopList.length !== 0) {
        $("#tbodyCompletedStopRoute").empty();
        for (var s = 0; s < cStopList.length; s++) {
            var atmnumbers = "";
            if (cStopList[s].atmnumber.length > 22) {
                atmnumbers = cStopList[s].atmnumber.substring(0, 20) + ".";
            }
            else {
                atmnumbers = cStopList[s].atmnumber;
            }
            var bind2 = "";
            bind2 += '';
            bind2 += '<tr><td title="' + cStopList[s].atmnumber + '">' + atmnumbers + '</td><td>' + cStopList[s].arrivaltime + ' </td><td>' + cStopList[s].departuretime + '</td><td>' + cStopList[s].km + '</td><td class="hdndisplayData">' + cStopList[s].dailyrunatmid + '</td><td class="hdndisplayData">' + cStopList[s].billtocustomer + '</td><td class="hdndisplayData">' + cStopList[s].closeseal + '</td><td class="hdndisplayData">' + cStopList[s].auditcount + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopList[s].atmid + ' </td><td class="hdndisplayData">' + cStopList[s].statusid + '</td><td class="hdndisplayData">' + cStopList[s].rundate + '</td><td class="hdndisplayData">' + cStopList[s].dailyrunid + '</td><td class="hdndisplayData">' + cStopList[s].upperlockid + '</td><td class="hdndisplayData">' + cStopList[s].lowerlockid + '</td><td class="hdndisplayData">' + cStopList[s].statusname + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopList[s].atmofficer1name + ' </td><td class="hdndisplayData">' + cStopList[s].rsp1 + '</td><td class="hdndisplayData">' + cStopList[s].rsp2 + '</td><td class="hdndisplayData">' + cStopList[s].comodity + '</td><td class="hdndisplayData">' + cStopList[s].parcelvalue + '</td><td class="hdndisplayData">' + cStopList[s].comodityid + '</td><td class="hdndisplayData">' + cStopList[s].servicetype + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopList[s].servicetypeid + ' </td><td class="hdndisplayData">' + cStopList[s].quantity + '</td><td class="hdndisplayData">' + cStopList[s].servicegroupid + '</td><td class="hdndisplayData">' + cStopList[s].iscounted + '</td><td class="hdndisplayData">' + cStopList[s].stoptypeid + '</td><td class="hdndisplayData">' + cStopList[s].swapamount + '</td><td class="hdndisplayData">' + cStopList[s].repleamount + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopList[s].atmamount + ' </td><td class="hdndisplayData">' + cStopList[s].operators + '</td><td class="hdndisplayData">' + cStopList[s].atmofficer1id + '</td><td class="hdndisplayData">' + cStopList[s].vehicleid + '</td><td class="hdndisplayData">' + cStopList[s].isamtrequired + '</td><td class="hdndisplayData">' + cStopList[s].isotccloserequired + '</td><td class="hdndisplayData">' + cStopList[s].atmofficer2id + '</td>';
            bind2 += '<td class="hdndisplayData">' + cStopList[s].atmsite + ' </td><td class="hdndisplayData">' + cStopList[s].atmstatusid + '</td><td class="hdndisplayData">' + cStopList[s].shipmenttypeid + '</td><td class="hdndisplayData">' + cStopList[s].runtypeid + '</td><td class="hdndisplayData">' + cStopList[s].flmcallid + '</td><td class="hdndisplayData">' + cStopList[s].DBCheque + '</td><td class="hdndisplayData">' + cStopList[s].StopAtm + '</td><td class="hdndisplayData">' + cStopList[s].vehicletypeid + '</td></tr> ';
            $("#tbodyCompletedStopRoute").append(bind2);
        }
    }
    else {
        $("#tbodyCompletedStopRoute").empty();
        var options02 = '<tr> <td colspan="5" valign="bottom" style="text - align: center">No Record Found</td></tr>';
        $("#tbodyCompletedStopRoute").append(options02);
    }

    //---commented on 8-4-2022
    // viewBycitClicked - SanthoshV 04-05-2023

    //if (stopList.length !== 0) {
    //    if (viewBycitClicked == false) {
    //        //$("#tbodyDepSlipDetails").empty();
    //        var DailyrunStopId = $("#hdntxtDailyrunStopId").val();
    //        for (var t = 0; t < stopList.length; t++) {
    //            var bind12 = "";
    //            var clickViewData = "";
    //            var activity = stopList[t].activity;
    //            if (activity === "CIT") {
    //                clickViewData = "ViewbyCIT(this)";
    //            }
    //            else if (activity === "ATM") {
    //                clickViewData = "ViewbyATM(this)";
    //            }
    //            var viewClickbtn = "";
    //            var activeClass = "";
    //            var addedit = stopList[t].addedit;
    //            if (addedit === "Add") {
    //                viewClickbtn = '<a href="#" class="btnsm" title="Add" onclick="' + clickViewData + '"><i class="fa fa-plus"></i></a>';
    //            }
    //            else {
    //                viewClickbtn = '<a href="#" class="btnsm" title="Edit" onclick="' + clickViewData + '"><i class="fa fa-eye"></i></a>';
    //                activeClass = 'class="activeTrView"';
    //            }
    //            var serviceType = "";
    //            if (stopList[t].servicetype.length > 10) {
    //                serviceType = stopList[t].servicetype.substring(0, 40) ;
    //            }
    //            else {
    //                serviceType = stopList[t].servicetype;
    //            }
    //            var pickupamount = "";
    //            var vpickupamount = "";
    //            pickupamount = stopList[t].pickupamount;
    //            vpickupamount = roundVal(pickupamount, 2);

    //            var Listdailyrunstopid = stopList[t].dailyrunstopid;
    //            if (DailyrunStopId === Listdailyrunstopid) {
    //                activeClass = 'class="activeTr"';
    //            }

    //            bind12 += '<tr ' + activeClass + '><td class="hdndisplayData">' + stopList[t].stopid + '</td><td>' + viewClickbtn + '</td><td>' + stopList[t].stopname + '</td><td>' + vpickupamount + '</td><td title="' + stopList[t].servicetype + '">' + serviceType + '</td><td>' + stopList[t].routeno + '</td>';
    //            bind12 += '<td>' + stopList[t].pickuptypenew + '</td><td class="hdndisplayData">' + stopList[t].customer + '</td><td class="hdndisplayData">' + stopList[t].dailyrunstopid + '</td><td class="hdndisplayData">' + stopList[t].dailyrunid + '</td><td class="hdndisplayData">' + stopList[t].billingcustomer + '</td><td class="hdndisplayData">' + stopList[t].stopdesc + '</td><td class="hdndisplayData">' + stopList[t].arrival_date + '</td> <td class="hdndisplayData">' + stopList[t].arrival_time + '</td> ';
    //            bind12 += '<td class="hdndisplayData">' + stopList[t].departure_date + '</td> <td class="hdndisplayData">' + stopList[t].departure_time + '</td> <td class="hdndisplayData">' + stopList[t].km + '</td> <td class="hdndisplayData">' + stopList[t].libamount + '</td> <td class="hdndisplayData">' + stopList[t].vehicletypeid + '</td> <td class="hdndisplayData">' + stopList[t].addedit + '</td> <td class="hdndisplayData">' + stopList[t].rundate + '</td> <td class="hdndisplayData">' + stopList[t].activity1 + '</td>';
    //            bind12 += '<td class="hdndisplayData">' + stopList[t].drservicetypeid + '</td> <td class="hdndisplayData">' + stopList[t].nil_servicetypeid + '</td> <td class="hdndisplayData">' + stopList[t].no_servicetypeid + '</td> <td class="hdndisplayData">' + stopList[t].depslip_isalphanumeric + '</td> <td class="hdndisplayData">' + stopList[t].depslip_minimum_legth + '</td> <td class="hdndisplayData">' + stopList[t].depslip_maximum_legth + '</td> <td class="hdndisplayData">' + stopList[t].scratchcard_isalphanumeric + '</td><td class="hdndisplayData">' + stopList[t].scratchcard_minimum_legth + '</td> <td class="hdndisplayData">' + stopList[t].scratchcard_maximum_legth + '</td><td>' + stopList[t].entryFrom + '</td></tr> ';
    //            $("#tbodyDepSlipDetails").append(bind12);

    //        }
    //    }
    //    viewBycitClicked = false;
    //}
    //else {
    //    $("#tbodyDepSlipDetails").empty();
    //    //var emptyRoute = '<tr> <td colspan="6" valign="bottom" style="text-align: center">No Record Found</td></tr>';
    //    //$("#tbodyDepSlipDetails").append(emptyRoute);
    //}

    var firstRow = $.grep(dSlipList, function (v) {
        return dSlipList[0].RowNumber === "1";
    });

    if (firstRow.length > 0) {
        SelectFirstRow(firstRow);
    }

}
function SelectFirstRow(firstRow) {
    var RowNumber = firstRow[0].RowNumber;
    var depslipno = firstRow[0].depslipno;
    var scratchcardno = firstRow[0].scratchcardno;
    var sealno = firstRow[0].sealno;
    //added by priyanka 01022024
    var shiftno = firstRow[0].shiftno;
    var cashierno = firstRow[0].casherno;
    var posno = firstRow[0].posno;
    var vDetailPickupAmount = "";
    var DetailPickupAmount = "";
    vDetailPickupAmount = firstRow[0].DetailPickupAmount;
    DetailPickupAmount = roundVal(vDetailPickupAmount, 2);


    var cdpid = firstRow[0].cdpid;
    var dailyrunstopid = firstRow[0].dailyrunstopid;
    var stopid = firstRow[0].stopid;
    var cdpsealid = firstRow[0].cdpsealid;
    var Reason = firstRow[0].Reason;
    var header_sealno = firstRow[0].header_sealno;
    //------
    var NOTE_DS_PCS_2000 = firstRow[0].NOTE_DS_PCS_2000;
    var NOTE_DS_AMT_2000 = firstRow[0].NOTE_DS_AMT_2000;
    var NOTE_PHY_PCS_2000 = firstRow[0].NOTE_PHY_PCS_2000;
    var NOTE_PHY_AMT_2000 = firstRow[0].NOTE_PHY_AMT_2000;
    var NOTE_DIFF_PCS_2000 = firstRow[0].NOTE_DIFF_PCS_2000;
    //------
    var NOTE_DS_PCS_500 = firstRow[0].NOTE_DS_PCS_500;
    var NOTE_DS_AMT_500 = firstRow[0].NOTE_DS_AMT_500;
    var NOTE_PHY_PCS_500 = firstRow[0].NOTE_PHY_PCS_500;
    var NOTE_PHY_AMT_500 = firstRow[0].NOTE_PHY_AMT_500;
    var NOTE_DIFF_PCS_500 = firstRow[0].NOTE_DIFF_PCS_500;
    //------
    var NOTE_DS_PCS_200 = firstRow[0].NOTE_DS_PCS_200;
    var NOTE_DS_AMT_200 = firstRow[0].NOTE_DS_AMT_200;
    var NOTE_PHY_PCS_200 = firstRow[0].NOTE_PHY_PCS_200;
    var NOTE_PHY_AMT_200 = firstRow[0].NOTE_PHY_AMT_200;
    var NOTE_DIFF_PCS_200 = firstRow[0].NOTE_DIFF_PCS_200;
    //------
    var NOTE_DS_PCS_100 = firstRow[0].NOTE_DS_PCS_100;
    var NOTE_DS_AMT_100 = firstRow[0].NOTE_DS_AMT_100;
    var NOTE_PHY_PCS_100 = firstRow[0].NOTE_PHY_PCS_100;
    var NOTE_PHY_AMT_100 = firstRow[0].NOTE_PHY_AMT_100;
    var NOTE_DIFF_PCS_100 = firstRow[0].NOTE_DIFF_PCS_100;
    //------
    var NOTE_DS_PCS_OLD_50 = firstRow[0].NOTE_DS_PCS_OLD_50;
    var NOTE_DS_AMT_OLD_50 = firstRow[0].NOTE_DS_AMT_OLD_50;
    var NOTE_PHY_PCS_OLD_50 = firstRow[0].NOTE_PHY_PCS_OLD_50;
    var NOTE_PHY_AMT_OLD_50 = firstRow[0].NOTE_PHY_AMT_OLD_50;
    var NOTE_DIFF_PCS_OLD_50 = firstRow[0].NOTE_DIFF_PCS_OLD_50;
    //------
    var NOTE_DS_PCS_NEW_50 = firstRow[0].NOTE_DS_PCS_NEW_50;
    var NOTE_DS_AMT_NEW_50 = firstRow[0].NOTE_DS_AMT_NEW_50;
    var NOTE_PHY_PCS_NEW_50 = firstRow[0].NOTE_PHY_PCS_NEW_50;
    var NOTE_PHY_AMT_NEW_50 = firstRow[0].NOTE_PHY_AMT_NEW_50;
    var NOTE_DIFF_PCS_NEW_50 = firstRow[0].NOTE_DIFF_PCS_NEW_50;
    //------
    var NOTE_DS_PCS_20 = firstRow[0].NOTE_DS_PCS_20;
    var NOTE_DS_AMT_20 = firstRow[0].NOTE_DS_AMT_20;
    var NOTE_PHY_PCS_20 = firstRow[0].NOTE_PHY_PCS_20;
    var NOTE_PHY_AMT_20 = firstRow[0].NOTE_PHY_AMT_20;
    var NOTE_DIFF_PCS_20 = firstRow[0].NOTE_DIFF_PCS_20;
    //------
    var NOTE_DS_PCS_10 = firstRow[0].NOTE_DS_PCS_10;
    var NOTE_DS_AMT_10 = firstRow[0].NOTE_DS_AMT_10;
    var NOTE_PHY_PCS_10 = firstRow[0].NOTE_PHY_PCS_10;
    var NOTE_PHY_AMT_10 = firstRow[0].NOTE_PHY_AMT_10;
    var NOTE_DIFF_PCS_10 = firstRow[0].NOTE_DIFF_PCS_10;
    //------
    var NOTE_DS_PCS_5 = firstRow[0].NOTE_DS_PCS_5;
    var NOTE_DS_AMT_5 = firstRow[0].NOTE_DS_AMT_5;
    var NOTE_PHY_PCS_5 = firstRow[0].NOTE_PHY_PCS_5;
    var NOTE_PHY_AMT_5 = firstRow[0].NOTE_PHY_AMT_5;
    var NOTE_DIFF_PCS_5 = firstRow[0].NOTE_DIFF_PCS_5;
    //------
    var NOTE_DS_PCS_2 = firstRow[0].NOTE_DS_PCS_2;
    var NOTE_DS_AMT_2 = firstRow[0].NOTE_DS_AMT_2;
    var NOTE_PHY_PCS_2 = firstRow[0].NOTE_PHY_PCS_2;
    var NOTE_PHY_AMT_2 = firstRow[0].NOTE_PHY_AMT_2;
    var NOTE_DIFF_PCS_2 = firstRow[0].NOTE_DIFF_PCS_2;
    //------
    var NOTE_DS_PCS_1 = firstRow[0].NOTE_DS_PCS_1;
    var NOTE_DS_AMT_1 = firstRow[0].NOTE_DS_AMT_1;
    var NOTE_PHY_PCS_1 = firstRow[0].NOTE_PHY_PCS_1;
    var NOTE_PHY_AMT_1 = firstRow[0].NOTE_PHY_AMT_1;
    var NOTE_DIFF_PCS_1 = firstRow[0].NOTE_DIFF_PCS_1;
    //------
    var COIN_DS_PCS_50 = firstRow[0].COIN_DS_PCS_50;
    var COIN_DS_AMT_50 = firstRow[0].COIN_DS_AMT_50;
    var COIN_PHY_PCS_50 = firstRow[0].COIN_PHY_PCS_50;
    var COIN_PHY_AMT_50 = firstRow[0].COIN_PHY_AMT_50;
    var COIN_DIFF_PCS_50 = firstRow[0].COIN_DIFF_PCS_50;
    //------
    var COIN_DS_PCS_20 = firstRow[0].COIN_DS_PCS_20;
    var COIN_DS_AMT_20 = firstRow[0].COIN_DS_AMT_20;
    var COIN_PHY_PCS_20 = firstRow[0].COIN_PHY_PCS_20;
    var COIN_PHY_AMT_20 = firstRow[0].COIN_PHY_AMT_20;
    var COIN_DIFF_PCS_20 = firstRow[0].COIN_DIFF_PCS_20;
    //------
    var COIN_DS_PCS_10 = firstRow[0].COIN_DS_PCS_10;
    var COIN_DS_AMT_10 = firstRow[0].COIN_DS_AMT_10;
    var COIN_PHY_PCS_10 = firstRow[0].COIN_PHY_PCS_10;
    var COIN_PHY_AMT_10 = firstRow[0].COIN_PHY_AMT_10;
    var COIN_DIFF_PCS_10 = firstRow[0].COIN_DIFF_PCS_10;
    //------
    var COIN_DS_PCS_5 = firstRow[0].COIN_DS_PCS_5;
    var COIN_DS_AMT_5 = firstRow[0].COIN_DS_AMT_5;
    var COIN_PHY_PCS_5 = firstRow[0].COIN_PHY_PCS_5;
    var COIN_PHY_AMT_5 = firstRow[0].COIN_PHY_AMT_5;
    var COIN_DIFF_PCS_5 = firstRow[0].COIN_DIFF_PCS_5;
    //------
    var COIN_DS_PCS_2 = firstRow[0].COIN_DS_PCS_2;
    var COIN_DS_AMT_2 = firstRow[0].COIN_DS_AMT_2;
    var COIN_PHY_PCS_2 = firstRow[0].COIN_PHY_PCS_2;
    var COIN_PHY_AMT_2 = firstRow[0].COIN_PHY_AMT_2;
    var COIN_DIFF_PCS_2 = firstRow[0].COIN_DIFF_PCS_2;
    //------
    var COIN_DS_PCS_1 = firstRow[0].COIN_DS_PCS_1;
    var COIN_DS_AMT_1 = firstRow[0].COIN_DS_AMT_1;
    var COIN_PHY_PCS_1 = firstRow[0].COIN_PHY_PCS_1;
    var COIN_PHY_AMT_1 = firstRow[0].COIN_PHY_AMT_1;
    var COIN_DIFF_PCS_1 = firstRow[0].COIN_DIFF_PCS_1;
    //------
    var COIN_DS_PCS_001 = firstRow[0].COIN_DS_PCS_001;
    var COIN_DS_AMT_001 = firstRow[0].COIN_DS_AMT_001;
    var COIN_PHY_PCS_001 = firstRow[0].COIN_PHY_PCS_001;
    var COIN_PHY_AMT_001 = firstRow[0].COIN_PHY_AMT_001;
    var COIN_DIFF_PCS_001 = firstRow[0].COIN_DIFF_PCS_001;
    //------
    var reasonid = firstRow[0].reasonid;
    var remarks = firstRow[0].remarks;
    var challannumber = firstRow[0].challannumber;
    var uniquecode = firstRow[0].uniquecode;
    var requestno = firstRow[0].requestno;
    var quantitycheque = firstRow[0].quantitycheque;
    var chequeaddress = firstRow[0].chequeaddress;
    var chequecustname = firstRow[0].chequecustname;
    var StopClientCodeId = firstRow[0].StopClientCodeId;
    var IsSaveButtonVisible = firstRow[0].IsSaveButtonVisible;
    var IsDfsVisible = firstRow[0].IsDfsVisible;
    var posno = firstRow[0].posno;
    var casherno = firstRow[0].casherno;
    var shiftno = firstRow[0].shiftno;
    var activity = firstRow[0].activity;
    var NOTE_AMT_TOTAL = firstRow[0].NOTE_AMT_TOTAL;
    var COIN_AMT_TOTAL = firstRow[0].COIN_AMT_TOTAL;
    // alert(COIN_AMT_TOTAL);
    var FINAL_AMT_TOTAL = firstRow[0].FINAL_AMT_TOTAL;
    var ByDenoAmt = firstRow[0].ByDenoAmt;
    var ExtraField1_displayText = firstRow[0].ExtratColumn1_displayText;
    var ExtraField1_minlength = firstRow[0].ExtratColumn1_minlength;
    var ExtraField1_maxlength = firstRow[0].ExtratColumn1_maxlength;
    var ExtraField1_isAlphaNumeric = firstRow[0].ExtratColumn1_isalphanumeric;
    var isExtraField1mandatory = firstRow[0].isExtraField1mandatory;
    if (isExtraField1mandatory === "1") {
        $("#lblExtraField1").html(ExtraField1_displayText + ' <span class="required" style="color:red;">*</span>');
        document.getElementById("txtChallanNo1").setAttribute("placeholder", ExtraField1_displayText);

        $("#txtChallanNo1")
            .attr("minlength", ExtraField1_minlength)
            .attr("maxlength", ExtraField1_maxlength)
            .attr("required", "required");

        $("#txtChallanNo1").off("keypress").on("keypress", function (e) {
            var ch = String.fromCharCode(e.which);

            if (ExtraField1_isAlphaNumeric === "1") {
                return /^[a-zA-Z0-9]$/.test(ch);
            }
            else {
                return /^[0-9]$/.test(ch);
            }
        });
    }
    else {
        $("#lblExtraField1").html(ExtraField1_displayText);
        document.getElementById("txtChallanNo1").setAttribute("placeholder", ExtraField1_displayText);

        $("#txtChallanNo1")
            .removeAttr("required")
            .removeAttr("minlength")
            .removeAttr("maxlength")
            .off("keypress");
    }
    if (ByDenoAmt === "Amt") {
        $('#chkAmt').prop('checked', true);
        $("#divDenomNamt").removeClass("disabledBtn");
        $("#divDenomNamt").addClass("disabledBtn");
        $("#btnDenominationSlip").removeClass("disabledBtn");
        $("#btnDenominationSlip").addClass("disabledBtn");
        $("#TotalAmt1").removeClass("hdndisplayData");
        $("#txtTotalAmt1").removeAttr("disabled");

    }
    else {
        $('#chkDenom').prop('checked', true);
        $("#divDenomNamt").removeClass("disabledBtn");
        $("#divDenomNamt").addClass("disabledBtn");
        $("#btnDenominationSlip").removeClass("disabledBtn");
        $("#txtTotalAmt1").removeAttr("disabled");
        // $("#txtSealNo1").removeAttr("disabled");
        $("#txtTotalAmt1").attr("disabled", "disabled");

        $("#TotalAmt1").removeClass("hdndisplayData");
        $("#TotalAmt1").addClass("hdndisplayData");
    }

    var NOTE_AMT_TOTAL1 = roundVal(NOTE_AMT_TOTAL, 2);
    var COIN_AMT_TOTAL1 = roundVal(COIN_AMT_TOTAL, 2);
    var FINAL_AMT_TOTAL1 = roundVal(FINAL_AMT_TOTAL, 2);


    $("#tfootPickupTotalAmount").text(NOTE_AMT_TOTAL1);
    $("#tfootPickupTotalCoinAmount").text(COIN_AMT_TOTAL1);

    $("#txtTotalNotesAmt").text(NOTE_AMT_TOTAL1);
    $("#txtTotalCoinAmt").text(COIN_AMT_TOTAL1);

    $("#txtNoteCoinSum").text(FINAL_AMT_TOTAL1);

    $("#txtDepSlip1").val(depslipno);
    $("#txtDepSlip2").val(depslipno);
    $("#hdnactivity").text(activity);
    $("#txtScratchCard1").val(scratchcardno);
    $("#txtScratchCard2").val(scratchcardno);
    $("#txtSealNo1").val(sealno);
    $("#txtSealNo2").val(sealno);
    $("#txtChallanNo1").val(challannumber);
    $("#txtChallanNo2").val(challannumber);

    $("#txtTotalAmt1").val(DetailPickupAmount);

    $("#ddlReason1").val(reasonid);
    $("#ddlReason2").val(reasonid);
    $("#ddlReason3").val(reasonid);

    //added by priyanka 01022024
    $("#txtshiftno").val(shiftno);
    $("#txtposno").val(posno);
    $("#txtcashierno").val(cashierno);

    $("#hdntxtcdpid").val(cdpid);
    $("#hdntxtCdpsealid").val(cdpsealid);

    $("#hdnisFirstTime").val("No");
    $("#hdnAddEdit").val("Edit");
    $("#hdnPickupSaveType").val("UpdateGrid");

    $(".headerField").removeAttr("disabled");
    $(".headerField").attr("disabled", "disabled");

    $("#btnAddNewSealPickup").removeClass("disabledBtn");
    $("#btnAddNewDepSlipPickup").removeClass("disabledBtn");

    $("#ddlClientCode1").val(StopClientCodeId);
    $("#ddlClientCode2").val(StopClientCodeId);
    $("#ddlClientCode3").val(StopClientCodeId);

    $("#txtUniqueCode1").val(uniquecode);
    $("#txtUniqueCode2").val(uniquecode);
    $("#txtUniqueCode3").val(uniquecode);
    $("#txtUniqueCode4").val(uniquecode);

    $("#txtNilPickupShift").val(shiftno);
    $("#txtNilPickupCashier").val(casherno);
    $("#txtNilPickupPOS").val(posno);

    $("#txtPickupRemark").val(remarks);
    $("#txtNilRemarks2").val(remarks);
    $("#txtNoPickupRemark").val(remarks);
    $("#txtCancelPickupRemark").val(remarks);

    $("#hdntxtStopID").val(stopid);
    $("#txtdailyrunatmid").val(dailyrunstopid);
    $('#tbodyDenom').empty();
    $('#tbodyDenomCoin').empty();

    //Note Table

    //-----------Denomination Note Table
    $("#tblDenomination").empty();
    var bind3 = "";
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note2000">2000</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_2000 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_2000 + '</span> </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_2000 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_2000 + '</span> </td>';
    bind3 += '<td><span class="badge badge-danger"><b class="note2" id="Note500">500</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsNote form-control dSlip2" value="' + NOTE_DS_PCS_500 + '" /></td><td><span class="slipAmt2 tdNote">' + NOTE_DS_AMT_500 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount2" value="' + NOTE_PHY_PCS_500 + '" /></td><td><span class="pDiff2 tdNote">' + NOTE_DIFF_PCS_500 + '</span></td></tr>';
    //----200 & 100
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note200">200</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_200 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_200 + '</span> </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_200 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_200 + '</span> </td>';
    bind3 += '<td><span class="badge badge-danger"><b class="note2" id="Note100">100</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsNote form-control dSlip2" value="' + NOTE_DS_PCS_100 + '" /></td><td><span class="slipAmt2 tdNote">' + NOTE_DS_AMT_100 + '</span></td> <td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount2" value="' + NOTE_PHY_PCS_100 + '" /></td><td><span class="pDiff2 tdNote">' + NOTE_DIFF_PCS_100 + '</span></td></tr>';
    //----50 new OLD
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note50New">50</b> New <i class="fa fa-inr"></i></span></td> </td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_NEW_50 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_NEW_50 + '</span> </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_NEW_50 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_NEW_50 + '</span> </td>';
    bind3 += '<td><span class="badge badge-danger"><b class="note2" id="Note50Old">50</b> OLD <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsNote form-control dSlip2" value="' + NOTE_DS_PCS_OLD_50 + '"/></td><td><span class="slipAmt2 tdNote">' + NOTE_DS_AMT_OLD_50 + '</span>  </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount2" value="' + NOTE_PHY_PCS_OLD_50 + '" /></td><td><span class="pDiff2 tdNote">' + NOTE_DIFF_PCS_OLD_50 + '</span></td></tr>';
    //----20 & 10
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note20">20</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_20 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_20 + '</span> </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_20 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_20 + '</span> </td>';
    bind3 += '<td><span class="badge badge-danger"><b class="note2" id="Note10">10</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsNote form-control dSlip2" value="' + NOTE_DS_PCS_10 + '" /></td><td><span class="slipAmt2 tdNote">' + NOTE_DS_AMT_10 + '</span>  </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount2" value="' + NOTE_PHY_PCS_10 + '" /></td><td><span class="pDiff2 tdNote">' + NOTE_DIFF_PCS_10 + '</span></td></tr>';
    //----5 & 2
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note5">5</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_5 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_5 + '</span> </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_5 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_5 + '</span> </td>';
    bind3 += '<td><span class="badge badge-danger"><b class="note2" id="Note2">2</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsNote form-control dSlip2" value="' + NOTE_DS_PCS_2 + '" /></td><td><span class="slipAmt2 tdNote">' + NOTE_DS_AMT_2 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount2" value="' + NOTE_PHY_PCS_2 + '" /></td><td><span class="pDiff2 tdNote">' + NOTE_DIFF_PCS_2 + '</span></td></tr>';
    //----1
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note1">1</b> <i class="fa fa-inr"></i></span></td><td><input type="text" id="" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_1 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_1 + '</span> </td><td><input type="text" id="txtTwoThousandCount" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_1 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_1 + '</span></td></tr>';

    $("#tblDenomination").append(bind3);

    //-----------Denomination Coin Table
    $("#tblDenominationCoin").empty();
    var bind4 = "";
    bind4 += '<tr><td><span class="badge badge-danger"><b class="note01" id="Coin50">50</b> <i class="fa fa-inr"></i> </span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsCoin form-control dSlip01" value="' + COIN_DS_PCS_50 + '" /></td><td><span class="slipAmt01 tdCoin">' + COIN_DS_AMT_50 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount01" value="' + COIN_PHY_PCS_50 + '" /></td><td><span class="pDiff01 tdCoin">' + COIN_DIFF_PCS_50 + '</span></td>';
    bind4 += '<td><span class="badge badge-danger"><b class="note02" id="Note20">20</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsCoin form-control dSlip02" value="' + COIN_DS_PCS_20 + '" /></td><td><span class="slipAmt02 tdNote">' + COIN_DS_AMT_20 + '</span>  </td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount02" value="' + COIN_PHY_PCS_20 + '" /></td><td><span class="pDiff02 tdCoin">' + COIN_DIFF_PCS_20 + '</span></td></tr>';

    bind4 += '<tr><td><span class="badge badge-danger"><b class="note01" id="Coin10">10</b> <i class="fa fa-inr"></i> </span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsCoin form-control dSlip01" value="' + COIN_DS_PCS_10 + '" /></td><td><span class="slipAmt01 tdCoin">' + COIN_DS_AMT_10 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount01" value="' + COIN_PHY_PCS_10 + '" /></td><td><span class="pDiff01 tdCoin">' + COIN_DIFF_PCS_10 + '</span></td>';
    bind4 += '<td><span class="badge badge-danger"><b class="note02" id="Coin5">5</b> <i class="fa fa-inr"></i></span></td><td><input type="text" id="txtFiveHundred" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsCoin form-control dSlip02" value="' + COIN_DS_PCS_5 + '" /></td><td><span class="slipAmt02 tdCoin">' + COIN_DS_AMT_5 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount02" value="' + COIN_PHY_PCS_5 + '" /></td><td><span class="pDiff02 tdCoin">' + COIN_DIFF_PCS_5 + '</span></td></tr>';
   //commented by priyanka calculation not working //bind4 += '<td><span class="badge badge-danger"><b class="note02" id="Coin5">5</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsCoin form-control dSlip02" value="' + COIN_DS_PCS_5 + '" /></td><td><span class="slipAmt02 tdCoin"></span>' + COIN_DS_AMT_5 + '</td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount02" value="' + COIN_PHY_PCS_5 + '" /></td><td><span class="pDiff02 tdCoin">' + COIN_DIFF_PCS_5 + '</span></td></tr>';
    //----2 & 1
    bind4 += '<tr><td><span class="badge badge-danger"><b class="note01" id="Coin2">2</b> <i class="fa fa-inr"></i></span></td> <td><input type="text" id="" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsCoin form-control dSlip01" value="' + COIN_DS_PCS_2 + '" /></td><td><span class="slipAmt01 tdCoin">' + COIN_DS_AMT_2 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount01" value="' + COIN_PHY_PCS_2 + '" /></td><td><span class="pDiff01 tdCoin">' + COIN_DIFF_PCS_2 + '</span></td>';
    bind4 += '<td><span class="badge badge-danger"><b class="note02" id="Coin1">1</b> <i class="fa fa-inr"></i></span></td><td><input type="text" id="txtFiveHundred" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsCoin form-control dSlip02" value="' + COIN_DS_PCS_1 + '" /></td><td><span class="slipAmt02 tdCoin">' + COIN_DS_AMT_1 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount02" value="' + COIN_PHY_PCS_1 + '" /></td><td><span class="pDiff02 tdCoin">' + COIN_DIFF_PCS_1 + '</span></td></tr>';
    //----2 & 1
    bind4 += '<tr><td><span class="badge badge-danger"><b class="note01" id="Note50New">0.01</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsCoin form-control dSlip01" value="' + COIN_DS_PCS_001 + '" /></td><td><span class="slipAmt01 tdCoin">' + COIN_DS_AMT_001 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount01" value="' + COIN_PHY_PCS_001 + '"/></td><td><span class="pDiff01 tdCoin">' + COIN_DIFF_PCS_001 + '</span></td></tr>';
    $("#tblDenominationCoin").append(bind4);

    var denomData = new Array();
    var denomCoinData = new Array();
    $('#tblDenomination tr').each(function () {
        var noteArray = {};
        var currentRow = $(this).closest("tr");
        //var final = isNaN(a) ? 0 : a
        noteArray.note1 = currentRow.find("td:eq(0)").text().trim();
        noteArray.depSlip1 = currentRow.find("td:eq(1) input").val();
        noteArray.slipAmt1 = currentRow.find("td:eq(2)").text().trim();
        noteArray.pCount1 = currentRow.find("td:eq(3) input").val();
        noteArray.pDiff1 = currentRow.find("td:eq(4)").text().trim();
        //-----
        noteArray.note2 = currentRow.find("td:eq(5)").text().trim();
        noteArray.depSlip2 = currentRow.find("td:eq(6) input").val();
        noteArray.slipAmt2 = currentRow.find("td:eq(7)").text().trim();
        noteArray.pCount2 = currentRow.find("td:eq(8) input").val();
        noteArray.pDiff2 = currentRow.find("td:eq(9)").text().trim();
        denomData.push(noteArray);
    });
    if (denomData.length !== 0) {
        for (var r = 0; r < denomData.length; r++) {
            var bind1 = "";
            bind1 += '<tr><td><span class="badge badge-danger">' + denomData[r].note1 + ' <i class="fa fa-inr"></i></span></td><td><b>' + denomData[r].depSlip1 + '</b></td><td>' + denomData[r].slipAmt1 + ' <i class="fa fa-inr"></i></td><td>' + denomData[r].pCount1 + '</td><td>' + denomData[r].pDiff1 + '</td>';
            if (denomData[r].depSlip2 !== undefined) {
                bind1 += '<td><span class="badge badge-danger">' + denomData[r].note2 + ' <i class="fa fa-inr"></i></span></td><td><b>' + denomData[r].depSlip2 + '</b></td><td>' + denomData[r].slipAmt2 + ' <i class="fa fa-inr"></i></td><td>' + denomData[r].pCount2 + '</td><td>' + denomData[r].pDiff2 + '</td></tr>';
            }
            else {
                bind1 += '</tr>';
            }
            $("#tbodyDenom").append(bind1);
        }
    }
    $('#tblDenominationCoin tr').each(function () {
        var CoinArray = {};
        var currentRow = $(this).closest("tr");
        CoinArray.note1 = currentRow.find("td:eq(0)").text().trim();
        CoinArray.depSlip1 = currentRow.find("td:eq(1) input").val();
        CoinArray.slipAmt1 = currentRow.find("td:eq(2)").text().trim();
        CoinArray.pCount1 = currentRow.find("td:eq(3) input").val();
        CoinArray.pDiff1 = currentRow.find("td:eq(4)").text().trim();
        //-----
        CoinArray.note2 = currentRow.find("td:eq(5)").text().trim();
        CoinArray.depSlip2 = currentRow.find("td:eq(6) input").val();
        CoinArray.slipAmt2 = currentRow.find("td:eq(7)").text().trim();
        CoinArray.pCount2 = currentRow.find("td:eq(8) input").val();
        CoinArray.pDiff2 = currentRow.find("td:eq(9)").text().trim();
        denomCoinData.push(CoinArray);
    });
    if (denomCoinData.length !== 0) {
        for (var r0 = 0; r0 < denomCoinData.length; r0++) {
            var bind01 = "";
            bind01 += '<tr><td><span class="badge badge-danger">' + denomCoinData[r0].note1 + ' <i class="fa fa-inr"></i></span></td><td><b>' + denomCoinData[r0].depSlip1 + '</b></td><td>' + denomCoinData[r0].slipAmt1 + ' <i class="fa fa-inr"></i></td><td>' + denomCoinData[r0].pCount1 + '</td><td>' + denomCoinData[r0].pDiff1 + '</td>';
            if (denomCoinData[r0].depSlip2 !== undefined) {
                bind01 += '<td><span class="badge badge-danger">' + denomCoinData[r0].note2 + ' <i class="fa fa-inr"></i></span></td><td><b>' + denomCoinData[r0].depSlip2 + '</b></td><td>' + denomCoinData[r0].slipAmt2 + ' <i class="fa fa-inr"></i></td><td>' + denomCoinData[r0].pCount2 + '</td><td>' + denomCoinData[r0].pDiff2 + '</td></tr>';
            }
            else {
                bind1 += '</tr>';
            }
            $("#tbodyDenomCoin").append(bind01);
        }
    }

    //swal("Successfull", "First Row selected", "success");
}

function ValidateExtraField1() {
    var isMandatory = $("#hdnisExtraField1mandatory").val();
    var displayText = $("#hdnExtraField1_displayText").val();
    var minLength = parseInt($("#hdnExtraField1_minlength").val() || 0);
    var maxLength = parseInt($("#hdnExtraField1_maxlength").val() || 0);
    var isAlphaNumeric = $("#hdnExtraField1_isAlphaNumeric").val();

    var value = $.trim($("#txtChallanNo1").val());

    // Skip validation if not mandatory
    if (isMandatory !== "1") {
        return true;
    }

    if (value === "") {
        swal("Empty Field", "Please enter " + displayText + ".", "error");
        $("#txtChallanNo1").focus();
        return false;
    }

    if (value.length < minLength) {
        swal("Error", displayText + " should contain at least " + minLength + " characters.", "error");
        $("#txtChallanNo1").focus();
        return false;
    }

    if (maxLength > 0 && value.length > maxLength) {
        swal("Error", displayText + " should not exceed " + maxLength + " characters.", "error");
        $("#txtChallanNo1").focus();
        return false;
    }

    if (isAlphaNumeric === "1") {
        if (!/^[A-Za-z0-9]+$/.test(value)) {
            swal("Error", displayText + " must be alphanumeric.", "error");
            $("#txtChallanNo1").focus();
            return false;
        }
    }
    else {
        if (!/^[0-9]+$/.test(value)) {
            swal("Error", displayText + " must contain only numbers.", "error");
            $("#txtChallanNo1").focus();
            return false;
        }
    }

    return true;
}

function viewDepositeSlipsUnderStops(current) {

    $("#tbodyDepositeSlipsUnderStop tr").removeClass("activeTr");
    $(current).closest("tr").addClass("activeTr");
    var RowNumber = $(current).closest("tr").find('td:eq(1)').text();
    var depslipno = $(current).closest("tr").find('td:eq(2)').text();
    var scratchcardno = $(current).closest("tr").find('td:eq(3)').text();
    var sealno = $(current).closest("tr").find('td:eq(4)').text();
    // var DetailPickupAmount = $(current).closest("tr").find('td:eq(5)').text();
    var vDetailPickupAmount = "";
    var DetailPickupAmount = "";
    vDetailPickupAmount = $(current).closest("tr").find('td:eq(5)').text();
    DetailPickupAmount = roundVal(vDetailPickupAmount, 2);

    var cdpid = $(current).closest("tr").find('td:eq(6)').text();
    var dailyrunstopid = $(current).closest("tr").find('td:eq(7)').text();
    var stopid = $(current).closest("tr").find('td:eq(8)').text();
    var cdpsealid = $(current).closest("tr").find('td:eq(9)').text();
    var Reason = $(current).closest("tr").find('td:eq(10)').text();
    var header_sealno = $(current).closest("tr").find('td:eq(11)').text();
    //------
    var NOTE_DS_PCS_2000 = $(current).closest("tr").find('td:eq(12)').text();
    var NOTE_DS_AMT_2000 = $(current).closest("tr").find('td:eq(13)').text();
    var NOTE_PHY_PCS_2000 = $(current).closest("tr").find('td:eq(14)').text();
    var NOTE_PHY_AMT_2000 = $(current).closest("tr").find('td:eq(15)').text();
    var NOTE_DIFF_PCS_2000 = $(current).closest("tr").find('td:eq(16)').text();
    //------
    var NOTE_DS_PCS_500 = $(current).closest("tr").find('td:eq(17)').text();
    var NOTE_DS_AMT_500 = $(current).closest("tr").find('td:eq(18)').text();
    var NOTE_PHY_PCS_500 = $(current).closest("tr").find('td:eq(19)').text();
    var NOTE_PHY_AMT_500 = $(current).closest("tr").find('td:eq(20)').text();
    var NOTE_DIFF_PCS_500 = $(current).closest("tr").find('td:eq(21)').text();
    //------
    var NOTE_DS_PCS_200 = $(current).closest("tr").find('td:eq(22)').text();
    var NOTE_DS_AMT_200 = $(current).closest("tr").find('td:eq(23)').text();
    var NOTE_PHY_PCS_200 = $(current).closest("tr").find('td:eq(24)').text();
    var NOTE_PHY_AMT_200 = $(current).closest("tr").find('td:eq(25)').text();
    var NOTE_DIFF_PCS_200 = $(current).closest("tr").find('td:eq(26)').text();
    //------
    var NOTE_DS_PCS_100 = $(current).closest("tr").find('td:eq(27)').text();
    var NOTE_DS_AMT_100 = $(current).closest("tr").find('td:eq(28)').text();
    var NOTE_PHY_PCS_100 = $(current).closest("tr").find('td:eq(29)').text();
    var NOTE_PHY_AMT_100 = $(current).closest("tr").find('td:eq(30)').text();
    var NOTE_DIFF_PCS_100 = $(current).closest("tr").find('td:eq(31)').text();
    //------
    var NOTE_DS_PCS_OLD_50 = $(current).closest("tr").find('td:eq(32)').text();
    var NOTE_DS_AMT_OLD_50 = $(current).closest("tr").find('td:eq(33)').text();
    var NOTE_PHY_PCS_OLD_50 = $(current).closest("tr").find('td:eq(34)').text();
    var NOTE_PHY_AMT_OLD_50 = $(current).closest("tr").find('td:eq(35)').text();
    var NOTE_DIFF_PCS_OLD_50 = $(current).closest("tr").find('td:eq(36)').text();
    //------
    var NOTE_DS_PCS_NEW_50 = $(current).closest("tr").find('td:eq(37)').text();
    var NOTE_DS_AMT_NEW_50 = $(current).closest("tr").find('td:eq(38)').text();
    var NOTE_PHY_PCS_NEW_50 = $(current).closest("tr").find('td:eq(39)').text();
    var NOTE_PHY_AMT_NEW_50 = $(current).closest("tr").find('td:eq(40)').text();
    var NOTE_DIFF_PCS_NEW_50 = $(current).closest("tr").find('td:eq(41)').text();
    //------
    var NOTE_DS_PCS_20 = $(current).closest("tr").find('td:eq(42)').text();
    var NOTE_DS_AMT_20 = $(current).closest("tr").find('td:eq(43)').text();
    var NOTE_PHY_PCS_20 = $(current).closest("tr").find('td:eq(44)').text();
    var NOTE_PHY_AMT_20 = $(current).closest("tr").find('td:eq(45)').text();
    var NOTE_DIFF_PCS_20 = $(current).closest("tr").find('td:eq(46)').text();
    //------
    var NOTE_DS_PCS_10 = $(current).closest("tr").find('td:eq(47)').text();
    var NOTE_DS_AMT_10 = $(current).closest("tr").find('td:eq(48)').text();
    var NOTE_PHY_PCS_10 = $(current).closest("tr").find('td:eq(49)').text();
    var NOTE_PHY_AMT_10 = $(current).closest("tr").find('td:eq(50)').text();
    var NOTE_DIFF_PCS_10 = $(current).closest("tr").find('td:eq(51)').text();
    //------
    var NOTE_DS_PCS_5 = $(current).closest("tr").find('td:eq(52)').text();
    var NOTE_DS_AMT_5 = $(current).closest("tr").find('td:eq(53)').text();
    var NOTE_PHY_PCS_5 = $(current).closest("tr").find('td:eq(54)').text();
    var NOTE_PHY_AMT_5 = $(current).closest("tr").find('td:eq(55)').text();
    var NOTE_DIFF_PCS_5 = $(current).closest("tr").find('td:eq(56)').text();
    //------
    var NOTE_DS_PCS_2 = $(current).closest("tr").find('td:eq(57)').text();
    var NOTE_DS_AMT_2 = $(current).closest("tr").find('td:eq(58)').text();
    var NOTE_PHY_PCS_2 = $(current).closest("tr").find('td:eq(59)').text();
    var NOTE_PHY_AMT_2 = $(current).closest("tr").find('td:eq(60)').text();
    var NOTE_DIFF_PCS_2 = $(current).closest("tr").find('td:eq(61)').text();
    //------
    var NOTE_DS_PCS_1 = $(current).closest("tr").find('td:eq(62)').text();
    var NOTE_DS_AMT_1 = $(current).closest("tr").find('td:eq(63)').text();
    var NOTE_PHY_PCS_1 = $(current).closest("tr").find('td:eq(64)').text();
    var NOTE_PHY_AMT_1 = $(current).closest("tr").find('td:eq(65)').text();
    var NOTE_DIFF_PCS_1 = $(current).closest("tr").find('td:eq(66)').text();
    //------
    var COIN_DS_PCS_50 = $(current).closest("tr").find('td:eq(67)').text();
    var COIN_DS_AMT_50 = $(current).closest("tr").find('td:eq(68)').text();
    var COIN_PHY_PCS_50 = $(current).closest("tr").find('td:eq(69)').text();
    var COIN_PHY_AMT_50 = $(current).closest("tr").find('td:eq(70)').text();
    var COIN_DIFF_PCS_50 = $(current).closest("tr").find('td:eq(71)').text();
    //------
    var COIN_DS_PCS_20 = $(current).closest("tr").find('td:eq(72)').text();
    var COIN_DS_AMT_20 = $(current).closest("tr").find('td:eq(73)').text();
    var COIN_PHY_PCS_20 = $(current).closest("tr").find('td:eq(74)').text();
    var COIN_PHY_AMT_20 = $(current).closest("tr").find('td:eq(75)').text();
    var COIN_DIFF_PCS_20 = $(current).closest("tr").find('td:eq(76)').text();
    //------
    var COIN_DS_PCS_10 = $(current).closest("tr").find('td:eq(77)').text();
    var COIN_DS_AMT_10 = $(current).closest("tr").find('td:eq(78)').text();
    var COIN_PHY_PCS_10 = $(current).closest("tr").find('td:eq(79)').text();
    var COIN_PHY_AMT_10 = $(current).closest("tr").find('td:eq(80)').text();
    var COIN_DIFF_PCS_10 = $(current).closest("tr").find('td:eq(81)').text();
    //------
    var COIN_DS_PCS_5 = $(current).closest("tr").find('td:eq(82)').text();
    var COIN_DS_AMT_5 = $(current).closest("tr").find('td:eq(83)').text();
    var COIN_PHY_PCS_5 = $(current).closest("tr").find('td:eq(84)').text();
    var COIN_PHY_AMT_5 = $(current).closest("tr").find('td:eq(85)').text();
    var COIN_DIFF_PCS_5 = $(current).closest("tr").find('td:eq(86)').text();
    //------
    var COIN_DS_PCS_2 = $(current).closest("tr").find('td:eq(87)').text();
    var COIN_DS_AMT_2 = $(current).closest("tr").find('td:eq(88)').text();
    var COIN_PHY_PCS_2 = $(current).closest("tr").find('td:eq(89)').text();
    var COIN_PHY_AMT_2 = $(current).closest("tr").find('td:eq(90)').text();
    var COIN_DIFF_PCS_2 = $(current).closest("tr").find('td:eq(91)').text();
    //------
    var COIN_DS_PCS_1 = $(current).closest("tr").find('td:eq(92)').text();
    var COIN_DS_AMT_1 = $(current).closest("tr").find('td:eq(93)').text();
    var COIN_PHY_PCS_1 = $(current).closest("tr").find('td:eq(94)').text();
    var COIN_PHY_AMT_1 = $(current).closest("tr").find('td:eq(95)').text();
    var COIN_DIFF_PCS_1 = $(current).closest("tr").find('td:eq(96)').text();
    //------
    var COIN_DS_PCS_001 = $(current).closest("tr").find('td:eq(97)').text();
    var COIN_DS_AMT_001 = $(current).closest("tr").find('td:eq(98)').text();
    var COIN_PHY_PCS_001 = $(current).closest("tr").find('td:eq(99)').text();
    var COIN_PHY_AMT_001 = $(current).closest("tr").find('td:eq(100)').text();
    var COIN_DIFF_PCS_001 = $(current).closest("tr").find('td:eq(101)').text();
    //------
    var reasonid = $(current).closest("tr").find('td:eq(102)').text();
    var remarks = $(current).closest("tr").find('td:eq(103)').text();
    var challannumber = $(current).closest("tr").find('td:eq(104)').text();
    var uniquecode = $(current).closest("tr").find('td:eq(105)').text();
    var requestno = $(current).closest("tr").find('td:eq(106)').text();
    var quantitycheque = $(current).closest("tr").find('td:eq(107)').text();
    var chequeaddress = $(current).closest("tr").find('td:eq(108)').text();
    var chequecustname = $(current).closest("tr").find('td:eq(109)').text();
    var StopClientCodeId = $(current).closest("tr").find('td:eq(110)').text();
    var IsSaveButtonVisible = $(current).closest("tr").find('td:eq(111)').text();
    var IsDfsVisible = $(current).closest("tr").find('td:eq(112)').text();
    var posno = $(current).closest("tr").find('td:eq(113)').text();
    var casherno = $(current).closest("tr").find('td:eq(114)').text();
    var shiftno = $(current).closest("tr").find('td:eq(115)').text();
    var activity = $(current).closest("tr").find('td:eq(116)').text();
    var NOTE_AMT_TOTAL = $(current).closest("tr").find('td:eq(117)').text();
    var COIN_AMT_TOTAL = $(current).closest("tr").find('td:eq(118)').text();
    var FINAL_AMT_TOTAL = $(current).closest("tr").find('td:eq(119)').text();
    var ByDenoAmt = $(current).closest("tr").find('td:eq(120)').text();
    var ExtraField1_displayText = $(current).closest("tr").find('td:eq(122)').text();
    var ExtraField1_minlength = $(current).closest("tr").find('td:eq(123)').text();
    var ExtraField1_maxlength = $(current).closest("tr").find('td:eq(124)').text();
    var ExtraField1_isAlphaNumeric = $(current).closest("tr").find('td:eq(125)').text();
    var isExtraField1mandatory = $(current).closest("tr").find('td:eq(126)').text();
    var NOTE_AMT_TOTAL1 = roundVal(NOTE_AMT_TOTAL, 2);
    var COIN_AMT_TOTAL1 = roundVal(COIN_AMT_TOTAL, 2);
    var FINAL_AMT_TOTAL1 = roundVal(FINAL_AMT_TOTAL, 2);


    $("#tfootPickupTotalAmount").text(NOTE_AMT_TOTAL1);
    $("#tfootPickupTotalCoinAmount").text(COIN_AMT_TOTAL1);

    $("#txtTotalNotesAmt").text(NOTE_AMT_TOTAL1);
    $("#txtTotalCoinAmt").text(COIN_AMT_TOTAL1);

    $("#txtNoteCoinSum").text(FINAL_AMT_TOTAL1);

    $("#txtDepSlip1").val(depslipno);
    $("#txtDepSlip2").val(depslipno);
    $("#hdnactivity").text(activity);
    $("#txtScratchCard1").val(scratchcardno);
    $("#txtScratchCard2").val(scratchcardno);
    $("#txtSealNo1").val(sealno);
    $("#txtSealNo2").val(sealno);
    $("#txtChallanNo1").val(challannumber);
    $("#txtChallanNo2").val(challannumber);
    $("#hdnExtraField1_displayText").val(ExtraField1_displayText);
    $("#hdnExtraField1_minlength").val(ExtraField1_minlength);
    $("#hdnExtraField1_maxlength").val(ExtraField1_maxlength);
    $("#hdnExtraField1_isAlphaNumeric").val(ExtraField1_isAlphaNumeric);
    $("#hdnisExtraField1mandatory").val(isExtraField1mandatory);

    if (isExtraField1mandatory === "1") {

        $("#lblExtraField1").html(ExtraField1_displayText + ' <span class="required" style="color:red;">*</span>');
        document.getElementById("txtChallanNo1").setAttribute("placeholder", ExtraField1_displayText);

        $("#txtChallanNo1")
            .attr("placeholder", ExtraField1_displayText)
            .attr("maxlength", ExtraField1_maxlength);

        $("#txtChallanNo1").off("keypress").on("keypress", function (e) {

            var ch = String.fromCharCode(e.which);

            if (ExtraField1_isAlphaNumeric === "1") {
                return /^[a-zA-Z0-9]$/.test(ch);
            }
            else {
                return /^[0-9]$/.test(ch);
            }
        });

    } else {

        $("#lblExtraField1").text(ExtraField1_displayText);
        document.getElementById("txtChallanNo1").setAttribute("placeholder", ExtraField1_displayText);

        $("#txtChallanNo1")
            .removeAttr("required")
            .removeAttr("minlength")
            .removeAttr("maxlength")
            .off("keypress");
    }

    $("#txtTotalAmt1").val(DetailPickupAmount);

    if (ByDenoAmt === "Amt") {
        $('#chkAmt').prop('checked', true);
        $("#divDenomNamt").removeClass("disabledBtn");
        $("#divDenomNamt").addClass("disabledBtn");
        $("#TotalAmt1").removeClass("hdndisplayData");
        $("#btnDenominationSlip").removeClass("disabledBtn");
        $("#btnDenominationSlip").addClass("disabledBtn");
        $("#txtTotalAmt1").removeAttr("disabled");
    }
    else {
        $('#chkDenom').prop('checked', true);
        $("#divDenomNamt").removeClass("disabledBtn");
        $("#divDenomNamt").addClass("disabledBtn");
        $("#btnDenominationSlip").removeClass("disabledBtn");
        $("#txtTotalAmt1").removeAttr("disabled");
        $("#txtTotalAmt1").attr("disabled", "disabled");

        $("#TotalAmt1").removeClass("hdndisplayData");
        $("#TotalAmt1").addClass("hdndisplayData");
    }

    $("#ddlReason1").val(reasonid);
    $("#ddlReason2").val(reasonid);
    $("#ddlReason3").val(reasonid);

    $("#hdntxtcdpid").val(cdpid);
    $("#hdntxtCdpsealid").val(cdpsealid);

    $("#hdnisFirstTime").val("No");
    $("#hdnAddEdit").val("Edit");
    $("#hdnPickupSaveType").val("UpdateGrid");

    $(".headerField").removeAttr("disabled");
    $(".headerField").attr("disabled", "disabled");

    $("#btnAddNewSealPickup").removeClass("disabledBtn");
    $("#btnAddNewDepSlipPickup").removeClass("disabledBtn");


    $("#ddlClientCode1").val(StopClientCodeId);
    $("#ddlClientCode2").val(StopClientCodeId);
    $("#ddlClientCode3").val(StopClientCodeId);


    $("#txtUniqueCode1").val(uniquecode);
    $("#txtUniqueCode2").val(uniquecode);
    $("#txtUniqueCode3").val(uniquecode);
    $("#txtUniqueCode4").val(uniquecode);

    $("#txtNilPickupShift").val(shiftno);
    $("#txtNilPickupCashier").val(casherno);
    $("#txtNilPickupPOS").val(posno);

    $("#txtPickupRemark").val(remarks);
    $("#txtNilRemarks2").val(remarks);
    $("#txtNoPickupRemark").val(remarks);
    $("#txtCancelPickupRemark").val(remarks);

    $("#hdntxtStopID").val(stopid);
    $("#txtdailyrunatmid").val(dailyrunstopid);
    $('#tbodyDenom').empty();
    $('#tbodyDenomCoin').empty();

    //Note Table   

    //-----------Denomination Note Table
    $("#tblDenomination").empty();
    var bind3 = "";
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note2000">2000</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_2000 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_2000 + '</span> </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_2000 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_2000 + '</span> </td>';
    bind3 += '<td><span class="badge badge-danger"><b class="note2" id="Note500">500</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsNote form-control dSlip2" value="' + NOTE_DS_PCS_500 + '" /></td><td><span class="slipAmt2 tdNote">' + NOTE_DS_AMT_500 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount2" value="' + NOTE_PHY_PCS_500 + '" /></td><td><span class="pDiff2 tdNote">' + NOTE_DIFF_PCS_500 + '</span></td></tr>';
    //----200 & 100
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note200">200</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_200 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_200 + '</span> </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_200 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_200 + '</span> </td>';
    bind3 += '<td><span class="badge badge-danger"><b class="note2" id="Note100">100</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsNote form-control dSlip2" value="' + NOTE_DS_PCS_100 + '" /></td><td><span class="slipAmt2 tdNote">' + NOTE_DS_AMT_200 + '</span></td> <td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount2" value="' + NOTE_PHY_PCS_100 + '" /></td><td><span class="pDiff2 tdNote">' + NOTE_DIFF_PCS_100 + '</span></td></tr>';
    //----50 new OLD
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note50New">50</b> New <i class="fa fa-inr"></i></span></td> </td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_NEW_50 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_NEW_50 + '</span> </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_NEW_50 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_NEW_50 + '</span> </td>';
    bind3 += '<td><span class="badge badge-danger"><b class="note2" id="Note50Old">50</b> OLD <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsNote form-control dSlip2" value="' + NOTE_DS_PCS_OLD_50 + '"/></td><td><span class="slipAmt2 tdNote">' + NOTE_DS_AMT_OLD_50 + '</span>  </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount2" value="' + NOTE_PHY_PCS_OLD_50 + '" /></td><td><span class="pDiff2 tdNote">' + NOTE_DIFF_PCS_OLD_50 + '</span></td></tr>';
    //----20 & 10
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note20">20</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_20 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_20 + '</span> </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_20 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_20 + '</span> </td>';
    bind3 += '<td><span class="badge badge-danger"><b class="note2" id="Note10">10</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsNote form-control dSlip2" value="' + NOTE_DS_PCS_10 + '" /></td><td><span class="slipAmt2 tdNote">' + NOTE_DS_AMT_10 + '</span>  </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount2" value="' + NOTE_PHY_PCS_10 + '" /></td><td><span class="pDiff2 tdNote">' + NOTE_DIFF_PCS_10 + '</span></td></tr>';
    //----5 & 2
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note5">5</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_5 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_5 + '</span> </td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_5 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_5 + '</span> </td>';
    bind3 += '<td><span class="badge badge-danger"><b class="note2" id="Note2">2</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsNote form-control dSlip2" value="' + NOTE_DS_PCS_2 + '" /></td><td><span class="slipAmt2 tdNote">' + NOTE_DS_AMT_2 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsNote form-control pCount2" value="' + NOTE_PHY_PCS_2 + '" /></td><td><span class="pDiff2 tdNote">' + NOTE_DIFF_PCS_2 + '</span></td></tr>';
    //----1
    bind3 += '<tr><td><span class="badge badge-danger"><b class="note1" id="Note1">1</b> <i class="fa fa-inr"></i></span></td><td><input type="text" id="" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsNote form-control dSlip1" value="' + NOTE_DS_PCS_1 + '" /></td><td><span class="slipAmt1 tdNote">' + NOTE_DS_AMT_1 + '</span> </td><td><input type="text" id="txtTwoThousandCount" onkeypress="return isNumber(event)" class="clsNote form-control pCount1" value="' + NOTE_PHY_PCS_1 + '" /></td><td><span class="pDiff1 tdNote">' + NOTE_DIFF_PCS_1 + '</span></td></tr>';

    $("#tblDenomination").append(bind3);

    //-----------Denomination Coin Table
    $("#tblDenominationCoin").empty();
    var bind4 = "";
    //----50 & 20
    bind4 += '<tr><td><span class="badge badge-danger"><b class="note01" id="Coin50">50</b> <i class="fa fa-inr"></i> </span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsCoin form-control dSlip01" value="' + COIN_DS_PCS_50 + '" /></td><td><span class="slipAmt01 tdCoin">' + COIN_DS_AMT_50 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount01" value="' + COIN_PHY_PCS_50 + '" /></td><td><span class="pDiff01 tdCoin">' + COIN_DIFF_PCS_50 + '</span></td>';
    bind4 += '<td><span class="badge badge-danger"><b class="note02" id="Note20">20</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsCoin form-control dSlip02" value="' + COIN_DS_PCS_20 + '" /></td><td><span class="slipAmt02 tdNote">' + COIN_DS_AMT_20 + '</span>  </td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount02" value="' + COIN_PHY_PCS_20 + '" /></td><td><span class="pDiff02 tdCoin">' + COIN_DIFF_PCS_20 + '</span></td></tr>';

    bind4 += '<tr><td><span class="badge badge-danger"><b class="note01" id="Coin10">10</b> <i class="fa fa-inr"></i> </span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsCoin form-control dSlip01" value="' + COIN_DS_PCS_10 + '" /></td><td><span class="slipAmt01 tdCoin">' + COIN_DS_AMT_10 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount01" value="' + COIN_PHY_PCS_10 + '" /></td><td><span class="pDiff01 tdCoin">' + COIN_DIFF_PCS_10 + '</span></td>';
    //bind4 += '<td><span class="badge badge-danger"><b class="note02" id="Coin5">5</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsCoin form-control dSlip02" value="' + COIN_DS_PCS_5 + '" /></td><td><span class="slipAmt02 tdCoin">0</span>' + COIN_DS_AMT_5 + '</td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount02" value="' + COIN_PHY_PCS_5 + '" /></td><td><span class="pDiff02 tdCoin">' + COIN_DIFF_PCS_5 + '</span></td></tr>';
    bind4 += '<td><span class="badge badge-danger"><b class="note02" id="Coin1">5</b> <i class="fa fa-inr"></i></span></td><td><input type="text" id="txtFiveHundred" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsCoin form-control dSlip02" value="' + COIN_DS_PCS_5 + '" /></td><td><span class="slipAmt02 tdCoin">' + COIN_DS_AMT_5 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount02" value="' + COIN_PHY_PCS_5 + '" /></td><td><span class="pDiff02 tdCoin">' + COIN_DIFF_PCS_5 + '</span></td></tr>';

    //----2 & 1
    bind4 += '<tr><td><span class="badge badge-danger"><b class="note01" id="Coin2">2</b> <i class="fa fa-inr"></i></span></td> <td><input type="text" id="" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsCoin form-control dSlip01" value="' + COIN_DS_PCS_2 + '" /></td><td><span class="slipAmt01 tdCoin">' + COIN_DS_AMT_2 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount01" value="' + COIN_PHY_PCS_2 + '" /></td><td><span class="pDiff01 tdCoin">' + COIN_DIFF_PCS_2 + '</span></td>';
    bind4 += '<td><span class="badge badge-danger"><b class="note02" id="Coin1">1</b> <i class="fa fa-inr"></i></span></td><td><input type="text" id="txtFiveHundred" onkeypress="return isNumber(event)" onchange="DenoSlipRS2(this)" class="clsCoin form-control dSlip02" value="' + COIN_DS_PCS_1 + '" /></td><td><span class="slipAmt02 tdCoin">' + COIN_DS_AMT_1 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount02" value="' + COIN_PHY_PCS_1 + '" /></td><td><span class="pDiff02 tdCoin">' + COIN_DIFF_PCS_1 + '</span></td></tr>';
    //----2 & 1
    bind4 += '<tr><td><span class="badge badge-danger"><b class="note01" id="Note50New">0.01</b> <i class="fa fa-inr"></i></span></td><td><input type="text" onkeypress="return isNumber(event)" onchange="DenoSlipRS1(this)" class="clsCoin form-control dSlip01" value="' + COIN_DS_PCS_001 + '" /></td><td><span class="slipAmt01 tdCoin">' + COIN_DS_AMT_001 + '</span></td><td><input type="text" onkeypress="return isNumber(event)" class="clsCoin form-control pCount01" value="' + COIN_PHY_PCS_001 + '"/></td><td><span class="pDiff01 tdCoin">' + COIN_DIFF_PCS_001 + '</span></td></tr>';
    $("#tblDenominationCoin").append(bind4);

    var denomData = new Array();
    var denomCoinData = new Array();
    $('#tblDenomination tr').each(function () {
        var noteArray = {};
        var currentRow = $(this).closest("tr");
        //var final = isNaN(a) ? 0 : a
        noteArray.note1 = currentRow.find("td:eq(0)").text().trim();
        noteArray.depSlip1 = currentRow.find("td:eq(1) input").val();
        noteArray.slipAmt1 = currentRow.find("td:eq(2)").text().trim();
        noteArray.pCount1 = currentRow.find("td:eq(3) input").val();
        noteArray.pDiff1 = currentRow.find("td:eq(4)").text().trim();
        //-----
        noteArray.note2 = currentRow.find("td:eq(5)").text().trim();
        noteArray.depSlip2 = currentRow.find("td:eq(6) input").val();
        noteArray.slipAmt2 = currentRow.find("td:eq(7)").text().trim();
        noteArray.pCount2 = currentRow.find("td:eq(8) input").val();
        noteArray.pDiff2 = currentRow.find("td:eq(9)").text().trim();
        denomData.push(noteArray);
    });
    if (denomData.length !== 0) {
        for (var r = 0; r < denomData.length; r++) {
            var bind1 = "";
            bind1 += '<tr><td><span class="badge badge-danger">' + denomData[r].note1 + ' <i class="fa fa-inr"></i></span></td><td><b>' + denomData[r].depSlip1 + '</b></td><td>' + denomData[r].slipAmt1 + ' <i class="fa fa-inr"></i></td><td>' + denomData[r].pCount1 + '</td><td>' + denomData[r].pDiff1 + '</td>';
            if (denomData[r].depSlip2 !== undefined) {
                bind1 += '<td><span class="badge badge-danger">' + denomData[r].note2 + ' <i class="fa fa-inr"></i></span></td><td><b>' + denomData[r].depSlip2 + '</b></td><td>' + denomData[r].slipAmt2 + ' <i class="fa fa-inr"></i></td><td>' + denomData[r].pCount2 + '</td><td>' + denomData[r].pDiff2 + '</td></tr>';
            }
            else {
                bind1 += '</tr>';
            }
            $("#tbodyDenom").append(bind1);
        }
    }
    $('#tblDenominationCoin tr').each(function () {
        var CoinArray = {};
        var currentRow = $(this).closest("tr");
        CoinArray.note1 = currentRow.find("td:eq(0)").text().trim();
        CoinArray.depSlip1 = currentRow.find("td:eq(1) input").val();
        CoinArray.slipAmt1 = currentRow.find("td:eq(2)").text().trim();
        CoinArray.pCount1 = currentRow.find("td:eq(3) input").val();
        CoinArray.pDiff1 = currentRow.find("td:eq(4)").text().trim();
        //-----
        CoinArray.note2 = currentRow.find("td:eq(5)").text().trim();
        CoinArray.depSlip2 = currentRow.find("td:eq(6) input").val();
        CoinArray.slipAmt2 = currentRow.find("td:eq(7)").text().trim();
        CoinArray.pCount2 = currentRow.find("td:eq(8) input").val();
        CoinArray.pDiff2 = currentRow.find("td:eq(9)").text().trim();
        denomCoinData.push(CoinArray);
    });
    if (denomCoinData.length !== 0) {
        for (var r0 = 0; r0 < denomCoinData.length; r0++) {
            var bind01 = "";
            bind01 += '<tr><td><span class="badge badge-danger">' + denomCoinData[r0].note1 + ' <i class="fa fa-inr"></i></span></td><td><b>' + denomCoinData[r0].depSlip1 + '</b></td><td>' + denomCoinData[r0].slipAmt1 + ' <i class="fa fa-inr"></i></td><td>' + denomCoinData[r0].pCount1 + '</td><td>' + denomCoinData[r0].pDiff1 + '</td>';
            if (denomCoinData[r0].depSlip2 !== undefined) {
                bind01 += '<td><span class="badge badge-danger">' + denomCoinData[r0].note2 + ' <i class="fa fa-inr"></i></span></td><td><b>' + denomCoinData[r0].depSlip2 + '</b></td><td>' + denomCoinData[r0].slipAmt2 + ' <i class="fa fa-inr"></i></td><td>' + denomCoinData[r0].pCount2 + '</td><td>' + denomCoinData[r0].pDiff2 + '</td></tr>';
            }
            else {
                bind1 += '</tr>';
            }
            $("#tbodyDenomCoin").append(bind01);
        }
    }

    setTimeout(function () {
        function disableButton(id) {
            $("#" + id).addClass("disabledBtn");
        }

        function enableButton(id) {
            $("#" + id).removeClass("disabledBtn");
        }

        if (isBurialCustomerVCBCompleted == 1) {
            disableButton("btnDenominationSlip");
            disableButton("btnAddNewSealPickup");
            disableButton("btnSavePickupData");
            disableButton("btnAddNewDepSlipPickup");
            disableButton("btnSaveNoPickupData");
            disableButton("btnSaveNilPickupData");
            disableButton("btnSaveCancelPickupData");


            $(".vault-alert")
                .text("Modification not allowed — VCB for this entry is closed. ")
                .show();
        }
        else if (isBurialCustomerVCBCompleted == 0) {
            enableButton("btnDenominationSlip");
            enableButton("btnAddNewSealPickup");
            enableButton("btnSavePickupData");
            enableButton("btnAddNewDepSlipPickup");
            enableButton("btnSaveNoPickupData");
            enableButton("btnSaveNilPickupData");
            enableButton("btnSaveCancelPickupData");

            $(".vault-alert").hide();
        }

    }, 1000);
}



function GetCustomerListForATM(Customerid) {
    var billtocustomerid = $('#ddlBillToCustomer option:selected').val();
    var branchid = $('#ddlBranch option:selected').val();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getServiceCustomerATM',
        data: '{ branchId:"' + branchid + '", billtocustomerId:"' + billtocustomerid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var customerList = results;
            Customer = 1;
            $("#ddlCustomerATM").empty();
            if (customerList.length > 0) {
                //var options1 = "<option value=''>--Select--</option>";
                //$("#ddlCustomerATM").append(options1);
                for (var a = 0; a < customerList.length; a++) {
                    var bill1 = "";
                    if (Customerid === customerList[a].customerid) {
                        bill1 = '<option value=' + customerList[a].customerid + '>' + customerList[a].customername + '</option>';
                        $("#ddlCustomerATM").append(bill1);
                    }
                    $("#ddlCustomerATM").append(Customerid);
                }

            }
            else {
                $("#ddlCustomerATM").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlCustomerATM").append(options01);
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

function GetFeederBranchForATM(feederbranchid) {
    var billtocustomerid = $('#ddlBillToCustomer option:selected').val();
    var customerid = $('#ddlCustomerATM option:selected').val();
    var branchid = $('#ddlBranch option:selected').val();
    $.ajax({
        type: "POST",
        async: false,
        url: '' + cdpSiteURL + '/CDPStop/getFeederBranchATM',
        data: '{ customerid:"' + customerid + '", branchId:"' + branchid + '", billtocustomerId:"' + billtocustomerid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var feederBranchList = results;
            $("#ddlFeederBranch").empty();
            if (feederBranchList.length > 0) {
                var options1 = "<option value=''>--Select--</option>";
                $("#ddlFeederBranch").append(options1);
                for (var a = 0; a < feederBranchList.length; a++) {
                    var bill1 = "";
                    bill1 = '<option value=' + feederBranchList[a].FeederBranchId + '>' + feederBranchList[a].FeederBranchName + '</option>';
                    $("#ddlFeederBranch").append(bill1);
                }
                $("#ddlFeederBranch").val(feederbranchid);
            }

            else {
                $("#ddlFeederBranch").empty();
                var options01 = "<option value=''>--Select--</option>";
                $("#ddlFeederBranch").append(options01);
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

function roundVal(num, n) {
    return parseFloat(Math.round(num * Math.pow(10, n)) / Math.pow(10, n)).toFixed(n);
}
function isValidText(evt) {
    var txt = String.fromCharCode(evt.which);
    if (!txt.match("[a-zA-Z ]")) {
        return false;
    }
}

function viewHeaderInformation() {
    var dailyrunid = $('#txtdailyrunid').val();
    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/viewHeaderInformation',
        data: '{dailyrunid:"' + dailyrunid + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var headerList = JSON.parse(response);
            if (headerList.length !== 0) {
                $("#tbodyHeaderDetails").empty();
                for (var s = 0; s < headerList.length; s++) {
                    var bind2 = "";
                    bind2 += '';
                    bind2 += '<tr><td>Route No : </td><td>' + headerList[s].routeno + '</td><td>Run Date : </td><td>' + headerList[s].rundate + '</td><td>Vehicle No : </td><td>' + headerList[s].vehicleno + '</td></tr>';
                    bind2 += '<tr><td>Crew 1 : </td><td>' + headerList[s].crew1 + '</td><td>Cell No 1 : </td><td>' + headerList[s].cellnumber1 + '</td><td>Driver : </td><td>' + headerList[s].driver + '</td></tr>';
                    bind2 += '<tr><td>Crew 2 : </td><td>' + headerList[s].crew2 + '</td><td>Cell No 2 : </td><td>' + headerList[s].cellnumber2 + '</td><td>Km Out : </td><td>' + headerList[s].kmout + '</td></tr>';
                    bind2 += '<tr><td>Gunman 1 : </td><td>' + headerList[s].Gunman1 + '</td><td>Loader 1: </td><td>' + headerList[s].Loader1 + '</td><td>Start Date Time : </td><td>' + headerList[s].starttime + '</td></tr>';
                    bind2 += '<tr><td>Gunman 2 : </td><td>' + headerList[s].Gunman2 + '</td><td>Loader 2: </td><td>' + headerList[s].Loader2 + '</td><td>&nbsp; </td><td>&nbsp;</td></tr>';
                    $("#tbodyHeaderDetails").append(bind2);
                }
            }
            else {
                $("#tbodyHeaderDetails").empty();
                var options02 = '<tr> <td colspan="5" valign="bottom" style="text - align: center">No Record Found</td></tr>';
                $("#tbodyHeaderDetails").append(options02);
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

//Added new function for View Signatures for Nill pickup SanthoshV 08/06/2023
function viewNillPickupSig() {
    var dailyrunStopId = $('#hdntxtDailyrunStopId').val();
    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/getDepositeSlipsDetails',
        data: '{dailyrunStopId:"' + dailyrunStopId + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var imageFile = JSON.parse(response);
            $("#depslipImage").addClass("md-show");
            if (imageFile.length !== 0) {
                $("#tbodyDepslipImage").empty();
                for (var s = 0; s < imageFile.length; s++) {
                    var srNo = s + 1;
                    var bind2 = "";
                    bind2 += '<tr><td>' + srNo + '</td><td class="hdndisplayData">' + imageFile[s].photoid + '</td><td class="hdndisplayData">' + imageFile[s].dailyrunstopid + '</td><td>' + imageFile[s].capturedon + '</td><td>' + imageFile[s].depslipno + '</td>';
                    bind2 += '<td>' + imageFile[s].sealno + '</td> <td>' + imageFile[s].phototype + '</td> <td><img class="img-thumbnail" src="' + imageFile[s].photoURL + '" onclick="openDepositeSlip(this)"/></td> </tr> ';
                    $("#tbodyDepslipImage").append(bind2);
                }
            }
            else {
                $("#tbodyDepslipImage").empty();
                var emptyRoute1 = '<tr><td colspan="6" align="center"><img style="padding: 0.25rem;background-color: #fff;border: 1px solid #dee2e6;" width="200" height="200" src="' + cdpSiteURL + '/Content/assest/images/no-found.png" /></td></tr>';
                $("#tbodyDepslipImage").append(emptyRoute1);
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


//Added new function for View Signatures for No pickup SanthoshV 08/06/2023
function viewNoPickupSig() {
    var dailyrunStopId = $('#hdntxtDailyrunStopId').val();
    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/getDepositeSlipsDetails',
        data: '{dailyrunStopId:"' + dailyrunStopId + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var imageFile = JSON.parse(response);
            $("#depslipImage").addClass("md-show");
            if (imageFile.length !== 0) {
                $("#tbodyDepslipImage").empty();
                for (var s = 0; s < imageFile.length; s++) {
                    var srNo = s + 1;
                    var bind2 = "";
                    bind2 += '<tr><td>' + srNo + '</td><td class="hdndisplayData">' + imageFile[s].photoid + '</td><td class="hdndisplayData">' + imageFile[s].dailyrunstopid + '</td><td>' + imageFile[s].capturedon + '</td><td>' + imageFile[s].depslipno + '</td>';
                    bind2 += '<td>' + imageFile[s].sealno + '</td> <td>' + imageFile[s].phototype + '</td> <td><img class="img-thumbnail" src="' + imageFile[s].photoURL + '" onclick="openDepositeSlip(this)"/></td> </tr> ';
                    $("#tbodyDepslipImage").append(bind2);
                }
            }
            else {
                $("#tbodyDepslipImage").empty();
                var emptyRoute1 = '<tr><td colspan="6" align="center"><img style="padding: 0.25rem;background-color: #fff;border: 1px solid #dee2e6;" width="200" height="200" src="' + cdpSiteURL + '/Content/assest/images/no-found.png" /></td></tr>';
                $("#tbodyDepslipImage").append(emptyRoute1);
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

function viewDepositeSlips() {
    var dailyrunStopId = $('#hdntxtDailyrunStopId').val();
    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/getDepositeSlipsDetails',
        data: '{dailyrunStopId:"' + dailyrunStopId + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var imageFile = JSON.parse(response);
            $("#depslipImage").addClass("md-show");
            if (imageFile.length !== 0) {
                $("#tbodyDepslipImage").empty();
                for (var s = 0; s < imageFile.length; s++) {
                    var srNo = s + 1;
                    var bind2 = "";
                    bind2 += '<tr><td>' + srNo + '</td><td class="hdndisplayData">' + imageFile[s].photoid + '</td><td class="hdndisplayData">' + imageFile[s].dailyrunstopid + '</td><td>' + imageFile[s].capturedon + '</td><td>' + imageFile[s].depslipno + '</td>';
                    bind2 += '<td>' + imageFile[s].sealno + '</td> <td>' + imageFile[s].phototype + '</td> <td><img class="img-thumbnail" src="' + imageFile[s].photoURL + '" onclick="openDepositeSlip(this)"/></td> </tr> ';
                    $("#tbodyDepslipImage").append(bind2);
                }
            }
            else {
                $("#tbodyDepslipImage").empty();
                var emptyRoute1 = '<tr><td colspan="6" align="center"><img style="padding: 0.25rem;background-color: #fff;border: 1px solid #dee2e6;" width="200" height="200" src="' + cdpSiteURL + '/Content/assest/images/no-found.png" /></td></tr>';
                $("#tbodyDepslipImage").append(emptyRoute1);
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

function openDepositeSlip(current) {
    var image = $(current).attr('src');
    var slipAmount = $(current).closest("tr").find('td:eq(1)').text();
    $("#imageSlipAmount").text(slipAmount);
    $("#depositeImage").empty();
    var images = "<img id='imgrotates' class='imgrotate1 imgthumbnail' src='" + image + "' />";
    $("#depositeImage").append(images);
    $("#depslipImage").removeClass("md-show");
    $("#modelImages").addClass("md-show");
}

//new code wasim khan 16-04-25
function isValidScratch(evt) {
    var txt = String.fromCharCode(evt.which);
    var scratchcard_isalphanumeric = $("#hdnscratchcard_isalphanumeric").val();

    if (scratchcard_isalphanumeric === "1") {
        return /^[a-zA-Z0-9]$/.test(txt);
    } else if (scratchcard_isalphanumeric === "0") {
        return /^[0-9]$/.test(txt);
    }
    return false;
}


//old code 
//function isValidScratch(evt) {
//    var txt = String.fromCharCode(evt.which);
//    var scratchcard_isalphanumeric = $("#hdnscratchcard_isalphanumeric").val();
//    if (scratchcard_isalphanumeric === "1") {
//        if (!txt.match(/[0-9a-zA-Z]/)) {
//            return false;
//        }
//    }
//    else if (scratchcard_isalphanumeric === "0") {
//        if (!txt.match("[0-9.]")) {
//            return false;
//        }
//    }
//}
function isValidDep(evt) {
    var txt = String.fromCharCode(evt.which);
    var depslip_isalphanumeric = $("#hdndepslip_isalphanumeric").val();
    if (depslip_isalphanumeric === "1") {
        if (!txt.match(/[0-9a-zA-Z]/)) {
            return false;
        }
    }
    else if (depslip_isalphanumeric === "0") {
        if (!txt.match("[0-9.]")) {
            return false;
        }
    }
}
function isValidSeal(evt) {
    var txt = String.fromCharCode(evt.which);
    var depslip_isalphanumeric = $("#hdnSealNO_isalphanumeric").val();
    if (depslip_isalphanumeric === "0") {
        if (!txt.match("[0-9.]")) {
            return false;
        }
    }
}

function checkDepositeSlip(currentID) {
    var depslip_minimum_legth = $("#hdndepslip_minimum_legth").val();
    var depslip_maximum_legth = $("#hdndepslip_maximum_legth").val();
    var value = $("#" + currentID).val();
    var charLength = value.length;
    var final = value / 1;
    if (final === 0) {
        swal("Error", "Enter a valid Dep-Slip No.", "error");
        $("#" + currentID).val('');
        return false;
    }
    if (charLength > depslip_maximum_legth) {
        swal("Error", 'Dep-Slip No Length is not valid, maximum ' + depslip_maximum_legth + ' allowed.', "error");
        $("#" + currentID).val(value.substring(0, depslip_maximum_legth));
        return false;
    }
    if (charLength < depslip_minimum_legth) {
        swal("Error", 'Dep-Slip No Length is not valid, minimum ' + depslip_minimum_legth + ' allowed.', "error");
        $("#" + currentID).val(value.substring(0, depslip_minimum_legth));
        return false;
    }
}
function checkSealNo(currentID) {
    var value = $("#" + currentID).val();
    var charLength = value.length;
    var final = value / 1;
    if (final === 0) {
        swal("Error", "Enter a valid Seal No.", "error");
        $("#" + currentID).val('');
        return false;
    }
}

function checkScratchCard(currentID) {
    var scratchcard_minimum_legth = $("#hdnscratchcard_minimum_legth").val();
    var scratchcard_maximum_legth = $("#hdnscratchcard_maximum_legth").val();
    var value = $("#" + currentID).val();
    var charLength = value.length;
    var final = value / 1;
    if (final === 0) {
        swal("Error", "Enter a valid Scratch Card No.", "error");
        $("#" + currentID).val('');
        return false;
    }
    if (charLength < scratchcard_minimum_legth) {
        swal("Error", 'Scratch Card Length is not valid, minimum ' + scratchcard_minimum_legth + ' allowed.', "error");
        $("#" + currentID).val(value.substring(0, scratchcard_minimum_legth));
        return false;
    }
    if (charLength > scratchcard_maximum_legth) {
        swal("Error", 'Scratch Card Length is not valid, maximum ' + scratchcard_maximum_legth + ' allowed.', "error");
        $("#" + currentID).val(value.substring(0, scratchcard_maximum_legth));
        return false;
    }
}

function ArrivalTimeATM(current) {
    var vstartTime = document.getElementById("txtArrivalTimeATM").value;
    var vendTime = document.getElementById("txtDepartureTimeATM").value;
    if (vendTime !== "") {
        var startTime = vstartTime.replace(':', '');
        var endTime = vendTime.replace(':', '');
        if (endTime <= startTime) {
            document.getElementById("txtArrivalTimeATM").value = "";
            swal("Error", "Arrival Time should be less than Departure Time", "error");
            return false;
        }
    }
}
function DepartureTimeATM(current) {
    var vstartTime = document.getElementById("txtArrivalTimeATM").value;
    var vendTime = document.getElementById("txtDepartureTimeATM").value;

    var startTime = vstartTime.replace(':', '');
    var endTime = vendTime.replace(':', '');
    if (endTime <= startTime) {
        document.getElementById("txtDepartureTimeATM").value = "";
        swal("Error", "Departure Time should be greater than Arrival Time", "error");
        return false;
    }
}
function ArrivalTimeChq(current) {
    var vstartTime = document.getElementById("txtArrivalTimeCheque").value;
    var vendTime = document.getElementById("txtDepartureTimeCheque").value;
    if (vendTime !== "") {
        var startTime = vstartTime.replace(':', '');
        var endTime = vendTime.replace(':', '');
        if (endTime <= startTime) {
            document.getElementById("txtArrivalTimeCheque").value = "";
            swal("Error", "Arrival Time should be less than Departure Time", "error");
            return false;
        }
    }
}
function DepartureTimeChq(current) {
    var vstartTime = document.getElementById("txtArrivalTimeCheque").value;
    var vendTime = document.getElementById("txtDepartureTimeCheque").value;

    var startTime = vstartTime.replace(':', '');
    var endTime = vendTime.replace(':', '');
    if (endTime <= startTime) {
        document.getElementById("txtDepartureTimeCheque").value = "";
        swal("Error", "Departure Time should be greater than Arrival Time", "error");
        return false;
    }
}
function ArrivalTime1(current) {
    var vstartTime = document.getElementById("txtArrivalTime1").value;
    var vendTime = document.getElementById("txtDepartureTime1").value;
    if (vendTime !== "") {
        var startTime = vstartTime.replace(':', '');
        var endTime = vendTime.replace(':', '');
        if (endTime <= startTime) {
            document.getElementById("txtArrivalTime1").value = "";
            swal("Error", "Arrival Time should be less than Departure Time", "error");
            return false;
        }
    }
}
function DepartureTime1(current) {
    var vstartTime = document.getElementById("txtArrivalTime1").value;
    var vendTime = document.getElementById("txtDepartureTime1").value;

    var startTime = vstartTime.replace(':', '');
    var endTime = vendTime.replace(':', '');
    if (endTime <= startTime) {
        document.getElementById("txtDepartureTime1").value = "";
        swal("Error", "Departure Time should be greater than Arrival Time", "error");
        return false;
    }
}
function ArrivalTime2(current) {
    var vstartTime = document.getElementById("txtArrivalTime2").value;
    var vendTime = document.getElementById("txtDepartureTime2").value;
    if (vendTime !== "") {
        var startTime = vstartTime.replace(':', '');
        var endTime = vendTime.replace(':', '');
        if (endTime <= startTime) {
            document.getElementById("txtArrivalTime2").value = "";
            swal("Error", "Arrival Time should be less than Departure Time", "error");
            return false;
        }
    }
}
function DepartureTime2(current) {
    var vstartTime = document.getElementById("txtArrivalTime2").value;
    var vendTime = document.getElementById("txtDepartureTime2").value;

    var startTime = vstartTime.replace(':', '');
    var endTime = vendTime.replace(':', '');
    if (endTime <= startTime) {
        document.getElementById("txtDepartureTime2").value = "";
        swal("Error", "Departure Time should be greater than Arrival Time", "error");
        return false;
    }
}
function ArrivalTime3(current) {
    var vstartTime = document.getElementById("txtArrivalTime3").value;
    var vendTime = document.getElementById("txtDepartureTime3").value;
    if (vendTime !== "") {
        var startTime = vstartTime.replace(':', '');
        var endTime = vendTime.replace(':', '');
        if (endTime <= startTime) {
            document.getElementById("txtArrivalTime3").value = "";
            swal("Error", "Arrival Time should be less than Departure Time", "error");
            return false;
        }
    }
}
function DepartureTime3(current) {
    var vstartTime = document.getElementById("txtArrivalTime3").value;
    var vendTime = document.getElementById("txtDepartureTime3").value;

    var startTime = vstartTime.replace(':', '');
    var endTime = vendTime.replace(':', '');
    if (endTime <= startTime) {
        document.getElementById("txtDepartureTime3").value = "";
        swal("Error", "Departure Time should be greater than Arrival Time", "error");
        return false;
    }
}


function viewSignature() {

    var dailyrunStopId = $('#hdntxtDailyrunStopId').val();
    var cdpid = $("#hdntxtcdpid").val();
    var StopClientCodeID = $("#ddlClientCode1 option:selected").val();
    if (StopClientCodeID === "" || StopClientCodeID === null) {
        //alert("Please Select Branch");
        swal("Empty Field", "Please Select Client", "error");
        return false;
    }
    var ajaxCallURL = '' + cdpSiteURL + '/CDPStop/cdpSignature';
    $.ajax({
        type: "GET",
        url: ajaxCallURL,
        data: { "dailyrunStopId": dailyrunStopId, "StopClientCodeID": StopClientCodeID, "cdpid": cdpid },
        success: function (data) {
            $("#divSignature").dialog({
                autoOpen: true,
                position: { my: "center", at: "top+200", of: window },
                width: 500,
                resizable: false,
                title: 'CDP Signature',
                modal: true,
                open: function () {
                    $('#divSignature').html(data);
                },
                buttons: {
                    Cancel: function () {
                        $(this).dialog("close");
                    }
                }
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
        }
    });
}
function btnSubmitChequepickupData() {
    var data = $("#hdnChequeSaveType").val();
    if (data === "Insert") {
        SubmitChequepickupData();
        bindStopList();
    }
    else if (data === "Update") {
        UpdateChequepickupData();
    }

}

//added by priyanka 09102024

function btnSubmitAddChequepickupData() {
    var data = $("#hdnChequeSaveType").val();
    if (data === "Insert") {
        SubmitAddChequepickupData();
        bindStopList();
    }
    else if (data === "Update") {
        UpdateAddChequepickupData();
    }

}

function SubmitChequepickupData() {
    var dailyrunid = $("#hdndailyrunid").val();
    var dailyrunstopid = $("#hdndailyrunstopid").val();
    var km = $("#txtStopKMCheque").val();
    var vehicletypeid = $("#hdnvehicletypeid").val();
    var departure_date = $("#txtDepartureDateCheque").val();
    var departure_time = $("#txtDepartureTimeCheque").val();
    var arrival_date = $("#txtArrivalDateCheque").val();
    var arrival_time = $("#txtArrivalTimeCheque").val();
    var stopid = $("#hdnStopId").val();
    var formatteddate = $('#hdnrundate').val();
    var parts = formatteddate.split('-');
    var rundate = parts[0] + '-' + parts[1] + '-' + parts[2];
    var branchid = $("#hdnbranchid").val();
    var servicetypeid = $('#ddlServiceTypeCheque option:selected').val();
    var requestno = $('#txtReqNo').val();
    var pickupamt = $('#txtChequeTotAmt').val();
    var quantity = $("#txtQuantity").val();
    var chequecustname = $("#txtCustomerName").val();
    var chequeaddress = $("#txtaddress").val();
    var ClientCode1 = $('#ddlClientCodeCQ option:selected').val();
    var chequesealno = $("#txtchequesealno").val();
    var regex = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;
    var dtRegex = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;

    if (requestno === "" || requestno === null || requestno === undefined) {
        swal("Empty Field", "Please enter Request Number ", "error");
        return false;
    }
    if (pickupamt === "" || pickupamt === null || pickupamt === undefined) {
        swal("Empty Field", "Please enter Pickup Amount ", "error");
        return false;
    }
    if (chequecustname === "" || chequecustname === null || chequecustname === undefined) {
        swal("Empty Field", "Please enter Customer Name ", "error");
        return false;
    }
    if (chequesealno === "" || chequesealno === null || chequesealno === undefined) {
        swal("Empty Field", "Please enter Seal Number ", "error");
        return false;
    }
   
    if (chequeaddress === "" || chequeaddress === null || chequeaddress === undefined) {
        swal("Empty Field", "Please enter Cheque Address ", "error");
        return false;
    }
    if (quantity === "" || quantity === null || quantity === undefined) {
        swal("Empty Field", "Please enter Valid Quantity Value ", "error");
        return false;
    }
    if (arrival_date === "" || arrival_date === null || arrival_date === undefined) {
        swal("Empty Field", "Please enter Arrival date", "error");
        return false;
    }
    if (arrival_time === "" || arrival_time === null || arrival_time === undefined) {
        swal("Empty Field", "Please enter Arrival time", "error");
        return false;
    }
    if (departure_date === "" || departure_date === null || departure_date === undefined) {
        swal("Empty Field", "Please enter Departure date", "error");
        return false;
    }
    if (departure_time === "" || departure_time === null || departure_time === undefined) {
        swal("Empty Field", "Please enter Departure time", "error");
        return false;
    }
    if (arrival_date !== "" || arrival_date !== null || arrival_date !== undefined) {
        if (!dtRegex.test(arrival_date)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (departure_date !== "" || departure_date !== null || departure_date !== undefined) {
        if (!dtRegex.test(departure_date)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (arrival_time !== "" || arrival_time !== null || arrival_time !== undefined) {
        if (!regex.test(arrival_time)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (departure_time !== "" || departure_time !== null || departure_time !== undefined) {
        if (!regex.test(departure_time)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (km === "" || km === null || km === undefined) {
        swal("Empty Field", "Please enter Pickup KM", "error");
        return false;
    }
    if (ClientCode1 === "" || ClientCode1 === "0" || ClientCode1 === null || ClientCode1 === undefined) {
        swal("Empty Field", "Please Select Client Code", "error");
        return false;
    }
   
    var pickUpDataCheque = {};
    pickUpDataCheque.dailyrunid = dailyrunid;
    pickUpDataCheque.dailyrunstopid = dailyrunstopid;
    pickUpDataCheque.km = km;
    pickUpDataCheque.vehicletypeid = vehicletypeid;
    pickUpDataCheque.PickupDate = departure_date;
    pickUpDataCheque.PickupTime = departure_time;
    pickUpDataCheque.ArrivlDate = arrival_date;
    pickUpDataCheque.ArrivlTime = arrival_time;
    pickUpDataCheque.addedby = "";
    pickUpDataCheque.stopid = stopid;
    pickUpDataCheque.rundate = rundate;
    pickUpDataCheque.branchid = branchid;
    pickUpDataCheque.servicetypeid = servicetypeid;
    pickUpDataCheque.pickupamt = pickupamt;
    pickUpDataCheque.requestno = requestno;
    pickUpDataCheque.quantity = quantity;
    pickUpDataCheque.chequecustname = chequecustname;
    pickUpDataCheque.chequeaddress = chequeaddress;
    pickUpDataCheque.stopclientcodeid = ClientCode1;
    pickUpDataCheque.Sealno = chequesealno;
    pickUpDataCheque.isFirstTime = "";
    pickUpDataCheque.retVal = "";
    pickUpDataCheque.retMessage = "";

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/SubmitPickUpDataCheque',
        data: '{PickUpDataCheque: ' + JSON.stringify(pickUpDataCheque) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.RetMessage;

            if (results.RetValue === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            else if (results.RetValue === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            else if (results.RetValue === "SUCCESS" || results.RetValue === "") {
                if (retMessage == "") {
                    retMessage = results.RetMessage;
                }
                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    /*loadDataByChequeAfterSave();*/
                    bindDepositeDataAfterSubmitCheque();
                    $("#hdnChequeSaveType").val("Update");
                    $("#nav_NillPickUpCheque").addClass("disabledField");
                    $("#nav_NoPickUpCheque").addClass("disabledField");
                    $("#nav_CancelPickupCheque").addClass("disabledField");
                    $(".headerField").removeAttr("disabled");
                    $(".headerField").attr("disabled", "disabled");
                    bindChequeDataAfterSubmit();
                });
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

//added by priyanka 09012024
function SubmitAddChequepickupData() {
    var dailyrunid = $("#hdndailyrunid").val();
    var dailyrunstopid = $("#hdndailyrunstopid").val();
    var km = $("#txtStopKMCheque").val();
    var vehicletypeid = $("#hdnvehicletypeid").val();
    var departure_date = $("#txtDepartureDateCheque").val();
    var departure_time = $("#txtDepartureTimeCheque").val();
    var arrival_date = $("#txtArrivalDateCheque").val();
    var arrival_time = $("#txtArrivalTimeCheque").val();
    var stopid = $("#hdnStopId").val();
    var formatteddate = $('#hdnrundate').val();
    var parts = formatteddate.split('-');
    var rundate = parts[0] + '-' + parts[1] + '-' + parts[2];
    var branchid = $("#hdnbranchid").val();
    var servicetypeid = $('#ddlServiceTypeCheque option:selected').val();
    var requestno = $('#txtReqNo').val();
    var pickupamt = $('#txtChequeTotAmt').val();
    var quantity = $("#txtQuantity").val();
    var chequecustname = $("#txtCustomerName").val();
    var chequeaddress = $("#txtaddress").val();
    var ClientCode1 = $('#ddlClientCodeCQ option:selected').val();
    var chequesealno = $("#txtchequesealno").val();
    var regex = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;
    var dtRegex = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;

    if (requestno === "" || requestno === null || requestno === undefined) {
        swal("Empty Field", "Please enter Request Number ", "error");
        return false;
    }
    if (pickupamt === "" || pickupamt === null || pickupamt === undefined) {
        swal("Empty Field", "Please enter Pickup Amount ", "error");
        return false;
    }
    if (chequecustname === "" || chequecustname === null || chequecustname === undefined) {
        swal("Empty Field", "Please enter Customer Name ", "error");
        return false;
    }
    if (chequesealno === "" || chequesealno === null || chequesealno === undefined) {
        swal("Empty Field", "Please enter Seal Number ", "error");
        return false;
    }
    if (chequeaddress === "" || chequeaddress === null || chequeaddress === undefined) {
        swal("Empty Field", "Please enter Cheque Address ", "error");
    }
    if (quantity === "" || quantity === null || quantity === undefined) {
        swal("Empty Field", "Please enter Valid Quantity Value ", "error");
        return false;
    }
    if (arrival_date === "" || arrival_date === null || arrival_date === undefined) {
        swal("Empty Field", "Please enter Arrival date", "error");
        return false;
    }
    if (arrival_time === "" || arrival_time === null || arrival_time === undefined) {
        swal("Empty Field", "Please enter Arrival time", "error");
        return false;
    }
    if (departure_date === "" || departure_date === null || departure_date === undefined) {
        swal("Empty Field", "Please enter Departure date", "error");
        return false;
    }
    if (departure_time === "" || departure_time === null || departure_time === undefined) {
        swal("Empty Field", "Please enter Departure time", "error");
        return false;
    }
    if (arrival_date !== "" || arrival_date !== null || arrival_date !== undefined) {
        if (!dtRegex.test(arrival_date)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (departure_date !== "" || departure_date !== null || departure_date !== undefined) {
        if (!dtRegex.test(departure_date)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (arrival_time !== "" || arrival_time !== null || arrival_time !== undefined) {
        if (!regex.test(arrival_time)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (departure_time !== "" || departure_time !== null || departure_time !== undefined) {
        if (!regex.test(departure_time)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (km === "" || km === null || km === undefined) {
        swal("Empty Field", "Please enter Pickup KM", "error");
        return false;
    }
    if (ClientCode1 === "" || ClientCode1 === "0" || ClientCode1 === null || ClientCode1 === undefined) {
        swal("Empty Field", "Please Select Client Code", "error");
        return false;
    }

    var pickUpDataCheque = {};
    pickUpDataCheque.dailyrunid = dailyrunid;
    pickUpDataCheque.dailyrunstopid = dailyrunstopid;
    pickUpDataCheque.km = km;
    pickUpDataCheque.vehicletypeid = vehicletypeid;
    pickUpDataCheque.PickupDate = departure_date;
    pickUpDataCheque.PickupTime = departure_time;
    pickUpDataCheque.ArrivlDate = arrival_date;
    pickUpDataCheque.ArrivlTime = arrival_time;
    pickUpDataCheque.addedby = "";
    pickUpDataCheque.stopid = stopid;
    pickUpDataCheque.rundate = rundate;
    pickUpDataCheque.branchid = branchid;
    pickUpDataCheque.servicetypeid = servicetypeid;
    pickUpDataCheque.pickupamt = pickupamt;
    pickUpDataCheque.requestno = requestno;
    pickUpDataCheque.quantity = quantity;
    pickUpDataCheque.chequecustname = chequecustname;
    pickUpDataCheque.chequeaddress = chequeaddress;
    pickUpDataCheque.stopclientcodeid = ClientCode1;
    pickUpDataCheque.Sealno = chequesealno;
    pickUpDataCheque.isFirstTime = "";
    pickUpDataCheque.retVal = "";
    pickUpDataCheque.retMessage = "";

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/SubmitPickUpDataCheque',
        data: '{PickUpDataCheque: ' + JSON.stringify(pickUpDataCheque) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.RetMessage;

            if (results.RetValue === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            else if (results.RetValue === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            else if (results.RetValue === "SUCCESS" || results.RetValue === "") {
                if (retMessage == "") {
                    retMessage = results.RetMessage;
                }
                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    // loadDataByChequeAfterSave();
                    //commented by priyanka on 10012024
                    // bindDepositeDataAfterSubmitCheque();
                    $("#hdnChequeSaveType").val("Insert");
                    $("#nav_NillPickUpCheque").addClass("disabledField");
                    $("#nav_NoPickUpCheque").addClass("disabledField");
                    $("#nav_CancelPickupCheque").addClass("disabledField");
                    $(".headerField").removeAttr("disabled");
                    $(".headerField").attr("disabled", "disabled");
                    bindChequeDataAfterSubmit();
                   
                    $("#txtLiabilityAmtCheque").val("").attr("disabled", false);
                    $("#txtTotalAmtCheque").val("").attr("disabled", false);
                    loadDataByChequeAfterSave();
                });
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

function UpdateChequepickupData() {
    var cdpid = $("#hdntxtcdpidchq").val();
    var dailyrunid = $("#hdndailyrunid").val();
    var dailyrunstopid = $("#hdndailyrunstopid").val();
    var km = $("#txtStopKMCheque").val();
    var vehicletypeid = $("#hdnvehicletypeid").val();
    var departure_date = $("#txtDepartureDateCheque").val();
    var departure_time = $("#txtDepartureTimeCheque").val();
    var arrival_date = $("#txtArrivalDateCheque").val();
    var arrival_time = $("#txtArrivalTimeCheque").val();
    var stopid = $("#hdnStopId").val();
    var rundate = $('#hdnrundate').val();
    var branchid = $("#hdnbranchid").val();
    var servicetypeid = $('#ddlServiceTypeCheque option:selected').val();
    var requestno = $('#txtReqNo').val();
    var pickupamt = $('#txtChequeTotAmt').val();
    var quantity = $("#txtQuantity").val();
    var chequecustname = $("#txtCustomerName").val();
    var chequeaddress = $("#txtaddress").val();
    var ClientCode1 = $('#ddlClientCodeCQ option:selected').val();
    var chequesealno = $("#txtchequesealno").val();
    var regex = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;
    var dtRegex = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;

    if (requestno === "" || requestno === null || requestno === undefined) {
        swal("Empty Field", "Please enter Request Number ", "error");
        return false;
    }
    if (pickupamt === "" || pickupamt === null || pickupamt === undefined) {
        swal("Empty Field", "Please enter Pickup Amount ", "error");
        return false;
    }
    if (chequecustname === "" || chequecustname === null || chequecustname === undefined) {
        swal("Empty Field", "Please enter Customer Name ", "error");
        return false;
    }
    if (chequesealno === "" || chequesealno === null || chequesealno === undefined) {
        swal("Empty Field", "Please enter Seal Number ", "error");
        return false;
    }
    if (chequeaddress === "" || chequeaddress === null || chequeaddress === undefined) {
        swal("Empty Field", "Please enter cheque Address ", "error");
        return false;
    }
    if (quantity === "" || quantity === null || quantity === undefined ) {
        swal("Empty Field", "Please enter Valid Quantity Value ", "error");
        return false;
    }
    if (arrival_date === "" || arrival_date === null || arrival_date === undefined) {
        swal("Empty Field", "Please enter Arrival date", "error");
        return false;
    }
    if (arrival_time === "" || arrival_time === null || arrival_time === undefined) {
        swal("Empty Field", "Please enter Arrival time", "error");
        return false;
    }
    if (departure_date === "" || departure_date === null || departure_date === undefined) {
        swal("Empty Field", "Please enter Departure date", "error");
        return false;
    }
    if (departure_time === "" || departure_time === null || departure_time === undefined) {
        swal("Empty Field", "Please enter Departure time", "error");
        return false;
    }
    if (arrival_date !== "" || arrival_date !== null || arrival_date !== undefined) {
        if (!dtRegex.test(arrival_date)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (departure_date !== "" || departure_date !== null || departure_date !== undefined) {
        if (!dtRegex.test(departure_date)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (arrival_time !== "" || arrival_time !== null || arrival_time !== undefined) {
        if (!regex.test(arrival_time)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (departure_time !== "" || departure_time !== null || departure_time !== undefined) {
        if (!regex.test(departure_time)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (km === "" || km === null || km === undefined) {
        swal("Empty Field", "Please enter Pickup KM", "error");
        return false;
    }
    if (ClientCode1 === "" || ClientCode1 === "0" || ClientCode1 === null || ClientCode1 === undefined) {
        swal("Empty Field", "Please Select Client Code", "error");
        return false;
    }

    var pickUpDataCheque = {};
    pickUpDataCheque.CdpId = cdpid;
    pickUpDataCheque.dailyrunid = dailyrunid;
    pickUpDataCheque.dailyrunstopid = dailyrunstopid;
    pickUpDataCheque.km = km;
    pickUpDataCheque.vehicletypeid = vehicletypeid;
    pickUpDataCheque.PickupDate = departure_date;
    pickUpDataCheque.PickupTime = departure_time;
    pickUpDataCheque.ArrivlDate = arrival_date;
    pickUpDataCheque.ArrivlTime = arrival_time;
    pickUpDataCheque.addedby = "";
    pickUpDataCheque.stopid = stopid;
    pickUpDataCheque.rundate = rundate;
    pickUpDataCheque.branchid = branchid;
    pickUpDataCheque.servicetypeid = servicetypeid;
    pickUpDataCheque.pickupamt = pickupamt;
    pickUpDataCheque.requestno = requestno;
    pickUpDataCheque.quantity = quantity;
    pickUpDataCheque.chequecustname = chequecustname;
    pickUpDataCheque.chequeaddress = chequeaddress;
    pickUpDataCheque.stopclientcodeid = ClientCode1;
    pickUpDataCheque.Sealno = chequesealno;
    pickUpDataCheque.isFirstTime = "";
    pickUpDataCheque.retVal = "";
    pickUpDataCheque.retMessage = "";

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/updatePickupDataCheque',
        data: '{PickUpDataCheque: ' + JSON.stringify(pickUpDataCheque) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.RetMessage;

            if (results.RetValue === "Failure") {
                swal("Error", retMessage, "error");
            }
            else if (results.RetValue === "Failure") {
                swal("Error", retMessage, "error");
            }
            else if (results.RetValue === "SUCCESS" || results.RetValue === "") {
                if (retMessage == "") {
                    retMessage = results.RetMessage;
                }
                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    /*loadDataByChequeAfterSave();*/
                    bindDepositeDataAfterSubmitCheque();
                    $("#nav_NillPickUpCheque").addClass("disabledField");
                    $("#nav_NoPickUpCheque").addClass("disabledField");
                    $("#nav_CancelPickupCheque").addClass("disabledField");
                    $(".headerField").removeAttr("disabled");
                    $(".headerField").attr("disabled", "disabled");
                    bindChequeDataAfterSubmit();
                });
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

//added by priyanka 11012024
function UpdateAddChequepickupData() {
    var cdpid = $("#hdntxtcdpidchq").val();
    var dailyrunid = $("#hdndailyrunid").val();
    var dailyrunstopid = $("#hdndailyrunstopid").val();
    var km = $("#txtStopKMCheque").val();
    var vehicletypeid = $("#hdnvehicletypeid").val();
    var departure_date = $("#txtDepartureDateCheque").val();
    var departure_time = $("#txtDepartureTimeCheque").val();
    var arrival_date = $("#txtArrivalDateCheque").val();
    var arrival_time = $("#txtArrivalTimeCheque").val();
    var stopid = $("#hdnStopId").val();
    var rundate = $('#hdnrundate').val();
    var branchid = $("#hdnbranchid").val();
    var servicetypeid = $('#ddlServiceTypeCheque option:selected').val();
    var requestno = $('#txtReqNo').val();
    var pickupamt = $('#txtChequeTotAmt').val();
    var quantity = $("#txtQuantity").val();
    var chequecustname = $("#txtCustomerName").val();
    var chequeaddress = $("#txtaddress").val();
    var ClientCode1 = $('#ddlClientCodeCQ option:selected').val();
    var chequesealno = $("#txtchequesealno").val();
    var regex = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;
    var dtRegex = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;

    if (requestno === "" || requestno === null || requestno === undefined) {
        swal("Empty Field", "Please enter Request Number ", "error");
        return false;
    }
    if (pickupamt === "" || pickupamt === null || pickupamt === undefined) {
        swal("Empty Field", "Please enter Pickup Amount ", "error");
        return false;
    }
    if (chequecustname === "" || chequecustname === null || chequecustname === undefined) {
        swal("Empty Field", "Please enter Customer Name ", "error");
        return false;
    }
    if (chequesealno === "" || chequesealno === null || chequesealno === undefined) {
        swal("Empty Field", "Please enter Seal Number ", "error");
        return false;
    }
    if (chequeaddress === "" || chequeaddress === null || chequeaddress === undefined) {
        swal("Empty Field", "Please enter Customer Address ", "error");
        return false;
    }
    if (quantity === "" || quantity === null || quantity === undefined) {
        swal("Empty Field", "Please enter Valid Quantity Value ", "error");
        return false;
    }
    if (arrival_date === "" || arrival_date === null || arrival_date === undefined) {
        swal("Empty Field", "Please enter Arrival date", "error");
        return false;
    }
    if (arrival_time === "" || arrival_time === null || arrival_time === undefined) {
        swal("Empty Field", "Please enter Arrival time", "error");
        return false;
    }
    if (departure_date === "" || departure_date === null || departure_date === undefined) {
        swal("Empty Field", "Please enter Departure date", "error");
        return false;
    }
    if (departure_time === "" || departure_time === null || departure_time === undefined) {
        swal("Empty Field", "Please enter Departure time", "error");
        return false;
    }
    if (arrival_date !== "" || arrival_date !== null || arrival_date !== undefined) {
        if (!dtRegex.test(arrival_date)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (departure_date !== "" || departure_date !== null || departure_date !== undefined) {
        if (!dtRegex.test(departure_date)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (arrival_time !== "" || arrival_time !== null || arrival_time !== undefined) {
        if (!regex.test(arrival_time)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (departure_time !== "" || departure_time !== null || departure_time !== undefined) {
        if (!regex.test(departure_time)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (km === "" || km === null || km === undefined) {
        swal("Empty Field", "Please enter Pickup KM", "error");
        return false;
    }
    if (ClientCode1 === "" || ClientCode1 === "0" || ClientCode1 === null || ClientCode1 === undefined) {
        swal("Empty Field", "Please Select Client Code", "error");
        return false;
    }

    var pickUpDataCheque = {};
    pickUpDataCheque.CdpId = cdpid;
    pickUpDataCheque.dailyrunid = dailyrunid;
    pickUpDataCheque.dailyrunstopid = dailyrunstopid;
    pickUpDataCheque.km = km;
    pickUpDataCheque.vehicletypeid = vehicletypeid;
    pickUpDataCheque.PickupDate = departure_date;
    pickUpDataCheque.PickupTime = departure_time;
    pickUpDataCheque.ArrivlDate = arrival_date;
    pickUpDataCheque.ArrivlTime = arrival_time;
    pickUpDataCheque.addedby = "";
    pickUpDataCheque.stopid = stopid;
    pickUpDataCheque.rundate = rundate;
    pickUpDataCheque.branchid = branchid;
    pickUpDataCheque.servicetypeid = servicetypeid;
    pickUpDataCheque.pickupamt = pickupamt;
    pickUpDataCheque.requestno = requestno;
    pickUpDataCheque.quantity = quantity;
    pickUpDataCheque.chequecustname = chequecustname;
    pickUpDataCheque.chequeaddress = chequeaddress;
    pickUpDataCheque.stopclientcodeid = ClientCode1;
    pickUpDataCheque.Sealno = chequesealno;
    pickUpDataCheque.isFirstTime = "";
    pickUpDataCheque.retVal = "";
    pickUpDataCheque.retMessage = "";

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/updatePickupDataCheque',
        data: '{PickUpDataCheque: ' + JSON.stringify(pickUpDataCheque) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.RetMessage;

            if (results.RetValue === "Failure") {
                swal("Error", retMessage, "error");
            }
            else if (results.RetValue === "Failure") {
                swal("Error", retMessage, "error");
            }
            else if (results.RetValue === "SUCCESS" || results.RetValue === "") {
                if (retMessage == "") {
                    retMessage = results.RetMessage;
                }
                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    $("#nav_NillPickUpCheque").addClass("disabledField");
                    $("#nav_NoPickUpCheque").addClass("disabledField");
                    $("#nav_CancelPickupCheque").addClass("disabledField");
                    $(".headerField").removeAttr("disabled");
                    $(".headerField").attr("disabled", "disabled");
                    bindChequeDataAfterSubmit();
                    //$("#txtDepartureTimeCheque").val("").attr("disabled", false);
                    //$("#txtStopKMCheque").val("").attr("disabled", false);
                    //$("#txtLiabilityAmtCheque").val("").attr("disabled", false);
                    //$("#txtTotalAmtCheque").val("").attr("disabled", false);
                    loadDataByChequeAfterSave();
                    });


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

function SubmitNoPickupDataCheque() {
    var ArrivalDate3 = $("#txtArrivalDateCheque3").val();
    var ArrivalTime3 = $("#txtArrivalTimeCheque3").val();
    var DepartureDate3 = $("#txtDepartureDateCheque3").val();
    var DepartureTime3 = $("#txtDepartureTimeCheque3").val();
    var StopKM3 = $("#txtStopKMCheque3").val();
    var NoPickupRemark = $("#w3remarkCheque4").val();
    var dailyrunid = $("#hdndailyrunid").val();
    var dailyrunstopid = $("#hdndailyrunstopid").val();
    var vehicletypeid = $("#hdnvehicletypeid").val();
    var rundate = $("#hdnrundate").val();
    var stopid = $("#hdnStopId").val();
    var branchid = $("#hdnbranchidChq").val();
    //var cdpid = $("#hdntxtcdpidchq").val();
    var AddEdit = $("#hdnAddEditCheque").val();
    var isFirstTime = $("#hdnisFirstTime").val();
    var Reason = $("#ddlReasonCheque3").val();
    var ServiceType3 = $('#ddlServiceTypeCheque3 option:selected').val();

    //var ClientCode3 = $('#ddlClientCode3 option:selected').val();
    var regex = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;
    var dtRegex = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;
    if (ArrivalDate3 === "" || ArrivalDate3 === null || ArrivalDate3 === undefined) {
        swal("Empty Field", "Please enter Arrival date", "error");
        return false;
    }
    if (ArrivalTime3 === "" || ArrivalTime3 === null || ArrivalTime3 === undefined) {
        swal("Empty Field", "Please enter Arrival time", "error");
        return false;
    }
    if (DepartureDate3 === "" || DepartureDate3 === null || DepartureDate3 === undefined) {
        swal("Empty Field", "Please enter Departure date", "error");
        return false;
    }
    if (DepartureTime3 === "" || DepartureTime3 === null || DepartureTime3 === undefined) {
        swal("Empty Field", "Please enter Departure time", "error");
        return false;
    }
    if (ArrivalDate3 !== "" || ArrivalDate3 !== null || ArrivalDate3 !== undefined) {
        if (!dtRegex.test(ArrivalDate3)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }
    if (DepartureDate3 !== "" || DepartureDate3 !== null || DepartureDate3 !== undefined) {
        if (!dtRegex.test(DepartureDate3)) {
            swal("Error", "Please enter valid Date format like DD-MM-yyyy.", "error");
            return false;
        }
    }

    if (ArrivalTime3 !== "" || ArrivalTime3 !== null || ArrivalTime3 !== undefined) {
        if (!regex.test(ArrivalTime3)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (DepartureTime3 !== "" || DepartureTime3 !== null || DepartureTime3 !== undefined) {
        if (!regex.test(DepartureTime3)) {
            swal("Error", "Please enter valid time in 24 hour format.", "error");
            return false;
        }
    }
    if (StopKM3 === "" || StopKM3 === null || StopKM3 === undefined) {
        swal("Empty Field", "Please enter Pickup KM", "error");
        return false;
    }
    if (Reason === "" || Reason === "0" || Reason === null || Reason === undefined) {
        swal("Empty Field", "Please Select Reason", "error");
        return false;
    }
    if (NoPickupRemark === "" || NoPickupRemark === null || NoPickupRemark === undefined) {
        swal("Empty Field", "Please Enter Remark", "error");
        return false;
    }
    var PickUp = {};
    PickUp.dailyrunid = dailyrunid;
    PickUp.dailyrunstopid = dailyrunstopid;
    PickUp.km = StopKM3;
    PickUp.vehicletypeid = vehicletypeid;
    PickUp.departure_date = DepartureDate3;
    PickUp.departure_time = DepartureTime3;
    PickUp.arrival_date = ArrivalDate3;
    PickUp.arrival_time = ArrivalTime3;
    PickUp.stopid = stopid;
    PickUp.rundate = rundate;
    PickUp.branchid = branchid;
    //PickUp.cdpid = cdpid;
    PickUp.remarks = NoPickupRemark;
    PickUp.flag = AddEdit;
    PickUp.isFirstTime = isFirstTime;
    PickUp.servicetypeid = ServiceType3;
    PickUp.Reason = Reason;

    $.ajax({
        type: "POST",
        cache: false,
        url: '' + cdpSiteURL + '/CDPStop/SubmitNoPickupData',
        data: '{NoPickupData: ' + JSON.stringify(PickUp) + '}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var results = JSON.parse(response);
            var retMessage = results.retMessage;
            if (results.retVal === "FAILURE") {
                swal("Error", retMessage, "error");
            }
            else if (results.retVal === "SUCCESS") {
                $("#hdntxtcdpidchq").val(results.ret_cdpsealid);

                $(".nav-item").removeClass("active");
                $(".tabBody").removeClass("active show");
                $("#nav_PickUpCheque").removeClass("disabledField");
                $("#nav_NillPickUpCheque").removeClass("disabledField");
                $("#nav_NoPickUpCheque").removeClass("disabledField");
                $("#nav_CancelPickupCheque").removeClass("disabledField");

                $("#nav_PickUpCheque").addClass("disabledField");
                $("#nav_NillPickUpCheque").addClass("disabledField");
                $("#nav_NoPickUpCheque").addClass("active");
                $("#nav_Three").addClass("active show");
                $("#nav_CancelPickupCheque").addClass("disabledField");
                $("#tblcheque").hide();

                swal({
                    title: "Wow!",
                    text: retMessage,
                    type: "success"
                }, function () {
                    bindDepositeDataAfterSubmitCheque();
                    bindStopList();
                });
            }
            else {
                swal("Error", results.retErrorData, "error");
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
function bindStopList() {

    var branchName = $('#ddlBranch option:selected').text();
    var pickupDate = $("#txtDateOfPickups").val();
    $("#spanBranch").text(branchName);
    $("#spanDateOfPickup").text(pickupDate);
    var branchid = $('#ddlBranch option:selected').val();
    var billtocustomerid = $('#ddlBillingCustomer option:selected').val();
    var customerid = $('#ddlCustomer option:selected').val();
    var pickupdate = $('#txtDateOfPickups').val();
    var dailyrunid = $('#ddlRouteNo option:selected').val();
    var stopName = $('#txtStopName').val();
    var depslipno = $('#txtDepositeSlipNo').val();
    var scratchcardno = $('#txtScratchCardNo').val();
    var pickupAmount = $('#txtPickupAmount').val();
    var flag = "ADD";
    var CdpStop = {};
    CdpStop.branchid = branchid;
    CdpStop.billtocustomerid = billtocustomerid;
    CdpStop.customerid = customerid;
    CdpStop.pickupdate = pickupdate;
    CdpStop.dailyrunid = dailyrunid;
    CdpStop.stopName = stopName;
    CdpStop.depslipno = depslipno;
    CdpStop.scratchcardno = scratchcardno;
    CdpStop.pickupamount = pickupAmount;
    CdpStop.flag = flag;
    CdpStop.cdpid = null;
    $("#hdnCDPId").val(null);

    $.ajax({
        type: "POST",
        url: '' + cdpSiteURL + '/CDPStop/SearchCDPStopEntry',
        data: '{cdp: ' + JSON.stringify(CdpStop) + '}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            var result = JSON.parse(response);

            var stopList = result.stopList;

            if (stopList.length !== 0) {
                $("#tbodyDepSlipDetails").empty();
                for (var r = 0; r < stopList.length; r++) {
                    var bind12 = "";
                    var clickViewData = "";
                    var activity = stopList[r].activity;
                    var serviceType = stopList[r].servicetype;
                    var stopType = stopList[r].stoptype;

                    //if (activity === "CIT") {
                    //    clickViewData = "ViewbyCIT(this)";
                    //    if (serviceType === "Cheque Pickup" || serviceType === "Cheque Deposit" || serviceType === "Cheque Deposit Service Failure") {
                    //        clickViewData = "ViewbyChequePickup(this)";
                    //    }
                    //    else if (serviceType === "ATM Cash Withdrawal") {
                    //        clickViewData = "ViewbyATM(this)";
                    //    }
                    //}
                    //else if (activity === "ATM") {
                    //    clickViewData = "ViewbyATM(this)";
                    //}


                    if (stopType === "Atm Withdrawal") {
                        clickViewData = "ViewbyATM(this)";
                    }
                    else if (stopType === "Cheque Pickup") {
                        clickViewData = "ViewbyChequePickup(this)";
                    }
                    else {
                        clickViewData = "ViewbyCIT(this)";
                    }
                    var activeClass = "";

                    var viewClickbtn = "";
                    var addedit = stopList[r].addedit;
                    if (addedit === "Add") {

                        viewClickbtn = '<a href="#" class="btnsm btnedit" title="Add" onclick="' + clickViewData + '"><i class="fa fa-plus"></i></a>';
                    }
                    else {
                        viewClickbtn = '<a href="#" class="btnsm btnedit" title="Edit" onclick="' + clickViewData + '"><i class="fa fa-eye"></i></a>';
                        activeClass = 'class="activeTrView"';
                    }
                    var serviceType = "";
                    var pickupamount = "";
                    var vpickupamount = "";
                    pickupamount = stopList[r].pickupamount;
                    vpickupamount = roundVal(pickupamount, 2);
                    if (stopList[r].servicetype.length > 10) {
                        serviceType = stopList[r].servicetype.substring(0, 40);
                    }
                    else {
                        serviceType = stopList[r].servicetype;
                    }
                    bind12 += '<tr ' + activeClass + '><td class="hdndisplayData">' + stopList[r].stopid + '</td><td>' + viewClickbtn + '</td><td>' + stopList[r].stopname + '</td><td>' + vpickupamount + '</td><td title="' + stopList[r].servicetype + '">' + serviceType + '</td><td>' + stopList[r].routeno + '</td>';
                    bind12 += '<td>' + stopList[r].pickuptypenew + '</td><td class="hdndisplayData">' + stopList[r].customer + '</td><td class="hdndisplayData">' + stopList[r].dailyrunstopid + '</td><td class="hdndisplayData">' + stopList[r].dailyrunid + '</td><td class="hdndisplayData">' + stopList[r].billingcustomer + '</td><td class="hdndisplayData">' + stopList[r].stopdesc + '</td><td class="hdndisplayData">' + stopList[r].arrival_date + '</td><td class="hdndisplayData">' + stopList[r].arrival_time + '</td><td class="hdndisplayData">' + stopList[r].departure_date + '</td>';
                    bind12 += '<td class="hdndisplayData">' + stopList[r].departure_time + '</td> <td class="hdndisplayData">' + stopList[r].km + '</td> <td class="hdndisplayData">' + stopList[r].libamount + '</td> <td class="hdndisplayData">' + stopList[r].vehicletypeid + '</td> <td class="hdndisplayData">' + stopList[r].addedit + '</td> <td class="hdndisplayData">' + stopList[r].rundate + '</td> <td class="hdndisplayData">' + stopList[r].activity1 + '</td> <td class="hdndisplayData">' + stopList[r].drservicetypeid + '</td> <td class="hdndisplayData">' + stopList[r].nil_servicetypeid + '</td>';
                    bind12 += '<td class="hdndisplayData">' + stopList[r].no_servicetypeid + '</td> <td class="hdndisplayData">' + stopList[r].depslip_isalphanumeric + '</td> <td class="hdndisplayData">' + stopList[r].depslip_minimum_legth + '</td> <td class="hdndisplayData">' + stopList[r].depslip_maximum_legth + '</td> <td class="hdndisplayData">' + stopList[r].scratchcard_isalphanumeric + '</td> <td class="hdndisplayData">' + stopList[r].scratchcard_minimum_legth + '</td> <td class="hdndisplayData">' + stopList[r].scratchcard_maximum_legth + '</td> <td>' + stopList[r].entryFrom + '</td> <td class="hdndisplayData">' + stopList[r].stoptype + '</td> <td class="hdndisplayData">' + stopList[r].pickupamount + '</td><td class="hdndisplayData">' + stopList[r].stopclientcodeid + '</td><td class="hdndisplayData">' + stopList[r].Reason + '</td><td class="hdndisplayData">' + stopList[r].IsDfsVisible + '</td></tr>';
                    $("#tbodyDepSlipDetails").append(bind12);
                }
            }
            else {
                $("#tbodyDepSlipDetails").empty();
            }
        }
    });
}

//---5-4-2022
function SearchCDPStopEntry_DataById() {
    $("#stopWithCIT").removeClass("rowdisabled");

    $("#stopWithCIT").addClass("rowdisabled");

    $("#tbodyCitHeader").empty();
    var bindCit = "";
    bindCit += '<tr><th title=""><span id="spanBranch"></span></th><th><span id="spanDateOfPickup"><i></i></span></th><th><span id="spanStopName"></span></th> <th><span id="spanBilling"></span></th>';
    bindCit += '<th><span id="spancustomer"></span></th> <th><span id="spanStopDesc"></span></th></tr>';

    $("#tbodyCitHeader").append(bindCit);

    $("#TotalAmt1").removeClass("hdndisplayData");
    $("#TotalAmt1").addClass("hdndisplayData");
    $("#divDenomNamt").removeClass("disabledBtn");
    $("#divDenomNamt").addClass("disabledBtn");
    $('#chkDenom').prop('checked', true);

    var CdpStop = {};
    CdpStop.branchid = $("#hdnBranchId").val();
    CdpStop.billtocustomerid = 0;
    CdpStop.customerid = 0;
    CdpStop.pickupdate = $("#hdnPickUpDate").val();
    CdpStop.dailyrunid = null;
    CdpStop.stopName = null;
    CdpStop.depslipno = null;
    CdpStop.scratchcardno = null;
    CdpStop.flag = "Edit";
    CdpStop.cdpid = $("#hdnCDPId").val();
    //$("#divPartial").html('');
    $.ajax({
        type: "POST",
        url: '' + cdpSiteURL + '/CDPStop/SearchCDPStopEntry',
        data: '{cdp: ' + JSON.stringify(CdpStop) + '}',
        contentType: "application/json; charset=utf-8",
        success: function (response) {

            // $("#divPartial").html(response);

            var result = JSON.parse(response);
            var stopList = result.stopList;
            $(".tdNote").text('0');
            $(".tdCoin").text('0');
            $(".clsNote").val('');
            $(".clsCoin").val('');

            $(".inptField").val('');
            $(".ddlField").val('0');
            if (stopList.length !== 0) {
                $("#tbodyDepSlipDetails").empty();
                $("#tbodyDepositeSlipsUnderStop").empty();
                $("#tbodyCompletedStopRoute").empty();
                for (var r = 0; r < stopList.length; r++) {
                    var bind12 = "";
                    var clickViewData = "";
                    var activity = stopList[r].activity;

                    if (activity === "CIT") {
                        clickViewData = "ViewbyCIT(this)";
                    }
                    else if (activity === "ATM") {
                        clickViewData = "ViewbyATM(this)";
                    }
                    var activeClass = "";

                    var viewClickbtn = "";
                    var addedit = stopList[r].addedit;
                    if (addedit === "Add") {

                        viewClickbtn = '<a href="#" class="btnsm btnedit" title="Add" onclick="' + clickViewData + '"><i class="fa fa-plus"></i></a>';
                    }
                    else {
                        viewClickbtn = '<a href="#" class="btnsm btnedit" title="Edit" onclick="' + clickViewData + '"><i class="fa fa-eye"></i></a>';
                        activeClass = 'class="activeTrView"';
                    }
                    var serviceType = "";
                    var pickupamount = "";
                    var vpickupamount = "";
                    pickupamount = stopList[r].pickupamount;
                    vpickupamount = roundVal(pickupamount, 2);
                    if (stopList[r].servicetype.length > 10) {
                        serviceType = stopList[r].servicetype.substring(0, 40);
                    }
                    else {
                        serviceType = stopList[r].servicetype;
                    }
                    bind12 += '<tr ' + activeClass + '><td class="hdndisplayData">' + stopList[r].stopid + '</td><td>' + viewClickbtn + '</td><td>' + stopList[r].stopname + '</td><td>' + vpickupamount + '</td><td title="' + stopList[r].servicetype + '">' + serviceType + '</td><td>' + stopList[r].routeno + '</td>';
                    bind12 += '<td>' + stopList[r].pickuptypenew + '</td><td class="hdndisplayData">' + stopList[r].customer + '</td><td class="hdndisplayData">' + stopList[r].dailyrunstopid + '</td><td class="hdndisplayData">' + stopList[r].dailyrunid + '</td><td class="hdndisplayData">' + stopList[r].billingcustomer + '</td><td class="hdndisplayData">' + stopList[r].stopdesc + '</td><td class="hdndisplayData">' + stopList[r].arrival_date + '</td><td class="hdndisplayData">' + stopList[r].arrival_time + '</td><td class="hdndisplayData">' + stopList[r].departure_date + '</td>';
                    bind12 += '<td class="hdndisplayData">' + stopList[r].departure_time + '</td> <td class="hdndisplayData">' + stopList[r].km + '</td> <td class="hdndisplayData">' + stopList[r].libamount + '</td> <td class="hdndisplayData">' + stopList[r].vehicletypeid + '</td> <td class="hdndisplayData">' + stopList[r].addedit + '</td> <td class="hdndisplayData">' + stopList[r].rundate + '</td> <td class="hdndisplayData">' + stopList[r].activity1 + '</td> <td class="hdndisplayData">' + stopList[r].drservicetypeid + '</td> <td class="hdndisplayData">' + stopList[r].nil_servicetypeid + '</td>';
                    bind12 += '<td class="hdndisplayData">' + stopList[r].no_servicetypeid + '</td> <td class="hdndisplayData">' + stopList[r].depslip_isalphanumeric + '</td> <td class="hdndisplayData">' + stopList[r].depslip_minimum_legth + '</td> <td class="hdndisplayData">' + stopList[r].depslip_maximum_legth + '</td> <td class="hdndisplayData">' + stopList[r].scratchcard_isalphanumeric + '</td> <td class="hdndisplayData">' + stopList[r].scratchcard_minimum_legth + '</td> <td class="hdndisplayData">' + stopList[r].scratchcard_maximum_legth + '</td> <td>' + stopList[r].entryFrom + '</td><td class="hdndisplayData">' + stopList[r].stopclientcodeid + '</td><td class="hdndisplayData">' + stopList[r].IsDfsVisible + '</td></tr>';
                    $("#tbodyDepSlipDetails").append(bind12);
                }

            }
            else {
                $("#tbodyDepSlipDetails").empty();
                //var emptyRoute = '<tr> <td colspan="7" valign="bottom" style="text-align: center">No Record Found</td></tr>';
                //$("#tbodyDepSlipDetails").append(emptyRoute);
            }


            activeAjaxConnections--;

            $("a.btnedit").click();
        },
        error: function (xhr) {
            activeAjaxConnections--;
            if (xhr.status === 0) {
                location.reload();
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
function showSweetAlert(exceptionMessage) {
    Swal.fire({
        title: 'Error!',
        text: exceptionMessage,
        icon: 'error',
        confirmButtonText: 'OK'
    });
}
